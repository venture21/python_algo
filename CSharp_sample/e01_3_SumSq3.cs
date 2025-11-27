using System;

namespace CSharp_sample
{
    class SumSq3
    {
        // 연속한 숫자 제곱의 합 구하기 알고리즘
        // 입력: n
        // 출력: 1부터 n까지 연속한 숫자의 제곱을 더한 합
        public static long SumSquares(long n)
        {
            return n * (n + 1) * (2 * n + 1) / 6;
        }

        static void Main(string[] args)
        {
            Console.WriteLine(SumSquares(10));   // 1부터 10까지 제곱의 합(입력:10, 출력:385)
            Console.WriteLine(SumSquares(100));  // 1부터 100까지 제곱의 합(입력:100, 출력:338350)
        }
    }
}
