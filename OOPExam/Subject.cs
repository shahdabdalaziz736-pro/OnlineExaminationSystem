using System;

namespace ExamSystem
{
   
    public class Subject
    {
        public int SubjectId { get; set; }
        public string SubjectName { get; set; }
        public Exam ExamOfSubject { get; set; }

        public Subject(int subjectId, string subjectName)
        {
            SubjectId = subjectId;
            SubjectName = subjectName;
        }

       
        public void CreateExam(string examType, int time)
        {
            if (examType.Equals("Final", StringComparison.OrdinalIgnoreCase))
                ExamOfSubject = new FinalExam(time);
            else if (examType.Equals("Practical", StringComparison.OrdinalIgnoreCase))
                ExamOfSubject = new PracticalExam(time);
            else
                throw new ArgumentException("Exam type must be 'Final' or 'Practical'.");
        }

        public override string ToString()
        {
            return $"Subject: {SubjectName} (ID: {SubjectId})";
        }
    }
}
