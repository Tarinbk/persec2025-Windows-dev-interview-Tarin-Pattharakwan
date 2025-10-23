using System;
using System.Collections.Generic;

public static class Seq
{
    // seed: ค่าตั้งต้น 0..3 ตัว, n: จำนวนผลลัพธ์ที่ต้องการ (>= 0)
    public static List<int> Tribonacci(IList<int> seed, int n)
    {
        if (n < 0) throw new ArgumentOutOfRangeException(nameof(n));
        var result = new List<int>(n);

        // เติมค่าตั้งต้นลงผลลัพธ์ (เอาแค่ 3 ตัวแรกถ้าให้มาเกิน)
        if (seed != null)
        {
            for (int i = 0; i < seed.Count && i < 3 && result.Count < n; i++)
                result.Add(seed[i]);
        }

        // สร้างค่าถัดไปจนกว่าจะครบ n ตัว
        while (result.Count < n)
        {
            // บวก 3 ตัวล่าสุด (ถ้ามีน้อยกว่านั้น ให้บวกเท่าที่มี)
            int sum = 0;
            int take = Math.Min(3, result.Count);
            for (int i = 1; i <= take; i++)
                sum += result[result.Count - i];

            result.Add(sum);
        }

        return result;
    }
}

class Program
{
    static void Main()
    {
        Print(Seq.Tribonacci(new[] { 1, 3, 5 }, 5));  
        Print(Seq.Tribonacci(new[] { 2, 2, 2 }, 3));   
        Print(Seq.Tribonacci(new[] { 10, 10, 10 }, 4));

        // เคสพิเศษ (เริ่มด้วย 1 ตัว / 2 ตัว / ว่าง)
        Print(Seq.Tribonacci(new[] { 7 }, 6));         
        Print(Seq.Tribonacci(new[] { 3, 4 }, 6));      
        Print(Seq.Tribonacci(Array.Empty<int>(), 5));  
    }

    static void Print<I>(IEnumerable<I> xs) => Console.WriteLine($"[{string.Join(", ", xs)}]");
}


