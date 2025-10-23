using System;
using System.Collections.Generic;

static class BracketChecker
{
    // คืนค่า true ถ้าวงเล็บใน s ถูกต้องครบคู่และเรียงซ้อนกันถูก
    public static bool AreBracketsBalanced(string s)
    {
        if (string.IsNullOrEmpty(s)) return true;

        var stack = new Stack<char>(s.Length);

        foreach (var ch in s)
        {
            // 5ถ้าเปิดเจอวงเล็บเปิด -> push
            if (ch is '(' or '[' or '{')
            {
                stack.Push(ch);
                continue;
            }

            // ถ้าเจอวงเล็บปิด -> ต้องมี String อยู่ใน Stack และต้องจับคู่ได้
            if (ch is ')' or ']' or '}')
            {
                if (stack.Count == 0) return false;

                var open = stack.Pop();
                if (!IsPair(open, ch)) return false;
            }
            
        }

        return stack.Count == 0;
    }

    private static bool IsPair(char open, char close) => (open, close) switch
    {
        ('(', ')') => true,
        ('[', ']') => true,
        ('{', '}') => true,
        _ => false
    };
}

class Program
{
    static void Main()
    {
        string[] tests =
        {
            "()", "([]]", "([{}])", "([[{}]]]", ")", "(]}])", "([)]",
            "{"
        };

        foreach (var t in tests)
        {
            var input = t.Replace(",", ""); 
            Console.WriteLine($"{input} => {BracketChecker.AreBracketsBalanced(input).ToString().ToLower()}");
        }
    }
}

