namespace OOP_Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject sub = new Subject();
            Console.Write("Enter Subject Id: ");
            sub.SubjectId = int.Parse(Console.ReadLine());

            Console.Write("Enter Subject Name: ");
            sub.SubjectName = Console.ReadLine();

            sub.ExamOfSubject = sub.CreatExam();

            Console.Write("Do you want to start the exam? (yes/no): ");
            string start = Console.ReadLine();

            if (start.ToLower() == "yes")
            {
                sub.ExamOfSubject.ShowExam();
            }

            Console.WriteLine("Exam Finished!");
        }
    }
}
