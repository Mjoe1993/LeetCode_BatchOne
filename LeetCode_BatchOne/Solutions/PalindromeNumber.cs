using System.Linq;

namespace LeetCode_BatchOne.Solutions
{
    public class PalindromeNumber
    {
        public bool IsPalindrome(int x)
        {
            string reverse = new string(x.ToString().Reverse().ToArray());
            if (reverse == x.ToString())
            {
                return true;
            }
            else
            { return false; }

        }
    }
}
