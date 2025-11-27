using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class BFS
    {
        // 그래프 탐색: 너비 우선 탐색
        // 입력: 그래프 g, 탐색 시작점 start
        // 출력: start에서 출발해 연결된 꼭짓점들을 출력
        public static void BfsSearch(Dictionary<int, List<int>> g, int start)
        {
            Queue<int> qu = new Queue<int>(); // 기억 장소 1: 앞으로 처리해야 할 꼭짓점을 큐에 저장
            HashSet<int> done = new HashSet<int>(); // 기억 장소 2: 이미 큐에 추가한 꼭짓점들을 집합에 기록(중복 방지)

            qu.Enqueue(start); // 시작점을 큐에 넣고 시작
            done.Add(start);   // 집합에도 추가

            while (qu.Count > 0)           // 큐에 처리할 꼭짓점이 남아있으면
            {
                int p = qu.Dequeue();      // 큐에서 처리 대상을 꺼내어
                Console.WriteLine(p);      // 꼭짓점 이름을 출력하고
                
                if (g.ContainsKey(p))
                {
                    foreach (int x in g[p])    // 대상 꼭짓점에 연결된 꼭짓점들 중에
                    {
                        if (!done.Contains(x)) // 아직 큐에 추가된 적이 없는 꼭짓점들을
                        {
                            qu.Enqueue(x);     // 큐에 추가하고
                            done.Add(x);       // 집합에도 추가
                        }
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            // 그래프 정보
            Dictionary<int, List<int>> g = new Dictionary<int, List<int>>
            {
                { 1, new List<int> { 2, 3 } },
                { 2, new List<int> { 1, 4, 5 } },
                { 3, new List<int> { 1 } },
                { 4, new List<int> { 2 } },
                { 5, new List<int> { 2 } }
            };

            BfsSearch(g, 1);
        }
    }
}
