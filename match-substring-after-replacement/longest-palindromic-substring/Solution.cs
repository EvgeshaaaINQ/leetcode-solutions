public class Solution {
    public string LongestPalindrome(string s) {
        int start = 0;
        int maxLen = 1;

        for (int center = 0; center < s.Length; center++) {
            int oddLen = Expand(s, center, center);
            int evenLen = Expand(s, center, center + 1);
            int len = Math.Max(oddLen, evenLen);

            if (len > maxLen) {
                maxLen = len;
                start = center - (len - 1) / 2;
            }
        }

        return s.Substring(start, maxLen);
    }

    private int Expand(string s, int left, int right) {
        while (left >= 0 && right < s.Length && s[left] == s[right]) {
            left--;
            right++;
        }
        return right - left - 1;
    }
}
