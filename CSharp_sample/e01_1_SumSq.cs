using System;

namespace CSharp_sample
{
    class SumSq
    {
        // 연속한 숫자 제곱의 합을 구하는 알고리즘
        // 입력: n
        // 출력: 1부터 n까지 연속한 숫자의 제곱을 더한 합
        public static int SumSquares(int n)
        {
            int s = 0;
            for (int i = 1; i <= n; i++)
            {
                s = s + i * i;
            }
            return s;
        }

        static void Main(string[] args)
        {
            Console.WriteLine(SumSquares(10));   // 1부터 10까지 제곱의 합(입력:10, 출력:385)
            Console.WriteLine(SumSquares(100));  // 1부터 100까지 제곱의 합(입력:100, 출력:338350)
        }
    }
}
