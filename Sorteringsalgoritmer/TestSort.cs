namespace Sorteringsalgoritmer;

using System;

public class TestSort 
{
    private static int[] create(int N, bool ordered) 
    {
        return ordered ?
            ArrayUtil.CreateOrdered(N) :
            ArrayUtil.CreateShuffeled(N);
    }
    
    private static double timeit(IntSorter sorter, int[] a) 
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        sorter.Sort(a);
        return watch.ElapsedMilliseconds / 1000.0;
    }

    private static void testSort(IntSorter sorter, int firstN, bool ordered)
    {
        double t1 = 0;
        int N = firstN / 2;
        for (int i = 0; i < 4; i++)
        {
            N *= 2;
            int[] a = create(N, ordered);
       

            GC.Collect();
            GC.WaitForPendingFinalizers();  // <---------- let cleanup happen


            t1 = timeit(sorter, a);
            Console.WriteLine("T(" + N + ")=" + t1);
            ArrayUtil.TestOrdered(a);
        }
        int[] b = create(4 * N, ordered);
        double t4 = timeit(sorter, b);
        ArrayUtil.TestOrdered(b);
        double t01 = t1 / (N * Math.Log(N)); // ”tid” per jämförelse
        double t04 = t4 / (4 * N * Math.Log(4 * N));
        Console.WriteLine("T(" + 4 * N + ")=" + t4 + " \ngrowth per N log N: " + t04 / t01);
        if (t04 / t01 > 1.5)
        { // should be 1.0, but we give it some slack
            Console.WriteLine(sorter.GetType().Name + ".sort appears not to run in O(N log N) time");
            Environment.Exit(1);
        }
    }

    private static void testSingleSort(IntSorter sorter, int N, bool ordered)
    {
        double t1 = 0;

        int[] a = create(N, ordered);
        t1 = timeit(sorter, a);
        Console.WriteLine("T(" + N + ")=" + t1);
        ArrayUtil.TestOrdered(a);
    }

    public static void Main() 
    {
        IntSorter sorter = new StandardSort();
        
        int firstN = 1000000;
        //int N = 50000000;

        Console.WriteLine("Unordered:");
        testSort(sorter, firstN, false);
        //testSingleSort(sorter, N, false);
        Console.WriteLine("\nOrdered:");
        testSort(sorter, firstN, true);
        //testSingleSort(sorter, N, true);

        Console.WriteLine("\n"+sorter.GetType().Name+".sort tested ok!");
        Environment.Exit(0);
    }
}
