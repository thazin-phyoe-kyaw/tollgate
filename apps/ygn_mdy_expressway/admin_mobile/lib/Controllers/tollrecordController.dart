import 'dart:convert';
import 'package:http/http.dart' as http;
import 'package:get/get.dart';
import 'package:get_storage/get_storage.dart';
import 'package:tgms/Models/tollrecord_model.dart';
import 'package:tgms/URL/url.dart';

class TollRecordController extends GetxController {
  final GetStorage _storage = GetStorage();
  var tollRecordList = <TollRecordModel>[].obs;
  var isLoading = false.obs;

  Future<void> fetchAndUpdateTollRecordList() async {
    isLoading.value = true;
    try {
      final documents = await getAllDocuments();
      final tollRecords =
          documents.map((doc) => TollRecordModel.fromJson(doc)).toList();
      tollRecordList.assignAll(tollRecords);
    } catch (e) {
      print('Error fetching toll records: $e');
    } finally {
      isLoading.value = false;
    }
  }

  Future<List<dynamic>> getAllDocuments() async {
    final url = Uri.parse('$base/tollrecords/_all_docs?include_docs=true');
    final authHeader = getAuth;

    if (authHeader.isEmpty) {
      throw Exception('Authorization header is empty');
    }

    final response =
        await http.get(url, headers: {'Authorization': authHeader});

    if (response.statusCode == 200) {
      final jsonData = jsonDecode(response.body);
      return (jsonData['rows'] as List<dynamic>)
          .map((doc) => doc['doc'])
          .toList();
    } else {
      throw Exception('Failed to load documents: ${response.reasonPhrase}');
    }
  }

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
}
