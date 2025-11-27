using System;

namespace CSharp_sample
{
    class GCD
    {
        // 최대공약수 구하기
        // 입력: a, b
        // 출력: a와 b의 최대공약수
        public static int Gcd(int a, int b)
        {
            int i = Math.Min(a, b); // 두 수 중에서 최솟값을 구하는 함수
            while (true)
            {
                if (a % i == 0 && b % i == 0)
                {
                    return i;
                }
                i = i - 1;  // i를 1만큼 감소시킴
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine(Gcd(1, 5));    // 1
            Console.WriteLine(Gcd(3, 6));    // 3
            Console.WriteLine(Gcd(60, 24));  // 12
            Console.WriteLine(Gcd(81, 27));  // 27
        }
    }
}
