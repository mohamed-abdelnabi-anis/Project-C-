using Project_C_.Answers;
using Project_C_.Exams;
using Project_C_.Questions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_
{
    internal class Program
    {
        static void Main(string[] args)
        {
           

            Subject math = new Subject("Mathematics", "MATH101");

         
            PracticeExam practiceExam = new PracticeExam(30, 2, math);

            
            TrueFalseQuestion q1 = new TrueFalseQuestion("Q1", "2*2 = 4 ?", 5);
            q1.Answers.Add(new Answer("True", true));
            q1.Answers.Add(new Answer("False", false));
            practiceExam.QA_Dictionary.Add(q1, q1.Answers[0]); 
           

            ChooseOneQuestion q2 = new ChooseOneQuestion("Q2", "Capital of France?", 5,
                new string[] { "Berlin", "Paris", "Rome" });
            q2.Answers.Add(new Answer("Berlin", false));
            q2.Answers.Add(new Answer("Paris", true));
            q2.Answers.Add(new Answer("Rome", false));
            practiceExam.QA_Dictionary.Add(q2, q2.Answers[1]); 

            
            practiceExam.ShowExam();


            FinalExam finalExam = new FinalExam(60, 2, math);


            finalExam.QA_Dictionary.Add(q1, q1.Answers[0]);
            finalExam.QA_Dictionary.Add(q2, q2.Answers[1]);

        
            finalExam.ShowExam();

            Console.WriteLine("\nProgram finished successfully!");
        }
    }
}
   