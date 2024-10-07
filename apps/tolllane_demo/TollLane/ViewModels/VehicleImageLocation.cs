using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLane.ViewModels {
    internal class VehicleImageLocation {
        public string FolderName { get; }
        public string FileName { get; }

        public VehicleImageLocation(string folder, string file) { 
            FolderName = folder;
            FileName = file;
        }
    }
}
