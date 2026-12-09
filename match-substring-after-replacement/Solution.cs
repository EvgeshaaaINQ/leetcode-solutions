public class Solution
{
    public bool MatchReplacement(string s, string sub, char[][] mappings)
    {
        bool[,] allowed = new bool[128, 128];
        foreach (char[] m in mappings)
        {
            allowed[m[0], m[1]] = true;
        }

        int n = s.Length;
        int len = sub.Length;

        for (int start = 0; start + len <= n; start++)
        {
            bool match = true;

            for (int j = 0; j < len; j++)
            {
                char fromS = s[start + j];
                char fromSub = sub[j];

                if (fromS != fromSub && !allowed[fromSub, fromS])
                {
                    match = false;
                    break;
                }
            }

            if (match)
            {
                return true;
            }
        }

        return false;
    }
}
