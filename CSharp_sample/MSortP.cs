using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class MSortP
    {
        // 쉽게 설명한 병합 정렬
        // 입력: 리스트 a
        // 출력: 정렬된 새 리스트
        public static List<int> MergeSort(List<int> a)
        {
            int n = a.Count;
            // 종료 조건: 정렬할 리스트의 자료 개수가 한 개 이하이면 정렬할 필요 없음
            if (n <= 1)
            {
                return a;
            }
            // 그룹을 나누어 각각 병합 정렬을 호출하는 과정
            int mid = n / 2;  // 중간을 기준으로 두 그룹으로 나눔
            List<int> g1 = MergeSort(a.GetRange(0, mid)); // 재귀 호출로 첫 번째 그룹을 정렬
            List<int> g2 = MergeSort(a.GetRange(mid, n - mid)); // 재귀 호출로 두 번째 그룹을 정렬
            
            // 두 그룹을 하나로 병합
            List<int> result = new List<int>();       // 두 그룹을 합쳐 만들 최종 결과
            while (g1.Count > 0 && g2.Count > 0)  // 두 그룹에 모두 자료가 남아 있는 동안 반복
            {
                if (g1[0] < g2[0]) // 두 그룹의 맨 앞 자료 값을 비교
                {
                    // g1의 값이 더 작으면 그 값을 빼내어 결과로 추가
                    result.Add(g1[0]);
                    g1.RemoveAt(0);
                }
                else
                {
                    // g2의 값이 더 작으면 그 값을 빼내어 결과로 추가
                    result.Add(g2[0]);
                    g2.RemoveAt(0);
                }
            }
            // 아직 남아 있는 자료들을 결과에 추가
            // g1과 g2 중 이미 빈 것은 while을 바로 지나감
            while (g1.Count > 0)
            {
                result.Add(g1[0]);
                g1.RemoveAt(0);
            }
            while (g2.Count > 0)
            {
                result.Add(g2[0]);
                g2.RemoveAt(0);
            }
            return result;
        }

        static void Main(string[] args)
        {
            List<int> d = new List<int> { 6, 8, 3, 9, 10, 1, 2, 4, 7, 5 };
            List<int> sorted = MergeSort(d);
            Console.WriteLine("[" + string.Join(", ", sorted) + "]");
        }
    }
}
