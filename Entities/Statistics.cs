using System;

public class Statistics
{
    public void AnalyzeNumbers(int normalNum, ref int refNum, out int outNum)
    {
        Console.WriteLine($"\nInside method:");
        Console.WriteLine($"Normal number (unchanged): {normalNum}");

        refNum = refNum * refNum;
        Console.WriteLine($"Ref number (squared): {refNum}");

        outNum = normalNum + refNum;
        Console.WriteLine($"Out number (sum): {outNum}");
    }
}