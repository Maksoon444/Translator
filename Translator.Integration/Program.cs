using System.Diagnostics;
using Translator.Core;

class Program
{
    private const string DosBoxPath = @"C:\Users\Maks ON\Desktop\SD_2-main\SD_2-main\C#\Translator\DOSBox\DOSBox.exe";
    private const string DataPath = @"C:\Users\Maks ON\Desktop\SD_2-main\SD_2-main\C#\Translator\DOSBox\data\";

    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("        ТРАНСЛЯТОР + DOSBox           ");
        Console.WriteLine("========================================");
        Console.WriteLine();

        if (!File.Exists(DosBoxPath))
        {
            Console.WriteLine($"❌ DOSBox не найден: {DosBoxPath}");
            Console.ReadKey();
            return;
        }
        Console.WriteLine("✅ DOSBox найден!");
        Console.WriteLine();

        string testCode = @"Var number, test, xored :Integer;

Begin
    number := 12365;
    test := (number + 1) * (2 / number - 5);
    xored := 5 ~ 3;
End;

Print test;
Print xored;";

        Console.WriteLine("📄 Компилируем...");
        Console.WriteLine("   ----------------------------------------");
        foreach (string line in testCode.Split('\n'))
        {
            Console.WriteLine($"   {line.TrimEnd()}");
        }
        Console.WriteLine("   ----------------------------------------");
        Console.WriteLine();

        string asmCode = "";
        try
        {
            var syntaxAnalyzer = new SyntaxAnalyzer();
            syntaxAnalyzer.Compile(testCode);
            asmCode = string.Join("\n", CodeGenerator.GetGeneratedCode());
            Console.WriteLine("✅ Компиляция успешна!");
            Console.WriteLine();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ ОШИБКА КОМПИЛЯЦИИ:");
            Console.WriteLine($"   {ex.Message}");
            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
            return;
        }

        Directory.CreateDirectory(DataPath);
        File.WriteAllText(DataPath + "compile.asm", asmCode);

        Console.WriteLine("📁 Файл сохранён: " + DataPath + "compile.asm");
        Console.WriteLine();

        string masmPath = DataPath + "MASM.EXE";
        string linkPath = DataPath + "LINK.EXE";

        if (!File.Exists(masmPath) || !File.Exists(linkPath))
        {
            Console.WriteLine("⚠️ MASM.EXE или LINK.EXE не найдены!");
            Console.WriteLine("   Положите их в: " + DataPath);
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("✅ MASM.EXE и LINK.EXE найдены!");
            Console.WriteLine();
        }

        Console.WriteLine("🚀 Запуск DOSBox...");

        string dataFullPath = Path.GetFullPath(DataPath);
        string arguments = $"-c \"mount C \\\"{dataFullPath}\\\"\" -c C: -c \"MASM.EXE compile.asm,,,;\" -c \"LINK.EXE compile.obj,,,,;\" -c compile.exe -c \"PAUSE\"";

        Console.WriteLine($"   Аргументы: {arguments}");
        Console.WriteLine();

        try
        {
            var psi = new ProcessStartInfo
            {
                FileName = DosBoxPath,
                Arguments = arguments,
                UseShellExecute = true,
                CreateNoWindow = false
            };

            Process.Start(psi);
            Console.WriteLine("✅ DOSBox запущен!");
            Console.WriteLine("   Должно открыться новое окно DOSBox.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка запуска DOSBox: {ex.Message}");
        }

        Console.WriteLine();
        Console.WriteLine("Нажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}