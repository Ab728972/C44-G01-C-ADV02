namespace C44_G01_C_ADV02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution1();
            Solution2();
            Solution3();
            Solution4();
            Solution5();
            Solution6();
            Solution7();
            Solution8();
            Solution9();
            Solution10();
            Solution11();
        }
        #region Problem 1: Count numbers greater than X in array
        static void Solution1()
        {
            Console.WriteLine("Problem 1: Count numbers greater than X in array");

            
            int[] arr = { 11, 5, 3 };
            int[] queries = { 1, 5, 13 };

            foreach (int x in queries)
            {
                int count = arr.Count(num => num > x);
                Console.WriteLine(count);
            }
            Console.WriteLine();
        }
        #endregion
        #region Problem 2: Check if array is palindrome
        static void Solution2()
        {
            Console.WriteLine("Problem 2: Check if array is palindrome");

            // Sample input
            int[] arr = { 1, 3, 2, 3, 1 };
            bool isPalindrome = true;

            for (int i = 0; i < arr.Length / 2; i++)
            {
                if (arr[i] != arr[arr.Length - 1 - i])
                {
                    isPalindrome = false;
                    break;
                }
            }

            Console.WriteLine(isPalindrome ? "YES" : "NO");
            Console.WriteLine();
        }
        #endregion
    }
}
