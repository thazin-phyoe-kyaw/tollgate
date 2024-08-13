import 'dart:convert';
import 'package:get/get.dart';
import 'package:get_storage/get_storage.dart';
import 'package:http/http.dart' as http;
import 'package:tgms/Models/tollgate_model.dart';
import 'package:tgms/URL/url.dart';

class GateController extends GetxController {
  final GetStorage _storage = GetStorage();
  final RxList<TollGate> gateList = <TollGate>[].obs;
  var isLoading = false.obs;

  GateController();

  // Method to get the auth header from storage
  String get getAuth {
    final username = _storage.read('username') ?? '';
    final password = _storage.read('password') ?? '';

    // Debugging credentials
    print('Username: $username');
    print('Password: $password');

    if (username.isEmpty || password.isEmpty) {
      throw Exception('Username or password is missing in storage.');
    }

    return 'Basic ' + base64Encode(utf8.encode('$username:$password'));
  }

  // Method to fetch all documents and update gateList
  Future<void> fetchAndUpdateGateList() async {
    isLoading.value = true;
    try {
      final documents = await getAllDocuments();
      // Convert raw documents to TollGate models
      final tollGates = documents.map((doc) => TollGate.fromJson(doc)).toList();
      // Update the observable list
      gateList.assignAll(tollGates);
      print('xxxxxxxxxxxXXXXXXXXXXXxxxxxxxxxxxxx');
      print(gateList);
      print('xxxxxxxxxxXXXXXXXXXXXXXXXxxxxxxxxxxxxxx');
    } catch (e) {
      print('Error: $e');
    } finally {
      isLoading.value = false;
      print('xxxxxxxxxxxXXXXXXXXXXXxxxxxxx');
      print(gateList);
      print('xxxxxxxxxxXXXXXXXXXXXXXXXxx');
    }
  }

  Future<List<dynamic>> getAllDocuments() async {
    final url = Uri.parse('$base/gates/_all_docs?include_docs=true');
    final authHeader = getAuth; // Get the auth header

    if (authHeader.isEmpty) {
      throw Exception('Authorization header is empty');
    }

    final response =
        await http.get(url, headers: {'Authorization': authHeader});

    print('xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx');
    print(response.statusCode);
    print('xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx');
    print(response.body);
    print('xxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxxx');

    if (response.statusCode == 200) {
      final jsonData = jsonDecode(response.body);
      return jsonData['rows'].map((doc) => doc['doc']).toList();
    } else {
      throw Exception('Failed to load documents: ${response.reasonPhrase}');
    }
  }
}
