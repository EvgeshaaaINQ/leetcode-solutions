public class Solution {
    public int MaxArea(int[] height) {
        int left = 0;
        int right = height.Length - 1;
        int best = 0;

        while (left < right) {
            int width = right - left;
            int minHeight = Math.Min(height[left], height[right]);
            best = Math.Max(best, width * minHeight);

            if (height[left] < height[right]) {
                left++;
            } else {
                right--;
            }
        }

        return best;
    }
}
