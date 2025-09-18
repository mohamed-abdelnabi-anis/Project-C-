using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_C_.Questions
{
    public class QuestionList : List<Question>
    {
        private string logFile;

        public QuestionList(string fileName)
        {
            logFile = fileName;
        }

        public new void Add(Question question)
        {
            base.Add(question);

            using (StreamWriter writer = new StreamWriter(logFile, true))
            {
                writer.WriteLine(question.ToString());
            }
        }
    }
}
