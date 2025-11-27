using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class SearchAll
    {
        // 리스트에서 특정 숫자 위치 전부 찾기
        // 입력: 리스트 a, 찾는 값 x 
        // 출력: 찾는 값의 위치 번호가 담긴 리스트, 찾는 값이 없으면 빈 리스트 []
        public static List<int> SearchList(List<int> a, int x)
        {
            int n = a.Count;  // 입력 크기 n
            List<int> result = new List<int>();  // 새 리스트를 만들어 결괏값을 저장
            for (int i = 0; i < n; i++)     // 리스트 a의 모든 값을 차례로
            {
                if (x == a[i])         // x값과 비교하여
                {
                    result.Add(i);  // 같으면 위치 번호를 결과 리스트에 추가
                }
            }
            return result;  // 만들어진 결과 리스트를 돌려줌
        }

        static void Main(string[] args)
        {
            List<int> v = new List<int> { 17, 92, 18, 33, 58, 7, 33, 42 };
            List<int> res1 = SearchList(v, 18);
            Console.WriteLine("[" + string.Join(", ", res1) + "]");   // [2]
            List<int> res2 = SearchList(v, 33);
            Console.WriteLine("[" + string.Join(", ", res2) + "]");   // [3, 6]
            List<int> res3 = SearchList(v, 900);
            Console.WriteLine("[" + string.Join(", ", res3) + "]");   // []
        }
    }
}
