using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    internal class FinalExam : Exam
    {
        public override void ShowExam()
        {
            int totalGrade = 0;
            int studentGrade = 0;

            Stopwatch sw = new Stopwatch();
            sw.Start();

            foreach (var q in Questions)
            {
                q.ShowQuestion();
                Console.Write("Your Answer: ");
                string input = Console.ReadLine();

                Answers chosen = null;

                if (q is MCQ)
                {
                    if (int.TryParse(input, out int ansId))
                    {
                        chosen = q.Answerlist.Find(a => a.AnswerID == ansId);
                    }
                }
                else if (q is True_False)
                {
                    if (input == "1")
                        chosen = new Answers { AnswerID = 1, AnswerText = "True" };
                    else if (input == "2")
                        chosen = new Answers { AnswerID = 2, AnswerText = "False" };
                }

                if (chosen != null && chosen.AnswerText == q.RightAnswer.AnswerText)
                {
                    studentGrade += q.Mark;
                }

                totalGrade += q.Mark;
                Console.WriteLine($"Correct Answer: {q.RightAnswer.AnswerText}");
                Console.WriteLine();
            }

            sw.Stop();
            Console.WriteLine($"Your Grade: {studentGrade}/{totalGrade}");
            Console.WriteLine($"Time Taken: {sw.Elapsed.Minutes} min {sw.Elapsed.Seconds} sec");
        }
    }
}
