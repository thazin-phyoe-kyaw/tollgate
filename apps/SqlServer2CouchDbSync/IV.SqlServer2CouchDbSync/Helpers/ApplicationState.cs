using Newtonsoft.Json;
using System.Text.Json;

namespace IV.SqlServer2CouchDbSync {
    public sealed class ApplicationState {
        private static readonly Lazy<ApplicationState> instance = new Lazy<ApplicationState>(() => new ApplicationState());
        private readonly Dictionary<string, object> state = new Dictionary<string, object>();
        private readonly object lockObject = new object();
        private readonly string filePath = "appstate.json"; // File to save state

        // Private constructor for Singleton
        private ApplicationState() {
            LoadState();
        }

        // Singleton instance
        public static ApplicationState Instance => instance.Value;

        // Get a value from the state
        public T Get<T>(string key) {
            lock (lockObject) {
                return state.ContainsKey(key) ? (T)state[key] : default!;
            }
        }

        // Set a value in the state and save to file
        public void Set(string key, object value) {
            lock (lockObject) {
                state[key] = value;
                SaveState();
            }
        }

        // Save state to a file (serialization)
        private void SaveState() {
            lock (lockObject) {
                try {
                    var json = JsonConvert.SerializeObject(state, Formatting.Indented,
                        new JsonSerializerSettings {
                            NullValueHandling = NullValueHandling.Ignore
                        });
                    File.WriteAllText(filePath, json);
                }
                catch (Exception ex) {
                    Console.WriteLine($"Failed to save application state: {ex.Message}");
                }
            }
        }

        // Load state from a file (deserialization)
        private void LoadState() {
            lock (lockObject) {
                try {
                    if (File.Exists(filePath)) {
                        var json = File.ReadAllText(filePath);
                        var loadedState = JsonConvert.DeserializeObject<Dictionary<string, object>>(json);
                        if (loadedState != null) {
                            foreach (var pair in loadedState) {
                                state[pair.Key] = pair.Value!;
                            }
                        }
                    }
                }
                catch (Exception ex) {
                    Console.WriteLine($"Failed to load application state: {ex.Message}");
                }
            }
        }
    }

}
