using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_EXAM
{
    using System;

    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, double mark)
            : base(header, body, mark)
        {
            Answers.Add(new Answer(1, "True"));
            Answers.Add(new Answer(2, "False"));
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
