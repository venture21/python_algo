using System;

namespace CSharp_sample
{
    class FactRec
    {
        // 연속한 숫자의 곱을 구하는 알고리즘
        // 입력: n
        // 출력: 1부터 n까지 연속한 숫자를 곱한 값
        public static int Factorial(int n)
        {
            if (n <= 1)
            {
                return 1;
            }
            return n * Factorial(n - 1);
        }

        static void Main(string[] args)
        {
            Console.WriteLine(Factorial(1));   // 1! = 1
            Console.WriteLine(Factorial(5));   // 5! = 120
            Console.WriteLine(Factorial(10));  // 10! = 3628800
        }
    }
}
