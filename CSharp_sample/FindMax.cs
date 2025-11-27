using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class FindMax
    {
        // 최댓값 구하기
        // 입력: 숫자가 n개 들어 있는 리스트
        // 출력: 숫자 n개 중 최댓값
        public static int FindMaximum(List<int> a, int n)
        {
            if (n == 1)
            {
                return a[0];
            }
            int max_n_1 = FindMaximum(a, n - 1); // n-1개 중 최댓값을 구함
            if (max_n_1 > a[n - 1])       // n-1개 중 최댓값과 n-1번 위치 값을 비교
            {
                return max_n_1;
            }
            else
            {
                return a[n - 1];
            }
        }

        static void Main(string[] args)
        {
            List<int> v = new List<int> { 17, 92, 18, 33, 58, 7, 33, 42 };
            Console.WriteLine(FindMaximum(v, v.Count));  // 함수에 리스트의 자료 갯수를 인자로 추가하여 호출
        }
    }
}
