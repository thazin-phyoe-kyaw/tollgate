import 'package:flutter/material.dart';
import 'package:get/get.dart';
import 'package:tgms/Controllers/gateController.dart';
import 'package:tgms/Screens/Utils/constants.dart';
import 'package:zoom_tap_animation/zoom_tap_animation.dart';

class Homepage extends StatefulWidget {
  const Homepage({super.key});

  @override
  State<Homepage> createState() => _HomepageState();
}

class _HomepageState extends State<Homepage> {
  final GateController _gateController = Get.put(GateController());

  @override
  void initState() {
    super.initState();
    _gateController.fetchAndUpdateGateList();
  }

  void _logout() {
    Get.offAllNamed('/login');
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: Colors.grey.shade100,
      body: Column(
        children: [
          Container(
            padding: EdgeInsets.symmetric(vertical: 10),
            alignment: Alignment.center,
            decoration: BoxDecoration(
              boxShadow: [
                BoxShadow(
                  offset: Offset(0, 3),
                  color: Colors.grey.shade400,
                  blurRadius: 5,
                )
              ],
              borderRadius: BorderRadius.vertical(bottom: Radius.circular(25)),
              gradient: LinearGradient(
                colors: [primary, primary],
                begin: Alignment.topCenter,
                end: Alignment.bottomCenter,
              ),
            ),
            width: double.infinity,
            child: SafeArea(
              child: Column(
                children: [
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      SizedBox(
                        width: 50,
                      ),
                      Image.asset(
                        'assets/images/logo.png',
                        scale: 5,
                      ),
                      IconButton(
                        onPressed: () {
                          showDialog(
                            context: context,
                            builder: (context) {
                              return AlertDialog(
                                title: Text(
                                  'Log Out!',
                                  // textAlign: TextAlign.center,
                                ),
                                content: Text(
                                  'Are you sure you want to log out?',
                                ),
                                actions: [
                                  TextButton(
                                    onPressed: () {
                                      Navigator.pop(context);
                                    },
                                    child: Text(
                                      'CANCEL',
                                      // style: TextStyle(color: primary),
                                    ),
                                  ),
                                  TextButton(
                                    onPressed: _logout,
                                    child: Text(
                                      'OK',
                                      // style: TextStyle(color: Colors.red),
                                    ),
                                  ),
                                ],
                              );
                            },
                          );
                        },
                        icon: Icon(
                          Icons.logout,
                          color: Colors.white,
                          size: 20,
                        ),
                      ),
                    ],
                  ),
                  SizedBox(height: 10),
                  Text(
                    'Integrated Toll Collection System',
                    textAlign: TextAlign.center,
                    style: TextStyle(
                      fontSize: 20,
                      fontWeight: FontWeight.bold,
                      color: Colors.white,
                    ),
                  ),
                  SizedBox(height: 10),
                ],
              ),
            ),
          ),
          Expanded(
            child: Padding(
              padding: const EdgeInsets.symmetric(horizontal: 20),
              child: Obx(() {
                if (_gateController.isLoading.value) {
                  return Center(
                    child: CircularProgressIndicator(),
                  );
                }
                if (_gateController.gateList.isEmpty) {
                  return Center(
                    child: Text('No gates available.'),
                  );
                }
                return GridView.builder(
                  gridDelegate: SliverGridDelegateWithFixedCrossAxisCount(
                    crossAxisCount: 2,
                  ),
                  itemCount: _gateController.gateList.length,
                  itemBuilder: (context, index) {
                    final tollGate = _gateController.gateList[index];
                    return Padding(
                      padding: const EdgeInsets.only(
                          left: 20, right: 20, bottom: 30, top: 5),
                      child: ZoomTapAnimation(
                        onTap: () {
                          Navigator.pushNamed(
                            context,
                            '/gatepage',
                            arguments: {
                              'showAll': false,
                              'document': tollGate,
                            },
                          );
                        },
                        child: Container(
                          decoration: BoxDecoration(
                            color: Colors.grey.shade100,
                            borderRadius: BorderRadius.all(Radius.circular(20)),
                            border: Border.all(
                              color: Colors.white.withOpacity(0.3),
                              width: 1.5,
                            ),
                            boxShadow: [
                              BoxShadow(
                                color: Colors.grey.shade400,
                                offset: Offset(2, 2),
                                blurRadius: 5,
                                spreadRadius: 2,
                              ),
                              BoxShadow(
                                color: Colors.white,
                                offset: Offset(-2, -2),
                                blurRadius: 5,
                                spreadRadius: 3,
                              ),
                            ],
                          ),
                          child: Column(
                            mainAxisAlignment: MainAxisAlignment.spaceEvenly,
                            children: [
                              Image.asset(
                                "assets/images/icon.png",
                                scale: 7,
                              ),
                              Text(
                                '${tollGate.name}',
                                textAlign: TextAlign.center,
                                style: TextStyle(
                                  fontSize: 14,
                                  fontWeight: FontWeight.bold,
                                  color: Colors.black,
                                ),
                              ),
                            ],
                          ),
                        ),
                      ),
                    );
                  },
                );
              }),
            ),
          ),
          Obx(() {
            if (_gateController.gateList.isNotEmpty) {
              return ZoomTapAnimation(
                child: ElevatedButton(
                  style: ButtonStyle(
                    elevation: WidgetStatePropertyAll(5),
                    backgroundColor: WidgetStatePropertyAll(primary),
                  ),
                  onPressed: () {
                    Navigator.pushNamed(
                      context,
                      '/gatepage',
                      arguments: {
                        'showAll': true,
                        'documents': _gateController.gateList,
                      },
                    );
                  },
                  child: Text(
                    'TOTAL',
                    style: TextStyle(
                      fontSize: 20,
                      fontWeight: FontWeight.bold,
                      color: Colors.white,
                    ),
                  ),
                ),
              );
            }
            return SizedBox.shrink();
          }),
          SizedBox(height: 10),
        ],
      ),
    );
  }
}
