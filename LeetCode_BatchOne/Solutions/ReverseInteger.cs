using System;
using System.Linq;

namespace LeetCode_BatchOne.Solutions
{
    public class ReverseInteger
    {
        public int Reverse(int x)
        {
            int absoluteValue = Math.Abs(x);
            string reverseString = new string(absoluteValue.ToString().Reverse().ToArray());
            int result = int.Parse(reverseString);
            if (x < 0)
            {
                result = result * -1;
            }
            if (result > int.MaxValue || result < int.MinValue)
            {
                return 0;
            }
            return result;
        }
    }
}
