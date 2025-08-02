using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam2
{
    internal class Answer
    {
        private int AnsId { get; set; }
        private string AnsText { get; set; }

        public Answer(int id, string text)
        {
            AnsId = id;
            AnsText = text;
        }

        public override string ToString()
        {
            return $"{AnsId}. {AnsText}";
        }

    }
}
