using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class Pairing
    {
        // n명에서 두 명을 뽑아 짝을 만드는 모든 경우를 찾는 알고리즘
        // 입력: n명의 이름이 들어 있는 리스트
        // 출력: 두 명을 뽑아 만들 수 있는 모든 짝
        public static void PrintPairs(List<string> a)
        {
            int n = a.Count;  // 리스트의 자료 개수를 n에 저장
            for (int i = 0; i < n - 1; i++)      // 0부터 n-2까지 반복
            {
                for (int j = i + 1; j < n; j++)  // i+1부터 n-1까지 반복
                {
                    Console.WriteLine(a[i] + " - " + a[j]);
                }
            }
        }

        static void Main(string[] args)
        {
            List<string> name = new List<string> { "Tom", "Jerry", "Mike" };
            PrintPairs(name);
            Console.WriteLine();
            List<string> name2 = new List<string> { "Tom", "Jerry", "Mike", "John" };
            PrintPairs(name2);
        }
    }
}
