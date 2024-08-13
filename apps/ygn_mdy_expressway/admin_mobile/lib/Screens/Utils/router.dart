import 'package:flutter/material.dart';
import 'package:tgms/Models/tollrecord_model.dart';
import 'package:tgms/Screens/GatePage/class_detail.dart';
import 'package:tgms/Screens/GatePage/gatepage.dart';
import 'package:tgms/Screens/Homepage/homepage.dart';
import 'package:tgms/Screens/Login/loginpage.dart';
import 'package:tgms/Screens/Splash/splashscreen.dart';

const String splash = '/';
const String homepage = '/home';
const String login = '/login';
const String gatepage = '/gatepage';
const String classDetail = '/classDetail';

class MyRoutes {
  static Route<dynamic> generateRoute(RouteSettings settings) {
    // Cast settings.arguments based on the route
    switch (settings.name) {
      case homepage:
        return MaterialPageRoute(builder: (context) => Homepage());
      case splash:
        return MaterialPageRoute(builder: (context) => SplashScreen());
      case login:
        return MaterialPageRoute(builder: (context) => Loginpage());
      case gatepage:
        // Directly cast to TollgateModel for Gatepage
        final argument = settings.arguments as Map<String, dynamic>;
        return MaterialPageRoute(
          builder: (context) => Gatepage(
            argument: argument,
          ),
        );
      case classDetail:
        // Extract arguments as a Map for ClassDetail
        final args = settings.arguments as Map<String, dynamic>;
        final tollrecord = args['tollRecord'] as List<TollRecordModel>;
        final selectedLane = args['selectedLane'] as String;
        // Safeguard against null and type issues for selectedDate
        final selectedDate = args['selectedDate'] is DateTime
            ? args['selectedDate'] as DateTime
            : DateTime.now(); // Default to current date if null or wrong type

        return MaterialPageRoute(
          builder: (context) => ClassDetail(
            tollRecords: tollrecord,
            selectedLane: selectedLane,
            selectedDate: selectedDate,
          ),
        );
      default:
        return MaterialPageRoute(
          builder: (context) => Scaffold(
            body: Center(child: Text('No Route Defined')),
          ),
        );
    }
  }
}
