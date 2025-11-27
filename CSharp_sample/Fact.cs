using System;

namespace CSharp_sample
{
    class Fact
    {
        // 연속한 숫자의 곱을 구하는 알고리즘
        // 입력: n
        // 출력: 1부터 n까지 연속한 숫자를 곱한 값
        public static int Factorial(int n)
        {
            int f = 1;                      // 곱을 계산할 변수, 초깃값은 1
            for (int i = 1; i <= n; i++)  // 1부터 n까지 반복
            {
                f = f * i;              // 곱셈 연산으로 수정
            }
            return f;
        }

        static void Main(string[] args)
        {
            Console.WriteLine(Factorial(1));   // 1! = 1
            Console.WriteLine(Factorial(5));   // 5! = 120
            Console.WriteLine(Factorial(10));  // 10! = 3628800
        }
    }
}
