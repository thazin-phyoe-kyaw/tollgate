using System;
using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using IV.MailSender;
using IV.MailSenderController.DataContext;
using IV.MailSenderController.Helper;
using Quartz;

namespace IV.MailSenderController
{
	public class MailSendingJob : IJob
	{

        public Task Execute(IJobExecutionContext context)
        {
            
        
            var fileBytes = PreapreAttachment();
            var summaryfileBytes = PreapreAttachmentSummary();
            var date = DateTime.Now.ToLocalTime().ToReportStr();
            var emailName = $"dailyreport_{date}.xlsx";
            var mail = EMailComposer.CreateMail(AppState.Instance.ToMail, AppState.Instance.Mail, "dailyreport", "", fileBytes, summaryfileBytes, emailName);

            // return EMailSender.SendEmail(mail);

            Console.WriteLine("Task");
            return Task.CompletedTask;
        }

        public static byte[] PreapreAttachmentSummary() {
            byte[] fileContent;
            var tonow = DateTime.Now;
                var todate = new DateTime(
                    tonow.Year,
                    tonow.Month,
                    tonow.Day,
                    tonow.Hour,
                    0, // Set minutes to 0
                    0,
                    0
                ); 
            var fromnow = DateTime.Now;
            var from = new DateTime(
                    fromnow.Year,
                    fromnow.Month,
                    fromnow.Day,
                    fromnow.Hour,
                    0, // Set minutes to 0
                    0,
                    0
                );
            var fromdate = from.AddHours(-6);
            var dbcontext = new TGMSContext();
            var tollRecord = dbcontext.TollRecords.Where(t=>t.CreatedAt>fromdate && t.CreatedAt<=todate).Take(1000000).ToList();
            var count = 0;
            var amount = 0;

            var summaries = tollRecord
                      .GroupBy(tr => tr.VehicleClass)
                      .Select(g => new Summary {
                          VehicleClass = g.Key,
                          Count = g.Count(tr => tr.TotalFare > 0),
                          FreeCount = g.Count(tr => tr.TotalFare == 0),
                          Amount = g.Sum(tr => tr.TotalFare)
                      })
                      .OrderBy(s => Convert.ToInt16(s.VehicleClass)) // Sorting by VehicleClass
                      .ToList();

            int countSum = summaries.Sum(s => s.Count);
            int freeCountSum = summaries.Sum(s => s.FreeCount);
            int amountSum = summaries.Sum(s => s.Amount);

            // Add the total summary
            summaries.Add(new Summary {
                VehicleClass = "Total",
                Count = countSum,
                FreeCount = freeCountSum,
                Amount = amountSum
            });


            // Creating an Excel file with ClosedXML
            using (var workbook = new XLWorkbook()) {
                var worksheet = workbook.Worksheets.Add("Sample Sheet");
                if (tollRecord.Count > 0) {
                    count = tollRecord.Count;
                    amount = tollRecord.Sum(pr => pr.TollFare);
                }



                worksheet.Cell(1, 1).Value = "From Time";
                worksheet.Cell(1, 2).Value = fromdate.ToStr();
                worksheet.Cell(1, 3).Value = "To Time";
                worksheet.Cell(1, 4).Value = todate.ToStr();

                worksheet.Cell(2, 1).Value = "Count";
                worksheet.Cell(2, 2).Value = count;
                worksheet.Cell(2, 3).Value = "Total Cash Amount";
                worksheet.Cell(2, 4).Value = amount;


                worksheet.Cell(3, 1).Value = "Vehicle Class";
                worksheet.Cell(3, 2).Value = "Fee Collected Count";
                worksheet.Cell(3, 3).Value = "Free Count";
                worksheet.Cell(3, 4).Value = "Total Amount";
                var i = 4;
                if (summaries.Count > 0) {
                    foreach (var record in summaries) {
                        worksheet.Cell(i, 1).Value = record.VehicleClass;
                        worksheet.Cell(i, 2).Value = record.Count;
                        worksheet.Cell(i, 3).Value = record.FreeCount;
                        worksheet.Cell(i, 4).Value = record.Amount;
                        i++;
                    }


                }

                using (var stream = new MemoryStream()) {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    fileContent = stream.ToArray();
                    return fileContent;
                }
            }

        }

        public static byte[] PreapreAttachment() {
            byte[] fileContent;
            var tonow = DateTime.Now;
            var todate = new DateTime(
                tonow.Year,
                tonow.Month,
                tonow.Day,
                tonow.Hour,
                0, // Set minutes to 0
                0,
                0
            );
            var fromnow = DateTime.Now;
            var from = new DateTime(
                    fromnow.Year,
                    fromnow.Month,
                    fromnow.Day,
                    fromnow.Hour,
                    0, // Set minutes to 0
                    0,
                    0
                );
            var fromdate = from.AddHours(-6);

            var dbcontext = new TGMSContext();
            var tollRecord = dbcontext.TollRecords.Where(t => t.CreatedAt > fromdate && t.CreatedAt <= todate).Take(1000000).ToList();
            var count = 0;
            var freecount = 0;
            var amount = 0;

            // Creating an Excel file with ClosedXML
            using (var workbook = new XLWorkbook()) {
                var worksheet = workbook.Worksheets.Add("Sample Sheet");
                if (tollRecord.Count > 0) {
                    count = tollRecord.Where(t=>t.TollFare>0).ToList().Count;
                    freecount= tollRecord.Where(t => t.TollFare <= 0).ToList().Count;
                    amount = tollRecord.Sum(pr => pr.TollFare);
                }



                worksheet.Cell(1, 1).Value = "From Time";
                worksheet.Cell(1, 2).Value = fromdate.ToStr();
                worksheet.Cell(1, 3).Value = "To Time";
                worksheet.Cell(1, 4).Value = todate.ToStr();

                worksheet.Cell(2, 1).Value = "Count";
                worksheet.Cell(2, 2).Value = count;
                worksheet.Cell(2, 3).Value = "Free Count";
                worksheet.Cell(2, 4).Value = freecount;
                worksheet.Cell(2, 5).Value = "Total Cash Amount";
                worksheet.Cell(2, 6).Value = amount;


                worksheet.Cell(3, 1).Value = "Vehicle Id";
                worksheet.Cell(3, 2).Value = "Vehicle Class";
                worksheet.Cell(3, 3).Value = "Total Amount";
                worksheet.Cell(3, 4).Value = "Toll Lane";
                worksheet.Cell(3, 5).Value = "Cashier";
                worksheet.Cell(3, 6).Value = "Created Time";
                var i = 4;
                if (tollRecord.Count > 0) {
                    foreach (var record in tollRecord) {
                        worksheet.Cell(i, 1).Value = record.VehicleId;
                        worksheet.Cell(i, 2).Value = record.VehicleClass;
                        worksheet.Cell(i, 3).Value = record.TollFare;
                        worksheet.Cell(i, 4).Value = record.TollLaneName;
                        worksheet.Cell(i, 5).Value = record.Cashier;
                        worksheet.Cell(i, 6).Value = record.CreatedAt.ToLocalTime().ToStr();
                        i++;
                    }


                }

                using (var stream = new MemoryStream()) {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    fileContent = stream.ToArray();
                    return fileContent;
                }
            }

        }
    }
}

