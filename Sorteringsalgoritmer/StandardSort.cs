using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sorteringsalgoritmer
{
    public class StandardSort : IntSorter
    {
        public void Sort(int[] a) => new SortedSet<int>(a, new Compare()).CopyTo(a);
    }

    public class Compare : IComparer<int>
    {
        int IComparer<int>.Compare(int x, int y) => x < y ? -1 : 1;
    }
}
