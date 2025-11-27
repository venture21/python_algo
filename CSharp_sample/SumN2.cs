using System;

namespace CSharp_sample
{
    class SumN2
    {
        // 1부터 n까지 연속한 숫자의 합을 구하는 알고리즘 2
        // 입력: n
        // 출력: 1부터 n까지의 숫자를 더한 값
        public static long Sum(long n)
        {
            return n * (n + 1) / 2;
        }

        static void Main(string[] args)
        {
            Console.WriteLine(Sum(10));   // 1부터 10까지 합(입력:10, 출력:55)
            Console.WriteLine(Sum(100));  // 1부터 100까지 합(입력:100, 출력:5050)
        }
    }
}
