using System;

namespace PalindromeExercise
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(IsPalindrome("Anna"));               // True
            Console.WriteLine(IsPalindrome("Hello"));              // False
            Console.WriteLine(IsPalindrome("Never odd or even"));  // True

            Console.WriteLine("Enter a text to check:");
            string input = Console.ReadLine();

            bool result = IsPalindrome(input);
            Console.WriteLine($"Is palindrome: {result}");
            Console.ReadKey();
        }

        public static bool IsPalindrome(string text)
        {
            if (text == null)
                throw new ArgumentNullException(nameof(text));

            string cleaned = text.ToLower().Replace(" ", "");

            int left = 0;
            int right = cleaned.Length - 1;

            while (left < right)
            {
                if (cleaned[left] != cleaned[right])
                    return false;

                left++;
                right--;
            }

            return true;
        }
    }
}