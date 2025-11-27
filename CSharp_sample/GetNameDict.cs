using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class GetNameDict
    {
        // 학생 번호에 해당하는 학생 이름 찾기(dict 이용)
        // 입력: 학생 명부 딕셔너리 s_info, 찾는 학생 번호 find_no
        // 출력: 해당하는 학생 이름, 해당하는 학생 번호가 없으면 물음표 "?"
        public static string GetName(Dictionary<int, string> s_info, int find_no)
        {
            if (s_info.ContainsKey(find_no))
            {
                return s_info[find_no];
            }
            else
            {
                return "?";  // 해당하는 번호가 없으면 물음표 
            }
        }

        static void Main(string[] args)
        {
            Dictionary<int, string> sample_info = new Dictionary<int, string>
            {
                { 39, "Justin" },
                { 14, "John" },
                { 67, "Mike" },
                { 105, "Summer" }
            };

            Console.WriteLine(GetName(sample_info, 105));
            Console.WriteLine(GetName(sample_info, 777));
        }
    }
}
