using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TollLane {
    public partial class BigScreenPage : HomePage {
        public BigScreenPage(ILogger logger) : base(logger) {
            InitializeComponent();
            PerformRuntimeInitialization();
        }
    }
}
