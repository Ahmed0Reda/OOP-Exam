using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    public abstract class Question 
    {
        public string HeaderOfQuestion { get; set; }
        public string BodyOfQuestion { get; set; }
        public int Mark {  get; set; }

        public List<Answers> Answerlist { get; set; } = new List<Answers>();   
        public Answers RightAnswer { get; set; }
        public abstract void ShowQuestion();

    }
}
