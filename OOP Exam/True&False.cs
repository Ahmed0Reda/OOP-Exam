using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Exam
{
    public class True_False : Question
    {
        public override void ShowQuestion()
        {
            Console.WriteLine($"{HeaderOfQuestion}: {BodyOfQuestion}");
            Console.WriteLine("1. True");
            Console.WriteLine("2. False");
        }
    }
}
