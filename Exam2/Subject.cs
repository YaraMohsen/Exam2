using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class Subject
    {
        private int SubjectId { get; set; }
        private string SubjectName { get; set; }
        public Exam ExamSubject { get; set; }

        public Subject(int id, string name)
        {
            SubjectId = id;
            SubjectName = name;
        }

        public void CreateExam(Exam exam)
        {
            ExamSubject = exam;
        }

        public void StartExam()
        {
            Console.WriteLine($"Subject: {SubjectName}\nExam Time: {SubjectExam.Time} mins\n");
            ExamSubject.ExamFunc();
        }
    }
}
