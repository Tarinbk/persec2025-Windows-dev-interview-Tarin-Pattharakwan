using System;

public static class CodeSorter
{
    // เรียงแล้วคืน array ใหม่
    public static string[] SortCodes(string[] items)
    {
        if (items == null) return Array.Empty<string>();

        var copy = (string[])items.Clone();
        Array.Sort(copy, CompareCodes);
        return copy;
    }

    // ตัวเปรียบเทียบหลัก
    private static int CompareCodes(string a, string b)
    {
        var pa = SplitPrefixAndNumber(a ?? string.Empty);
        var pb = SplitPrefixAndNumber(b ?? string.Empty);

        // เรียงตาม prefix (ไม่แยกพิมพ์เล็ก/ใหญ่)
        int c1 = string.Compare(pa.prefix, pb.prefix, StringComparison.OrdinalIgnoreCase);
        if (c1 != 0) return c1;

        // ถ้า prefix เท่ากัน ให้เรียงตามตัวเลข
        int c2 = pa.number.CompareTo(pb.number);
        if (c2 != 0) return c2;

        // กันกรณีเท่ากันทุกอย่าง ใช้เทียบทั้งสตริงให้มีลำดับคงที่
        return string.Compare(a, b, StringComparison.Ordinal);
    }

    // แยก "ตัวอักษรนำหน้า" กับ "ตัวเลขถัดมา"
    private static (string prefix, int number) SplitPrefixAndNumber(string s)
    {
        int i = 0;
        while (i < s.Length && char.IsLetter(s[i])) i++;

        string prefix = s.Substring(0, i);

        int j = i;
        while (j < s.Length && char.IsDigit(s[j])) j++;

        string numStr = (j > i) ? s.Substring(i, j - i) : "0";
        int.TryParse(numStr, out int number);

        return (prefix, number);
    }
}
class Program
{
    static void Main()
    {
        var a1 = new[] { "TH19", "SG20", "TH2" };
        var a2 = new[] { "TH10", "TH3Netflix", "TH1", "TH7" };

        Console.WriteLine(string.Join(", ", CodeSorter.SortCodes(a1)));
        Console.WriteLine(string.Join(", ", CodeSorter.SortCodes(a2)));
    }
}

