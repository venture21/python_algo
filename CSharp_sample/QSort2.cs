using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class QSort2
    {
        // 퀵 정렬
        // 입력: 리스트 a
        // 출력: 없음(입력으로 주어진 a가 정렬됨)
        // 리스트 a의 어디부터(start) 어디까지(end)가 정렬 대상인지
        // 범위를 지정하여 정렬하는 재귀 호출 함수
        public static void QuickSortSub(List<int> a, int start, int end)
        {
            // 종료 조건: 정렬 대상이 1개 이하면 정렬할 필요 없음
            if (end - start <= 0)
            {
                return;
            }
            // 기준 값을 정하고 기준 값에 맞춰 리스트 안에서 각 자료의 위치를 맞춤
            // [기준 값보다 작은 값들, 기준 값, 기준 값보다 큰 값들]
            int pivot = a[end];    // 편의상 리스트의 마지막 값을 기준 값으로 정합
            int i = start;
            for (int j = start; j < end; j++)
            {
                if (a[j] <= pivot)
                {
                    // Swap
                    int temp = a[i];
                    a[i] = a[j];
                    a[j] = temp;
                    i += 1;
                }
            }
            // Swap pivot to correct position
            int temp2 = a[i];
            a[i] = a[end];
            a[end] = temp2;
            
            // 재귀 호출 부분
            QuickSortSub(a, start, i - 1); // 기준 값보다 작은 그룹을 재귀 호출로 다시 정렬
            QuickSortSub(a, i + 1, end);   // 기준 값보다 큰 그룹을 재귀 호출로 다시 정렬
        }

        // 리스트 전체(0 ~ len(a)-1)를 대상으로 재귀 호출 함수 호출
        public static void QuickSort(List<int> a)
        {
            QuickSortSub(a, 0, a.Count - 1);
        }

        static void Main(string[] args)
        {
            List<int> d = new List<int> { 6, 8, 3, 9, 10, 1, 2, 4, 7, 5 };
            QuickSort(d);
            Console.WriteLine("[" + string.Join(", ", d) + "]");
        }
    }
}
