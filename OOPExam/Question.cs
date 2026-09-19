using System;

namespace ExamSystem
{
   
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; protected set; }

        public Answer[] AnswerList { get; set; }
        public Answer RightAnswer { get; set; }

       
        protected Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
        }

        
        protected Question(string header, string body) : this(header, body, 1)
        {
        }

       
        public abstract bool CheckAnswer(Answer studentAnswer);

        
        public virtual object Clone()
        {
            
            Question clone = (Question)this.MemberwiseClone();

           
            clone.AnswerList = (Answer[])this.AnswerList.Clone();

            return clone;
        }

      
        public int CompareTo(Question other)
        {
            if (other == null) return 1; 
            return this.Mark.CompareTo(other.Mark);
        }

       
        public override string ToString()
        {
            return $"[{Header}] {Body} (Mark: {Mark})";
        }
    }
}
