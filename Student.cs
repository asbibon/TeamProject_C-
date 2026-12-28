using System;
using System.Collections.Generic;
using System.Text;

namespace Групповой_проект
{
    public class Student
    {
        private Person _dataStudent;
        private Education _formOfStudy;
        private int _number;
        private List<Exam> _exams = new List<Exam>();

        public Student(Person dataStudent, Education formOfStudy, int number)
        {
            _dataStudent = dataStudent;
            _formOfStudy = formOfStudy;
            Number = number;
        }

        public Student()
        {
            _dataStudent = new Person();
            _formOfStudy = Education.Bachelor;
            _number = 101;
            _exams = new List<Exam>
            {
                new Exam()
            };
        }

        public int Number
        {
            get { return _number; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("число не может быть отрицательным");
                }
                _number = value;
            }
        }

        public Person DataStudent
        {
            get { return _dataStudent; }
            set { _dataStudent = value; }
        }

        public Education FormOfStudy
        {
            get { return _formOfStudy; }
            set { _formOfStudy = value; }
        }

        public List<Exam> Exams
        {
            get { return _exams; }
            set { _exams = value; }
        }

        public double AverageGrade
        {
            get
            {
                if (_exams == null || _exams.Count == 0)
                {
                    return 0.0;
                }
                double sum = 0.0;
                foreach (var item in _exams)
                {
                    sum += item.Mark;
                }
                return sum / _exams.Count;
            }
        }

        public void AddExams(params Exam[] exam)
        {
            if (exam == null || exam.Length == 0)
            {
                return;
            }
            if (_exams == null)
            {
                _exams = new List<Exam>();
            }
            _exams.AddRange(exam);
        }

        public virtual string ToShortString()
        {
            return $"Студент: {_dataStudent.ToShortString()}, Форма обучения: {_formOfStudy}, Группа: {_number}, Средний балл: {AverageGrade:F2}";
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Студент: {_dataStudent}");
            sb.AppendLine($"Форма обучения: {_formOfStudy}");
            sb.AppendLine($"Номер группы: {_number}");
            sb.AppendLine("Сданные экзамены:");

            if (_exams == null || _exams.Count == 0)
            {
                sb.AppendLine("Нет сданных экзаменов");
            }
            else
            {
                foreach (Exam exam in _exams)
                {
                    sb.AppendLine($"  - {exam}");
                }
            }
            return sb.ToString();
        }

        public bool this[Education index] => _formOfStudy == index;
    }
}
