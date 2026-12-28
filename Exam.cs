using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Групповой_проект
{
    public enum Education
    {
        Specialist,
        Bachelor,
        SecondEducation
    }
    public class Exam
    {
        private string subject;
        private int mark;
        private DateTime dateExam;
        public string Subject
        {
            get { return subject; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    subject = value;
                }
                else
                {
                    throw new ArgumentException("Название предмета не может быть пустым!");
                }
            }
        }
        public int Mark
        {
            get { return mark; }
            set
            {
                if (value > 0 && value < 11)
                {
                    mark = value;
                }
                else
                {
                    throw new ArgumentException("Оценка не может быть меньше 1 или больше 10!");
                }
            }
        }
        public DateTime DateExam
        {
            get { return dateExam; }
            set
            {
                if (value != DateTime.MinValue)
                {
                    dateExam = value;
                }
                else
                {
                    throw new ArgumentException("Дата экзамена не может быть пустой!");
                }
            }
        }
        public Exam(string Subject, int Mark, DateTime DateExam)
        {
            subject = Subject;
            mark = Mark;
            dateExam = DateExam;
        }
        public Exam()
        {
            Subject = "UPP";
            Mark = 8;
            DateExam = new DateTime(2026, 12, 16);
        }
        public override string ToString()
        {
            return $"Название предмета: {Subject}\nОценка: {Mark}\nДата экзамена: {DateExam.ToShortDateString()}";
        }

    }
}