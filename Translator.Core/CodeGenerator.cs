using System;
using System.Collections.Generic;

namespace Translator.Core
{
    public static class CodeGenerator
    {
        private static List<string> code = new List<string>();
        private static int countLabels = 0;

        public static void AddLabel()
        {
            countLabels++;
        }

        public static string GetCurrentLabel()
        {
            return "label" + countLabels.ToString();
        }

        public static void AddInstruction(string instruction)
        {
            code.Add(instruction);
        }

        public static void DeclareDataSegment()
        {
            AddInstruction("data segment");
        }

        public static void DeclareStackAndCodeSegments()
        {
            AddInstruction("PRINT_BUF DW ' ' DUP(10)");
            AddInstruction("BUFEND    DW '$'");
            AddInstruction("data ends");
            AddInstruction("stk segment stack");
            AddInstruction("db 256 dup (\"?\")");
            AddInstruction("stk ends");
            AddInstruction("code segment");
            AddInstruction("assume cs:code,ds:data,ss:stk");
            AddInstruction("start:");
            AddInstruction("main proc");
            AddInstruction("mov ax,data");
            AddInstruction("mov ds,ax");
        }

        public static void DeclareMainProcedureEnd()
        {
            AddInstruction("mov ax,4c00h");
            AddInstruction("int 21h");
            AddInstruction("main endp");
        }

        public static void DeclareEndOfCode()
        {
            AddInstruction("code ends");
            AddInstruction("end main");
        }

        public static void DeclarePrintProcedure()
        {
            AddInstruction("PRINT PROC NEAR");
            AddInstruction("MOV CX, 10");
            AddInstruction("MOV DI, BUFEND - PRINT_BUF");
            AddInstruction("PRINT_LOOP:");
            AddInstruction("MOV DX, 0");
            AddInstruction("DIV CX");
            AddInstruction("ADD DL, '0'");
            AddInstruction("MOV [PRINT_BUF + DI - 1], DL");
            AddInstruction("DEC DI");
            AddInstruction("CMP AL, 0");
            AddInstruction("JNE PRINT_LOOP");
            AddInstruction("LEA DX, PRINT_BUF");
            AddInstruction("ADD DX, DI");
            AddInstruction("MOV AH, 09H");
            AddInstruction("INT 21H");
            AddInstruction("RET");
            AddInstruction("PRINT ENDP");
        }

        public static void DeclareVariables(NameTable nameTable)
        {
            foreach (var node in nameTable.GetIdentifiers())
            {
                AddInstruction($"{node.Name}  dw    1");
            }
        }

        public static void AddImplicationInstruction()
        {
            AddInstruction("pop bx");
            AddInstruction("pop ax");
            AddInstruction("not ax");
            AddInstruction("and ax, 1");
            AddInstruction("or ax, bx");
            AddInstruction("push ax");
        }

        public static void AddDisjunctionInstruction()
        {
            AddInstruction("pop bx");
            AddInstruction("pop ax");
            AddInstruction("or ax, bx");
            AddInstruction("push ax");
        }

        public static void AddConjunctionInstruction()
        {
            AddInstruction("pop bx");
            AddInstruction("pop ax");
            AddInstruction("and ax, bx");
            AddInstruction("push ax");
        }

        public static void AddNegationInstruction()
        {
            AddInstruction("pop ax");
            AddInstruction("not ax");
            AddInstruction("and ax, 1");
            AddInstruction("push ax");
        }

        public static void AddExtractFalseInstruction()
        {
            AddInstruction("mov ax, 0");
            AddInstruction("push ax");
        }

        public static void AddExtractTrueInstruction()
        {
            AddInstruction("mov ax, 1");
            AddInstruction("push ax");
        }

        public static void AddExtractValueInstruction()
        {
            AddInstruction("mov ax, " + LexicalAnalyzer.CurrentName);
            AddInstruction("push ax");
        }

        public static void AddLoadIntegerInstruction(string currentName)
        {
            AddInstruction($"mov ax, {currentName}");
            AddInstruction("push ax");
        }

        public static string[] GetGeneratedCode()
        {
            return code.ToArray();
        }

        public static void Initialize()
        {
            code.Clear();
            countLabels = 0;
        }

        public static void AddSumInstruction()
        {
            AddInstruction("pop bx");
            AddInstruction("pop ax");
            AddInstruction("add ax, bx");
            AddInstruction("push ax");
        }

        public static void AddSubtractInstruction()
        {
            AddInstruction("pop bx");
            AddInstruction("pop ax");
            AddInstruction("sub ax, bx");
            AddInstruction("push ax");
        }

        public static void AddMultiplicationInstruction()
        {
            AddInstruction("pop bx");
            AddInstruction("pop ax");
            AddInstruction("mul bx");
            AddInstruction("push ax");
        }

        public static void AddDivisionInstruction()
        {
            AddInstruction("pop bx");
            AddInstruction("pop ax");
            AddInstruction("xor dx, dx");
            AddInstruction("div bx");
            AddInstruction("mov ax, al");
            AddInstruction("push ax");
        }

        public static void AddRemainderInstruction()
        {
            AddInstruction("pop bx");
            AddInstruction("pop ax");
            AddInstruction("xor dx, dx");
            AddInstruction("div bx");
            AddInstruction("mov ax, dx");
            AddInstruction("push ax");
        }

        public static void AddXorInstruction()
        {
            AddInstruction("pop bx");
            AddInstruction("pop ax");
            AddInstruction("xor ax, bx");
            AddInstruction("push ax");
        }
    }
}