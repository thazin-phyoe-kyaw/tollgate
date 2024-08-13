import 'package:flutter/material.dart';
import 'package:get_storage/get_storage.dart';
import 'package:tgms/Screens/Utils/constants.dart';
import 'package:tgms/URL/url.dart';
import 'package:tgms/services/services.dart';

class Loginpage extends StatefulWidget {
  const Loginpage({super.key});

  @override
  State<Loginpage> createState() => _LoginpageState();
}

class _LoginpageState extends State<Loginpage> {
  final _formKey = GlobalKey<FormState>();
  final TextEditingController _usernameController = TextEditingController();
  final TextEditingController _passwordController = TextEditingController();
  bool _isLoading = false;
  final GetStorage _storage = GetStorage();
  bool isVisible = false;

  void _login() async {
    if (_formKey.currentState?.validate() ?? false) {
      setState(() {
        _isLoading = true;
      });

      final username = _usernameController.text;
      final password = _passwordController.text;

      try {
        _storage.write('username', username);
        _storage.write('password', password);

        final CouchDBService couchDBService =
            CouchDBService(base, 'gates', username, password);
        final documents = await couchDBService.getAllDocuments();

        Navigator.pushReplacementNamed(context, '/home', arguments: {
          'documents': documents,
          'couchDBService': couchDBService,
        });
      } catch (e) {
        print('Login error: $e');
        ScaffoldMessenger.of(context)
            .showSnackBar(SnackBar(content: Text('Login failed!')));
      } finally {
        setState(() {
          _isLoading = false;
        });
      }
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      body: Padding(
        padding: const EdgeInsets.all(16.0),
        child: Form(
          key: _formKey,
          child: Column(
            mainAxisAlignment: MainAxisAlignment.center,
            children: [
              Image.asset(
                'assets/images/splash.png',
                scale: 3,
              ),
              SizedBox(height: 10),
              Text(
                'Integrated Toll Collection System',
                textAlign: TextAlign.center,
                style: TextStyle(
                    fontSize: 20, fontWeight: FontWeight.bold, color: primary),
              ),
              SizedBox(height: 30),
              TextFormField(
                controller: _usernameController,
                style: TextStyle(
                    fontSize: 16, color: primary, fontWeight: FontWeight.w500),
                decoration: InputDecoration(
                  labelText: 'Username',
                  labelStyle: TextStyle(
                      fontSize: 16,
                      color: primary,
                      fontWeight: FontWeight.w500),
                  border: OutlineInputBorder(
                      borderRadius: BorderRadius.circular(10)),
                  enabledBorder: OutlineInputBorder(
                      borderSide: BorderSide(color: primary),
                      borderRadius: BorderRadius.circular(10)),
                  focusedBorder: OutlineInputBorder(
                      borderSide: BorderSide(color: primary),
                      borderRadius: BorderRadius.circular(10)),
                ),
                validator: (value) {
                  if (value == null || value.isEmpty) {
                    return 'Please enter your username';
                  }
                  if (value != _storage.read('username')) {
                    return 'Incorret username';
                  }
                  return null;
                },
              ),
              SizedBox(height: 20),
              TextFormField(
                controller: _passwordController,
                obscureText: isVisible ? false : true,
                style: TextStyle(
                    fontSize: 16, color: primary, fontWeight: FontWeight.w500),
                decoration: InputDecoration(
                    labelText: 'Password',
                    labelStyle: TextStyle(
                        fontSize: 16,
                        color: primary,
                        fontWeight: FontWeight.w500),
                    border: OutlineInputBorder(
                        borderRadius: BorderRadius.circular(10)),
                    enabledBorder: OutlineInputBorder(
                        borderSide: BorderSide(color: primary),
                        borderRadius: BorderRadius.circular(10)),
                    focusedBorder: OutlineInputBorder(
                        borderSide: BorderSide(color: primary),
                        borderRadius: BorderRadius.circular(10)),
                    suffixIcon: IconButton(
                        onPressed: () {
                          setState(() {
                            isVisible = !isVisible;
                          });
                        },
                        icon: Icon(
                          isVisible ? Icons.visibility : Icons.visibility_off,
                          color: primary,
                        ))),
                validator: (value) {
                  if (value == null || value.isEmpty) {
                    return 'Please enter your password';
                  }
                  if (value.length < 6) {
                    return 'Password must be at least 6 characters long';
                  }
                  if (value != _storage.read('password')) {
                    return 'Incorrect Password';
                  }
                  return null;
                },
              ),
              SizedBox(height: 30),
              ElevatedButton(
                style: ButtonStyle(
                    backgroundColor: WidgetStatePropertyAll(primary)),
                onPressed: _isLoading ? null : _login,
                child: _isLoading
                    ? CircularProgressIndicator(
                        valueColor: AlwaysStoppedAnimation<Color>(Colors.white),
                      )
                    : Text(
                        'Login',
                        style: appBarTitle,
                      ),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
