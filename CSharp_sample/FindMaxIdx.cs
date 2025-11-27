using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class FindMaxIdx
    {
        // 최댓값의 위치 구하기
        // 입력: 숫자가 n개 들어 있는 리스트
        // 출력: 숫자 n개 중에서 최댓값이 있는 위치(0부터 n-1까지의 값)
        public static int FindMaxIndex(List<int> a)
        {
            int n = a.Count;   // 입력 크기 n
            int max_idx = 0;   // 리스트 중 0번 위치를 일단 최댓값 위치로 기억
            for (int i = 1; i < n; i++)
            {
                if (a[i] > a[max_idx])  // 이번 값이 현재까지 기억된 최댓값보다 크면
                {
                    max_idx = i;        // 최댓값의 위치를 변경
                }
            }
            return max_idx;
        }

        static void Main(string[] args)
        {
            List<int> v = new List<int> { 17, 92, 18, 33, 58, 7, 33, 42 };
            Console.WriteLine(FindMaxIndex(v));
        }
    }
}
