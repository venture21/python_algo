using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class PalindromeP
    {
        // 주어진 문장이 회문인지 아닌지 찾기(큐와 스택의 특징을 이용)
        // 입력: 문자열 s
        // 출력: 회문이면 True, 아니면 False
        public static bool IsPalindrome(string s)
        {
            // 큐와 스택을 리스트로 정의
            Queue<char> qu = new Queue<char>();
            Stack<char> st = new Stack<char>();
            // 1단계: 문자열의 알파벳 문자를 각각 큐와 스택에 넣음
            foreach (char x in s)
            {
                // 해당 문자가 알파벳이면(공백, 특수문자, 숫자가 아니면)
                // 큐와 스택에 각각 그 문자를 추가
                if (char.IsLetter(x))
                {
                    qu.Enqueue(char.ToLower(x));
                    st.Push(char.ToLower(x));
                }
            }
            // 2단계: 큐와 스택에 들어 있는 문자를 꺼내면서 비교
            while (qu.Count > 0)  // 큐에 문자가 남아 있는 동안 반복
            {
                if (qu.Dequeue() != st.Pop())  // 큐와 스택에서 꺼낸 문자가 다르면 회문이 아님
                {
                    return false;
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
