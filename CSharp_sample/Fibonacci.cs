using System;

namespace CSharp_sample
{
    class Fibonacci
    {
        // n번째 피보나치 수열 찾기
        // 입력: n값(0부터 시작)
        // 출력: n번째 피보나치 수열 값
        public static int Fibo(int n)
        {
            if (n <= 1)
            {
                return n;  // n = 0 -> 0 | n = 1 -> 1
            }
            return Fibo(n - 2) + Fibo(n - 1);
        }

        static void Main(string[] args)
        {
            Console.WriteLine(Fibo(7));
            Console.WriteLine(Fibo(10));
        }
    }
}
