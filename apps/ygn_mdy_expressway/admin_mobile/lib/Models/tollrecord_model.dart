class TollRecordModel {
  String id;
  String rev;
  String vehicleId;
  String vehicleClassCode;
  int tollFare;
  int totalFare;
  DateTime createdAt;
  String freePassId;
  String freePass;
  String cashier;
  String tollGateId;
  String tollGateName;
  String fromGateCode;
  String fromGateName;
  String toGateCode;
  String toGateName;
  String tollLaneId;
  String tollLaneName;
  String imagePath;
  String slipNumber;
  int weight;
  int allowedWeight;
  bool isLoadedVehicle;
  int section;
  bool isFreePass;
  bool isQR;
  String directionName;
  String sublaneName;
  String sublaneId;

  TollRecordModel({
    required this.id,
    required this.rev,
    required this.vehicleId,
    required this.vehicleClassCode,
    required this.tollFare,
    required this.totalFare,
    required this.createdAt,
    required this.freePassId,
    required this.freePass,
    required this.cashier,
    required this.tollGateId,
    required this.tollGateName,
    required this.fromGateCode,
    required this.fromGateName,
    required this.toGateCode,
    required this.toGateName,
    required this.tollLaneId,
    required this.tollLaneName,
    required this.imagePath,
    required this.slipNumber,
    required this.weight,
    required this.allowedWeight,
    required this.isLoadedVehicle,
    required this.section,
    required this.isFreePass,
    required this.isQR,
    required this.directionName,
    required this.sublaneName,
    required this.sublaneId,
  });

  factory TollRecordModel.fromJson(Map<String, dynamic> json) {
    return TollRecordModel(
      id: json['_id'],
      rev: json['_rev'],
      vehicleId: json['vehicleId'],
      vehicleClassCode: json['vehicleClassCode'],
      tollFare: json['tollFare'],
      totalFare: json['totalFare'],
      createdAt: DateTime.parse(json['createdAt']),
      freePassId: json['freePassId'],
      freePass: json['freePass'],
      cashier: json['cashier'],
      tollGateId: json['tollGateId'],
      tollGateName: json['tollGateName'],
      fromGateCode: json['fromGateCode'],
      fromGateName: json['fromGateName'],
      toGateCode: json['toGateCode'],
      toGateName: json['toGateName'],
      tollLaneId: json['tollLaneId'],
      tollLaneName: json['tollLaneName'],
      imagePath: json['imagePath'],
      slipNumber: json['slipNumber'],
      weight: json['weight'],
      allowedWeight: json['allowedWeight'],
      isLoadedVehicle: json['isLoadedVehicle'],
      section: json['section'],
      isFreePass: json['isFreePass'],
      isQR: json['isQR'],
      directionName: json['directionName'],
      sublaneName: json['sublaneName'],
      sublaneId: json['sublaneId'],
    );
  }

  Map<String, dynamic> toJson() {
    return {
      '_id': id,
      '_rev': rev,
      'vehicleId': vehicleId,
      'vehicleClassCode': vehicleClassCode,
      'tollFare': tollFare,
      'totalFare': totalFare,
      'createdAt': createdAt.toIso8601String(),
      'freePassId': freePassId,
      'freePass': freePass,
      'cashier': cashier,
      'tollGateId': tollGateId,
      'tollGateName': tollGateName,
      'fromGateCode': fromGateCode,
      'fromGateName': fromGateName,
      'toGateCode': toGateCode,
      'toGateName': toGateName,
      'tollLaneId': tollLaneId,
      'tollLaneName': tollLaneName,
      'imagePath': imagePath,
      'slipNumber': slipNumber,
      'weight': weight,
      'allowedWeight': allowedWeight,
      'isLoadedVehicle': isLoadedVehicle,
      'section': section,
      'isFreePass': isFreePass,
      'isQR': isQR,
      'directionName': directionName,
      'sublaneName': sublaneName,
      'sublaneId': sublaneId,
    };
  }

  where(bool Function(dynamic car) param0) {}
}
