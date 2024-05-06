BEGIN TRY

BEGIN TRAN;

-- CreateTable
CREATE TABLE [dbo].[AppConfigs] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Name] NVARCHAR(max) NOT NULL,
    [TollgateId] INT NOT NULL,
    [TollLaneId] INT,
    [Value] NVARCHAR(max),
    [Value2] NVARCHAR(max),
    [Value3] NVARCHAR(max),
    CONSTRAINT [PK_AppConfigs] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[ExtraChargeDetails] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Charge] DECIMAL(18,2) NOT NULL,
    [OverweightChargeTimes] DECIMAL(18,2) NOT NULL,
    [ExtraChargeId] INT NOT NULL,
    [VehicleClassId] INT NOT NULL,
    CONSTRAINT [PK_dbo.ExtraChargeDetails] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[ExtraCharges] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Name] NVARCHAR(max),
    [TollgateId] INT NOT NULL,
    CONSTRAINT [PK_dbo.ExtraCharges] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[FreePassGroups] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Name] NVARCHAR(max),
    CONSTRAINT [PK_dbo.FreePassGroups] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[FreePassTypes] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Name] NVARCHAR(max),
    [Description] NVARCHAR(max),
    [FreePassGroupId] INT NOT NULL,
    CONSTRAINT [PK_dbo.FreePassTypes] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[LaneOperators] (
    [Id] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF__LaneOperator__Id__7A672E12] DEFAULT newsequentialid(),
    [Name] NVARCHAR(max),
    [OperatorType] INT NOT NULL,
    [DOB] DATETIME,
    [JoinDate] DATETIME,
    [Education] NVARCHAR(max),
    [Address] NVARCHAR(max),
    [OperatorCode] NVARCHAR(max),
    [ShiftId] INT,
    [Password] NVARCHAR(max),
    [Fingerprint] NVARCHAR(max),
    [FingerprintRecordDate] DATETIME,
    [TollgateId] INT NOT NULL,
    [OperatorHelperId] UNIQUEIDENTIFIER,
    [OldId] INT,
    CONSTRAINT [PK_dbo.LaneOperators] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[NRICs] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [RegionCode] INT NOT NULL,
    [TownshipCode] NVARCHAR(max),
    [Number] NVARCHAR(max),
    [NRICType] INT NOT NULL,
    CONSTRAINT [PK_dbo.NRICs] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[RoadDirections] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Name] NVARCHAR(max),
    [Description] NVARCHAR(max),
    CONSTRAINT [PK_dbo.RoadDirections] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[ShiftPlans] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [ShiftName] NVARCHAR(max),
    CONSTRAINT [PK_dbo.ShiftPlans] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[SubLaneCoverageDistances] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Name] NVARCHAR(max),
    [Description] NVARCHAR(max),
    [SortOrder] INT NOT NULL,
    [Factor] DECIMAL(18,2) NOT NULL,
    [CoverageDistanceInInch] INT NOT NULL,
    [CoverageFrom] INT NOT NULL,
    [CoverageTo] INT NOT NULL,
    [TollGateId] INT NOT NULL CONSTRAINT [DF__SubLaneCo__TollG__7B5B524B] DEFAULT 0,
    CONSTRAINT [PK_dbo.SubLaneCoverageDistances] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[SubLaneMaps] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [IsPrimary] BIT NOT NULL,
    [SubLane_Id] INT,
    [TollLane_Id] INT,
    CONSTRAINT [PK_dbo.SubLaneMaps] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[SubLanes] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Name] NVARCHAR(max),
    [Description] NVARCHAR(max),
    [SortOrder] INT NOT NULL,
    [Factor] DECIMAL(18,2),
    [CoverageDistanceInInch] INT NOT NULL,
    [CoverageFrom] INT NOT NULL,
    [CoverageTo] INT NOT NULL,
    [TollGateId] INT NOT NULL,
    [IsFullDistance] INT NOT NULL,
    [CollectToll] INT NOT NULL,
    CONSTRAINT [PK_dbo.SubLanes] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[TollExtraCharges] (
    [Id] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF__TollExtraCha__Id__7C4F7684] DEFAULT newsequentialid(),
    [ExtraChargeName] NVARCHAR(max),
    [ExtraCharge] DECIMAL(18,2) NOT NULL,
    [OverweightExtraCharge] DECIMAL(18,2) NOT NULL,
    [OverweightChargeTimes] DECIMAL(18,2) NOT NULL,
    [OverweightTon] DECIMAL(18,2) NOT NULL,
    [TollId] UNIQUEIDENTIFIER NOT NULL,
    [ExtraChargeDetailId] INT NOT NULL,
    CONSTRAINT [PK_dbo.TollExtraCharges] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[TollFares] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Fare] DECIMAL(18,2) NOT NULL,
    [VehicleClassId] INT NOT NULL,
    [TollgateId] INT NOT NULL,
    [RoadDirectionId] INT NOT NULL,
    CONSTRAINT [PK_dbo.TollFares] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[Tollgates] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Name] NVARCHAR(max),
    [Description] NVARCHAR(max),
    [Code] NVARCHAR(max),
    [CoverageDistanceInInch] INT NOT NULL,
    [CoverageFrom] INT NOT NULL,
    [CoverageTo] INT NOT NULL,
    [Location] NVARCHAR(max),
    [Latitude] FLOAT(53) NOT NULL,
    [Longitude] FLOAT(53) NOT NULL,
    CONSTRAINT [PK_dbo.Tollgates] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[TollLanes] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Name] NVARCHAR(max),
    [Description] NVARCHAR(max),
    [Code] NVARCHAR(max),
    [RoadDirectionId] INT NOT NULL,
    [TollgateId] INT NOT NULL,
    [IsWeightingScaleLane] BIT NOT NULL,
    [SubLane_Id] INT,
    CONSTRAINT [PK_dbo.TollLanes] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[Tolls] (
    [Id] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF__Tolls__Id__7D439ABD] DEFAULT newsequentialid(),
    [VehicleId] UNIQUEIDENTIFIER NOT NULL,
    [NumberPlate] NVARCHAR(max),
    [VehicleClassId] INT NOT NULL,
    [VehicleClassCode] NVARCHAR(max),
    [ANPR] NVARCHAR(max),
    [TollLaneId] INT NOT NULL,
    [IsWeightingScaleLane] BIT NOT NULL,
    [TollgateId] INT NOT NULL,
    [RoadDirectionId] INT NOT NULL,
    [TollFare] DECIMAL(18,2) NOT NULL,
    [ExtraCharge] DECIMAL(18,2) NOT NULL,
    [OverWeightCharge] DECIMAL(18,2) NOT NULL,
    [OverWeightExtraCharge] DECIMAL(18,2) NOT NULL,
    [Weight] DECIMAL(18,2) NOT NULL,
    [AllowedWeight] DECIMAL(18,2) NOT NULL,
    [ExtraWeight] DECIMAL(18,2) NOT NULL,
    [IsSpecialVehicle] BIT NOT NULL,
    [IsFreePass] BIT NOT NULL,
    [FreePassId] INT NOT NULL,
    [IsUnloadedVehicle] BIT NOT NULL,
    [TollDate] DATETIME NOT NULL,
    [Time] DATETIME NOT NULL,
    [LaneOperatorId] UNIQUEIDENTIFIER NOT NULL,
    [LaneOperatorName] NVARCHAR(max),
    [SlipNumber] NVARCHAR(max),
    [IsReveseDirection] BIT NOT NULL,
    [Note1] NVARCHAR(max),
    [Note2] NVARCHAR(max),
    [SublaneId] INT,
    CONSTRAINT [PK_dbo.Tolls] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[UserLogs] (
    [Id] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF__UserLogs__Id__7E37BEF6] DEFAULT newsequentialid(),
    [LaneOperatorId] UNIQUEIDENTIFIER NOT NULL,
    [LaneId] INT NOT NULL,
    [TollgateId] INT NOT NULL,
    [Time] DATETIME NOT NULL,
    [Activity] INT NOT NULL,
    [Note] NVARCHAR(max),
    [Note2] NVARCHAR(max),
    CONSTRAINT [PK_dbo.UserLogs] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[Users] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Name] NVARCHAR(max),
    [UserId] NVARCHAR(max),
    [AspNetLoginId] NVARCHAR(max),
    [Sex] INT NOT NULL,
    [UserType] INT NOT NULL,
    [Picture] NVARCHAR(max),
    [NRIC_Id] INT,
    CONSTRAINT [PK_dbo.Users] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[VehicleClasses] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Name] NVARCHAR(max),
    [ClassId] NVARCHAR(max),
    [ClassCode] NVARCHAR(max),
    [Description] NVARCHAR(max),
    [EngDescription] NVARCHAR(max),
    [Image] NVARCHAR(max),
    [Weight] DECIMAL(18,2) NOT NULL,
    [WeightingScaleDifference] DECIMAL(18,2) NOT NULL,
    [RainySeasonAllowedWeight] DECIMAL(18,2) NOT NULL,
    [SummerAllowedWeight] DECIMAL(18,2) NOT NULL,
    [IsActive] BIT NOT NULL,
    [HasLoadedUnloadedStatus] BIT NOT NULL,
    CONSTRAINT [PK_dbo.VehicleClasses] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[Vehicles] (
    [Id] UNIQUEIDENTIFIER NOT NULL CONSTRAINT [DF__Vehicles__Id__7F2BE32F] DEFAULT newsequentialid(),
    [NumberPlate] NVARCHAR(max),
    [Description] NVARCHAR(max),
    [VehicleClassId] INT NOT NULL,
    [Note] NVARCHAR(max),
    [OldId] INT,
    CONSTRAINT [PK_dbo.Vehicles] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[ReportShiftSummary] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Shift] NVARCHAR(max),
    [ShiftId] INT NOT NULL,
    [LaneId] INT NOT NULL,
    [LaneName] NVARCHAR(max),
    [Class] NVARCHAR(max),
    [SubLaneId] INT NOT NULL,
    [LoadedCount] INT NOT NULL,
    [UnloadedCount] INT NOT NULL,
    [LoadedFare] INT NOT NULL,
    [UnLoadedFare] INT NOT NULL,
    [TotalCount] INT NOT NULL,
    [TotalFare] INT NOT NULL,
    [Date] DATETIME NOT NULL,
    CONSTRAINT [PK_dbo.ReportShiftSummary] PRIMARY KEY CLUSTERED ([Id])
);

-- CreateTable
CREATE TABLE [dbo].[ReportDailyCash] (
    [Id] INT NOT NULL IDENTITY(1,1),
    [Shift] NVARCHAR(max),
    [ShiftId] INT NOT NULL,
    [LaneDirectionId] INT NOT NULL,
    [LaneDirectionName] NVARCHAR(max),
    [SubLaneId] INT NOT NULL,
    [Class1Count] INT NOT NULL,
    [Class1Ton] INT NOT NULL,
    [Class1Amount] INT NOT NULL,
    [Class2Count] INT NOT NULL,
    [Class2Ton] INT NOT NULL,
    [Class2Amount] INT NOT NULL,
    [Class3Count] INT NOT NULL,
    [Class3Ton] INT NOT NULL,
    [Class3Amount] INT NOT NULL,
    [Class4Count] INT NOT NULL,
    [Class4Ton] INT NOT NULL,
    [Class4Amount] INT NOT NULL,
    [Class5Count] INT NOT NULL,
    [Class5Ton] INT NOT NULL,
    [Class5Amount] INT NOT NULL,
    [Class6Count] INT NOT NULL,
    [Class6Ton] INT NOT NULL,
    [Class6Amount] INT NOT NULL,
    [Class7Count] INT NOT NULL,
    [Class7Ton] INT NOT NULL,
    [Class7Amount] INT NOT NULL,
    [Class8Count] INT NOT NULL,
    [Class8Ton] INT NOT NULL,
    [Class8Amount] INT NOT NULL,
    [AllClassCarCount] INT NOT NULL,
    [AllClassAmount] INT NOT NULL,
    [Date] DATETIME NOT NULL,
    CONSTRAINT [PK_dbo.ReportDailyCash] PRIMARY KEY CLUSTERED ([Id])
);

-- AddForeignKey
ALTER TABLE [dbo].[ExtraChargeDetails] ADD CONSTRAINT [FK_dbo.ExtraChargeDetails_dbo.ExtraCharges_ExtraChargeId] FOREIGN KEY ([ExtraChargeId]) REFERENCES [dbo].[ExtraCharges]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[ExtraChargeDetails] ADD CONSTRAINT [FK_dbo.ExtraChargeDetails_dbo.VehicleClasses_VehicleClassId] FOREIGN KEY ([VehicleClassId]) REFERENCES [dbo].[VehicleClasses]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[ExtraCharges] ADD CONSTRAINT [FK_dbo.ExtraCharges_dbo.Tollgates_TollgateId] FOREIGN KEY ([TollgateId]) REFERENCES [dbo].[Tollgates]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[FreePassTypes] ADD CONSTRAINT [FK_dbo.FreePassTypes_dbo.FreePassGroups_FreePassGroupId] FOREIGN KEY ([FreePassGroupId]) REFERENCES [dbo].[FreePassGroups]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[LaneOperators] ADD CONSTRAINT [FK_dbo.LaneOperators_dbo.LaneOperators_OperatorHelperId] FOREIGN KEY ([OperatorHelperId]) REFERENCES [dbo].[LaneOperators]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[LaneOperators] ADD CONSTRAINT [FK_dbo.LaneOperators_dbo.ShiftPlans_ShiftId] FOREIGN KEY ([ShiftId]) REFERENCES [dbo].[ShiftPlans]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[LaneOperators] ADD CONSTRAINT [FK_dbo.LaneOperators_dbo.Tollgates_TollgateId] FOREIGN KEY ([TollgateId]) REFERENCES [dbo].[Tollgates]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[SubLaneMaps] ADD CONSTRAINT [FK_dbo.SubLaneMaps_dbo.SubLanes_SubLane_Id] FOREIGN KEY ([SubLane_Id]) REFERENCES [dbo].[SubLanes]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[SubLaneMaps] ADD CONSTRAINT [FK_dbo.SubLaneMaps_dbo.TollLanes_TollLane_Id] FOREIGN KEY ([TollLane_Id]) REFERENCES [dbo].[TollLanes]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[TollExtraCharges] ADD CONSTRAINT [FK_dbo.TollExtraCharges_dbo.ExtraChargeDetails_ExtraChargeDetailId] FOREIGN KEY ([ExtraChargeDetailId]) REFERENCES [dbo].[ExtraChargeDetails]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[TollFares] ADD CONSTRAINT [FK_dbo.TollFares_dbo.RoadDirections_RoadDirectionId] FOREIGN KEY ([RoadDirectionId]) REFERENCES [dbo].[RoadDirections]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[TollFares] ADD CONSTRAINT [FK_dbo.TollFares_dbo.Tollgates_TollgateId] FOREIGN KEY ([TollgateId]) REFERENCES [dbo].[Tollgates]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[TollFares] ADD CONSTRAINT [FK_dbo.TollFares_dbo.VehicleClasses_VehicleClassId] FOREIGN KEY ([VehicleClassId]) REFERENCES [dbo].[VehicleClasses]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[TollLanes] ADD CONSTRAINT [FK_dbo.TollLanes_dbo.RoadDirections_RoadDirectionId] FOREIGN KEY ([RoadDirectionId]) REFERENCES [dbo].[RoadDirections]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[TollLanes] ADD CONSTRAINT [FK_dbo.TollLanes_dbo.SubLaneCoverageDistances_SubLaneCoverageDistance_Id] FOREIGN KEY ([SubLane_Id]) REFERENCES [dbo].[SubLaneCoverageDistances]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[TollLanes] ADD CONSTRAINT [FK_dbo.TollLanes_dbo.Tollgates_TollgateId] FOREIGN KEY ([TollgateId]) REFERENCES [dbo].[Tollgates]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[Tolls] ADD CONSTRAINT [FK_dbo.Tolls_dbo.LaneOperators_LaneOperatorId] FOREIGN KEY ([LaneOperatorId]) REFERENCES [dbo].[LaneOperators]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[Tolls] ADD CONSTRAINT [FK_dbo.Tolls_dbo.TollLanes_TollLaneId] FOREIGN KEY ([TollLaneId]) REFERENCES [dbo].[TollLanes]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[Tolls] ADD CONSTRAINT [FK_dbo.Tolls_dbo.Vehicles_VehicleId] FOREIGN KEY ([VehicleId]) REFERENCES [dbo].[Vehicles]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[UserLogs] ADD CONSTRAINT [FK_dbo.UserLogs_dbo.LaneOperators_LaneOperatorId] FOREIGN KEY ([LaneOperatorId]) REFERENCES [dbo].[LaneOperators]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[UserLogs] ADD CONSTRAINT [FK_dbo.UserLogs_dbo.TollLanes_LaneId] FOREIGN KEY ([LaneId]) REFERENCES [dbo].[TollLanes]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[Users] ADD CONSTRAINT [FK_dbo.Users_dbo.NRICs_NRIC_Id] FOREIGN KEY ([NRIC_Id]) REFERENCES [dbo].[NRICs]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

-- AddForeignKey
ALTER TABLE [dbo].[Vehicles] ADD CONSTRAINT [FK_dbo.Vehicles_dbo.VehicleClasses_VehicleClassId] FOREIGN KEY ([VehicleClassId]) REFERENCES [dbo].[VehicleClasses]([Id]) ON DELETE NO ACTION ON UPDATE NO ACTION;

COMMIT TRAN;

END TRY
BEGIN CATCH

IF @@TRANCOUNT > 0
BEGIN
    ROLLBACK TRAN;
END;
THROW

END CATCH
