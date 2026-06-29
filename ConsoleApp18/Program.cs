using System.Collections;
using System.Net;
using ConsoleApp18;

namespace ConsoleApp18
{


    interface ICalc
    {
        int Less(int valueToCompare);
        int Greater(int valueToCompare);
    }


    interface IOutput2
    {
        void ShowEven();

        void ShowOdd();
    }


    interface ICalc2
    {
        int CountDistinct();

        int EqualToValue(int valueToCompare);
    }


    class Array1 : IEnumerable, ICalc, IOutput2, ICalc2
    {
        Random random = new Random();
        public int[]? array { get; set; }

        public Array1(int array_size)
        {
            array = new int[array_size];

            for (int i = 0; i < array_size; i++)
            {
                array[i] = random.Next(1, 100);
            }
        }

        public int Less(int valueToCompare)
        {
            if (array == null)
            {
                throw new ArgumentNullException("array is null");
            }
            int count = 0;
            foreach (var item in array)
            {
                if (item < valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }

        public int Greater(int valueToCompare)
        {
            if (array == null)
            {
                throw new ArgumentNullException("array is null");
            }
            int count = 0;
            foreach (var item in array)
            {
                if (item > valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }

        public IEnumerator GetEnumerator()
        {
            if (array == null)
            {
                throw new ArgumentNullException("array is null");//bunu asagidaki xeberdarliq getsin deye yazmisam
            }
            return array.GetEnumerator();
        }

        public void ShowEven()
        {
            if (array == null)
            {
                throw new ArgumentNullException("array is null");
            }
            Console.WriteLine("Massivdeki cut elementler");
            foreach (var item in array)
            {
                if (item % 2 == 0)
                {
                    Console.Write(item + "  ");
                }
            }
            Console.WriteLine();
        }

        public void ShowOdd()
        {
            if (array == null)
            {
                throw new ArgumentNullException("array is null");
            }
            Console.WriteLine("Massivdeki tek elementler");
            foreach (var item in array)
            {
                if (item % 2 != 0)
                {
                    Console.Write(item + "  ");
                }
            }
            Console.WriteLine();
        }

        public int CountDistinct()
        {
            if (array == null)
            {
                throw new ArgumentNullException("array is null");
            }
            int count = 0;

            for (int i = 0; i < array.Length; i++)
            {
                int no_unic = 0;
                for (int k = 0; k < array.Length; k++)
                {
                    if (array[i] == array[k])
                    {
                        if (i == k)
                        {
                            continue;
                        }
                        no_unic++;
                    }
                }
                if (no_unic == 0)
                {
                    count++;
                }
            }
            return count;
        }

        public int EqualToValue(int valueToCompare)
        {
            if (array == null)
            {
                throw new ArgumentNullException("array is null");
            }
            int count = 0;
            foreach (var item in array)
            {
                if (item==valueToCompare)
                {
                    count++;
                }
            }
            return count;
        }
    }


}


internal class Program
{
    static void Main(string[] args)
    {

        try
        {
            Array1 array = new Array1(20);

            foreach (var item in array)
            {
                Console.Write(item + "  ");
            }
            Console.WriteLine();

            int valueToCompare = 50;

            Console.WriteLine($"{valueToCompare}-den kicik elementlerin sayi: {array.Less(valueToCompare)}");
            Console.WriteLine($"{valueToCompare}-den boyuk elementlerin sayi: {array.Greater(valueToCompare)}");

            array.ShowOdd();
            array.ShowEven();

            Console.WriteLine($"Massivde unic elementlerin sayi: {array.CountDistinct()}");
            Console.WriteLine($"{valueToCompare}-e beraber elementlerin sayi: {array.EqualToValue(valueToCompare)}");
        }
        catch (ArgumentNullException ex)
        {

            Console.WriteLine($"Xeta: {ex.Message}");
        }
       


    }
}

