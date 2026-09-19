using System;

namespace ExamSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Console.WriteLine("           Examination system");
            Console.WriteLine("------------------------------------------\n");

           
            Subject csharpSubject = new Subject(1, "C# Fundamentals");
            csharpSubject.CreateExam("Final", time: 40);

            // 3 easy questions
            Question q1 = new TrueFalseQuestion(
                header: "Q1",
                body: "C# is a statically typed language.",
                mark: 5,
                correctAnswerIsTrue: true);

            Question q2 = new TrueFalseQuestion(
                header: "Q2",
                body: "A struct is a reference type.",
                mark: 5,
                correctAnswerIsTrue: false);

            Answer[] q3Choices =
            {
                new Answer(1, "Stack"),
                new Answer(2, "Heap"),
                new Answer(3, "Register"),
                new Answer(4, "Cache")
            };
            Question q3 = new MCQQuestion(
                header: "Q3",
                body: "Reference type objects are stored on the ____.",
                mark: 5,
                choices: q3Choices,
                rightAnswerId: 2);

         // hard q
            Answer[] q4Choices =
            {
                new Answer(1, "override"),
                new Answer(2, "virtual"),
                new Answer(3, "abstract"),
                new Answer(4, "sealed")
            };
            Question q4 = new MCQQuestion(
                header: "Q4",
                body: "Which keyword must be used in the BASE class method before a derived class can override it?",
                mark: 15,
                choices: q4Choices,
                rightAnswerId: 2);

            csharpSubject.ExamOfSubject.AddQuestion(q1);
            csharpSubject.ExamOfSubject.AddQuestion(q2);
            csharpSubject.ExamOfSubject.AddQuestion(q3);
            csharpSubject.ExamOfSubject.AddQuestion(q4);

            Console.WriteLine(csharpSubject);
            Console.WriteLine(csharpSubject.ExamOfSubject);
            Console.WriteLine();

            csharpSubject.ExamOfSubject.ShowExam();

            Console.WriteLine("\n                That's the end of the exam. Best wishes, Shahd.\n");
          
        }
    }
}
