using System;
using System.Collections.Generic;
using System.Text;

namespace MethodAssignment
{
    public class MathOperations2
    {
         // Adds two integers.The second parameter is optional and defaults to 10.
        // <param name = "num1">First integer</param>
       // <param name = "num2">Second integer (optional)</param>
      // <returns>Sum of num1 and num2</returns>

        public int AddNumbers( int num1, int num2 = 10)
        {
            return num1 + num2;
        }
    }
}
