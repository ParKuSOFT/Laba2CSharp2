using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba2CSharp2
{
    internal class ClassTask3
    {
        public int TaskFor()
        {
            int resultat = 0;
            for (int i = 0; i <= 10; i += 2)
            {
                resultat += (int)Math.Pow(i, 2);
            }
            return resultat;
        }

        public int TaskForeach()
        {
            int resultat = 0;
            IList<int> list = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            foreach (int i in list)
            {
                if (i % 2 == 0)
                {
                    resultat += (int)Math.Pow(i, 2);
                }
            }
            return resultat;
        }

        public int TaskLINQ1()
        {
            int resultat = 0;
            IList<int> list = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            resultat = (from l in list
                        where l % 2 == 0
                        select (int)Math.Pow(l, 2)).Sum();
            return resultat;
        }

        public int TaskLINQ2()
        {
            int resultat = 0;
            IList<int> list = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            resultat = list.Where(l => l % 2 == 0).Select(l => (int)Math.Pow(l, 2)).Sum();
            return resultat;
        }
    }
}
