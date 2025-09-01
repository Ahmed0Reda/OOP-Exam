using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam ExamOfSubject { get; set; }
        public Exam CreatExam()
        {
            Console.WriteLine("Enter exam type (1. Final, 2. Practical): ");
            int type = int.Parse(Console.ReadLine());

            Console.Write("Enter Exam Time (minutes): ");
            int time = int.Parse(Console.ReadLine());

            Console.Write("Enter number of questions: ");
            int numQ = int.Parse(Console.ReadLine());

            Exam exam = (type == 1) ? (Exam)new FinalExam() : new ParcticalExam();
            exam.TimeOfExam = time;
            exam.NumberOfQuestions = numQ;
            for (int i = 0; i < numQ; i++)
            {
                Console.WriteLine($"Enter type of Question {i + 1} (1. MCQ, 2. True/False): ");
                int qType = int.Parse(Console.ReadLine());

                Question q = (qType == 1) ? (Question)new MCQ() : new True_False();

                Console.Write("Enter Question Header: ");
                q.HeaderOfQuestion = Console.ReadLine();

                Console.Write("Enter Question Body: ");
                q.BodyOfQuestion = Console.ReadLine();

                Console.Write("Enter Question Mark: ");
                q.Mark = int.Parse(Console.ReadLine());

                if (q is MCQ)
                {
                    Console.Write("How many choices? ");
                    int choices = int.Parse(Console.ReadLine());

                    for (int j = 0; j < choices; j++)
                    {
                        Console.Write($"Enter choice {j + 1}: ");
                        string ansText = Console.ReadLine();
                        q.Answerlist.Add(new Answers { AnswerID = j + 1, AnswerText = ansText });
                    }

                    Console.Write("Enter Correct Answer ID: ");
                    int correctId = int.Parse(Console.ReadLine());
                    q.RightAnswer = q.Answerlist.Find(a => a.AnswerID == correctId);
                }
                else if (q is True_False)
                {
                    Console.Write("Enter Correct Answer (1. True, 2. False): ");
                    string correct = Console.ReadLine();
                    q.RightAnswer = (correct == "1") ?
                        new Answers { AnswerID = 1, AnswerText = "True" } :
                        new Answers { AnswerID = 2, AnswerText = "False" };
                }

                exam.Questions.Add(q);
            }

            return exam;

        }

                public override string ToString()
        {
            return $"Subject: {SubjectName} (ID={SubjectId})";
        }
    }
}
