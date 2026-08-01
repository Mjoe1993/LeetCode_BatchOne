using System.Text;

namespace LeetCode_BatchOne.Solutions
{
    public class StringToInteger
    {
        public int MyAtoi(string s)
        {
            string noSpace = s.TrimStart();
            int count = 0;
            StringBuilder output = new StringBuilder();
            foreach (char a in noSpace)
            {
                if (count == 0)
                {
                    if (a == '+' || a == '-' || char.IsDigit(a))
                    {
                        output.Append(a);
                    }
                    else
                    {
                        break;
                    }

                }
                else
                {
                    if (char.IsDigit(a))
                    {
                        output.Append(a);
                    }
                    else
                    {
                        break;
                    }
                }
                count++;
            }
            if (string.IsNullOrEmpty(output.ToString()) || output.ToString() == "" || output.ToString() == "-" || output.ToString() == "+")
            {
                return 0;
            }
            // Prevent long.Parse overflow
            if (!long.TryParse(output.ToString(), out long value))
            {
                return output[0] == '-' ? int.MinValue : int.MaxValue;
            }

            if (value > int.MaxValue)
            {
                return int.MaxValue;
            }

            if (value < int.MinValue)
            {
                return int.MinValue;
            }
            return int.Parse(output.ToString());
        }
    }
}
