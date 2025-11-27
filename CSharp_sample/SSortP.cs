using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class SSortP
    {
        // 쉽게 설명한 선택 정렬
        // 입력: 리스트 a
        // 출력: 정렬된 새 리스트

        // 주어진 리스트에서 최솟값의 위치를 돌려주는 함수
        public static int FindMinIdx(List<int> a)
        {
            int n = a.Count;
            int min_idx = 0;
            for (int i = 1; i < n; i++)
            {
                if (a[i] < a[min_idx])
                {
                    min_idx = i;
                }
            }
            return min_idx;
        }

        public static List<int> SelSort(List<int> a)
        {
            List<int> result = new List<int>();  // 새 리스트를 만들어 정렬된 값을 저장
            while (a.Count > 0)     // 주어진 리스트에 값이 남아있는 동안 계속
            {
                int min_idx = FindMinIdx(a);  // 리스트에 남아 있는 값 중 최솟값의 위치
                int value = a[min_idx];    // 찾은 최솟값을 빼내어 value에 저장
                a.RemoveAt(min_idx);
                result.Add(value);     // value를 결과 리스트 끝에 추가
            }
            return result;
        }

        static void Main(string[] args)
        {
            List<int> d = new List<int> { 2, 4, 5, 1, 3 };
            List<int> sorted = SelSort(d);
            Console.WriteLine("[" + string.Join(", ", sorted) + "]");
        }
    }
}
