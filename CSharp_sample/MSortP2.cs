using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class MSortP2
    {
        // 병합 정렬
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
            int mid = n / 2;  // 중간을 기준으로 두 그룹으로 나눔
            List<int> g1 = a.GetRange(0, mid);
            List<int> g2 = a.GetRange(mid, n - mid);
            
            MergeSort(g1);  // 재귀 호출로 첫 번째 그룹을 정렬
            MergeSort(g2);  // 재귀 호출로 두 번째 그룹을 정렬
            
            // 두 그룹을 하나로 병합
            int i1 = 0;
            int i2 = 0;
            int ia = 0;
            while (i1 < g1.Count && i2 < g2.Count)
            {
                if (g1[i1] < g2[i2])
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
            // 아직 남아 있는 자료들을 결과에 추가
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
