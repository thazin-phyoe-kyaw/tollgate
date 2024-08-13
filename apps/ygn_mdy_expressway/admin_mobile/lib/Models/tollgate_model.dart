class TollGate {
  final String id;
  final String Id;
  final String code;
  final String name;
  final String description;

  TollGate({
    required this.id,
    required this.Id,
    required this.code,
    required this.name,
    required this.description,
  });

  // Factory method to create a TollGate instance from JSON
  factory TollGate.fromJson(Map<String, dynamic> json) {
    return TollGate(
      id: json['_id'] as String,
      Id: json['Id'] as String,
      code: json['Code'] as String,
      name: json['Name'] as String,
      description: json['Description'] as String,
    );
  }

  // Method to convert TollGate instance to JSON
  Map<String, dynamic> toJson() {
    return {
      '_id': id,
      'Id': Id,
      'Code': code,
      'Name': name,
      'Description': description,
    };
  }
}
