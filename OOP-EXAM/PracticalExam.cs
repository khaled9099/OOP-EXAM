using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_EXAM
{
    using System;

    public class PracticalExam : Exam
    {
        public PracticalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions) { }

        public override void ShowExam()
        {
            foreach (var q in Questions)
            {
                q.Display();
                Console.Write("Your answer: ");
                int ans = int.Parse(Console.ReadLine());
                Console.WriteLine($"Correct answer is: {q.RightAnswerId}");
            }
        }
    }


}
