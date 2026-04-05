using System;

class LargestNumber
{
    static void Main()
    {
        int[] arr = { 10, 45, 78, 23, 89 };

        int max = arr[0];

        foreach (int num in arr)
        {
            if (num > max)
                max = num;
        }

        Console.WriteLine("Largest: " + max);
    }
}