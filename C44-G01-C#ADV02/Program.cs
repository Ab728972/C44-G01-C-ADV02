using System.Collections;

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
        #region Problem 3: Reverse queue using stack
        static void Solution3()
        {
            Console.WriteLine("Problem 3: Reverse queue using stack");

            // Sample input
            Queue<int> queue = new Queue<int>();
            for (int i = 1; i <= 5; i++) queue.Enqueue(i);

            Console.WriteLine("Original queue: " + string.Join(", ", queue));

            Stack<int> stack = new Stack<int>();
            while (queue.Count > 0)
            {
                stack.Push(queue.Dequeue());
            }

            while (stack.Count > 0)
            {
                queue.Enqueue(stack.Pop());
            }

            Console.WriteLine("Reversed queue: " + string.Join(", ", queue));
            Console.WriteLine();
        }
        #endregion
        #region Problem 4: Check balanced parentheses
        static void Solution4()
        {
            Console.WriteLine("Problem 4: Check balanced parentheses");

            // Sample input
            string input = "[()]{}";
            bool isBalanced = true;
            Stack<char> stack = new Stack<char>();

            foreach (char c in input)
            {
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                else
                {
                    if (stack.Count == 0)
                    {
                        isBalanced = false;
                        break;
                    }

                    char top = stack.Pop();
                    if ((c == ')' && top != '(') ||
                        (c == ']' && top != '[') ||
                        (c == '}' && top != '{'))
                    {
                        isBalanced = false;
                        break;
                    }
                }
            }

            if (stack.Count > 0) isBalanced = false;

            Console.WriteLine(isBalanced ? "Balanced" : "Not Balanced");
            Console.WriteLine();
        }
        #endregion
        #region Problem 5: Remove duplicates from array
        static void Solution5()
        {
            Console.WriteLine("Problem 5: Remove duplicates from array");

            // Sample input
            int[] arr = { 1, 2, 2, 3, 4, 4, 5 };

            // Using LINQ
            int[] distinctArr = arr.Distinct().ToArray();

            Console.WriteLine("Original array: " + string.Join(", ", arr));
            Console.WriteLine("Array without duplicates: " + string.Join(", ", distinctArr));
            Console.WriteLine();
        }
        #endregion
        #region Problem 6: Remove odd numbers from ArrayList
        static void Solution6()
        {
            Console.WriteLine("Problem 6: Remove odd numbers from ArrayList");

            // Sample input
            ArrayList list = new ArrayList() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            Console.WriteLine("Original list: " + string.Join(", ", list.ToArray()));

            for (int i = list.Count - 1; i >= 0; i--)
            {
                if ((int)list[i] % 2 != 0)
                {
                    list.RemoveAt(i);
                }
            }

            Console.WriteLine("List without odd numbers: " + string.Join(", ", list.ToArray()));
            Console.WriteLine();
        }
        #endregion
        #region Problem 7: Generic queue with different data types
        static void Solution7()
        {
            Console.WriteLine("Problem 7: Generic queue with different data types");

            Queue<object> queue = new Queue<object>();
            queue.Enqueue(1);
            queue.Enqueue("Apple");
            queue.Enqueue(5.28);

            Console.WriteLine("Queue contents:");
            foreach (var item in queue)
            {
                Console.WriteLine(item + " (" + item.GetType() + ")");
            }
            Console.WriteLine();
        }
        #endregion
        #region Problem 8: Search for target in stack
        static void Solution8()
        {
            Console.WriteLine("Problem 8: Search for target in stack");

            Stack<int> stack = new Stack<int>();
            for (int i = 1; i <= 10; i++) stack.Push(i);

            Console.Write("Enter target number to search: ");
            int target = int.Parse(Console.ReadLine());

            int count = 0;
            bool found = false;
            Stack<int> tempStack = new Stack<int>();

            while (stack.Count > 0)
            {
                count++;
                int current = stack.Pop();
                tempStack.Push(current);

                if (current == target)
                {
                    found = true;
                    break;
                }
            }

            // Restore the stack
            while (tempStack.Count > 0)
            {
                stack.Push(tempStack.Pop());
            }

            if (found)
            {
                Console.WriteLine($"Target was found successfully and the count = {count}");
            }
            else
            {
                Console.WriteLine("Target was not found");
            }
            Console.WriteLine();
        }
        #endregion
        #region Problem 9: Find intersection of two arrays with duplicates
        static void Solution9()
        {
            Console.WriteLine("Problem 9: Find intersection of two arrays with duplicates");

            // Sample input
            int[] arr1 = { 1, 2, 3, 4, 4 };
            int[] arr2 = { 10, 4, 4 };

            Dictionary<int, int> freq1 = GetFrequencyMap(arr1);
            Dictionary<int, int> freq2 = GetFrequencyMap(arr2);

            List<int> intersection = new List<int>();

            foreach (var pair in freq1)
            {
                if (freq2.ContainsKey(pair.Key))
                {
                    int minCount = Math.Min(pair.Value, freq2[pair.Key]);
                    for (int i = 0; i < minCount; i++)
                    {
                        intersection.Add(pair.Key);
                    }
                }
            }

            Console.WriteLine("Intersection: [" + string.Join(", ", intersection) + "]");
            Console.WriteLine();
        }

        static Dictionary<int, int> GetFrequencyMap(int[] arr)
        {
            Dictionary<int, int> freq = new Dictionary<int, int>();
            foreach (int num in arr)
            {
                if (freq.ContainsKey(num))
                {
                    freq[num]++;
                }
                else
                {
                    freq[num] = 1;
                }
            }
            return freq;
        }
        #endregion
        #region Problem 10: Find contiguous sublist with target sum
        static void Solution10()
        {
            Console.WriteLine("Problem 10: Find contiguous sublist with target sum");

            // Sample input
            ArrayList list = new ArrayList() { 1, 2, 3, 7, 5 };
            int target = 12;

            for (int i = 0; i < list.Count; i++)
            {
                int sum = 0;
                for (int j = i; j < list.Count; j++)
                {
                    sum += (int)list[j];
                    if (sum == target)
                    {
                        ArrayList sublist = new ArrayList();
                        for (int k = i; k <= j; k++)
                        {
                            sublist.Add(list[k]);
                        }
                        Console.WriteLine("Sublist found: [" + string.Join(", ", sublist.ToArray()) + "]");
                        Console.WriteLine();
                        return;
                    }
                    else if (sum > target)
                    {
                        break;
                    }
                }
            }

            Console.WriteLine("No sublist found with the target sum");
            Console.WriteLine();
        }
        #endregion
        #region Problem 11: Reverse first K elements of queue
        static void Solution11()
        {
            Console.WriteLine("Problem 11: Reverse first K elements of queue");

            // Sample input
            Queue<int> queue = new Queue<int>();
            for (int i = 1; i <= 5; i++) queue.Enqueue(i);
            int k = 3;

            Console.WriteLine("Original queue: " + string.Join(", ", queue));

            Stack<int> stack = new Stack<int>();
            for (int i = 0; i < k; i++)
            {
                stack.Push(queue.Dequeue());
            }

            Queue<int> tempQueue = new Queue<int>();
            while (stack.Count > 0)
            {
                tempQueue.Enqueue(stack.Pop());
            }

            while (queue.Count > 0)
            {
                tempQueue.Enqueue(queue.Dequeue());
            }

            queue = tempQueue;
            Console.WriteLine("Modified queue: " + string.Join(", ", queue));
            Console.WriteLine();
        }
        #endregion
    }
}
