using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class SameNameDict
    {
        // 두 번 이상 나온 이름 찾기
        // 입력: 이름이 n개 들어 있는 리스트
        // 출력: n개의 이름 중 반복되는 이름의 집합
        public static HashSet<string> FindSameName(List<string> a)
        {
            // 1단계: 각 이름의 등장 횟수를 딕셔너리로 만듦
            Dictionary<string, int> name_dict = new Dictionary<string, int>();
            foreach (string name in a)  // 리스트 a에 있는 자료들을 차례로 반복
            {
                if (name_dict.ContainsKey(name))     // 이름이 name_dict에 있으면
                {
                    name_dict[name] += 1;  // 등장 횟수를 1 증가
                }
                else                     // 새 이름이면
                {
                    name_dict[name] = 1;   // 등장 횟수를 1로 저장
                }
            }

            // 2단계: 만들어진 딕셔너리에서 등장 횟수가 2 이상인 것을 결과에 추가
            HashSet<string> result = new HashSet<string>();  // 결괏값을 저장할 빈 집합
            foreach (string name in name_dict.Keys)  // 딕셔너리 name_dict에 있는 자료들을 차례로 반복
            {
                if (name_dict[name] >= 2)
                {
                    result.Add(name);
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
