using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_5
{
    internal class LoopTasks
    {
        // 1) Using for loop — Sum from 1 to N
        public void SumFromOneToN()
        {
            Console.Write("Enter a number (N): ");
            int n = Convert.ToInt32(Console.ReadLine());

            int sum = 0;
            for (int i = 1; i <= n; i++)
            {
                sum += i;
            }

            Console.WriteLine("Sum from 1 to " + n + " = " + sum);
        }


        // 2) Using while loop — Skip multiples of 4, break at 15
        public void PrintNumbersWithWhile()
        {
            int i = 1;

            Console.WriteLine("Numbers from 1 to 20 (skip multiples of 4, stop at 15):");
            while (i <= 20)
            {
                if (i == 15)
                    break; // Stop when number is 15

                if (i % 4 == 0)
                {
                    i++;
                    continue; // Skip multiples of 4
                }

                Console.WriteLine(i);
                i++;
            }
        }


        // 3) Using foreach loop — Sum of array elements
        public void SumArrayElements()
        {
            int[] numbers = { 3, 5, 7, 9, 11 };

            int total = 0;
            foreach (int num in numbers)
            {
                total += num;
            }

            Console.WriteLine("Sum of array elements: " + total);
        }
    }
}
