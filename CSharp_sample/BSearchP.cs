using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class BSearchP
    {
        // 리스트에서 특정 숫자 위치 찾기(이분 탐색)
        // 입력: 리스트 a, 찾는 값 x
        // 출력: 찾으면 그 값의 위치, 찾지 못하면 -1
        public static int BinarySearch(List<int> a, int x)
        {
            // 탐색할 범위를 저장하는 변수 start, end
            // 리스트 전체를 범위로 탐색 시작(0 ~ len(a)-1)
            int start = 0;
            int end = a.Count - 1;

            while (start <= end) // 탐색할 범위가 남아 있는 동안 반복
            {
                int mid = (start + end) / 2;  // 탐색 범위의 중간 위치
                if (x == a[mid])   // 발견!
                {
                    return mid;
                }
                else if (x > a[mid])  // 찾는 값이 더 크면 오른쪽으로 범위를 좁혀 계속 탐색
                {
                    start = mid + 1;
                }
                else             // 찾는 값이 더 작으면 왼쪽으로 범위를 좁혀 계속 탐색
                {
                    end = mid - 1;
                }
            }

            return -1;  // 찾지 못했을 때
        }

        static void Main(string[] args)
        {
            List<int> d = new List<int> { 1, 4, 9, 16, 25, 36, 49, 64, 81 };
            Console.WriteLine(BinarySearch(d, 36));
            Console.WriteLine(BinarySearch(d, 50));
        }
    }
}
