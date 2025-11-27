using System;

namespace CSharp_sample
{
    class Palindrome
    {
        // 주어진 문장이 회문인지 확인(문자열의 앞뒤를 서로 비교)
        // 입력: 문자열 s 
        // 출력: 회문이면 True, 아니면 False
        public static bool IsPalindrome(string s)
        {
            int i = 0;          // 문자열의 앞에서 비교할 위치
            int j = s.Length - 1; // 문자열의 뒤에서 비교할 위치
            while (i < j)   // 중간까지만 검사하면 됨
            {
                // i 위치에 있는 문자가 알파벳 문자가 아니면 뒤로 이동
                if (char.IsLetter(s[i]) == false)
                {
                    i += 1;
                }
                // j 위치에 있는 문자가 알파벳 문자가 아니면 앞으로 이동
                else if (char.IsLetter(s[j]) == false)
                {
                    j -= 1;
                }
                // i, j 위치 둘다 알파벳 문자가 있으면 두 문자를 비교하고 다르면 회문이 아님
                else if (char.ToLower(s[i]) != char.ToLower(s[j]))
                {
                    return false;
                }
                // i와 j 위치에 두 문자를 비교하고 같으면 다음 비교 대상으로 넘어감
                else
                {
                    i += 1;
                    j -= 1;
                }
            }

            return true;
        }

        static void Main(string[] args)
        {
            Console.WriteLine(IsPalindrome("Wow"));
            Console.WriteLine(IsPalindrome("Madam, I’m Adam."));
            Console.WriteLine(IsPalindrome("Madam, I am Adam."));
        }
    }
}
