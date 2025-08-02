using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class Exam
    {
        private int Time { get; set; } // in minutes
        public int NumOfQues { get; set; }
        public Question[] Questions { get; set; }

        public Exam(int time, int numOfQues)
        {
            Time = time;
            NumOfQues = numOfQues;
        }

        public void ExamFunc()
        {

        }
    }
}
