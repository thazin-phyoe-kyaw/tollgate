export class TollRecord {
  Shift!: string;
  Class!: string;
  LoadedCount!: number;
  UnloadedCount!: number;
  LoadFare!: number;
  UnloadedFare!: number;
  TotalCount!: number;
  TotalFare!: number;

  constructor(Shift: string, Class: string, LoadedCount: number, UnloadedCount: number, TotalCount: number, TotalFare: number) {
    this.Shift = Shift;
    this.Class = Class;
    this.LoadedCount = LoadedCount;
    this.UnloadedCount = UnloadedCount;
    this.TotalCount = TotalCount;
    this.TotalFare = TotalFare;
  }
}

export class DailyShiftSummary {
  Shift: string;
  Class: string;
  LoadedCount: number;
  UnloadedCount: number;
  LoadedFare: number;
  UnLoadedFare: number;
  TotalFare: number;
  TotalCount: number;
  Date: Date;
  SubLaneId: number;
  ShiftId: number;
  LaneId: number;
  LaneName: string;
  constructor(
    Shift: string,
    Class: string,
    LoadedCount: number,
    UnloadedCount: number,
    TotalCount: number,
    TotalFare: number,
    Date: Date,
    SubLaneId: number,
    ShiftId: number,
    LaneId: number,
    LaneName: string
  ) {
    this.Shift = Shift;
    this.Class = Class;
    this.LoadedCount = LoadedCount;
    this.UnloadedCount = UnloadedCount;
    this.TotalCount = TotalCount;
    this.TotalFare = TotalFare;
    this.Date = Date;
    this.SubLaneId = SubLaneId;
    (this.ShiftId = ShiftId), (this.LaneId = LaneId), (this.LaneName = LaneName);
  }
}

export class DailyReport {
  Date: Date;
  Shift!: string;
  ShiftId: number;
  SubLaneId: number;
  LaneDirection!: string;
  LaneDirectionId: number;
  Class1Count!: number;
  Class1Ton!: number;
  Class1Amount!: number;
  Class2Count!: number;
  Class2Ton!: number;
  Class2Amount!: number;
  Class3Count!: number;
  Class3Ton!: number;
  Class3Amount!: number;
  Class4Count!: number;
  Class4Ton!: number;
  Class4Amount!: number;
  Class5Count!: number;
  Class5Ton!: number;
  Class5Amount!: number;
  Class6Count!: number;
  Class6Ton!: number;
  Class6Amount!: number;
  Class7Count!: number;
  Class7Ton!: number;
  Class7Amount!: number;
  Class8Count!: number;
  Class8Ton!: number;
  Class8Amount!: number;
  AllClassCarCount!: number;
  AllClassAmount!: number;
}
