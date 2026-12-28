using System;
using System.Collections.Generic;
using System.Text;

namespace GroupProject
{
    public class Person
    {
        private string name;
        private string fio;
        private DateTime data;
        public Person(string name, string fio, DateTime data)
        {
            this.name = name;
            this.fio = fio;
            this.data = data;
        }
        public Person() 
        {
            name = "Lina";
            fio = "Kovaleva";
            data = new DateTime(2000, 1, 22);
        }
        public string Name
        {
            get { return name; } 
            set 
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    name = value;
                }
                else
                {
                    throw new ArgumentException("Имя не может быть пустым!");
                }
            }
        }
        public string Fio
        {
            get { return fio; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    fio = value;
                }
                else
                {
                    throw new ArgumentException("Фамилия не может быть пустая!");
                }
            }
        }
        public DateTime Data
        {
            get { return data; }
            set
            {
                if (value != DateTime.MinValue &&                
           value.Year >= 1900 && value <= DateTime.Now && 
           value.Month >= 1 && value.Month <= 12 &&       
           value.Day >= 1 && value.Day <= DateTime.DaysInMonth(value.Year, value.Month)) 
                {
                    data = value;
                }
                else
                {
                    throw new ArgumentException("Некорректная дата рождения!");
                }
            }
        }
        public int Year
        {
            get { return data.Year; }
            set
            {
                if(value >= 1900 && value <= DateTime.Now.Year)
                {
                    data = new DateTime(value, data.Month, data.Day);
                }
                else
                {
                    throw new ArgumentException("Некорректный год рождения!");
                }
            }
        }
        public override string ToString()
        {
            return $"Имя: {name}\nФамилия: {fio}\nДата рождения: {data.ToShortDateString()}";
        }
        public virtual string ToShortString()
        {
            return $"Имя: {name}, Фамилия: {fio}";
        }
    }
}
