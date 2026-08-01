using System.Linq;

namespace LeetCode_BatchOne.Solutions
{
    public class MedianTwoSortedArrays
    {
        public double FindMedianSortedArrays(int[] nums1, int[] nums2)
        {
            int[] combined = nums1.Concat(nums2).ToArray();

            int[] sortAscending = (from a in combined
                                   orderby a
                                   select a).ToArray();
            double output = double.MinValue;
            int totalLength = nums1.Length + nums2.Length;

            if (totalLength % 2 == 0)
            {
                int x = (totalLength / 2);
                int y = x + 1;
                double tempOutput = sortAscending[x - 1] + sortAscending[y - 1];
                output = tempOutput / 2;


            }
            else
            {
                int x = (totalLength / 2) + 1;
                output = sortAscending[x - 1];
            }

            return output;
        }
    }
}
