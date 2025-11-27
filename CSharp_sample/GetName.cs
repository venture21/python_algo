using System;
using System.Collections.Generic;

namespace CSharp_sample
{
    class GetName
    {
        // 학생 번호에 해당하는 학생 이름 찾기
        // 입력: 학생 번호 리스트 s_no, 학생 이름 리스트 s_name, 찾는 학생 번호 find_no
        // 출력: 해당하는 학생 이름, 학생 이름이 없으면 물음표 "?"
        public static string GetStudentName(List<int> s_no, List<string> s_name, int find_no)
        {
            int n = s_no.Count;  // 입력 크기 n
            for (int i = 0; i < n; i++)
            {
                if (find_no == s_no[i]) // 학생 번호가 찾는 학생 번호와 같으면
                {
                    return s_name[i];   // 해당하는 학생 이름을 결과로 반환
                }
            }
            return "?";  // 자료를 다 뒤져서 못 찾았으면 물음표 반환
        }

        static void Main(string[] args)
        {
            List<int> sample_no = new List<int> { 39, 14, 67, 105 };
            List<string> sample_name = new List<string> { "Justin", "John", "Mike", "Summer" };
            Console.WriteLine(GetStudentName(sample_no, sample_name, 105));
            Console.WriteLine(GetStudentName(sample_no, sample_name, 777));
        }
    }
}
