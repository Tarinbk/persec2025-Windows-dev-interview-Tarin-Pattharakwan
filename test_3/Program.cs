using System;
using System.Collections.Generic;

public static class AutoCompleteUtil
{
    // search: คำค้นหา, items: รายการคำ, maxResult: จำนวนผลลัพธ์สูงสุด
    public static string[] Autocomplete(string search, string[] items, int maxResult)
    {
        if (string.IsNullOrWhiteSpace(search) || items == null || maxResult <= 0)
            return Array.Empty<string>();

        var hits = new List<(string word, int index)>();

        foreach (var w in items)
        {
            if (string.IsNullOrEmpty(w)) continue;

            // หา index ของคำค้นแบบ ignore case
            int idx = w.IndexOf(search, StringComparison.OrdinalIgnoreCase);
            if (idx >= 0)
            {
                hits.Add((w, idx));
            }
        }
        
        hits.Sort((a, b) =>
        {
            int byPrefix = a.index.CompareTo(b.index); 
            if (byPrefix != 0) return byPrefix;
            return string.Compare(a.word, b.word, StringComparison.OrdinalIgnoreCase);
        });

        // ตัดให้ไม่เกิน maxResult
        var take = Math.Min(maxResult, hits.Count);
        var result = new string[take];
        for (int i = 0; i < take; i++)
            result[i] = hits[i].word;

        return result;
    }
}
class Program
{
    static void Main()
    {
        var items = new[] { "Mother", "Think", "Worthy", "Apple", "Android" };
        var r = AutoCompleteUtil.Autocomplete("th", items, 2);
        Console.WriteLine($"[{string.Join(", ", r)}]");
    }
}


