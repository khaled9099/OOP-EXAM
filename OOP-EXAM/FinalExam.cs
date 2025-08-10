using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_EXAM
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;

    public class FinalExam : Exam
    {
        public FinalExam(int time, int numberOfQuestions) : base(time, numberOfQuestions) { }

        public override void ShowExam()
        {
            double totalMarks = 0;
            var summary = new List<string>();
            var timer = Stopwatch.StartNew();

            foreach (var q in Questions)
            {
                q.Display();
                Console.Write("Your answer: ");
                int ans = int.Parse(Console.ReadLine());

                if (ans == q.RightAnswerId)
                    totalMarks += q.Mark;

                // Store summary with question text and answers
                summary.Add(
                    $"Question: {q.Body}\n" +
                    $"Your Answer => {q.Answers[ans - 1].AnswerText}\n" +
                    $"Correct Answer => {q.Answers[q.RightAnswerId - 1].AnswerText}\n"
                );
            }

            timer.Stop();

            Console.Clear();
            foreach (var line in summary)
            {
                Console.WriteLine(line);
            }

            Console.WriteLine($"Your Grade is {totalMarks} from {Questions.Count * Questions[0].Mark}");
            Console.WriteLine($"Time = {timer.Elapsed}");
            Console.WriteLine("\nThank you");
        }
    }

}