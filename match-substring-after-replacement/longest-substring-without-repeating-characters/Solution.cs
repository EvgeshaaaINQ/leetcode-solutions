public class Solution {
    public int LengthOfLongestSubstring(string s) {
        Dictionary<char, int> lastIndex = new Dictionary<char, int>();
        int left = 0;
        int best = 0;

        for (int right = 0; right < s.Length; right++) {
            char c = s[right];

            if (lastIndex.TryGetValue(c, out int prev) && prev >= left) {
                left = prev + 1;
            }

            lastIndex[c] = right;
            best = Math.Max(best, right - left + 1);
        }

        return best;
    }
}
