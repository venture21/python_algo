using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class SSortP2
    {
        // 선택 정렬
        // 입력: 리스트 a
        // 출력: 없음(입력으로 주어진 a가 정렬됨)
        public static void SelSort(List<int> a)
        {
            int n = a.Count;
            for (int i = 0; i < n - 1; i++)  // 0부터 n-2까지 반복
            {
                // i번 위치부터 끝까지 자료 값 중 최솟값의 위치를 찾음
                int min_idx = i;
                for (int j = i + 1; j < n; j++)
                {
                    if (a[j] < a[min_idx])
                    {
                        min_idx = j;
                    }
                }
                // 찾은 최솟값을 i번 위치로
                int temp = a[i];
                a[i] = a[min_idx];
                a[min_idx] = temp;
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
