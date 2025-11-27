using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class ISort
    {
        // 내림차순 삽입 정렬
        // 입력: 리스트 a
        // 출력: 없음(입력으로 주어진 a가 정렬됨)
        public static void InsSort(List<int> a)
        {
            int n = a.Count;
            for (int i = 1; i < n; i++)
            {
                int key = a[i];
                int j = i - 1;
                while (j >= 0 && a[j] < key)  // 부등호 방향 뒤집기
                {
                    a[j + 1] = a[j];
                    j -= 1;
                }
                a[j + 1] = key;
            }
        }

        static void Main(string[] args)
        {
            List<int> d = new List<int> { 2, 4, 5, 1, 3 };
            InsSort(d);
            Console.WriteLine("[" + string.Join(", ", d) + "]");
        }
    }
}
