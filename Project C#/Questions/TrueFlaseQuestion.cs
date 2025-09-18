using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_
{
    
        public class TrueFalseQuestion : Question
        {
            public TrueFalseQuestion(string header, string body, int marks)
                : base(header, body, marks) { }

            public override void ShowQuestion()
            {
                Console.WriteLine($"{Header}\n{Body}\n1. True\n2. False");
            }
        
    }
}
