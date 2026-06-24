using Microsoft.Win32;
using System.Diagnostics;
using System.IO;
using System.Windows;
using Translator.Core;
using Translator.View.ViewModel.Core;

namespace Translator.View.ViewModel
{
    public class MainViewModel : ObservableObject
    {
        private static string DosBoxApplicationPath =
            Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", "DOSBox", "DOSBox.exe"));

        private const string DosBoxProgramData = @"DOSBox\data\";
        private const string SourceFileName = "code";
        private const string ProgramFileName = "compile";

        private RelayCommand? openFileCommand = null;
        public RelayCommand OpenFileCommand
        {
            get
            {
                return openFileCommand ??
                  (openFileCommand = new RelayCommand(obj =>
                  {
                      OpenFile();
                  }));
            }
        }

        private void OpenFile()
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                if (Path.GetExtension(openFileDialog.FileName) != ".txt")
                {
                    MessageBox.Show("Пожалуйста, выберите текстовый файл (.txt)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                InputText = File.ReadAllText(openFileDialog.FileName);
            }
        }

        private RelayCommand? saveFileCommand = null;
        public RelayCommand SaveFileCommand
        {
            get
            {
                return saveFileCommand ??
                  (saveFileCommand = new RelayCommand(obj =>
                  {
                      SaveFile();
                  }));
            }
        }

        private void SaveFile()
        {
            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                File.WriteAllText(saveFileDialog.FileName, InputText);
            }
        }

        private RelayCommand? compileAndRunCommand = null;
        public RelayCommand CompileAndRunCommand
        {
            get
            {
                return compileAndRunCommand ??
                  (compileAndRunCommand = new RelayCommand(obj =>
                  {
                      string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                      string sourceFilePath = Path.Combine(baseDirectory, SourceFileName + ".txt");
                      string compiledFilePath = Path.Combine(baseDirectory, ProgramFileName + ".asm");
                      File.WriteAllText(sourceFilePath, InputText);

                      try
                      {
                          var syntaxAnalyzer = new SyntaxAnalyzer();
                          syntaxAnalyzer.Compile(InputText);

                          var code = string.Join("\n", CodeGenerator.GetGeneratedCode());
                          OutputText = code;
                          File.WriteAllText(compiledFilePath, code);
                          RunDosBoxTest(ProgramFileName, code);
                      }
                      catch (Exception ex)
                      {
                          OutputText = "ОШИБКА: " + ex.Message + "\n" + ex.StackTrace;
                      }
                  }));
            }
        }

        void RunDosBoxTest(string fileName, string code)
        {
            string dosboxPath = DosBoxApplicationPath;

            if (!File.Exists(dosboxPath))
            {
                MessageBox.Show($"DOSBox.exe не найден по пути: {dosboxPath}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string fullPath = DosBoxProgramData + fileName + ".asm";
            Directory.CreateDirectory(DosBoxProgramData);
            File.WriteAllText(fullPath, code);

            string dataFullPath = Path.GetFullPath(DosBoxProgramData);
            string mountData = $"mount C \"{dataFullPath}\"";
            string masmData = $"MASM.EXE {fileName}.asm,,,;";
            string linkData = $"LINK.EXE {fileName}.obj,,,,;";
            string programLaunch = $"{fileName}.exe";

            var psi = new ProcessStartInfo
            {
                FileName = dosboxPath,
                Arguments = $"-c \"{mountData}\" -c C: -c \"{masmData}\" -c \"{linkData}\" -c {programLaunch} -c \"exit\"",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = false
            };

            try
            {
                var process = Process.Start(psi);
                if (process != null)
                {
                    process.WaitForExit(5000);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка запуска DOSBox: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string _inputText;
        private string _outputText;

        public string InputText
        {
            get => _inputText;
            set
            {
                _inputText = value;
                OnPropertyChanged(nameof(InputText));
            }
        }

        public string OutputText
        {
            get => _outputText;
            set
            {
                _outputText = value;
                OnPropertyChanged(nameof(OutputText));
            }
        }
    }
}