using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class Maze
    {
        // 미로 찾기 프로그램(그래프 탐색)
        // 입력: 미로 정보 g, 출발점 start, 도착점 end
        // 출력: 미로를 나가기 위한 이동 경로는 문자열, 나갈 수 없는 미로면 물음표("?")
        public static string SolveMaze(Dictionary<string, List<string>> g, string start, string end)
        {
            Queue<string> qu = new Queue<string>();       // 기억 장소 1: 앞으로 처리해야 할 이동 경로를 큐에 저장
            HashSet<string> done = new HashSet<string>();  // 기억 장소 2: 이미 큐에 추가한 꼭짓점들을 집합에 기록(중복 방지)

            qu.Enqueue(start);  // 출발점을 큐에 넣고 시작
            done.Add(start);   // 집합에도 추가

            while (qu.Count > 0)           // 큐에 처리할 경로가 남아 있으면
            {
                string p = qu.Dequeue();   // 큐에서 처리 대상을 꺼냄
                string v = p.Substring(p.Length - 1);       // 큐에 저장된 이동 경로의 마지막 문자가 현재 처리해야 할 꼭짓점
                if (v == end)    // 처리해야 할 꼭짓점이 도착점이면(목적지 도착!)
                {
                    return p;    // 지금까지의 전체 이동 경로를 돌려주고 종료
                }
                if (g.ContainsKey(v))
                {
                    foreach (string x in g[v])  // 대상 꼭짓점에 연결된 꼭짓점들 중에
                    {
                        if (!done.Contains(x))     // 아직 큐에 추가된 적이 없는 꼭짓점을
                        {
                            qu.Enqueue(p + x);  // 이동 경로에 새 꼭짓점으로 추가하여 큐에 저장하고
                            done.Add(x);       // 집합에도 추가함
                        }
                    }
                }
            }

            // 탐색을 마칠 때까지 도착점이 나오지 않으면 나갈 수 없는 미로임
            return "?";
        }

        static void Main(string[] args)
        {
            Dictionary<string, List<string>> maze = new Dictionary<string, List<string>>
            {
                { "a", new List<string> { "e" } },
                { "b", new List<string> { "c", "f" } },
                { "c", new List<string> { "b", "d" } },
                { "d", new List<string> { "c" } },
                { "e", new List<string> { "a", "i" } },
                { "f", new List<string> { "b", "g", "j" } },
                { "g", new List<string> { "f", "h" } },
                { "h", new List<string> { "g", "l" } },
                { "i", new List<string> { "e", "m" } },
                { "j", new List<string> { "f", "k", "n" } },
                { "k", new List<string> { "j", "o" } },
                { "l", new List<string> { "h", "p" } },
                { "m", new List<string> { "i", "n" } },
                { "n", new List<string> { "m", "j" } },
                { "o", new List<string> { "k" } },
                { "p", new List<string> { "l" } }
            };

            Console.WriteLine(SolveMaze(maze, "a", "p"));
        }
    }
}
