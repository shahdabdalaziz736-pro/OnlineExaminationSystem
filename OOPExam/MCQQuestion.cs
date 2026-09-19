using System;
using System.Linq;

namespace ExamSystem
{
  
    public class MCQQuestion : Question
    {
        public MCQQuestion(string header, string body, int mark, Answer[] choices, int rightAnswerId)
            : base(header, body, mark)
        {
            AnswerList = choices;

           
            RightAnswer = choices.FirstOrDefault(a => a.AnswerId == rightAnswerId);
        }

        public override bool CheckAnswer(Answer studentAnswer)
        {
            return studentAnswer != null && studentAnswer.AnswerId == RightAnswer.AnswerId;
        }

        public override string ToString()
        {
            return base.ToString() + " [MCQ]";
        }
    }
}
