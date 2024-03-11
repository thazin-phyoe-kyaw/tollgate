using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1 {
    public class MainViewModel: ReactiveObject {
        private string _applicationTitle;
        private string _withCanExecuteParameter;

        public MainViewModel() {
            // Set properties
            ApplicationTitle = "ReactiveUI Winforms Samples by Asesjix - Commands";
            // Create parameterless command
            ParameterlessCommand = ReactiveCommand.Create(Parameterless);
            // Create command with parameter
            WithParameterCommand = ReactiveCommand.Create<string>(WithParameter);
            // Create command with can execute
            WithCanExecuteCommand = ReactiveCommand.Create(WithCanExecute,
                this.WhenAnyValue(vm => vm.WithCanExecuteParameter).Select(s => string.IsNullOrEmpty(s) == false));
        }

        public string ApplicationTitle {
            get => _applicationTitle;
            set => this.RaiseAndSetIfChanged(ref _applicationTitle, value);
        }

        public string WithCanExecuteParameter {
            get => _withCanExecuteParameter;
            set => this.RaiseAndSetIfChanged(ref _withCanExecuteParameter, value);
        }

        public ReactiveCommand<Unit, Unit> ParameterlessCommand { get; private set; }
        public ReactiveCommand<string, Unit> WithParameterCommand { get; }
        public ReactiveCommand<Unit, Unit> WithCanExecuteCommand { get; }

        private void Parameterless() {
            MessageBox.Show("You pressed the button!", ApplicationTitle, MessageBoxButtons.OK);
        }

        private void WithParameter(string message) {
            MessageBox.Show(message, ApplicationTitle, MessageBoxButtons.OK);
        }

        private void WithCanExecute() {
            MessageBox.Show(WithCanExecuteParameter, ApplicationTitle, MessageBoxButtons.OK);
        }
    }
}
