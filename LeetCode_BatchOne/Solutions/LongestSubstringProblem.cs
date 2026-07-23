using System.Linq;
using System.Text;

namespace LeetCode_BatchOne.Solutions
{
    public class LongestSubstringProblem
    {

        public int LengthOfLongestSubstring(string s)
        {
            StringBuilder result = new StringBuilder();
            int tempLength = 0;
            foreach (char a in s)
            {
                if (!result.ToString().Contains(a.ToString()))
                {
                    result.Append(a);
                }
                else
                {
                    if (result.Length > tempLength) tempLength = result.Length;

                    int duplicateIndex = result.ToString().IndexOf(a);
                    result = result.Remove(0, duplicateIndex + 1);
                    //result = result.Clear();
                    result.Append(a);
                }

            }
            if (s.Any(char.IsWhiteSpace))
            {
                tempLength = 1;
            }
            if (tempLength < result.Length)
            {
                tempLength = result.Length;
            }

            return tempLength;
        }
    }
}
