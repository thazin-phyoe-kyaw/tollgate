import 'dart:convert';
import 'package:http/http.dart' as http;

class CouchDBService {
  final String dbUrl;
  final String dbName;
  final String username;
  final String password;

  CouchDBService(this.dbUrl, this.dbName, this.username, this.password);

  // Method to get basic auth header
  String get getAuth {
    return 'Basic ' + base64Encode(utf8.encode('$username:$password'));
  }

  Future<List<dynamic>> getAllDocuments() async {
    final url = Uri.parse('$dbUrl/$dbName/_all_docs?include_docs=true');

    final response = await http.get(url, headers: {'Authorization': getAuth});
    if (response.statusCode == 200) {
      final jsonData = jsonDecode(response.body);
      return jsonData['rows'].map((doc) => doc['doc']).toList();
    } else {
      throw Exception('Failed to load documents: ${response.reasonPhrase}');
    }
  }
}
