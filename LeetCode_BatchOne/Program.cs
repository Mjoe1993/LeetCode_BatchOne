using LeetCode_BatchOne.Solutions;
using System;

namespace LeetCode_BatchOne
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //LeetCode1
            TwoSumProblem twoSumProblem = new TwoSumProblem();
            int[] arrayInput = { 3, 3 };
            int target = 6;
            int[] outputLeetCode1 = twoSumProblem.TwoSum(arrayInput, target);
            foreach (var x in outputLeetCode1)
            {
                Console.WriteLine(x.ToString());
            }

            Console.WriteLine("LeetCode1 Done");
            //LeetCode3

            LongestSubstringProblem longestSubstringProblem = new LongestSubstringProblem();

            int outputLeetCode3 = longestSubstringProblem.LengthOfLongestSubstring("dvdf");

            Console.WriteLine(outputLeetCode3);
            Console.WriteLine("LeetCode3 Done");

            //LeetCode4
            MedianTwoSortedArrays medianTwoSortedArrays = new MedianTwoSortedArrays();
            int[] num1 = { 1, 2 };
            int[] num2 = { 3, 4 };
            double outputLeetCode4 = medianTwoSortedArrays.FindMedianSortedArrays(num1, num2);
            Console.WriteLine(outputLeetCode4);
            Console.WriteLine("LeetCode4 Done");

            //LeetCode5
            LongestPalindromeSubString longestPalindromeSubString = new LongestPalindromeSubString();
            string outputLeetCode5 = longestPalindromeSubString.LongestPalindrome("babad");
            Console.WriteLine(outputLeetCode5);
            Console.WriteLine("LeetCode5 Done");

            //LeetCode6
            ZigZagConversion zigZagConversion = new ZigZagConversion();
            string outputLeetCode6 = zigZagConversion.Convert("PAYPALISHIRING", 3);
            Console.WriteLine(outputLeetCode6);
            Console.WriteLine("LeetCode6 Done");

            //LeetCode7
            ReverseInteger reverseInteger = new ReverseInteger();
            int outputLeetCode7 = reverseInteger.Reverse(-123);
            Console.WriteLine(outputLeetCode7);
            Console.WriteLine("LeetCode7 Done");

            //LeetCode8
            StringToInteger stringToInteger = new StringToInteger();
            int outputLeetCode8 = stringToInteger.MyAtoi("-91283472332");
            Console.WriteLine(outputLeetCode8);
            Console.WriteLine("LeetCode8 Done");

            //LeetCode 9
            PalindromeNumber palindromeNumber = new PalindromeNumber();
            bool outputLeetCode9 = palindromeNumber.IsPalindrome(121);
            Console.WriteLine(outputLeetCode9);
            Console.WriteLine("LeetCode9 Done");



        }
    }
}
