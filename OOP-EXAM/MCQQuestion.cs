using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_EXAM
{
    using System;
    using System.Collections.Generic;

    public class MCQQuestion : Question
    {
        public MCQQuestion(string header, string body, double mark, List<Answer> answers, int rightAnswerId)
            : base(header, body, mark)
        {
            Answers = answers;
            RightAnswerId = rightAnswerId;
        }

        public override void Display()
        {
            Console.WriteLine($"{Header} - {Mark} Marks");
            Console.WriteLine(Body);
            foreach (var ans in Answers)
                Console.WriteLine(ans);
        }
    }


}
