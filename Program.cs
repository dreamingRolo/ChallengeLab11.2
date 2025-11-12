/*Given a string text, you want to use the characters of text to form as many 
 * instances of the word "balloon" as possible.
You can use each character in text at most once. Return the maximum number of 
instances that can be formed.
Example 1:
Input: text = "nlaebolko"
Output: 1
Example 2:
Input: text = "loonbalxballpoon"
Output: 2
Example 3:
Input: text = "leetcode"
Output: 0
*/

namespace ChallengeLab11._2
{
    class BalloonProblem
    {
        static void Main()
        {
            Console.WriteLine(MaxNumberOfBalloons("nlaebolko"));        // Output: 1
            Console.WriteLine(MaxNumberOfBalloons("loonbalxballpoon")); // Output: 2
            Console.WriteLine(MaxNumberOfBalloons("leetcode"));         // Output: 0
        }

        static int MaxNumberOfBalloons(string text)
        {
            var count = new Dictionary<char, int>();
            foreach (char c in text)
            {
                if ("balloon".Contains(c))
                {
                    if (!count.ContainsKey(c)) count[c] = 0;
                    count[c]++;
                }
            }

            // Get counts safely (default 0 if not found)
            int b = count.ContainsKey('b') ? count['b'] : 0;
            int a = count.ContainsKey('a') ? count['a'] : 0;
            int l = count.ContainsKey('l') ? count['l'] : 0;
            int o = count.ContainsKey('o') ? count['o'] : 0;
            int n = count.ContainsKey('n') ? count['n'] : 0;

            return Math.Min(
                Math.Min(b, a),
                Math.Min(Math.Min(l / 2, o / 2), n)
            );
        }
    }
}
