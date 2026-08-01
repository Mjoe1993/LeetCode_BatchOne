using System.Text;

namespace LeetCode_BatchOne.Solutions
{
    public class ZigZagConversion
    {
        /*
         * Example 1:

Input: s = "PAYPALISHIRING", numRows = 3
Output: "PAHNAPLSIIGYIR"
Example 2:

Input: s = "PAYPALISHIRING", numRows = 4
Output: "PINALSIGYAHRPI"
Explanation:
P     I    N
A   L S  I G
Y A   H R
P     I
Example 3:

Input: s = "A", numRows = 1
Output: "A"
         */
        public string Convert(string s, int numRows)
        {
            StringBuilder[] example = new StringBuilder[numRows];
            StringBuilder result = new StringBuilder();
            bool isUp = true;
            int arrayNum = 0;
            if (numRows == 1)
            {
                return s;
            }

            for (int i = 0; i < example.Length; i++)
            {
                example[i] = new StringBuilder();
            }
            foreach (char a in s)
            {
                example[arrayNum].Append(a);

                if (isUp)
                {
                    arrayNum++;
                }
                else
                {
                    arrayNum--;
                }
                if (arrayNum == numRows - 1)
                {
                    isUp = false;
                }
                else if (arrayNum == 0)
                {
                    isUp = true;
                }
            }

            foreach (var a in example)
            {
                result.Append(a);
            }

            return result.ToString();
        }
    }
}
