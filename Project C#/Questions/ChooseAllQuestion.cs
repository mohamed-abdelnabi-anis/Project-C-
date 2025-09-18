using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Questions
{
    public class ChooseAllQuestion : Question
    {
        public string[] Choices { get; set; }

        public ChooseAllQuestion(string header, string body, int marks, string[] choices)
            : base(header, body, marks)
        {
            Choices = choices;
        }

        public override void ShowQuestion()
        {
            Console.WriteLine($"{Header}\n{Body}");
            for (int i = 0; i < Choices.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Choices[i]}");
            }
            Console.WriteLine($"(Choose all that apply)\nMarks: {Marks}");
        }
    }
}
