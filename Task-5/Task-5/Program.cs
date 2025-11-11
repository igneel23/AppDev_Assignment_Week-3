using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LoopTasks loops = new LoopTasks();

            // Calling all the methods one by one
            loops.SumFromOneToN();
            Console.WriteLine(); // for spacing

            loops.PrintNumbersWithWhile();
            Console.WriteLine();

            loops.SumArrayElements();

            Console.ReadLine(); 
        }
    }
}
