using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    public class MCQ : Question
    {
        public override void ShowQuestion()
        {
            Console.WriteLine($"{HeaderOfQuestion}: {BodyOfQuestion}");
            foreach (var ans in Answerlist)
            {
                Console.WriteLine(ans);
            }
        }
    }
}
