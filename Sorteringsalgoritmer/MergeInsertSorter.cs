using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sorteringsalgoritmer
{
    internal class MergeInsertSorter : IntSorter
    {
        const int M = 100;

        private int[] arr;

        public void Sort(int[] a)
        {
            arr = new int[a.Length];

            int lo = 0;
            int hi = a.Length - 1;

            Sort(a, lo, hi);
        }

        private void Sort(int[] a, int lo, int hi)
        {
            if (!(hi > lo)) return;

            int mid = lo + (hi - lo) / 2;

            if (hi - lo < M)
            {
                InsertSort(a, lo, hi);
            }
            else
            {
                Sort(a, lo, mid);
                Sort(a, mid + 1, hi);
                Merge(a, lo, mid, hi);
            }
        }

        private void Merge(int[] a, int lo, int mid, int hi)
        {
            for (int k = lo; k <= hi; k++)
            {
                arr[k] = a[k];
            }

            int i = lo;
            int j = mid + 1;

            for (int k = lo; k <= hi; k++)
            {
                if (i > mid)
                {
                    a[k] = arr[j++];
                }
                else if (j > hi)
                {
                    a[k] = arr[i++];
                }
                else
                {
                    if (arr[i] <= arr[j])
                    {
                        a[k] = arr[i++];
                    }
                    else
                    {
                        a[k] = arr[j++];
                    }
                }
            }
        }

        public void InsertSort(int[] a, int lo, int hi)
        {
            for (int i = lo; i <= hi; i++)
            {
                for (int j = i; j > lo && a[j] < a[j - 1]; j--)
                {
                    (a[j - 1], a[j]) = (a[j], a[j - 1]);
                }
            }
        }
    }
}
