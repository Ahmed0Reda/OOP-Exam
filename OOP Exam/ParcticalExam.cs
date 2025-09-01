using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    public class ParcticalExam : Exam
    {
        public override void ShowExam()
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            foreach (var q in Questions)
            {
                q.ShowQuestion();
                Console.Write("Your Answer: ");
                string input = Console.ReadLine();
                Console.WriteLine($"Correct Answer: {q.RightAnswer.AnswerText}");
                Console.WriteLine();
            }

            sw.Stop();
            Console.WriteLine($"Time Taken: {sw.Elapsed.Minutes} min {sw.Elapsed.Seconds} sec");
        }
    }
}

