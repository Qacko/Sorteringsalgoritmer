using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sorteringsalgoritmer
{
    internal class QuickInsertSorter : IntSorter
    {
        const int M = 100;

        public void Sort(int[] a)
        {
            ArrayUtil.Shuffle(a);

            int lo = 0;
            int hi = a.Length - 1;

            Sort(a, lo, hi);
        }

        private void Sort(int[] a, int lo, int hi)
        {            
            if (!(hi > lo)) return;

            var p = a[lo];

            int i = lo;
            int j = hi+1;

            bool run = true;

            while (run)
            {
                do
                {
                    i++;
                }
                while (i < hi && a[i] < p);
                do
                {
                    j--;
                }
                while (a[j] > p);

                if (i >= j)
                {
                    run = false;
                }
                else
                {
                    (a[i], a[j]) = (a[j], a[i]);
                }
            }

            a[lo] = a[j];
            a[j] = p;

            if (hi - lo < M)
            {
                InsertSort(a, lo, hi);
            }
            else
            {
                Sort(a, lo, j - 1);
                Sort(a, j + 1, hi);
            }
        }

        public void InsertSort(int[] a, int lo, int hi)
        {
            for (int i = lo; i < hi+1; i++)
            {
                for (int j = i; j > lo && a[j] < a[j - 1]; j--)
                {
                    (a[j - 1], a[j]) = (a[j], a[j - 1]);
                }
            }
        }
    }
}