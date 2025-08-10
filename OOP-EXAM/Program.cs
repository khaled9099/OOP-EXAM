using OOP_EXAM;
using System;
using System.Collections.Generic;

public class Program
{
    public static void Main()
    {
        Console.Write("Enter Subject ID: ");
        int subId = int.Parse(Console.ReadLine());

        Console.Write("Enter Subject Name: ");
        string subName = Console.ReadLine();

        Subject subject = new Subject(subId, subName);

        Console.WriteLine("\nChoose Exam Type:");
        Console.WriteLine("1. Final Exam");
        Console.WriteLine("2. Practical Exam");
        Console.Write("Your choice: ");
        int examType = int.Parse(Console.ReadLine());

        Console.Write("Enter Exam Time in minutes: ");
        int time = int.Parse(Console.ReadLine());

        Console.Write("Enter Number of Questions: ");
        int numQuestions = int.Parse(Console.ReadLine());

        Exam exam;
        if (examType == 1)
            exam = new FinalExam(time, numQuestions);
        else
            exam = new PracticalExam(time, numQuestions);

       
        for (int i = 0; i < numQuestions; i++)
        {
            Console.WriteLine($"\nCreating Question {i + 1}");
            Console.WriteLine("1. True/False");
            Console.WriteLine("2. MCQ");
            Console.Write("Select question type: ");
            int qType = int.Parse(Console.ReadLine());

            Console.Write("Enter Question Header: ");
            string header = Console.ReadLine();

            Console.Write("Enter Question Body: ");
            string body = Console.ReadLine();

            Console.Write("Enter Question Mark: ");
            double mark = double.Parse(Console.ReadLine());

            if (qType == 1) // True/False
            {
                var tf = new TrueFalseQuestion(header, body, mark);
                Console.Write("Enter Right Answer (1=True, 2=False): ");
                tf.RightAnswerId = int.Parse(Console.ReadLine());
                exam.Questions.Add(tf);
            }
            else // MCQ
            {
                var answers = new List<Answer>();
                for (int a = 1; a <= 3; a++)
                {
                    Console.Write($"Enter Answer {a}: ");
                    answers.Add(new Answer(a, Console.ReadLine()));
                }

                Console.Write("Enter Right Answer number: ");
                int rightAns = int.Parse(Console.ReadLine());

                var mcq = new MCQQuestion(header, body, mark, answers, rightAns);
                exam.Questions.Add(mcq);
            }
        }

        subject.CreateExam(exam);

        Console.Write("\nDo you want to start the exam? (yes/no): ");
        string startChoice = Console.ReadLine().Trim().ToLower();

        if (startChoice == "yes" || startChoice == "y")
        {
            Console.WriteLine("\nExam starting...\n");
            subject.SubjectExam.ShowExam();
        }
        else
        {
            Console.WriteLine("\nExam creation completed. Exiting without starting the exam.");
        }
    }
}
