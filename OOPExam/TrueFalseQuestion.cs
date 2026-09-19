using System;

namespace ExamSystem
{
    
    public class TrueFalseQuestion : Question
    {
      
        public TrueFalseQuestion(string header, string body, int mark, bool correctAnswerIsTrue)
            : base(header, body, mark)
        {
            AnswerList = new Answer[]
            {
                new Answer(1, "True"),
                new Answer(2, "False")
            };

            RightAnswer = correctAnswerIsTrue ? AnswerList[0] : AnswerList[1];
        }

        public override bool CheckAnswer(Answer studentAnswer)
        {
            return studentAnswer != null && studentAnswer.AnswerId == RightAnswer.AnswerId;
        }

        public override string ToString()
        {
            return base.ToString() + " [True/False]";
        }
    }
}
