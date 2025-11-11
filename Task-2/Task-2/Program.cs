using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //calling the PerformNullChecks() method 

            NullOperations nullOps = new NullOperations();
            nullOps.PerformNullChecks();

            Console.ReadLine(); 
        }
    }
}
