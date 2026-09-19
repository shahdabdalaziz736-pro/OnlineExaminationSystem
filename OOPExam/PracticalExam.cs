using System;

namespace ExamSystem
{
    public class PracticalExam : Exam
    {
        public PracticalExam(int time) : base(time)
        {
        }

    
        public override void ShowExam()
        {
            Console.WriteLine("\n------------ Practical Exam ------------");
            Console.WriteLine($"Duration: {Time} minutes | Questions: {NumberOfQuestions}\n");

            foreach (Question q in Questions)
            {
                Console.WriteLine(q);
                foreach (Answer a in q.AnswerList)
                    Console.WriteLine("   " + a);
                Console.WriteLine();
            }

            Console.WriteLine("Exam finished. Correct answers were:");
            foreach (Question q in Questions)
                Console.WriteLine($" - {q.Header}: {q.RightAnswer}");
        }
    }
}
