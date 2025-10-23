using System;

public static class DigitTools
{
    // รับค่าเป็นบวก แล้วเรียงหลักจากมากไปน้อย
    public static int SortDigitsDesc(int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n), "ต้องเป็นจำนวนเต็มบวก");

        // แปลงเป็นตัวอักษร -> เรียง -> กลับด้านให้มาก→น้อย -> แปลงกลับเป็น int
        var chars = n.ToString().ToCharArray();
        Array.Sort(chars);     // น้อย→มาก
        Array.Reverse(chars);  // มาก→น้อย

        return int.Parse(new string(chars));
    }
}
class Program
{
    static void Main()
    {
        Console.WriteLine(DigitTools.SortDigitsDesc(3008)); 
        Console.WriteLine(DigitTools.SortDigitsDesc(1989)); 
        Console.WriteLine(DigitTools.SortDigitsDesc(2679)); 
        Console.WriteLine(DigitTools.SortDigitsDesc(9163)); 
    }
}

