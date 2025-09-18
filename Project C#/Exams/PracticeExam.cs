using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Exams
{
    public class PracticeExam : Exam
    {
        public PracticeExam(int time, int numberOfQuestions, Subject subject)
            : base(time, numberOfQuestions, subject) { }

        public override void ShowExam()
        {
            Console.WriteLine("=== Practice Exam ===");
            foreach (var item in QA_Dictionary)
            {
                Console.WriteLine(item.Key.Body);
                item.Key.Answers.ShowAnswers();
                Console.WriteLine($"Correct Answer: {item.Value.Text}\n");
            }
        }
    }
}
