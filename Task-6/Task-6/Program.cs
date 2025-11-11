using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ExceptionTasks exceptionTasks = new ExceptionTasks();

            // Call both methods
            exceptionTasks.ConvertToInteger();
            Console.WriteLine(); 

            exceptionTasks.CheckPassword();

            Console.ReadLine(); 
        }
    }
}
