using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace CSharp_sample
{
    class Compare
    {
        // 최대 수익 문제를 푸는 두 알고리즘의 계산 속도 비교하기
        // 최대 수익 문제를 O(n*n)과 O(n)으로 푸는 알고리즘을 각각 수행하여
        // 걸린 시간을 출력/비교함

        // 최대 수익: 느린 O(n*n) 알고리즘
        public static int MaxProfitSlow(List<int> prices)
        {
            int n = prices.Count;
            int max_profit = 0;

            for (int i = 0; i < n - 1; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    int profit = prices[j] - prices[i];
                    if (profit > max_profit)
                    {
                        max_profit = profit;
                    }
                }
            }

            return max_profit;
        }

        // 최대 수익: 빠른 O(n) 알고리즘
        public static int MaxProfitFast(List<int> prices)
        {
            int n = prices.Count;
            int max_profit = 0;
            int min_price = prices[0];

            for (int i = 1; i < n; i++)
            {
                int profit = prices[i] - min_price;
                if (profit > max_profit)
                {
                    max_profit = profit;
                }
                if (prices[i] < min_price)
                {
                    min_price = prices[i];
                }
            }

            return max_profit;
        }

        public static void Test(int n)
        {
            // 테스트 자료 만들기(5000부터 20000까지의 난수를 주가로 사용)
            List<int> a = new List<int>();
            Random rand = new Random();
            for (int i = 0; i < n; i++)
            {
                a.Add(rand.Next(5000, 20001));
            }

            // 느린 O(n*n) 알고리즘 테스트
            Stopwatch sw = new Stopwatch();
            sw.Start();
            int mps = MaxProfitSlow(a);  // 계산 수행
            sw.Stop();
            double time_slow = sw.Elapsed.TotalSeconds;

            // 빠른 O(n) 알고리즘 테스트
            sw.Restart();
            int mpf = MaxProfitFast(a);  // 계산 수행
            sw.Stop();
            double time_fast = sw.Elapsed.TotalSeconds;

            // 결과 출력: 계산 결과
            Console.WriteLine(n + " " + mps + " " + mpf);  // 입력 크기, 각각 알고리즘이 계산한 최대 수익 값(같아야 함)

            // 결과 출력: 계산 시간 비교
            double m = 0;  // 느린 알고리즘과 빠른 알고리즘의 수행 시간 비율을 저장할 변수
            if (time_fast > 0)  // 컴퓨터 환경에 따라 빠른 알고리즘 시간이 0으로 측정될 수 있음(이럴 때는 0을 출력)
            {
                m = time_slow / time_fast;  // 느린 알고리즘 시간 / 빠른 알고리즘 시간
            }
            // 입력 크기, 느린 알고리즘 수행 시간, 빠른 알고리즘 수행 시간, 느린 알고리즘 시간 / 빠른 알고리즘 시간
            Console.WriteLine($"{n} {time_slow:F5} {time_fast:F5} {m:F2}");
        }

        static void Main(string[] args)
        {
            Test(100);
            Test(10000);
            // Test(100000);  // 수행 시간이 오래 걸리므로 일단 주석 처리
        }
    }
}
