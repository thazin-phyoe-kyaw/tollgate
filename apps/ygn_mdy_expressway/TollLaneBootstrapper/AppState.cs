using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TollLaneBootstrapper {
    internal class AppState {
        private static readonly Lazy<AppState> _lazy = new Lazy<AppState>(() => new AppState(Thread.CurrentThread.ManagedThreadId));
        public static AppState Instance => _lazy.Value;

        public int InitializedBy { get; }
        public string AppRootPath { get; private set; }

        public AppSettings Settings { get; private set; }

        private AppState(int initializedBy) {
            InitializedBy = initializedBy;

            var path = AppDomain.CurrentDomain.BaseDirectory;
            AppRootPath = Directory.GetParent(path).FullName;

        }

        public void ApplyAppSettings(AppSettings settings) {
            Settings = settings;
        }
    }
}
