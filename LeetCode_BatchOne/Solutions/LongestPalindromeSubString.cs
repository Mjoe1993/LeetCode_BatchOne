using System.Linq;
using System.Text;

namespace LeetCode_BatchOne.Solutions
{
    public class LongestPalindromeSubString
    {/*        
        LeetCode 5 Longest Palindromic Substring
        Example 1:
        Input: s = "babad"
        Output: "bab"
        Explanation: "aba" is also a valid answer.

        Example 2:
        Input: s = "cbbd"
        Output: "bb"  */
        public string LongestPalindrome(string s)
        {
            char[] stringSplit = s.ToCharArray();
            StringBuilder temp = new StringBuilder();
            string output = "";
            //int tempLenght = int.MinValue;
            for (int i = 0; i < s.Length; i++)
            {
                temp.Clear();
                for (int j = i; j < s.Length; j++)
                {
                    if (i == j)
                    {
                        temp.Append(stringSplit[i]);
                        continue;
                    }
                    temp.Append(stringSplit[j]);
                    if (temp[0] == stringSplit[j] && output.Length < temp.Length)
                    {
                        string reverseString = new string(temp.ToString().Reverse().ToArray());
                        if (reverseString == temp.ToString())
                        {
                            output = temp.ToString();
                        }
                    }


                }
            }

            if (output == "")
            {
                output = stringSplit[0].ToString();
            }
            return output;
        }
    }
}
