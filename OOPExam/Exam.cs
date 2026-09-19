using System;
using System.Collections.Generic;

namespace ExamSystem
{
   
    public abstract class Exam
    {
        public int Time { get; set; }
        public List<Question> Questions { get; set; }

        public int NumberOfQuestions => Questions.Count;

        protected Exam(int time)
        {
            Time = time;
            Questions = new List<Question>();
        }

        public void AddQuestion(Question q)
        {
            Questions.Add(q);
        }

        public abstract void ShowExam();

        public override string ToString()
        {
            return $"Exam - Duration: {Time} min, Questions: {NumberOfQuestions}";
        }
    }
}
