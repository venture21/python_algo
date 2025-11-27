using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class Friend
    {
        // 친구 리스트에서 자신의 모든 친구를 찾는 알고리즘
        // 입력: 친구 관계 그래프 g, 모든 친구를 찾을 자신 start
        // 출력: 모든 친구의 이름
        public static void PrintAllFriends(Dictionary<string, List<string>> g, string start)
        {
            Queue<string> qu = new Queue<string>();       // 기억 장소1: 앞으로 처리해야 할 사람들을 큐에 저장
            HashSet<string> done = new HashSet<string>();  // 기억 장소2: 이미 큐에 추가한 사람들을 집합에 기록(중복 방지)

            qu.Enqueue(start);  // 자신을 큐에 넣고 시작
            done.Add(start);   // 집합에도 추가

            while (qu.Count > 0)           // 큐에 처리할 사람이 남아 있는 동안
            {
                string p = qu.Dequeue();   // 큐에서 처리 대상을 한 명 꺼내
                Console.WriteLine(p);        // 이름을 출력하고
                if (g.ContainsKey(p))
                {
                    foreach (string x in g[p])  // 그의 친구들 중에
                    {
                        if (!done.Contains(x))  // 아직 큐에 추가된 적이 없는 사람을
                        {
                            qu.Enqueue(x);   // 큐에 추가하고
                            done.Add(x);    // 집합에도 추가
                        }
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            Dictionary<string, List<string>> fr_info = new Dictionary<string, List<string>>
            {
                { "Summer", new List<string> { "John", "Justin", "Mike" } },
                { "John", new List<string> { "Summer", "Justin" } },
                { "Justin", new List<string> { "John", "Summer", "Mike", "May" } },
                { "Mike", new List<string> { "Summer", "Justin" } },
                { "May", new List<string> { "Justin", "Kim" } },
                { "Kim", new List<string> { "May" } },
                { "Tom", new List<string> { "Jerry" } },
                { "Jerry", new List<string> { "Tom" } }
            };

            PrintAllFriends(fr_info, "Summer");
            Console.WriteLine();
            PrintAllFriends(fr_info, "Jerry");
        }
    }
}
