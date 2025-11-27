using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class ISortP
    {
        // 쉽게 설명한 삽입 정렬
        // 입력: 리스트 a
        // 출력: 정렬된 새 리스트

        // 리스트 r에서 v가 들어가야 할 위치를 돌려주는 함수
        public static int FindInsIdx(List<int> r, int v)
        {
            // 이미 정렬된 리스트 r의 자료를 앞에서부터 차례로 확인하여
            for (int i = 0; i < r.Count; i++)
            {
                // v 값보다 i번 위치에 있는 자료 값이 크면
                // v가 그 값 바로 앞에 놓여야 정렬 순서가 유지됨
                if (v < r[i])
                {
                    return i;
                }
            }
            // 적절한 위치를 못 찾았을 때는
            // v가 r의 모든 자료보다 크다는 뜻이므로 맨 뒤에 삽입
            return r.Count;
        }

        public static List<int> InsSort(List<int> a)
        {
            List<int> result = new List<int>();  // 새 리스트를 만들어 정렬된 값을 저장
            while (a.Count > 0)     // 기존 리스트에 값이 남아 있는 동안 반복
            {
                int value = a[0];
                a.RemoveAt(0); // 기존 리스트에서 한 개를 꺼냄
                int ins_idx = FindInsIdx(result, value);  // 꺼낸 값이 들어갈 적당한 위치 찾기
                result.Insert(ins_idx, value);  // 찾은 위치에 값 삽입(이후 값은 한 칸씩 밀려남)
            }
            return result;
        }

        static void Main(string[] args)
        {
            List<int> d = new List<int> { 2, 4, 5, 1, 3 };
            List<int> sorted = InsSort(d);
            Console.WriteLine("[" + string.Join(", ", sorted) + "]");
        }
    }
}
