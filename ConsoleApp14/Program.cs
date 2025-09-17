#region Task1

//namespace ConsoleApp14
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            string name = " Hikmet  Abbasov ";
//            string result = RemoveSpaces(name);
//            Console.WriteLine(result); // Çıktı: HikmetAbbasov
//        }

//        // Parametr olaraq bir string qəbul edən və bütün boşluqları silən metod
//        static string RemoveSpaces(string input)
//        {
//            return input.Replace(" ", "");
//        }
//    }
//}
#endregion
#region Task2
//namespace ConsoleApp14
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            int[] nums = { 1, 5, 7 };
//nums = AddToArray(nums, 3);
//Console.WriteLine(string.Join(",", nums));
//}

//        static string RemoveSpaces(string input)
//{
//    return input.Replace(" ", "");
//}

//static int[] AddToArray(int[] array, int value)
//{
//    int[] newArray = new int[array.Length + 1];
//    array.CopyTo(newArray, 0);
//    newArray[newArray.Length - 1] = value;
//    return newArray;
//}
//    }
//}


#endregion
#region Task3
//2)Verilmis n ve m (n<m) ededleri arasindaki tek ededlerin sayini tapin.

//namespace ConsoleApp14
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            int n = 5;
//            int m = 15;
//            int count = CountOddNumbers(n, m);
//            Console.WriteLine($"{n} ve {m} tek ededlerin sayı: {count}");
//        }

//        static int CountOddNumbers(int n, int m)
//        {
//            int count = 0;
//            for (int i = n + 1; i < m; i++)
//            {
//                if (i % 2 != 0)
//                    count++;
//            }
//            return count;
//        }
//    }
//}
#endregion
#region Task4
//3) Verilmiş n və m (n < m) ədədləri arasındakı tək ədədlərin cəmini tapın.

//namespace ConsoleApp14
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            int n = 5;
//            int m = 15;
//            int sum = SumOddNumbers(n, m);
//            Console.WriteLine($"{n} ve {m} araliginda edelerin cemi: {sum}");
//        }

//        static int SumOddNumbers(int n, int m)
//        {
//            int sum = 0;
//            for (int i = n + 1; i < m; i++)
//            {
//                if (i % 2 != 0)
//                    sum += i;
//            }
//            return sum;
//        }
//    }
//}
#endregion