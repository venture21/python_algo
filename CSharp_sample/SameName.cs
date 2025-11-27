using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class SameName
    {
        // 두 번 이상 나온 이름 찾기
        // 입력: 이름이 n개 들어 있는 리스트
        // 출력: 이름 n개 중 반복되는 이름의 집합
        public static HashSet<string> FindSameName(List<string> a)
        {
            int n = a.Count;   // 리스트의 자료 개수를 n에 저장
            HashSet<string> result = new HashSet<string>();  // 결과를 저장할 빈 집합
            for (int i = 0; i < n - 1; i++)      // 0부터 n-2까지 반복
            {
                for (int j = i + 1; j < n; j++)  // i+1부터 n-1까지 반복
                {
                    if (a[i] == a[j])       // 이름이 같으면
                    {
                        result.Add(a[i]);   // 찾은 이름을 result에 추가
                    }
                }
            }
            return result;
        }

        static void Main(string[] args)
        {
            List<string> name = new List<string> { "Tom", "Jerry", "Mike", "Tom" };
            HashSet<string> res1 = FindSameName(name);
            Console.WriteLine("{" + string.Join(", ", res1) + "}");

            List<string> name2 = new List<string> { "Tom", "Jerry", "Mike", "Tom", "Mike" };
            HashSet<string> res2 = FindSameName(name2);
            Console.WriteLine("{" + string.Join(", ", res2) + "}");
        }
    }
}
