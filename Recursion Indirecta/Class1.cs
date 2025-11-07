using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Recursion_Indirecta
{
    internal class Class1
    {

        public void ejemplo()
        {

            // hay dos tipos de recursion:  directa e indirecta
            // hay dos pasos : paso basico y un paso recursivo

            void paso1()
            {
                int i = 0;
                i = i + 1;
                if (i>10)    
                {
                    Console.WriteLine(i);// paso basico
                }
                else {
                    paso1();  // paso recursivo
                }

               
            }

         void paso2() {
                int i = 0;
                i = i + 1;
                paso1();
            }

        }
    }
}
