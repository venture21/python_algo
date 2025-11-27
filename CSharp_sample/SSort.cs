using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class SSort
    {
        // 내림차순 선택 정렬
        // 입력: 리스트 a
        // 출력: 없음(입력으로 주어진 a가 정렬됨)
        public static void SelSort(List<int> a)
        {
            int n = a.Count;
            for (int i = 0; i < n - 1; i++)
            {
                int max_idx = i;  // 최솟값(min) 대신 최댓값(max)을 찾아야 함
                for (int j = i + 1; j < n; j++)
                {
                    if (a[j] > a[max_idx])  // 부등호 방향 뒤집기
                    {
                        max_idx = j;
                    }
                }
                // Swap
                int temp = a[i];
                a[i] = a[max_idx];
                a[max_idx] = temp;
            }
        }

        static void Main(string[] args)
        {
            List<int> d = new List<int> { 2, 4, 5, 1, 3 };
            SelSort(d);
            Console.WriteLine("[" + string.Join(", ", d) + "]");
        }
    }
}
