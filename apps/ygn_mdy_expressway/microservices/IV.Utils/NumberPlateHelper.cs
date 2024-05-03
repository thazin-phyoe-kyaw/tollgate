using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IV.Utils {
    public static class NumberPlateHelper {
        //https://www.myanmarrtad.com/?q=en/article/68
        //https://en.wikipedia.org/wiki/Vehicle_registration_plates_of_Myanmar
        static readonly List<string> regionCodes = new() { "NPW", "KCN", "KYH", "KYN", "CHN", "SGG", "TNI", "BGO", "MGY", "MDY", "MON", "RKE", "YGN", "SHN", "AYY" };
        public static string CleanupLPRC100PlateNumber(string numberPlate) {
            var np = numberPlate.Trim('\0').Trim();
            if (np.Length > 3) {
                var regionCode = np.Substring(0, 3);

                
                if (regionCodes.Contains(regionCode)) {
                    np = np.Substring(3);
                }
            }
            np = AddDash(np);
            return np;
        }

        private static string AddDash(string plate) {
            if (plate.Contains("-"))
                return plate;

            const int digitCount = 4;
            var idx = plate.Length - 1;
            var digitFound = 0;
            while (true) {
                if (plate[idx] != ' ') {
                    digitFound++;
                    if (digitFound == digitCount)
                        break;
                }
                idx--;
                if (idx < 0)
                    break;
            }

            var dashedNumber = $"{plate.Substring(0, idx)}-{plate.Substring(idx)}";
            return dashedNumber;
        }

        public static int IndexOfRegion(string plate) {
            foreach (var regionCode in regionCodes) {
                var index = plate.IndexOf(regionCode, StringComparison.Ordinal);
                if (index >= 0)
                    return index;
            }

            return -1;
        }

        public static Tuple<string, string> SplitPrefixAndNumber(string plate) {
            var prefix = "";
            var number = "";
            for (var i = plate.Length - 1; i >= 0; i--) {
                if (char.IsNumber(plate[i]) && number.Length < 4) {
                    number = plate[i] + number;
                }
                else {
                    prefix = plate.Substring(0, plate.Length - number.Length);
                    break;
                }
            }

            return new Tuple<string, string>(prefix, number);
        }

        public static string CleanupLPRC100PlateNumber2(string rawPlate, bool addDash = true) {
            rawPlate = rawPlate.Trim('\0').Trim();
            var plate = "";
            var dash = addDash ? "-" : "";

            int prefixIdx;
            Console.Write($"{rawPlate}\t");
            if ((prefixIdx = rawPlate.IndexOf("CD", StringComparison.Ordinal)) >= 0) {
                plate = rawPlate.Substring(prefixIdx).Insert(2, " ");
                //Console.WriteLine(plate);
            }
            else if ((prefixIdx = rawPlate.IndexOf("UN", StringComparison.Ordinal)) >= 0) {
                plate = rawPlate.Substring(prefixIdx).Insert(2, " ");
                //Console.WriteLine(plate);
            }
            else if ((prefixIdx = rawPlate.IndexOf("RLG", StringComparison.Ordinal)) >= 0) {
                plate = rawPlate.Substring(prefixIdx).Insert(3, "-");
                //Console.WriteLine(plate);
            }
            else if ((prefixIdx = rawPlate.IndexOf("HSE", StringComparison.Ordinal)) >= 0) {
                plate = rawPlate.Substring(prefixIdx).Insert(3, "-");
                //Console.WriteLine(plate);
            }
            else {
                plate = rawPlate;
                if ((prefixIdx = IndexOfRegion(rawPlate)) >= 0) {
                    plate = rawPlate.Substring(rawPlate.Length - 6);
                }

                var plateParts = SplitPrefixAndNumber(plate);

                var prefix = plateParts.Item1;
                var number = plateParts.Item2;
                if (prefix.Length > 2)
                    prefix = prefix.Substring(prefix.Length - 2);
                if (prefix.Length == 1) {
                    plate = $"{prefix}{dash}{number}";
                    //Console.WriteLine(plate);
                }
                else if (prefix.Length == 2) {
                    if ((prefix[0] == prefix[1]) && char.IsLetter(prefix[0])) {
                        // taxi
                        plate = $"{prefix}{dash}{number}";
                        //Console.WriteLine(plate);
                    }
                    else if (char.IsDigit(prefix[0]) && char.IsLetter(prefix[1])) {
                        // normal
                        plate = $"{prefix}{dash}{number}";
                        //Console.WriteLine(plate);
                    }
                    else if (char.IsDigit(prefix[0]) && char.IsDigit(prefix[1])) {
                        // eg 10-2145
                        if (prefix[1] == '5') {
                            var prefixCharArr = prefix.ToCharArray();
                            prefixCharArr[1] = 'S';
                            prefix = new string(prefixCharArr);
                            plate = $"{prefix}{dash}{number}";
                            Console.WriteLine(plate);
                        }
                        else {
                            plate = $"{prefix}{dash}{number}";
                            //Console.WriteLine(plate);
                        }
                    }
                    else {
                        plate = $"{prefix}{dash}{number}";
                        //Console.WriteLine(plate);
                    }
                }
                else {
                    plate = $"{prefix}{dash}{number}";
                    //Console.WriteLine(plate);
                }
            }

            return plate;
        }
        public static string CleanupDahuaPlateNumber(string rawPlate, bool addDash = false) {
            rawPlate = rawPlate.Trim('\0').Trim();
            var plate = "";
            var dash = addDash ? "-" : "";

            if (rawPlate == "No Plate") return rawPlate;

            int prefixIdx;
            //Console.Write($"{line}\t");
            if ((prefixIdx = rawPlate.IndexOf("CD", StringComparison.Ordinal)) >= 0) {
                plate = rawPlate.Substring(prefixIdx).Insert(2, " ");
                //Console.WriteLine(plate);
            }
            else if ((prefixIdx = rawPlate.IndexOf("UN", StringComparison.Ordinal)) >= 0) {
                plate = rawPlate.Substring(prefixIdx).Insert(2, " ");
                //Console.WriteLine(plate);
            }
            else if ((prefixIdx = rawPlate.IndexOf("RLG", StringComparison.Ordinal)) >= 0) {
                plate = rawPlate.Substring(prefixIdx).Insert(3, "-");
                //Console.WriteLine(plate);
            }
            else if ((prefixIdx = rawPlate.IndexOf("HSE", StringComparison.Ordinal)) >= 0) {
                plate = rawPlate.Substring(prefixIdx).Insert(3, "-");
                //Console.WriteLine(plate);
            }
            else {
                plate = rawPlate;
                if ((prefixIdx = IndexOfRegion(rawPlate)) >= 0) {
                    plate = rawPlate.Substring(rawPlate.Length - 6);
                }

                var plateParts = SplitPrefixAndNumber(plate);

                var prefix = plateParts.Item1;
                var number = plateParts.Item2;
                if (prefix.Length > 2)
                    prefix = prefix.Substring(prefix.Length - 2);
                if (prefix.Length == 1) {
                    plate = $"{prefix}{dash}{number}";
                    //Console.WriteLine(plate);
                }
                else if (prefix.Length == 2) {
                    if (prefix[0] == prefix[1] && char.IsLetter(prefix[0])) {
                        // taxi
                        plate = $"{prefix}{dash}{number}";
                        //Console.WriteLine(plate);
                    }
                    else if (char.IsDigit(prefix[0]) && char.IsLetter(prefix[1])) {
                        // normal
                        plate = $"{prefix}{dash}{number}";
                        //Console.WriteLine(plate);
                    }
                    else if (char.IsDigit(prefix[0]) && char.IsDigit(prefix[1])) {
                        // eg 10-2145
                        if (prefix[1] == '5') {
                            var prefixCharArr = prefix.ToCharArray();
                            prefixCharArr[1] = 'S';
                            prefix = new string(prefixCharArr);
                            plate = $"{prefix}{dash}{number}";
                            //Console.WriteLine(plate);
                        }
                        else {
                            plate = $"{prefix}{dash}{number}";
                            //Console.WriteLine(plate);
                        }
                    }
                    else {
                        plate = $"{prefix}{dash}{number}";
                        //Console.WriteLine(plate);
                    }
                }
                else {
                    plate = $"{prefix}{dash}{number}";
                    //Console.WriteLine(plate);
                }
            }

            return plate;
        }

        public static string NumberPlate_Filter(string veicleId) {
            var rawPlate = veicleId.Split("-");

            var plate = veicleId;
            var prefix = rawPlate[0];
            var number = rawPlate[1];

            var prefixArr = prefix.ToCharArray();
            var prefix2 = prefix.Trim();

            int prefixIdx;
            Console.Write($"{rawPlate}\t");
            if (prefix == "CD" || prefix == "UN") {
                return plate;
                //Console.WriteLine(plate);
            }
            else if (prefix == "RLG" && number.Length == 6) {
                return plate;
                //Console.WriteLine(plate);
            }
            else if (prefix == "HSE" && number.Length == 6) {
                return plate;
                //Console.WriteLine(plate);
            }
            else if (prefix.Length == 2) {
                if (prefix.All(char.IsLetter) && (prefixArr[0] == prefixArr[1]) && number.Length == 4 && number.All(char.IsDigit)) {
                    // taxi
                    return plate;
                    //Console.WriteLine(plate);
                }
                else if (char.IsDigit(prefixArr[0])&& char.IsLetter(prefixArr[1])&& number.Length == 4 && number.All(char.IsDigit)) {
                    return plate;
                }
                else {
                    return null;
                }
            }
            return null;
        }
    }
}