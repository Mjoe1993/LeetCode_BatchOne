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










        }
    }
}
