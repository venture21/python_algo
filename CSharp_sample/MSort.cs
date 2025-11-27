using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class MSort
    {
        // 내림차순 병합 정렬
        // 입력: 리스트 a
        // 출력: 없음(입력으로 주어진 a가 정렬됨)
        public static void MergeSort(List<int> a)
        {
            int n = a.Count;
            // 종료 조건: 정렬할 리스트의 자료 개수가 한 개 이하이면 정렬할 필요가 없음
            if (n <= 1)
            {
                return;
            }
            // 그룹을 나누어 각각 병합 정렬을 호출하는 과정
            int mid = n / 2;
            List<int> g1 = a.GetRange(0, mid);
            List<int> g2 = a.GetRange(mid, n - mid);
            
            MergeSort(g1);
            MergeSort(g2);
            
            // 두 그룹을 합치는 과정(병합)
            int i1 = 0;
            int i2 = 0;
            int ia = 0;
            while (i1 < g1.Count && i2 < g2.Count)
            {
                if (g1[i1] > g2[i2])  // 부등호 방향 뒤집기
                {
                    a[ia] = g1[i1];
                    i1 += 1;
                    ia += 1;
                }
                else
                {
                    a[ia] = g2[i2];
                    i2 += 1;
                    ia += 1;
                }
            }
            while (i1 < g1.Count)
            {
                a[ia] = g1[i1];
                i1 += 1;
                ia += 1;
            }
            while (i2 < g2.Count)
            {
                a[ia] = g2[i2];
                i2 += 1;
                ia += 1;
            }
        }

        static void Main(string[] args)
        {
            List<int> d = new List<int> { 6, 8, 3, 9, 10, 1, 2, 4, 7, 5 };
            MergeSort(d);
            Console.WriteLine("[" + string.Join(", ", d) + "]");
        }
    }
}
