using System;

namespace Exam2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Exam_Type;
            Subject ExamSubj=new Subject(1,"C#");
           
            Console.Write("Which type of exams you need ? [Final =1  or Practical= 2] ");
            Exam_Type=Convert.ToInt32(Console.ReadLine());

            Console.Write("Which type of exams you need ? [Final =1  or Practical= 2] ");
            Exam_Type = Convert.ToInt32(Console.ReadLine());

            if (Exam_Type == 1)
            {
                ExamSubj.CreateExam()
            }
            else if (Exam_Type == 2)
            {

            }
            else
            {
                Console.Write("Wrong type");
            }
        }
    }
}
