using System;

namespace CSharp_sample
{
    class Sum
    {
        // 연속한 숫자의 합을 구하는 알고리즘
        // 입력: n
        // 출력: 1부터 n까지 연속한 숫자를 더한 합
        public static int SumN(int n)
        {
            if (n == 0)
            {
                return 0;
            }
            return SumN(n - 1) + n;
        }

        static void Main(string[] args)
        {
            Console.WriteLine(SumN(10));   // 1부터 10까지의 합(입력:10, 출력:55)
            Console.WriteLine(SumN(100));  // 1부터 100까지의 합(입력:100, 출력:5050)
        }
    }
}
