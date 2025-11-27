using System;

namespace CSharp_sample
{
    class GCDRec
    {
        // 최대공약수 구하기
        // 입력: a, b
        // 출력: a와 b의 최대공약수
        public static int Gcd(int a, int b)
        {
            if (b == 0)  // 종료 조건
            {
                return a;
            }
            return Gcd(b, a % b);  // 좀 더 작은 값으로 자기 자신을 호출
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
