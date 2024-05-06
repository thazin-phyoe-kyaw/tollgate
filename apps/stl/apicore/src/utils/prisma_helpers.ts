import { PrismaClient } from "@prisma/client";

export async function getTollSummaryByDate(prisma: PrismaClient, date: string) {
  try {
    const result = await prisma.$queryRaw`EXEC GetTollSummary ${date}`;
    return result;
  } catch (error) {
    console.log("error", error);
    return null;
  }
}
