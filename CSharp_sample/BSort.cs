using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class BSort
    {
        // 거품 정렬
        // 입력: 리스트 a
        // 출력: 없음(입력으로 주어진 a가 정렬됨)
        public static void BubbleSort(List<int> a)
        {
            int n = a.Count;
            while (true)  // 정렬이 완료될 때까지 계속 수행
            {
                bool changed = false;  // 자료를 앞뒤로 바꾸었는지 여부
                // 자료를 훑어 보면서 뒤집힌 자료가 있으면 바꾸고 바뀌었다고 표시
                for (int i = 0; i < n - 1; i++)
                {
                    if (a[i] > a[i + 1]) // 앞이 뒤보다 크면
                    {
                        Console.WriteLine("[" + string.Join(", ", a) + "]");        // 정렬 과정 출력(참고용)
                        // Swap
                        int temp = a[i];
                        a[i] = a[i + 1];
                        a[i + 1] = temp;
                        changed = true;  // 자료가 앞뒤로 바뀌었음을 기록
                    }
                }
                // 자료를 한 번 훑어보는 동안 바뀐 적이 없다면 정렬이 완성된 것이므로 종료
                // 바뀐 적이 있으면 다시 앞에서부터 비교 반복
                if (changed == false)
                {
                    return;
                }
            }
        }

        static void Main(string[] args)
        {
            List<int> d = new List<int> { 2, 4, 5, 1, 3 };
            BubbleSort(d);
            Console.WriteLine("[" + string.Join(", ", d) + "]");
        }
    }
}
