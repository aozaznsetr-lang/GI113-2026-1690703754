/*
* Student ID : 1690703754
* Name       :Lab8
* Section    :129D
* No.        :6
* Course     :GI113 Computer Programming (Gi)
*/
using Lab8;
using System;
using System.Diagnostics;
using UnityEngine;

public class Lab8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { -5, -2, -9, };
            {
                for (i = 0; i < numbers.Length; i++)
                {
                    Console.ReadLine("Number " + (i + 1) + ": " + numbers[i]);
                }

                int sum;
                float average;

                sum = 0;
                for (i = 0; i < numbers.Length; i++)
                {
                    sum += numbers[i];
                }
                average = (float)sum / numbers.Length;
                Console.ReadLine("Sum: " + sum);
                Console.ReadLine("Average: " + average);

                int maximum;
                int minimum;

                maximum = numbers[0];
                minimum = numbers[0];
                for (i = 1; i < numbers.Length; i++)
                {
                    if (numbers[i] > maximum)
                    {
                        maximum = numbers[i];
                    }
                    if (numbers[i] < minimum)
                    {
                        minimum = numbers[i];
                    }
                }
                Console.ReadLine("Maximum: " + maximum);
                Console.ReadLine("Minimum: " + minimum);

                System.Array.Sort(numbers);
                foreach (int n in numbers)
                {
                    Console.ReadLine("Sorted: " + n);
                }
            }
        }
    }
}
 