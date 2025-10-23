using System;
using System.Text;

public static class Roman
{
    // Int -> Roman (ช่วงที่รองรับ 1..3999)
    public static string ToRoman(int n)
    {
        if (n < 1 || n > 3999) throw new ArgumentOutOfRangeException(nameof(n));

        int[] vals = { 1000, 900, 500, 400, 100, 90, 50, 40, 10, 9, 5, 4, 1 };
        string[] syms = { "M", "CM", "D", "CD", "C", "XC", "L", "XL", "X", "IX", "V", "IV", "I" };

        var sb = new StringBuilder();
        for (int i = 0; i < vals.Length; i++)
        {
            while (n >= vals[i])
            {
                sb.Append(syms[i]);
                n -= vals[i];
            }
        }
        return sb.ToString();
    }

    // Roman -> Int (รับ I,V,X,L,C,D,M; ไม่สนพิมพ์เล็ก/ใหญ่)
    public static int FromRoman(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) throw new ArgumentException("Empty roman.", nameof(s));

        s = s.Trim().ToUpperInvariant();

        int ValueOf(char c) => c switch
        {
            'I' => 1,
            'V' => 5,
            'X' => 10,
            'L' => 50,
            'C' => 100,
            'D' => 500,
            'M' => 1000,
            _ => throw new ArgumentException($"Invalid roman symbol: {c}")
        };

        int total = 0;
        for (int i = 0; i < s.Length; i++)
        {
            int curr = ValueOf(s[i]);
            int next = (i + 1 < s.Length) ? ValueOf(s[i + 1]) : 0;

            // ถ้าค่าน้อยกว่าอักขระถัดไป → ลบ (subtractive)
            total += (curr < next) ? -curr : curr;
        }

        // ตรวจทวนรูปแบบ (แปลงกลับแล้วต้องเท่ากัน)
        if (ToRoman(total) != s)
            throw new ArgumentException("Invalid roman format.");

        return total;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine(Roman.ToRoman(1989)); 
        Console.WriteLine(Roman.ToRoman(2000)); 
        Console.WriteLine(Roman.ToRoman(68));   
        Console.WriteLine(Roman.ToRoman(109));  

        Console.WriteLine(Roman.FromRoman("MCMLXXXIX")); 
        Console.WriteLine(Roman.FromRoman("MM"));       
        Console.WriteLine(Roman.FromRoman("LXVIII"));    
        Console.WriteLine(Roman.FromRoman("CIX"));       
    }
}

