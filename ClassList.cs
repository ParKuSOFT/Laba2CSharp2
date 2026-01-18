using Laba2CSharp2.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba2CSharp2
{
    internal class ClassList: IGenerate<List<int>>, ISort<List<int>>
    {
        Random rnd = new Random();
        public List<int> Generate()
        {
            List<int> list = new List<int>();
            for (int i = 0; i < 1000000; i++)
            {
                list.Add(rnd.Next(-100, 100));
            }
            return list;
        }

        public void Sort(List<int> list)
        {
            if (list == null || list.Count < 2)
            {
                return; // Nothing to do for null or lists with fewer than 2 elements
            }
            int absFirstElement = Math.Abs(list[0]); // Absolute value of the first element

            for (int i = list.Count - 1; i >= 1; i--) // Iterate from the end (excluding the first element)
            {
                int absCurrentElement = Math.Abs(list[i]);

                if (absCurrentElement % absFirstElement == 0 || absFirstElement % absCurrentElement == 0)
                {
                    list.RemoveAt(i); // Remove the element if it's a multiple or a divisor of the first element
                }
            }


            for (int i = 1; i < list.Count; i++)
            {
                int a = list[i - 1] % 2;
                int b = list[i] % 2;

                if (a == b) // Elements have the same parity
                {
                    list.Insert(i, 0);
                    i++; // Skip over the inserted 0 in the next iteration
                }
            }
        }
    }
}
