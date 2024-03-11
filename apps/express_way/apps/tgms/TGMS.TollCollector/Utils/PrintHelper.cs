using IV.SlipPrinter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TGMS.TollCollector.Utils {
    public static class PrintHelper {
        public static List<PrintLine> GetSlipHeader() {
            var printlines = new List<PrintLine>();
            return printlines;
        }
        //public static async void PrintShiftSummary() {
        //    var graphQl = new GraphQLService(AppState.Instance.DataApiUrl);
        //    var record = await graphQl.GetParkingRecords();
        //    var summary = GetParkingSummaryInternal(record);

        //    var printlines = PrintHelper.GetSlipHeader();
        //    printlines.Add(new PrintLine("Casher Summary"));
        //    printlines.Add(new PrintLine("Time", DateTime.Now.ToStr()));
        //    printlines.Add(new PrintLine("Casher", AppState.Instance.User.name));
        //    printlines.Add(new PrintLine("Gate", AppState.Instance.GateName));
        //    printlines.Add(new PrintLine());
        //    printlines.Add(new PrintLine($"{AppState.Instance.VehicleType} Count", summary.CarCount.ToString("#,##0")));
        //    printlines.Add(new PrintLine($"Free & Season {AppState.Instance.VehicleType} Count", summary.FreeCarCount.ToString("#,##0")));
        //    printlines.Add(new PrintLine($"Redemption {AppState.Instance.VehicleType} Count", summary.RedemptionCarCount.ToString("#,##0")));
        //    printlines.Add(new PrintLine("Amount", $"{AppState.Instance.CurrencySign} {summary.CollectedAmount:#,##0}"));

        //    var slipPrinter = new SlipPrinter(printlines, AppState.Instance.PrinterType);
        //    slipPrinter.Print();
        //}

        //public static async void PrintSupervisorSummary(DateTime from, DateTime to) {
        //    var graphQl = new GraphQLService(AppState.Instance.DataApiUrl);
        //    var record = await graphQl.GetParkingRecordsByTime(from,to);
        //    var summary = GetParkingSummaryInternal(record);

        //    var printlines = PrintHelper.GetSlipHeader();
        //    printlines.Add(new PrintLine("Supervisor Summary"));
        //    printlines.Add(new PrintLine("Time", DateTime.Now.ToStr()));
        //    printlines.Add(new PrintLine("Supervisor", AppState.Instance.User.name));
        //    printlines.Add(new PrintLine("Gate", AppState.Instance.GateName));
        //    printlines.Add(new PrintLine("From", from.ToLocalTime().ToStr()));
        //    printlines.Add(new PrintLine("To", to.ToLocalTime().ToStr()));
        //    printlines.Add(new PrintLine());
        //    printlines.Add(new PrintLine($"{AppState.Instance.VehicleType} Count", summary.CarCount.ToString("#,##0")));
        //    printlines.Add(new PrintLine($"Free & Season {AppState.Instance.VehicleType} Count", summary.FreeCarCount.ToString("#,##0")));
        //    printlines.Add(new PrintLine($"Redemption {AppState.Instance.VehicleType} Count", summary.RedemptionCarCount.ToString("#,##0")));
        //    printlines.Add(new PrintLine("Amount", $"{AppState.Instance.CurrencySign} {summary.CollectedAmount:#,##0}"));

        //    var slipPrinter = new SlipPrinter(printlines, AppState.Instance.PrinterType);
        //    slipPrinter.Print();
        //}

        //private static ParkingSummary GetParkingSummaryInternal(List<ParkingRecord> prList) {

        //    var totalFee = prList.Sum(pr => pr.collected_amount);
        //    var totalCarCount = prList.Count;
        //    var totalFreeCarCount = prList.Count(pr => pr.special_pass_id != null);
        //    var totalRedemptionCarCount = prList.Count(pr => pr.redemption_id != null);

        //    var summary = new ParkingSummary { CollectedAmount = totalFee, CarCount = totalCarCount, FreeCarCount = totalFreeCarCount, RedemptionCarCount = totalRedemptionCarCount };

        //    return summary;
        //}
    }
}
