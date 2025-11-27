using System;

namespace CSharp_sample
{
    class SumN
    {
        // 1부터 n까지 연속한 숫자의 합을 구하는 알고리즘 1
        // 입력: n
        // 출력: 1부터 n까지의 숫자를 더한 값
        public static int Sum(int n)
        {
            int s = 0;  // 합을 계산할 변수
            for (int i = 1; i <= n; i++)  // 1부터 n까지 반복
            {
                s = s + i;
            }
            return s;
        }

        static void Main(string[] args)
        {
            Console.WriteLine(Sum(10));   // 1부터 10까지 합(입력:10, 출력:55)
            Console.WriteLine(Sum(100));  // 1부터 100까지 합(입력:100, 출력:5050)
        }
    }
}
