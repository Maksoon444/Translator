using System;
using System.Collections.Generic;

namespace Translator.Core
{
    public class SyntaxAnalyzer
    {
        private NameTable nameTable = new NameTable();
        private string currentLabel = "";
        private string currentSwitchLabel = "";
        private string currentLoopEndLabel = "";

        public void Compile(string code)
        {
            LexicalAnalyzer.Initialize(code);
            CodeGenerator.Initialize();
            CodeGenerator.DeclareDataSegment();

            LexicalAnalyzer.ParseNextLexem();
            ParseVariableDeclaration();
            CodeGenerator.DeclareVariables(nameTable);

            CodeGenerator.DeclareStackAndCodeSegments();
            CheckLexem(Lexems.Semi);
            CheckLexem(Lexems.Begin);

            ParseInstructionSequence();

            CheckLexem(Lexems.End);
            CheckLexem(Lexems.Semi);

            ParsePrintInstruction();
            CodeGenerator.DeclareMainProcedureEnd();
            CodeGenerator.DeclarePrintProcedure();
            CodeGenerator.DeclareEndOfCode();
        }

        private void ParsePrintInstruction()
        {
            CheckLexem(Lexems.Print);
            while (true)
            {
                if (LexicalAnalyzer.CurrentLexem == Lexems.Name)
                {
                    CodeGenerator.AddInstruction("mov ax, " + LexicalAnalyzer.CurrentName);
                    CodeGenerator.AddInstruction("push ax");
                    CodeGenerator.AddInstruction("CALL PRINT");
                    CodeGenerator.AddInstruction("pop ax");
                    LexicalAnalyzer.ParseNextLexem();
                }
                else if (LexicalAnalyzer.CurrentLexem == Lexems.Semi) break;
                else if (LexicalAnalyzer.CurrentLexem == Lexems.Comma) LexicalAnalyzer.ParseNextLexem();
                else Error();
            }
        }

        private void ParseVariableDeclaration()
        {
            CheckLexem(Lexems.Var);

            List<string> variables = new List<string>();

            while (true)
            {
                if (LexicalAnalyzer.CurrentLexem == Lexems.Name)
                {
                    string variableName = LexicalAnalyzer.CurrentName;
                    LexicalAnalyzer.ParseNextLexem();

                    if (LexicalAnalyzer.CurrentLexem == Lexems.Colon)
                    {
                        LexicalAnalyzer.ParseNextLexem();

                        if (LexicalAnalyzer.CurrentLexem == Lexems.Logical)
                        {
                            variables.Add(variableName);
                            foreach (var v in variables)
                                nameTable.AddIdentifier(v, tCat.Var, tType.Bool);
                            variables.Clear();
                            LexicalAnalyzer.ParseNextLexem();
                        }
                        else if (LexicalAnalyzer.CurrentLexem == Lexems.Integer)
                        {
                            variables.Add(variableName);
                            foreach (var v in variables)
                                nameTable.AddIdentifier(v, tCat.Var, tType.Int);
                            variables.Clear();
                            LexicalAnalyzer.ParseNextLexem();
                        }
                        else
                        {
                            Error();
                        }
                    }
                    else if (LexicalAnalyzer.CurrentLexem == Lexems.Comma)
                    {
                        variables.Add(variableName);
                        LexicalAnalyzer.ParseNextLexem();
                    }
                    else
                    {
                        Error();
                    }
                }
                else
                {
                    break;
                }
            }
        }

        private void ParseInstructionSequence()
        {
            while (LexicalAnalyzer.CurrentLexem != Lexems.End &&
                   LexicalAnalyzer.CurrentLexem != Lexems.EOF &&
                   LexicalAnalyzer.CurrentLexem != Lexems.EndIf &&
                   LexicalAnalyzer.CurrentLexem != Lexems.EndWhile &&
                   LexicalAnalyzer.CurrentLexem != Lexems.Else &&
                   LexicalAnalyzer.CurrentLexem != Lexems.ElseIf &&
                   LexicalAnalyzer.CurrentLexem != Lexems.Default &&
                   LexicalAnalyzer.CurrentLexem != Lexems.Break)
            {
                ParseInstruction();
                if (LexicalAnalyzer.CurrentLexem == Lexems.Semi)
                    LexicalAnalyzer.ParseNextLexem();
            }
        }

        private void ParseInstruction()
        {
            if (LexicalAnalyzer.CurrentLexem == Lexems.Name)
            {
                Identifier x = nameTable.FindByName(LexicalAnalyzer.CurrentName);
                if (!x.Equals(default(Identifier)))
                {
                    ParseAssignmentInstruction();
                    CodeGenerator.AddInstruction("pop ax");
                    CodeGenerator.AddInstruction("mov " + x.Name + ", ax");
                }
                else
                {
                    Error();
                }
            }
            else if (LexicalAnalyzer.CurrentLexem == Lexems.If)
            {
                ParseBranching();
            }
            else if (LexicalAnalyzer.CurrentLexem == Lexems.While)
            {
                ParseLoop();
            }
            else if (LexicalAnalyzer.CurrentLexem == Lexems.For)
            {
                ParseForLoop();
            }
            else if (LexicalAnalyzer.CurrentLexem == Lexems.Switch)
            {
                ParseSwitch();
            }
            else if (LexicalAnalyzer.CurrentLexem == Lexems.Break)
            {
                LexicalAnalyzer.ParseNextLexem();
                if (!string.IsNullOrEmpty(currentSwitchLabel))
                    CodeGenerator.AddInstruction("jmp " + currentSwitchLabel);
                else if (!string.IsNullOrEmpty(currentLoopEndLabel))
                    CodeGenerator.AddInstruction("jmp " + currentLoopEndLabel);
            }
        }

        private void ParseForLoop()
        {
            CheckLexem(Lexems.For);

            string varName = LexicalAnalyzer.CurrentName;
            LexicalAnalyzer.ParseNextLexem();

            CheckLexem(Lexems.Assign);
            ParseExpression();

            CodeGenerator.AddInstruction("pop ax");
            CodeGenerator.AddInstruction("mov " + varName + ", ax");

            bool isDownTo = false;
            if (LexicalAnalyzer.CurrentLexem == Lexems.To)
            {
                LexicalAnalyzer.ParseNextLexem();
                isDownTo = false;
            }
            else if (LexicalAnalyzer.CurrentLexem == Lexems.DownTo)
            {
                LexicalAnalyzer.ParseNextLexem();
                isDownTo = true;
            }
            else
            {
                Error();
            }

            ParseExpression();
            CodeGenerator.AddInstruction("pop bx");

            int stepValue = 1;
            if (LexicalAnalyzer.CurrentLexem == Lexems.Step)
            {
                LexicalAnalyzer.ParseNextLexem();
                string stepStr = LexicalAnalyzer.CurrentName;
                if (int.TryParse(stepStr, out int val))
                    stepValue = val;
                LexicalAnalyzer.ParseNextLexem();
            }

            CheckLexem(Lexems.Do);

            CodeGenerator.AddLabel();
            string loopStart = CodeGenerator.GetCurrentLabel();
            CodeGenerator.AddLabel();
            string loopEnd = CodeGenerator.GetCurrentLabel();

            string oldLoopEnd = currentLoopEndLabel;
            currentLoopEndLabel = loopEnd;

            CodeGenerator.AddInstruction(loopStart + ":");
            CodeGenerator.AddInstruction("mov ax, " + varName);
            CodeGenerator.AddInstruction("cmp ax, bx");

            if (isDownTo)
                CodeGenerator.AddInstruction("jl " + loopEnd);
            else
                CodeGenerator.AddInstruction("jg " + loopEnd);

            ParseInstructionSequence();

            CodeGenerator.AddInstruction("mov ax, " + varName);
            if (isDownTo)
                CodeGenerator.AddInstruction("sub ax, " + stepValue);
            else
                CodeGenerator.AddInstruction("add ax, " + stepValue);
            CodeGenerator.AddInstruction("mov " + varName + ", ax");

            CodeGenerator.AddInstruction("jmp " + loopStart);
            CodeGenerator.AddInstruction(loopEnd + ":");

            currentLoopEndLabel = oldLoopEnd;

            CheckLexem(Lexems.EndWhile);
        }

        private void ParseSwitch()
        {
            CheckLexem(Lexems.Switch);

            ParseExpression();
            CheckLexem(Lexems.Of);

            string tempVar = "__switch_temp";
            if (nameTable.FindByName(tempVar).Equals(default(Identifier)))
            {
                nameTable.AddIdentifier(tempVar, tCat.Var, tType.Int);
            }
            CodeGenerator.AddInstruction("pop ax");
            CodeGenerator.AddInstruction("mov " + tempVar + ", ax");

            CodeGenerator.AddLabel();
            string switchEnd = CodeGenerator.GetCurrentLabel();
            string oldSwitchLabel = currentSwitchLabel;
            currentSwitchLabel = switchEnd;

            while (LexicalAnalyzer.CurrentLexem == Lexems.Case)
            {
                LexicalAnalyzer.ParseNextLexem();

                string caseValue = LexicalAnalyzer.CurrentName;
                LexicalAnalyzer.ParseNextLexem();

                CheckLexem(Lexems.Colon);

                CodeGenerator.AddLabel();
                string caseLabel = CodeGenerator.GetCurrentLabel();

                CodeGenerator.AddInstruction("mov ax, " + tempVar);
                CodeGenerator.AddInstruction("cmp ax, " + caseValue);
                CodeGenerator.AddInstruction("je " + caseLabel);

                CodeGenerator.AddInstruction("jmp " + switchEnd);
                CodeGenerator.AddInstruction(caseLabel + ":");

                ParseInstructionSequence();
            }

            if (LexicalAnalyzer.CurrentLexem == Lexems.Default)
            {
                LexicalAnalyzer.ParseNextLexem();
                CheckLexem(Lexems.Colon);

                CodeGenerator.AddLabel();
                string defaultLabel = CodeGenerator.GetCurrentLabel();
                CodeGenerator.AddInstruction("jmp " + defaultLabel);
                CodeGenerator.AddInstruction(defaultLabel + ":");

                ParseInstructionSequence();
            }

            CheckLexem(Lexems.End);
            CodeGenerator.AddInstruction(switchEnd + ":");

            currentSwitchLabel = oldSwitchLabel;
        }

        private void ParseLoop()
        {
            CheckLexem(Lexems.While);
            CodeGenerator.AddLabel();
            string upperLabel = CodeGenerator.GetCurrentLabel();
            CodeGenerator.AddLabel();
            string lowerLabel = CodeGenerator.GetCurrentLabel();
            currentLabel = lowerLabel;

            string oldLoopEnd = currentLoopEndLabel;
            currentLoopEndLabel = lowerLabel;

            CodeGenerator.AddInstruction(upperLabel + ":");
            ParseExpression();
            CheckLexem(Lexems.Do);
            ParseInstructionSequence();
            CheckLexem(Lexems.EndWhile);
            CodeGenerator.AddInstruction("jmp " + upperLabel);
            CodeGenerator.AddInstruction(lowerLabel + ":");

            currentLoopEndLabel = oldLoopEnd;
        }

        private void ParseBranching()
        {
            CheckLexem(Lexems.If);

            CodeGenerator.AddLabel();
            string lowerLabel = CodeGenerator.GetCurrentLabel();
            currentLabel = lowerLabel;
            CodeGenerator.AddLabel();
            string exitLabel = CodeGenerator.GetCurrentLabel();
            bool onlyIf = true;

            ParseExpression();
            CheckLexem(Lexems.Then);
            ParseInstructionSequence();
            CodeGenerator.AddInstruction("jmp " + exitLabel);

            while (LexicalAnalyzer.CurrentLexem == Lexems.ElseIf)
            {
                onlyIf = false;
                CodeGenerator.AddInstruction(lowerLabel + ":");
                CodeGenerator.AddLabel();
                lowerLabel = CodeGenerator.GetCurrentLabel();
                currentLabel = lowerLabel;

                LexicalAnalyzer.ParseNextLexem();
                ParseExpression();
                CheckLexem(Lexems.Then);
                ParseInstructionSequence();
                CodeGenerator.AddInstruction("jmp " + exitLabel);
            }

            if (LexicalAnalyzer.CurrentLexem == Lexems.Else)
            {
                onlyIf = false;
                CodeGenerator.AddInstruction(lowerLabel + ":");
                LexicalAnalyzer.ParseNextLexem();
                ParseInstructionSequence();
            }
            if (onlyIf)
            {
                CodeGenerator.AddInstruction(lowerLabel + ":");
            }
            CheckLexem(Lexems.EndIf);
            CodeGenerator.AddInstruction(exitLabel + ":");
        }

        private void ParseAssignmentInstruction()
        {
            LexicalAnalyzer.ParseNextLexem();
            if (LexicalAnalyzer.CurrentLexem == Lexems.Assign)
            {
                LexicalAnalyzer.ParseNextLexem();
                ParseExpression();
            }
            else
            {
                Error();
            }
        }

        private tType ParseExpression()
        {
            tType t = ParseImplication();

            while (LexicalAnalyzer.CurrentLexem == Lexems.Equal ||
                   LexicalAnalyzer.CurrentLexem == Lexems.NotEqual ||
                   LexicalAnalyzer.CurrentLexem == Lexems.Less ||
                   LexicalAnalyzer.CurrentLexem == Lexems.Greater ||
                   LexicalAnalyzer.CurrentLexem == Lexems.LessOrEqual ||
                   LexicalAnalyzer.CurrentLexem == Lexems.GreaterOrEqual)
            {
                string jump = "";
                switch (LexicalAnalyzer.CurrentLexem)
                {
                    case Lexems.Equal: jump = "jne"; break;
                    case Lexems.NotEqual: jump = "je"; break;
                    case Lexems.Greater: jump = "jle"; break;
                    case Lexems.GreaterOrEqual: jump = "jl"; break;
                    case Lexems.Less: jump = "jge"; break;
                    case Lexems.LessOrEqual: jump = "jg"; break;
                }
                LexicalAnalyzer.ParseNextLexem();
                ParseSumOrSubtraction();
                CodeGenerator.AddInstruction("pop ax");
                CodeGenerator.AddInstruction("pop bx");
                CodeGenerator.AddInstruction("cmp bx, ax");
                CodeGenerator.AddInstruction(jump + " " + currentLabel);
                currentLabel = "";
                t = tType.Bool;
            }
            return t;
        }

        private tType ParseImplication()
        {
            tType type = ParseDisjunction();
            while (LexicalAnalyzer.CurrentLexem == Lexems.Implication)
            {
                LexicalAnalyzer.ParseNextLexem();
                tType s_type = ParseDisjunction();
                if (type == tType.Bool && s_type == tType.Bool)
                    CodeGenerator.AddImplicationInstruction();
                else
                    Error();
            }
            return type;
        }

        private tType ParseDisjunction()
        {
            tType type = ParseConjunction();
            while (LexicalAnalyzer.CurrentLexem == Lexems.Disjunction)
            {
                LexicalAnalyzer.ParseNextLexem();
                tType s_type = ParseConjunction();
                if (type == tType.Bool && s_type == tType.Bool)
                    CodeGenerator.AddDisjunctionInstruction();
                else
                    Error();
            }
            return type;
        }

        private tType ParseConjunction()
        {
            tType type = ParseSumOrSubtraction();
            while (LexicalAnalyzer.CurrentLexem == Lexems.Conjunction)
            {
                LexicalAnalyzer.ParseNextLexem();
                tType s_type = ParseSumOrSubtraction();
                if (type == tType.Bool && s_type == tType.Bool)
                    CodeGenerator.AddConjunctionInstruction();
                else
                    Error();
            }
            return type;
        }

        private tType ParseSumOrSubtraction()
        {
            tType type = ParseMultiplicationOrDivisionOrRemainder();
            while (LexicalAnalyzer.CurrentLexem == Lexems.Sum ||
                   LexicalAnalyzer.CurrentLexem == Lexems.Subtract ||
                   LexicalAnalyzer.CurrentLexem == Lexems.Xor)
            {
                Lexems operatorLexem = LexicalAnalyzer.CurrentLexem;
                LexicalAnalyzer.ParseNextLexem();
                tType s_type = ParseMultiplicationOrDivisionOrRemainder();
                if (type == s_type && type == tType.Int)
                {
                    if (operatorLexem == Lexems.Sum)
                        CodeGenerator.AddSumInstruction();
                    else if (operatorLexem == Lexems.Subtract)
                        CodeGenerator.AddSubtractInstruction();
                    else if (operatorLexem == Lexems.Xor)
                        CodeGenerator.AddXorInstruction();
                    else
                        Error();
                }
                else
                    Error();
            }
            return type;
        }

        private tType ParseMultiplicationOrDivisionOrRemainder()
        {
            tType type = ParseSubexpression();
            while (LexicalAnalyzer.CurrentLexem == Lexems.Multiplication ||
                   LexicalAnalyzer.CurrentLexem == Lexems.Division ||
                   LexicalAnalyzer.CurrentLexem == Lexems.Remainder)
            {
                Lexems operatorLexem = LexicalAnalyzer.CurrentLexem;
                LexicalAnalyzer.ParseNextLexem();
                tType s_type = ParseSubexpression();

                if (type == s_type && type == tType.Int)
                {
                    if (operatorLexem == Lexems.Multiplication)
                        CodeGenerator.AddMultiplicationInstruction();
                    else if (operatorLexem == Lexems.Division)
                        CodeGenerator.AddDivisionInstruction();
                    else if (operatorLexem == Lexems.Remainder)
                        CodeGenerator.AddRemainderInstruction();
                    else
                        Error();
                }
                else
                    Error();
            }
            return type;
        }

        private tType ParseSubexpression()
        {
            if (LexicalAnalyzer.CurrentLexem == Lexems.Negation)
            {
                LexicalAnalyzer.ParseNextLexem();
                tType type = ParseSubexpression();

                if (type == tType.Bool)
                {
                    CodeGenerator.AddNegationInstruction();
                    return tType.Bool;
                }
                else
                {
                    Error();
                }
            }
            else if (LexicalAnalyzer.CurrentLexem == Lexems.Name)
            {
                Identifier x = nameTable.FindByName(LexicalAnalyzer.CurrentName);
                if (!x.Equals(default(Identifier)) && x.Category == tCat.Var)
                {
                    CodeGenerator.AddExtractValueInstruction();
                    LexicalAnalyzer.ParseNextLexem();
                    return x.Type;
                }
                else
                {
                    Error();
                }
            }
            else if (LexicalAnalyzer.CurrentLexem == Lexems.True)
            {
                CodeGenerator.AddExtractTrueInstruction();
                LexicalAnalyzer.ParseNextLexem();
                return tType.Bool;
            }
            else if (LexicalAnalyzer.CurrentLexem == Lexems.False)
            {
                CodeGenerator.AddExtractFalseInstruction();
                LexicalAnalyzer.ParseNextLexem();
                return tType.Bool;
            }
            else if (LexicalAnalyzer.CurrentLexem == Lexems.Integer)
            {
                CodeGenerator.AddLoadIntegerInstruction(LexicalAnalyzer.CurrentName);
                LexicalAnalyzer.ParseNextLexem();
                return tType.Int;
            }
            else if (LexicalAnalyzer.CurrentLexem == Lexems.LeftBracket)
            {
                LexicalAnalyzer.ParseNextLexem();
                tType type = ParseExpression();
                CheckLexem(Lexems.RightBracket);
                return type;
            }
            else
            {
                Error();
            }
            return tType.None;
        }

        private void CheckLexem(Lexems expectedLexem)
        {
            if (LexicalAnalyzer.CurrentLexem != expectedLexem)
            {
                Error();
            }
            LexicalAnalyzer.ParseNextLexem();
        }

        private void Error()
        {
            throw new Exception(
                $"Ошибка в строке {Reader.LineNumber}, позиция {Reader.CharacterPositionInLine}: " +
                $"Неверная лексема: {LexicalAnalyzer.CurrentLexem}");
        }
    }
}