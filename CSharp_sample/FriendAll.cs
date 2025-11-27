using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class FriendAll
    {
        // 친구 리스트에서 자신의 모든 친구를 찾고 친구들의 친밀도를 계산하는 알고리즘
        // 입력: 친구 관계 그래프 g, 모든 친구를 찾을 자신 start
        // 출력: 모든 친구의 이름과 자신과의 친밀도
        public static void PrintAllFriends(Dictionary<string, List<string>> g, string start)
        {
            Queue<Tuple<string, int>> qu = new Queue<Tuple<string, int>>();       // 기억 장소 1: 앞으로 처리해야 할 (사람 이름, 친밀도) 튜플을 큐에 저장
            HashSet<string> done = new HashSet<string>();  // 기억 장소 2: 이미 큐에 추가한 사람을 집합에 기록(중복 방지)

            qu.Enqueue(new Tuple<string, int>(start, 0));  // (사람 이름, 친밀도) 정보를 하나의 튜플로 묶어 처리(자기 자신 친밀도: 0)
            done.Add(start);        // 집합에도 추가

            while (qu.Count > 0)               // 큐에 처리할 사람이 남아 있는 동안
            {
                Tuple<string, int> p = qu.Dequeue();  // 큐에서 (사람 이름, 친밀도) 정보를 p와 d로 각각 꺼냄
                Console.WriteLine(p.Item1 + " " + p.Item2);         // 사람 이름과 친밀도를 출력
                
                if (g.ContainsKey(p.Item1))
                {
                    foreach (string x in g[p.Item1])      // 친구들 중에
                    {
                        if (!done.Contains(x))          // 아직 큐에 추가된 적이 없는 사람을
                        {
                            qu.Enqueue(new Tuple<string, int>(x, p.Item2 + 1));  // 친밀도를 1 증가시켜 큐에 추가하고
                            done.Add(x);            // 집합에도 추가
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
