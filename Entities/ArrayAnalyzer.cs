using System;

public class ArrayAnalyzer
{
    public void AnalyzeArray(int[] numbers, ref int max, out double average)
    {
        if (numbers == null || numbers.Length == 0)
        {
            max = 0;
            average = 0.0;
            return;
        }

        max = numbers[0];
        int sum = 0;

        for (int i = 0; i < numbers.Length; i++)
        {
            sum += numbers[i];

            if (numbers[i] > max)
            {
                max = numbers[i];
            }
        }

        average = (double)sum / numbers.Length;

    }
}