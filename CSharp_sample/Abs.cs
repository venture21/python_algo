using System;

namespace CSharp_sample
{
    class Abs
    {
        // 절댓값 알고리즘 1(부호 판단)
        // 입력: 실수 a
        // 출력: a의 절댓값
        public static double AbsSign(double a)
        {
            if (a >= 0)
            {
                return a;
            }
            else
            {
                return -a;
            }
        }

        // 절댓값 알고리즘 2(제곱-제곱근)
        // 입력: 실수 a
        // 출력: a의 절댓값
        public static double AbsSquare(double a)
        {
            double b = a * a;
            return Math.Sqrt(b);  // 수학 모듈의 제곱근 함수
        }

        static void Main(string[] args)
        {
            Console.WriteLine(AbsSign(5));
            Console.WriteLine(AbsSign(-3));
            Console.WriteLine();
            Console.WriteLine(AbsSquare(5));
            Console.WriteLine(AbsSquare(-3));
        }
    }
}
