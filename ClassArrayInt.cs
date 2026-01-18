using Laba2CSharp2.interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba2CSharp2
{
    internal class ClassArrayInt: IGenerate<int[]>
    {
        Random rnd = new Random();
        public int[] Generate()
        {
            int[] array = new int[100000];
            for (int i = 0; i < array.Length; i++)
            {
                array[i] = rnd.Next(100);
            }
            return array;
        }
    }
}
