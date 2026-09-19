using System;

namespace ExamSystem
{
    public class FinalExam : Exam
    {
        public FinalExam(int time) : base(time)
        {
        }

      
        public override void ShowExam()
        {
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("               Final exam");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine($"Duration: {Time} minutes | Questions: {NumberOfQuestions}");
            Console.WriteLine("------------------------------------------\n");

            int totalGrade = 0;
            int studentGrade = 0;
            int questionNumber = 1;

            foreach (Question q in Questions)
            {
                Console.WriteLine($"Question {questionNumber} of {NumberOfQuestions}");
                Console.WriteLine(q);               
                foreach (Answer a in q.AnswerList)
                    Console.WriteLine("   " + a);     

                totalGrade += q.Mark;

                Console.Write("\nYour answer is : ");
                int chosenId = int.Parse(Console.ReadLine());

              
                Answer chosen = Array.Find(q.AnswerList, a => a.AnswerId == chosenId);
                bool isCorrect = q.CheckAnswer(chosen);

                if (isCorrect)
                    studentGrade += q.Mark;

                Console.WriteLine(isCorrect ? "Result: Correct " : "Result: Incorrect ");
                Console.WriteLine("------------------------------------------\n");

                questionNumber++;
            }

            Console.WriteLine($"Final grade: {studentGrade} / {totalGrade}");
            Console.WriteLine("-------------------------------------");
        }
    }
}
