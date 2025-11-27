using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class Search
    {
        // 리스트에서 특정 숫자 위치 찾기
        // 입력: 리스트 a, 찾는 값 x 
        // 출력: 찾으면 그 값의 위치, 찾지 못하면 -1
        public static int SearchList(List<int> a, int x)
        {
            int n = a.Count;  // 입력 크기 n
            for (int i = 0; i < n; i++)  // 리스트 a의 모든 값을 차례로
            {
                if (x == a[i])      // x 값과 비교하여
                {
                    return i;       // 같으면 위치 돌려줍니다.
                }
            }
            return -1;   // 끝까지 비교해서 없으면 -1을 돌려줍니다.
        }

        static void Main(string[] args)
        {
            List<int> v = new List<int> { 17, 92, 18, 33, 58, 7, 33, 42 };
            Console.WriteLine(SearchList(v, 18));   // 2
            Console.WriteLine(SearchList(v, 33));   // 3
            Console.WriteLine(SearchList(v, 900));  // -1
        }
    }
}
