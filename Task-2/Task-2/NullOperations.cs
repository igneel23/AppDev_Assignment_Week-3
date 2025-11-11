using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    internal class NullOperations
    {
        public void PerformNullChecks()
        {
             //  Declare a string variable named username and assign null
            string username = null;

            //  Check null using the Ternary Operator (? :)
            string message = (username == null) ? "Username is not available" : username;
            Console.WriteLine("Ternary Check: " + message);

            // Perform null checking using the Null-Coalescing Operator (??)
            Console.WriteLine("Null-Coalescing Check: " + (username ?? "Username is not available"));

            //  compatible way to assign if null:
            // Option A: using the null-coalescing operator on the right-hand side
            username = username ?? "Iraj Nepali";

           
            // Step 6: Print the updated value
            Console.WriteLine("Updated Username: " + username);
        }
    }
}
