public enum Lexems
{
    None, Name,
    True, False, Logical, Integer,
    Begin, End, Var, Print, Assign, If, While, EndIf, EndWhile,
    Equal, NotEqual, Less, LessOrEqual, Greater, GreaterOrEqual,
    Then, ElseIf, Else, Do, LeftBracket, RightBracket, Semi, Comma,
    EOF, Colon, Remainder,
    Disjunction, Conjunction, Implication, Negation, BinaryOp,
    Sum, Subtract, Multiplication, Division,
    Xor, For, To, DownTo, Step, Switch, Case, Default, Of, Break
}

public struct Keyword
{
    public string word;
    public Lexems lex;
}

public static class LexicalAnalyzer
{
    private static Keyword[] keywords = new Keyword[30];
    private static int keywordsPointer = 0;
    private static Lexems currentLexem = Lexems.None;
    private static string currentName = "";
    private const int MaxIdentifierLength = 50;

    public static void Initialize(string code)
    {
        keywordsPointer = 0;

        AddKeyword("Begin", Lexems.Begin);
        AddKeyword("End", Lexems.End);
        AddKeyword("Var", Lexems.Var);
        AddKeyword("Print", Lexems.Print);
        AddKeyword("Logical", Lexems.Logical);
        AddKeyword("True", Lexems.True);
        AddKeyword("False", Lexems.False);
        AddKeyword("Integer", Lexems.Integer);
        AddKeyword("If", Lexems.If);
        AddKeyword("While", Lexems.While);
        AddKeyword("EndIf", Lexems.EndIf);
        AddKeyword("EndWhile", Lexems.EndWhile);
        AddKeyword("Then", Lexems.Then);
        AddKeyword("ElseIf", Lexems.ElseIf);
        AddKeyword("Else", Lexems.Else);
        AddKeyword("Do", Lexems.Do);

        AddKeyword("For", Lexems.For);
        AddKeyword("To", Lexems.To);
        AddKeyword("DownTo", Lexems.DownTo);
        AddKeyword("Step", Lexems.Step);
        AddKeyword("Switch", Lexems.Switch);
        AddKeyword("Case", Lexems.Case);
        AddKeyword("Default", Lexems.Default);
        AddKeyword("Of", Lexems.Of);
        AddKeyword("Break", Lexems.Break);

        Reader.Initialize(code);
        currentLexem = Lexems.None;
    }

    private static void AddKeyword(string keyword, Lexems lex)
    {
        Keyword kw = new Keyword { word = keyword, lex = lex };
        keywords[keywordsPointer++] = kw;
    }

    private static Lexems GetKeywordLexem(string keyword)
    {
        for (int i = 0; i < keywordsPointer; i++)
        {
            if (keywords[i].word == keyword)
                return keywords[i].lex;
        }
        return Lexems.Name;
    }

    public static void ParseNextLexem()
    {
        while (char.IsWhiteSpace(Reader.CurrentSymbol))
            Reader.ReadNextSymbol();

        if (Reader.CurrentSymbol == Reader.EndOfFile)
        {
            currentLexem = Lexems.EOF;
            return;
        }

        if (char.IsLetter(Reader.CurrentSymbol))
        {
            ParseIdentifier();
        }
        else if (char.IsDigit(Reader.CurrentSymbol))
        {
            ParseInteger();
        }
        else if (Reader.CurrentSymbol == '(')
        {
            currentName = "";
            Reader.ReadNextSymbol();
            currentLexem = Lexems.LeftBracket;
        }
        else if (Reader.CurrentSymbol == ')')
        {
            currentName = "";
            Reader.ReadNextSymbol();
            currentLexem = Lexems.RightBracket;
        }
        else if (Reader.CurrentSymbol == ';')
        {
            currentName = "";
            Reader.ReadNextSymbol();
            currentLexem = Lexems.Semi;
        }
        else if (Reader.CurrentSymbol == ':')
        {
            Reader.ReadNextSymbol();
            if (Reader.CurrentSymbol == '=')
            {
                currentName = "";
                Reader.ReadNextSymbol();
                currentLexem = Lexems.Assign;
            }
            else
            {
                currentName = "";
                currentLexem = Lexems.Colon;
            }
        }
        else if (Reader.CurrentSymbol == ',')
        {
            currentName = "";
            Reader.ReadNextSymbol();
            currentLexem = Lexems.Comma;
        }
        else if (Reader.CurrentSymbol == '+')
        {
            currentName = "";
            currentLexem = Lexems.Sum;
            Reader.ReadNextSymbol();
        }
        else if (Reader.CurrentSymbol == '-')
        {
            currentName = "";
            currentLexem = Lexems.Subtract;
            Reader.ReadNextSymbol();
        }
        else if (Reader.CurrentSymbol == '*')
        {
            currentName = "";
            currentLexem = Lexems.Multiplication;
            Reader.ReadNextSymbol();
        }
        else if (Reader.CurrentSymbol == '/')
        {
            currentName = "";
            currentLexem = Lexems.Division;
            Reader.ReadNextSymbol();
        }
        else if (Reader.CurrentSymbol == '%')
        {
            currentName = "";
            currentLexem = Lexems.Remainder;
            Reader.ReadNextSymbol();
        }
        else if (Reader.CurrentSymbol == '!')
        {
            Reader.ReadNextSymbol();
            if (Reader.CurrentSymbol == '=')
            {
                currentName = "";
                Reader.ReadNextSymbol();
                currentLexem = Lexems.NotEqual;
            }
            else
            {
                currentName = "";
                currentLexem = Lexems.Negation;
            }
        }
        else if (Reader.CurrentSymbol == '&')
        {
            currentName = "";
            currentLexem = Lexems.Conjunction;
            Reader.ReadNextSymbol();
        }
        else if (Reader.CurrentSymbol == '|')
        {
            currentName = "";
            currentLexem = Lexems.Disjunction;
            Reader.ReadNextSymbol();
        }
        else if (Reader.CurrentSymbol == '^')
        {
            currentName = "";
            currentLexem = Lexems.Implication;
            Reader.ReadNextSymbol();
        }
        else if (Reader.CurrentSymbol == '~')
        {
            currentName = "";
            currentLexem = Lexems.Xor;
            Reader.ReadNextSymbol();
        }
        else if (Reader.CurrentSymbol == '<')
        {
            Reader.ReadNextSymbol();
            if (Reader.CurrentSymbol == '=')
            {
                currentName = "";
                Reader.ReadNextSymbol();
                currentLexem = Lexems.LessOrEqual;
            }
            else
            {
                currentName = "";
                currentLexem = Lexems.Less;
            }
        }
        else if (Reader.CurrentSymbol == '>')
        {
            Reader.ReadNextSymbol();
            if (Reader.CurrentSymbol == '=')
            {
                currentName = "";
                Reader.ReadNextSymbol();
                currentLexem = Lexems.GreaterOrEqual;
            }
            else
            {
                currentName = "";
                currentLexem = Lexems.Greater;
            }
        }
        else if (Reader.CurrentSymbol == '=')
        {
            Reader.ReadNextSymbol();
            if (Reader.CurrentSymbol == '=')
            {
                currentName = "";
                Reader.ReadNextSymbol();
                currentLexem = Lexems.Equal;
            }
            else
            {
                throw new Exception($"Ошибка: Недопустимый символ: {Reader.CurrentSymbol}");
            }
        }
        else
        {
            throw new Exception($"Ошибка: Недопустимый символ: {Reader.CurrentSymbol}");
        }
    }

    private static void ParseInteger()
    {
        string integerValue = "";
        do
        {
            integerValue += Reader.CurrentSymbol;
            Reader.ReadNextSymbol();
        }
        while (char.IsDigit(Reader.CurrentSymbol));

        currentName = integerValue;
        currentLexem = Lexems.Integer;
    }

    private static void ParseIdentifier()
    {
        string identifier = "";
        do
        {
            identifier += Reader.CurrentSymbol;
            Reader.ReadNextSymbol();
        }
        while (char.IsLetter(Reader.CurrentSymbol) && identifier.Length < MaxIdentifierLength);

        if (identifier.Length >= MaxIdentifierLength)
        {
            throw new Exception("Ошибка: Длина идентификатора превышает максимальную допустимую.");
        }

        currentName = identifier;
        currentLexem = GetKeywordLexem(identifier);
    }

    public static Lexems CurrentLexem => currentLexem;
    public static string CurrentName => currentName;
}