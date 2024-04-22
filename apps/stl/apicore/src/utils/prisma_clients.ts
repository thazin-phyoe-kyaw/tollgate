import { PrismaClient } from "@prisma/client";

let gateCodes: string[] = [];
if (process.env.GATE_CODES) {
  gateCodes = process.env.GATE_CODES?.split(",");
}

if (gateCodes.length === 0) {
  gateCodes = ["PYG", "TPK"]; //, "TTT", "KK", "KP"];
}

const prismaClients: { [key: string]: PrismaClient } = gateCodes.reduce((acc: { [key: string]: PrismaClient }, code: string) => {
  acc[code] = new PrismaClient({
    datasourceUrl: `sqlserver://192.168.1.100\\SQLEXPRESS;database=TGMS.${code};username=sa;password=password@123;trustServerCertificate=true;`,
  });
  return acc;
}, {});

console.log("prismaClients", Object.keys(prismaClients));
export default prismaClients;
