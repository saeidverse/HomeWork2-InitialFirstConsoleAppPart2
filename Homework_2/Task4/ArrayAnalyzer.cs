using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task4
{
    class ArrayAnalyzer
    {


        public void AnalyzArray(int[] arrayNumbers, ref int max, out double average)
        {
            if (arrayNumbers != null)
            {

                max = 0;
                int sum = 0;
                foreach (int number in arrayNumbers)
                {
                    if (number > max)
                        max = number;

                    sum += number;
                }
                average = (double)sum / max;

            }
            else
            {
                max = 0;
                average = 0.0;
            }
        }
    }
}
