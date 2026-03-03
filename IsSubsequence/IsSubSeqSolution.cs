using System;
using System.Collections.Generic;
using System.Text;

namespace IsSubsequence
{
    public class IsSubSeqSolution
    {
        public bool IsSubsequence(string s, string t)
        {
            int sIndex = 0;
            for (int i = 0; i < s.Length; i++)
            {
                if (t.Substring(sIndex).Contains(s[i]))
                {
                    sIndex = t.IndexOf(s[i], sIndex) + 1;
                    continue;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }
    }
}
