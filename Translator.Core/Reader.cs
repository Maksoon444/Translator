public static class Reader
{
    private static int lineNumber = 1;
    private static int characterPositionInLine = 0;
    private static int currentSymbol = -1;
    private static string code = "";

    public static int LineNumber => lineNumber;
    public static int CharacterPositionInLine => characterPositionInLine;
    public static char CurrentSymbol => code[currentSymbol];
    public const char EndOfFile = '\0';

    public static void ReadNextSymbol()
    {
        currentSymbol++;
        if (currentSymbol >= code.Length)
            return;

        if (code[currentSymbol] == EndOfFile)
        {
            return;
        }
        else if (code[currentSymbol] == '\n')
        {
            lineNumber++;
            characterPositionInLine = 0;
        }
        else if (code[currentSymbol] == '\r' || code[currentSymbol] == '\t')
        {
            ReadNextSymbol();
            return;
        }
        else
        {
            characterPositionInLine++;
        }
    }

    public static void Initialize(string code)
    {
        Reader.code = code;
        currentSymbol = -1;
        lineNumber = 1;
        characterPositionInLine = 0;
        ReadNextSymbol();
    }
}