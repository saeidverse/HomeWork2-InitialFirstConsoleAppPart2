using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task3
{
    class Statistics
    {
        public void AnalyzeNumber(int number_1, ref int number_2, out int number_3)
        {
            number_3 = number_1 + number_2;
            number_2 = number_2 * number_2;
            Console.WriteLine($"print num3 in method : { number_1}");
        }


    }
}
