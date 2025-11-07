using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Recursion
{
    internal class Program
    {
        static void Main(string[] args)
        {

            
           

           int n = 5;
          Console.WriteLine($" el factorial de {n} {Factorial(n)}");
            Console.Read();
        }
     
        public static int Factorial(int n)  // 5
        {
            if (n == 0) // punto basico
                return 1;
            else
                return n * Factorial(n - 1); // punto recursivo
           
        }
        /* Pila
         * 5 * Fac(4)
         * 
         * 
         * 
         * 
         * 
         */


      
    }
}
