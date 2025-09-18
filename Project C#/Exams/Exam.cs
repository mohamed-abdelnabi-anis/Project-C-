using Project_C_.Answers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Project_C_.Exams
{
    public abstract class Exam : ICloneable, IComparable<Exam>
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Dictionary<Question, Answer> QA_Dictionary { get; set; }
        public string Mode { get; set; }
        public Subject Subject { get; set; }

        public Exam(int time, int numberOfQuestions, Subject subject)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Subject = subject;
            QA_Dictionary = new Dictionary<Question, Answer>();
            Mode = "Queued";
        }

        public abstract void ShowExam();
        public object Clone()
        {
            return this.MemberwiseClone();
        }

        public int CompareTo(Exam other)
        {
            if (other == null) return 1;
            return this.Time.CompareTo(other.Time);
        }

        public override string ToString()
        {
            return $"Exam for {Subject.Name} - Time: {Time} minutes, Questions: {NumberOfQuestions}, Mode: {Mode}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Exam other)
            {
                return this.Time == other.Time &&
                       this.NumberOfQuestions == other.NumberOfQuestions &&
                       this.Subject.Name == other.Subject.Name;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Time, NumberOfQuestions, Subject?.Name);
        }
  
  
    }
}
