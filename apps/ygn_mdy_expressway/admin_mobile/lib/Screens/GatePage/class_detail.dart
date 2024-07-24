import 'dart:io';

import 'package:flutter/material.dart';
import 'package:intl/intl.dart';
import 'package:tgms/Models/tollrecord_model.dart';
import 'package:tgms/Screens/Utils/constants.dart';

class ClassDetail extends StatefulWidget {
  final List<TollRecordModel> tollRecords;
  final String selectedLane;
  final DateTime selectedDate;

  const ClassDetail({
    super.key,
    required this.tollRecords,
    required this.selectedLane,
    required this.selectedDate,
  });

  @override
  _ClassDetailState createState() => _ClassDetailState();
}

class _ClassDetailState extends State<ClassDetail> {
  bool _isLoading = true;
  List<TollRecordModel> _filteredRecords = [];
  List<TollRecordModel> _searchResults = [];
  final TextEditingController _searchController = TextEditingController();

  @override
  void initState() {
    super.initState();
    _filterRecords();
    _searchController.addListener(_onSearchChanged);
  }

  @override
  void dispose() {
    _searchController.removeListener(_onSearchChanged);
    _searchController.dispose();
    super.dispose();
  }

  Future<void> _filterRecords() async {
    await Future.delayed(Duration(seconds: 2));
    final filteredRecords = widget.tollRecords.where((record) {
      final isLaneMatch = widget.selectedLane == 'All' ||
          record.tollLaneName == widget.selectedLane;
      final isDateMatch = DateFormat('yyyy-MM-dd').format(record.createdAt) ==
          DateFormat('yyyy-MM-dd').format(widget.selectedDate);
      return isLaneMatch && isDateMatch;
    }).toList();

    setState(() {
      _filteredRecords = filteredRecords;
      _searchResults = filteredRecords;
      _isLoading = false;
    });
  }

  void _onSearchChanged() {
    setState(() {
      _searchResults = _filteredRecords.where((record) {
        final query = _searchController.text.toLowerCase();
        final vehicleIdMatch = record.vehicleId.toLowerCase().contains(query);
        final createdAtMatch =
            DateFormat('HH:mm:ss').format(record.createdAt).contains(query);
        final tollLaneNameMatch =
            record.tollLaneName.toLowerCase().contains(query);
        final tollFareMatch = record.tollFare.toString().contains(query);
        return vehicleIdMatch ||
            createdAtMatch ||
            tollLaneNameMatch ||
            tollFareMatch;
      }).toList();
    });
  }

  void _showImageDialog(String imagePath) {
    showDialog(
      context: context,
      builder: (context) {
        Widget imageWidget;
        try {
          if (imagePath.startsWith('http') || imagePath.startsWith('https')) {
            imageWidget = Image.network(imagePath);
          } else {
            imageWidget = Image.file(File(imagePath));
          }
        } catch (e) {
          imageWidget = Text('Error loading image');
        }
        return AlertDialog(
          content: imageWidget,
          actions: [
            TextButton(
              onPressed: () => Navigator.of(context).pop(),
              child: Text('Close'),
            ),
          ],
        );
      },
    );
  }

  // void _showImageDialog(String imagePath) {
  //   showDialog(
  //     context: context,
  //     builder: (context) => AlertDialog(
  //       content: imagePath.startsWith('http')
  //           ? Image.network(
  //               imagePath,
  //               errorBuilder: (context, error, stackTrace) {
  //                 return Text('Could not load image');
  //               },
  //             )
  //           : Image.file(
  //               File(imagePath),
  //               errorBuilder: (context, error, stackTrace) {
  //                 return Text('Could not load image 111');
  //               },
  //             ),
  //       actions: [
  //         TextButton(
  //           onPressed: () => Navigator.of(context).pop(),
  //           child: Text('Close'),
  //         ),
  //       ],
  //     ),
  //   );
  // }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        backgroundColor: primary,
        title: _filteredRecords.isNotEmpty
            ? Text('Class ${_filteredRecords.first.vehicleClassCode}')
            : Text('Class Detail'),
        titleTextStyle: appBarTitle,
        iconTheme: IconThemeData(color: Colors.white),
        actions: [
          Padding(
            padding: const EdgeInsets.all(8.0),
            child: Text(
              DateFormat('yyyy-MM-dd').format(widget.selectedDate),
              style: TextStyle(color: Colors.white),
            ),
          ),
        ],
      ),
      body: _isLoading
          ? Center(
              child: CircularProgressIndicator(
              color: primary,
            ))
          : Padding(
              padding: const EdgeInsets.only(left: 8, right: 8, top: 7),
              child: Column(
                children: [
                  Row(
                    mainAxisAlignment: MainAxisAlignment.spaceBetween,
                    children: [
                      Expanded(
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text(
                              'Count : ${_searchResults.length}',
                              style: TextStyle(
                                  fontSize: 15, fontWeight: FontWeight.bold),
                            ),
                            Text(
                              'Total \t\t: ${NumberFormat('#,##0').format(_searchResults.fold(0, (sum, item) => sum + item.tollFare))} Ks',
                              style: TextStyle(
                                  fontSize: 15, fontWeight: FontWeight.bold),
                            ),
                          ],
                        ),
                      ),
                      Expanded(
                        child: Container(
                          height: 40,
                          child: TextField(
                            controller: _searchController,
                            cursorColor: primary,
                            decoration: InputDecoration(
                                hintText: 'Search',
                                contentPadding: EdgeInsets.all(5),
                                border: OutlineInputBorder(
                                    borderRadius: BorderRadius.circular(25)),
                                focusedBorder: OutlineInputBorder(
                                    borderSide: BorderSide(color: primary),
                                    borderRadius: BorderRadius.circular(25)),
                                prefixIcon: Icon(Icons.search),
                                focusColor: primary),
                          ),
                        ),
                      ),
                    ],
                  ),
                  SizedBox(
                    height: 7,
                  ),
                  Divider(
                    height: 1,
                  ),
                  Table(
                    columnWidths: {
                      0: FixedColumnWidth(50.0),
                      1: FlexColumnWidth(),
                      2: FixedColumnWidth(80.0),
                      3: FixedColumnWidth(100.0),
                    },
                    children: [
                      TableRow(children: [
                        TableCell(
                          child: Padding(
                            padding: const EdgeInsets.all(8.0),
                            child: Text(
                              'No.',
                              textAlign: TextAlign.end,
                              style: TextStyle(
                                  fontSize: 16,
                                  color: Colors.black,
                                  fontWeight: FontWeight.w500),
                            ),
                          ),
                        ),
                        TableCell(
                          child: Padding(
                            padding: const EdgeInsets.only(
                                top: 8, bottom: 8, left: 15),
                            child: Text(
                              'Car Number',
                              textAlign: TextAlign.start,
                              style: TextStyle(
                                  fontSize: 16,
                                  color: Colors.black,
                                  fontWeight: FontWeight.w500),
                            ),
                          ),
                        ),
                        TableCell(
                          child: Padding(
                            padding: const EdgeInsets.all(8.0),
                            child: Text(
                              'Lane',
                              textAlign: TextAlign.center,
                              style: TextStyle(
                                  fontSize: 16,
                                  color: Colors.black,
                                  fontWeight: FontWeight.w500),
                            ),
                          ),
                        ),
                        TableCell(
                          child: Padding(
                            padding: const EdgeInsets.all(8.0),
                            child: Text(
                              'Amount',
                              textAlign: TextAlign.center,
                              style: TextStyle(
                                  fontSize: 16,
                                  color: Colors.black,
                                  fontWeight: FontWeight.w500),
                            ),
                          ),
                        ),
                      ]),
                    ],
                  ),
                  Divider(
                    height: 1,
                  ),
                  Expanded(
                    child: SingleChildScrollView(
                      child: Table(
                        columnWidths: {
                          0: FixedColumnWidth(50.0),
                          1: FlexColumnWidth(),
                          2: FixedColumnWidth(80.0),
                          3: FixedColumnWidth(100.0),
                        },
                        children: [
                          for (var i = 0; i < _searchResults.length; i++)
                            TableRow(children: [
                              TableCell(
                                child: Padding(
                                  padding: const EdgeInsets.symmetric(
                                      vertical: 12, horizontal: 5),
                                  child: Text(
                                    '${i + 1}.',
                                    textAlign: TextAlign.end,
                                  ),
                                ),
                              ),
                              TableCell(
                                child: InkWell(
                                  onTap: () {
                                    print(_searchResults[i].imagePath);
                                    _showImageDialog(
                                        _searchResults[i].imagePath);
                                  },
                                  child: Padding(
                                    padding: const EdgeInsets.only(
                                      left: 20,
                                      top: 12,
                                      bottom: 8,
                                    ),
                                    child: Column(
                                      crossAxisAlignment:
                                          CrossAxisAlignment.start,
                                      children: [
                                        Text(
                                          '${_searchResults[i].vehicleId}',
                                        ),
                                        Text(
                                          DateFormat('HH:mm:ss').format(
                                              _searchResults[i].createdAt),
                                          style: TextStyle(fontSize: 12),
                                        )
                                      ],
                                    ),
                                  ),
                                ),
                              ),
                              TableCell(
                                child: Padding(
                                  padding:
                                      const EdgeInsets.symmetric(vertical: 12),
                                  child: Text(
                                    '${_searchResults[i].tollLaneName}',
                                    textAlign: TextAlign.center,
                                  ),
                                ),
                              ),
                              TableCell(
                                child: Padding(
                                  padding: const EdgeInsets.only(
                                      top: 12, bottom: 12, right: 20),
                                  child: Text(
                                    '${NumberFormat('#,##0').format(_searchResults[i].tollFare)} \tKs',
                                    textAlign: TextAlign.end,
                                  ),
                                ),
                              ),
                            ]),
                        ],
                      ),
                    ),
                  ),
                ],
              ),
            ),
    );
  }
}
