using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Answers
{
    public class AnswerList : List<Answer>
    {
        public void ShowAnswers()
        {
            for (int i = 0; i < this.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {this[i].Text}");
            }
        }
    }
}
