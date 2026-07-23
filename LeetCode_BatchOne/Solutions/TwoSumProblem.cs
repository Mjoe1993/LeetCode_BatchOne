namespace LeetCode_BatchOne.Solutions
{
    public class TwoSumProblem
    {

        /*       Input: nums = [2, 7, 11, 15], target = 9
                Output: [0, 1]
                Explanation: Because nums[0] + nums[1] == 9, we return [0, 1].

                Example 2:
                Input: nums = [3, 2, 4], target = 6
                Output: [1, 2]

                Example 3:
                Input: nums = [3, 3], target = 6
                Output: [0, 1]
         public int[] TwoSum(int[] num, int target)
         */


        public int[] TwoSum(int[] num, int target)
        {


            int[] output = new int[2];
            int tempResult = int.MinValue;
            bool isCorrect = false;

            int length = num.Length;
            for (int i = 0; i < length; i++)
            {
                for (int j = 0; j < length; j++)
                {
                    if (i == j)
                    {
                        continue;
                    }
                    tempResult = num[i] + num[j];
                    if (tempResult == target)
                    {
                        output[0] = i;
                        output[1] = j;
                        isCorrect = true;
                        break;
                    }

                }
                if (isCorrect)
                { break; }
            }

            return output;
        }


    }
}
