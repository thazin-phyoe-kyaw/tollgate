import { PrismaClient } from "@prisma/client";

let gateCodes: string[] = [];
if (process.env.GATE_CODES) {
  gateCodes = process.env.GATE_CODES?.split(",");
}

if (gateCodes.length === 0) {
  gateCodes = ["YT", "PYGBGO", "TPK", "TTT", "KYP", "KK"];
}

const prismaClients: { [key: string]: PrismaClient } = gateCodes.reduce((acc: { [key: string]: PrismaClient }, code: string) => {
  if (!code) {
    code = "PYGBGO";
  }
console.log(`sqlserver://${process.env.DB_SERVER};database=TGMS.${code};username=sa;password=password@123;trustServerCertificate=true;`)
  acc[code] = new PrismaClient({
    datasourceUrl: `sqlserver://${process.env.DB_SERVER};database=TGMS.${code};username=sa;password=password@123;trustServerCertificate=true;`,
  });

  return acc;
}, {});
export default prismaClients;
// console.log( `${process.env.DB_URL};database=TGMS.${code};username=sa;password=password@123;trustServerCertificate=true;`)
// datasourceUrl: `sqlserver://192.168.1.100\SQLEXPRESS;database=TGMS.TTT;username=sa;password=password@123;trustServerCertificate=true;`
