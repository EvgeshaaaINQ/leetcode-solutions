public class Solution
{
    public bool MatchReplacement(string s, string sub, char[][] mappings)
    {
        // allowed[a, b] = true, если символ a можно заменить на b
        bool[,] allowed = new bool[128, 128];
        foreach (char[] m in mappings)
        {
            allowed[m[0], m[1]] = true;
        }

        int n = s.Length;
        int len = sub.Length;

        // Пробуємо кожну можливу позицію початку підрядка в s
        for (int start = 0; start + len <= n; start++)
        {
            bool match = true;

            for (int j = 0; j < len; j++)
            {
                char fromS = s[start + j];
                char fromSub = sub[j];

                // Символ підходить, якщо він збігається або його можна замінити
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
