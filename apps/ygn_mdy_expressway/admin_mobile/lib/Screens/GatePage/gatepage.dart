import 'package:flutter/material.dart';
import 'package:get/get.dart';
import 'package:tgms/Controllers/tollrecordController.dart';
import 'package:intl/intl.dart';
import 'package:dropdown_button2/dropdown_button2.dart';
import 'package:flutter_holo_date_picker/flutter_holo_date_picker.dart';
import 'package:tgms/Models/tollrecord_model.dart';
import 'package:tgms/Screens/Utils/constants.dart';

class Gatepage extends StatefulWidget {
  final Map<String, dynamic> argument;

  const Gatepage({super.key, required this.argument});

  @override
  State<Gatepage> createState() => _GatepageState();
}

class _GatepageState extends State<Gatepage> {
  final _formKey = GlobalKey<FormState>();
  final TollRecordController _tollRecordController =
      Get.put(TollRecordController());

  var selectedLane = 'All'.obs;
  var selectedDate = DateTime.now().obs;

  List<TollRecordModel> get filteredTollRecords {
    return _tollRecordController.tollRecordList.where((record) {
      if (widget.argument['showAll'] == false) {
        bool matchesGate = record.tollGateId == widget.argument['document'].Id;
        bool matchesLane = selectedLane.value == 'All' ||
            record.tollLaneName == selectedLane.value;
        bool matchesDate = DateFormat('yyyy-MM-dd').format(record.createdAt) ==
            DateFormat('yyyy-MM-dd').format(selectedDate.value);

        return matchesGate && matchesLane && matchesDate;
      } else {
        bool matchesLane = selectedLane.value == 'All' ||
            record.tollLaneName == selectedLane.value;
        bool matchesDate = DateFormat('yyyy-MM-dd').format(record.createdAt) ==
            DateFormat('yyyy-MM-dd').format(selectedDate.value);

        return matchesLane && matchesDate;
      }
    }).toList();
  }

  Map<String, List<TollRecordModel>> get groupedTollRecords {
    var groupedRecords = <String, List<TollRecordModel>>{};
    for (var record in filteredTollRecords) {
      if (!groupedRecords.containsKey(record.vehicleClassCode)) {
        groupedRecords[record.vehicleClassCode] = [];
      }
      groupedRecords[record.vehicleClassCode]!.add(record);
    }

    // Sort the keys numerically
    var sortedKeys = groupedRecords.keys.toList()
      ..sort((a, b) => int.parse(a).compareTo(int.parse(b)));

    var sortedGroupedRecords = <String, List<TollRecordModel>>{};
    for (var key in sortedKeys) {
      sortedGroupedRecords[key] = groupedRecords[key]!;
    }

    return sortedGroupedRecords;
  }

  @override
  void initState() {
    super.initState();
    _tollRecordController.fetchAndUpdateTollRecordList();
  }

  Future<void> onDateChanged(DateTime datePicked) async {
    selectedDate.value = datePicked;
    await _tollRecordController.fetchAndUpdateTollRecordList();
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      backgroundColor: Colors.grey.shade100,
      appBar: AppBar(
        backgroundColor: Colors.blue,
        title: widget.argument['showAll'] == true
            ? Text('All Toll Gate')
            : Text(widget.argument['document'].name),
        titleTextStyle: TextStyle(
          color: Colors.white,
          fontSize: 18,
          fontWeight: FontWeight.bold,
        ),
        iconTheme: IconThemeData(color: Colors.white),
        actions: [
          StreamBuilder<DateTime>(
            stream:
                Stream.periodic(Duration(seconds: 1), (_) => DateTime.now()),
            builder: (context, snapshot) {
              DateTime currentDate =
                  snapshot.hasData ? snapshot.data! : DateTime.now();
              return Padding(
                padding: const EdgeInsets.all(8.0),
                child: Center(
                  child: Text(
                    DateFormat('yyyy-MM-dd HH:mm:ss').format(currentDate),
                    style: TextStyle(color: Colors.white),
                  ),
                ),
              );
            },
          ),
        ],
      ),
      body: Obx(() {
        if (_tollRecordController.isLoading.value) {
          return Center(
            child: CircularProgressIndicator(
              color: primary,
            ),
          );
        } else {
          return Form(
            key: _formKey,
            child: Padding(
              padding: const EdgeInsets.symmetric(horizontal: 8),
              child: Column(
                children: [
                  Padding(
                    padding: const EdgeInsets.symmetric(vertical: 5),
                    child: Row(
                      children: [
                        Expanded(
                          child: Obx(() {
                            return DropdownButtonFormField2<String>(
                              isExpanded: true,
                              value: selectedLane.value,
                              decoration: InputDecoration(
                                contentPadding:
                                    const EdgeInsets.symmetric(vertical: 5),
                                border: OutlineInputBorder(
                                  borderRadius: BorderRadius.circular(15),
                                ),
                              ),
                              hint: const Text(
                                'Select Lane',
                                style: TextStyle(fontSize: 14),
                              ),
                              items: [
                                'All',
                                'Lane 1',
                                'Lane 2',
                                'Lane 3',
                                'Lane 6',
                                'Lane 7',
                                'Lane 8',
                              ]
                                  .map((item) => DropdownMenuItem<String>(
                                        value: item,
                                        child: Text(
                                          item,
                                          style: const TextStyle(fontSize: 14),
                                        ),
                                      ))
                                  .toList(),
                              onChanged: (value) {
                                selectedLane.value = value ?? 'All';
                              },
                              buttonStyleData: const ButtonStyleData(
                                padding: EdgeInsets.only(right: 8),
                              ),
                              iconStyleData: const IconStyleData(
                                icon: Icon(
                                  Icons.arrow_drop_down,
                                  color: Colors.black45,
                                ),
                                iconSize: 24,
                              ),
                              dropdownStyleData: DropdownStyleData(
                                decoration: BoxDecoration(
                                  borderRadius: BorderRadius.circular(15),
                                ),
                              ),
                              menuItemStyleData: const MenuItemStyleData(
                                padding: EdgeInsets.symmetric(horizontal: 16),
                              ),
                            );
                          }),
                        ),
                        SizedBox(width: 10),
                        Expanded(
                          child: InkWell(
                            onTap: () async {
                              var datePicked =
                                  await DatePicker.showSimpleDatePicker(
                                context,
                                firstDate: DateTime(1900),
                                lastDate: DateTime(2100),
                                dateFormat: "dd-MMMM-yyyy",
                                locale: DateTimePickerLocale.en_us,
                                looping: true,
                              );

                              if (datePicked != null) {
                                _tollRecordController.isLoading.value = true;
                                await onDateChanged(datePicked);
                                _tollRecordController.isLoading.value = false;
                              }
                            },
                            child: Container(
                              padding: EdgeInsets.only(left: 15),
                              decoration: BoxDecoration(
                                borderRadius: BorderRadius.circular(15),
                                border: Border.all(width: 0.7),
                              ),
                              child: Row(
                                mainAxisAlignment:
                                    MainAxisAlignment.spaceBetween,
                                children: [
                                  Obx(() {
                                    return Text(
                                      DateFormat('dd-MM-yyyy').format(
                                        selectedDate.value,
                                      ),
                                    );
                                  }),
                                  IconButton(
                                    onPressed: () async {
                                      var datePicked =
                                          await DatePicker.showSimpleDatePicker(
                                        context,
                                        firstDate: DateTime(1900),
                                        lastDate: DateTime.now(),
                                        dateFormat: "dd-MMMM-yyyy",
                                        locale: DateTimePickerLocale.en_us,
                                        looping: true,
                                      );

                                      if (datePicked != null) {
                                        _tollRecordController.isLoading.value =
                                            true;
                                        await onDateChanged(datePicked);
                                        _tollRecordController.isLoading.value =
                                            false;
                                      }
                                    },
                                    icon: Icon(Icons.calendar_month),
                                  ),
                                ],
                              ),
                            ),
                          ),
                        ),
                      ],
                    ),
                  ),
                  Padding(
                    padding: const EdgeInsets.only(left: 5, right: 5, top: 5),
                    child: Row(
                      mainAxisAlignment: MainAxisAlignment.spaceBetween,
                      children: [
                        Obx(() {
                          return Text(
                            'Count : ${filteredTollRecords.length}',
                            style: TextStyle(
                              fontSize: 16,
                              fontWeight: FontWeight.bold,
                            ),
                          );
                        }),
                        Obx(() {
                          return Text(
                            'Total : ${NumberFormat('#,##0').format(
                              filteredTollRecords.fold(
                                  0, (sum, item) => sum + item.tollFare),
                            )} Ks',
                            style: TextStyle(
                              fontSize: 16,
                              fontWeight: FontWeight.bold,
                            ),
                          );
                        }),
                      ],
                    ),
                  ),
                  Expanded(
                    child: Obx(() {
                      var groupedRecords = groupedTollRecords;
                      return ListView.builder(
                        itemCount: groupedRecords.keys.length,
                        itemBuilder: (context, index) {
                          var vehicleClassCode =
                              groupedRecords.keys.elementAt(index);
                          var records = groupedRecords[vehicleClassCode]!;

                          return Column(
                            children: [
                              ListTile(
                                title: Text('Class $vehicleClassCode'),
                                subtitle: Text('Count : ${records.length}'),
                                trailing: Text(
                                  '${NumberFormat('#,##0').format(
                                    records.fold(
                                        0, (sum, item) => sum + item.tollFare),
                                  )} Ks',
                                  style: TextStyle(fontSize: 16),
                                ),
                                onTap: () {
                                  Navigator.pushNamed(
                                    context,
                                    '/classDetail',
                                    arguments: {
                                      'tollRecord': records,
                                      'selectedLane': selectedLane.value,
                                      'selectedDate': selectedDate.value,
                                    },
                                  );
                                },
                              ),
                              Divider(
                                height: 1,
                              )
                            ],
                          );
                        },
                      );
                    }),
                  ),
                ],
              ),
            ),
          );
        }
      }),
    );
  }
}
