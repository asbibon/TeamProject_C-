using System;
using System.Collections.Generic;
using System.Text;

namespace Групповой_проект
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("БАЗОВАЯ ДЕМОНСТРАЦИЯ КЛАССА STUDENT");
            Student baseStudent = new Student();
            Console.WriteLine("Краткая информация (конструктор по умолчанию):");
            Console.WriteLine(baseStudent.ToShortString());

            Console.WriteLine("\nПроверка индексатора:");
            Console.WriteLine($"Specialist: {baseStudent[Education.Specialist]}");
            Console.WriteLine($"Bachelor: {baseStudent[Education.Bachelor]}");
            Console.WriteLine($"SecondEducation: {baseStudent[Education.SecondEducation]}");

            baseStudent.DataStudent = new Person("Алексей", "Смирнов", new DateTime(2002, 5, 14));
            baseStudent.FormOfStudy = Education.Specialist;
            baseStudent.Number = 517;
            baseStudent.Exams = new List<Exam>
            {
                new Exam("Математика", 8, new DateTime(2025, 1, 15))
            };
            Console.WriteLine("\nПосле присвоения значений свойствам:");
            Console.WriteLine(baseStudent.ToString());

            baseStudent.AddExams(
                new Exam("Базы данных", 9, new DateTime(2025, 1, 20)),
                new Exam("Сети", 10, new DateTime(2025, 1, 24))
            );
            Console.WriteLine("После добавления экзаменов через AddExams:");
            Console.WriteLine(baseStudent.ToString());


            // =========================================================================
            // ЧАСТЬ 2. ВЫПОЛНЕНИЕ ЗАДАНИЙ 1–10 (ВАРИАНТ 1)
            // =========================================================================
            Console.WriteLine("==========================================");
            Console.WriteLine("           ЗАДАНИЯ ВАРИАНТА 1             ");
            Console.WriteLine("==========================================");

            // Задание 1
            Console.WriteLine("\n--- Задание 1 ---");
            Person pDefault = new Person();
            Person pEkaterina = new Person("Екатерина", "Иванова", new DateTime(1998, 5, 12));
            Console.WriteLine("По умолчанию (полная):\n" + pDefault.ToString());
            Console.WriteLine("По умолчанию (краткая): " + pDefault.ToShortString());
            Console.WriteLine("Екатерина (полная):\n" + pEkaterina.ToString());
            Console.WriteLine("Екатерина (краткая): " + pEkaterina.ToShortString());

            // Задание 2
            Console.WriteLine("\n--- Задание 2 ---");
            Person pAnna = new Person("Анна", "Сидорова", new DateTime(2000, 3, 15));
            Console.WriteLine("До изменения года:\n" + pAnna.ToString());
            pAnna.Year = 1999;
            Console.WriteLine("После изменения года:\n" + pAnna.ToString());

            // Задание 3
            Console.WriteLine("\n--- Задание 3 ---");
            Exam exam1 = new Exam("ООП", 9, new DateTime(2025, 1, 20));
            Console.WriteLine("До изменения:\n" + exam1.ToString());
            exam1.Subject = "Информационная безопасность";
            exam1.Mark = 10;
            exam1.DateExam = new DateTime(2025, 1, 25);
            Console.WriteLine("После изменения:\n" + exam1.ToString());

            // Задание 4
            Console.WriteLine("\n--- Задание 4 ---");
            Student st4 = new Student(
                new Person("Екатерина", "Смирнова", new DateTime(2001, 10, 5)),
                Education.Specialist,
                101
            );
            Console.WriteLine("До изменения: " + st4.ToShortString());
            st4.FormOfStudy = Education.Bachelor;
            st4.Number = 202;
            Console.WriteLine("После изменения: " + st4.ToShortString());

            // Задание 5
            Console.WriteLine("\n--- Задание 5 ---");
            Student st5 = new Student(
                new Person("Иван", "Петров", new DateTime(2002, 6, 10)),
                Education.Bachelor,
                202
            );
            Console.WriteLine($"Specialist -> {st5[Education.Specialist]}");
            Console.WriteLine($"Bachelor -> {st5[Education.Bachelor]}");
            Console.WriteLine($"SecondEducation -> {st5[Education.SecondEducation]}");

            // Задание 6
            Console.WriteLine("\n--- Задание 6 ---");
            Student st6 = new Student();
            st6.DataStudent = new Person("Мария", "Кузнецова", new DateTime(2000, 3, 14));
            st6.FormOfStudy = Education.Bachelor;
            st6.Number = 305;
            st6.Exams = new List<Exam>
            {
                new Exam("Базы данных", 7, new DateTime(2025, 2, 10)),
                new Exam("Сети", 8, new DateTime(2025, 2, 12))
            };
            Console.WriteLine(st6.ToString());

            // Задание 7
            Console.WriteLine("--- Задание 7 ---");
            Student st7 = new Student(
                new Person("Екатерина", "Орлова", new DateTime(1999, 7, 1)),
                Education.SecondEducation,
                42
            );
            st7.AddExams(
                new Exam("ООП", 9, new DateTime(2025, 1, 18)),
                new Exam("Право ИБ", 10, new DateTime(2025, 1, 21))
            );
            Console.WriteLine(st7.ToString());

            // Задание 8
            Console.WriteLine("--- Задание 8 ---");
            Student st8 = new Student(
                new Person("Анна", "Лебедева", new DateTime(2001, 2, 2)),
                Education.Bachelor,
                123
            );
            st8.AddExams(
                new Exam("АиП", 6, DateTime.Today),
                new Exam("Алгебра", 8, DateTime.Today.AddDays(-1)),
                new Exam("Физика", 7, DateTime.Today.AddDays(-2))
            );
            Console.WriteLine(st8.ToShortString());

            // Задание 9
            Console.WriteLine("\n--- Задание 9 ---");
            Student st9 = new Student(
                new Person("Екатерина", "Павлова", new DateTime(2002, 11, 3)),
                Education.Specialist,
                221
            );
            Console.WriteLine(st9.ToShortString());
            Console.WriteLine($"Specialist -> {st9[Education.Specialist]}, Bachelor -> {st9[Education.Bachelor]}, SecondEducation -> {st9[Education.SecondEducation]}");

            st9.FormOfStudy = Education.Bachelor;
            st9.Number = 333;
            st9.AddExams(new Exam("Проектирование ПО", 9, new DateTime(2025, 2, 22)));
            Console.WriteLine("\nПосле первого обновления:");
            Console.WriteLine(st9.ToString());

            st9.AddExams(
                new Exam("Теория вычислительных процессов", 8, new DateTime(2025, 2, 25)),
                new Exam("ИБ и право", 10, new DateTime(2025, 2, 27))
            );
            Console.WriteLine("После добавления ещё двух экзаменов:");
            Console.WriteLine(st9.ToString());

            // Задание 10
            Console.WriteLine("--- Задание 10 (Сортировка по убыванию среднего балла) ---");
            Student[] students = new Student[3];

            students[0] = new Student(new Person("Анна", "Лебедева", new DateTime(2001, 2, 2)), Education.Bachelor, 101);
            students[0].AddExams(
                new Exam("ООП", 8, DateTime.Today),
                new Exam("Алгоритмы", 9, DateTime.Today.AddDays(-1))
            );

            students[1] = new Student(new Person("Борис", "Михайлов", new DateTime(2000, 3, 3)), Education.Specialist, 102);
            students[1].AddExams(
                new Exam("Сети", 7, DateTime.Today)
            );

            students[2] = new Student(new Person("Екатерина", "Соловьёва", new DateTime(1999, 4, 4)), Education.SecondEducation, 103);
            students[2].AddExams(
                new Exam("ИБ", 10, DateTime.Today),
                new Exam("Право", 10, DateTime.Today.AddDays(-2)),
                new Exam("Архитектура ПО", 9, DateTime.Today.AddDays(-3))
            );

            // Сортировка массива по убыванию AverageGrade без использования LINQ
            Array.Sort(students, (s1, s2) => s2.AverageGrade.CompareTo(s1.AverageGrade));

            foreach (Student st in students)
            {
                Console.WriteLine(st.ToShortString());
            }


            // =========================================================================
            // ЧАСТЬ 3. СРАВНЕНИЕ ВРЕМЕНИ РАБОТЫ С МАССИВАМИ EXAM
            // =========================================================================
            Console.WriteLine("\n==========================================");
            Console.WriteLine("  СРАВНЕНИЕ ПРОИЗВОДИТЕЛЬНОСТИ МАССИВОВ   ");
            Console.WriteLine("==========================================");
            Console.WriteLine("Введите число строк и столбцов (например: 2000 2000 или 2000,2000).");
            Console.WriteLine("Доступные разделители: пробел, запятая, точка с запятой, двоеточие:");

            string input = Console.ReadLine();
            char[] separators = new char[] { ' ', ',', ';', ':' };
            string[] parts = input.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            int nrow = int.Parse(parts[0]);
            int ncolumn = int.Parse(parts[1]);
            int totalElements = nrow * ncolumn;

            // 1. Создание и заполнение одномерного массива
            Exam[] oneDimArray = new Exam[totalElements];
            for (int i = 0; i < totalElements; i++)
            {
                oneDimArray[i] = new Exam();
            }
            // 2. Создание и заполнение двумерного прямоугольного массива
            Exam[,] rectArray = new Exam[nrow, ncolumn];
            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    rectArray[i, j] = new Exam();
                }
            }
            // 3. Создание и заполнение двумерного ступенчатого массива
            Exam[][] jaggedArray = new Exam[nrow][];
            for (int i = 0; i < nrow; i++)
            {
                jaggedArray[i] = new Exam[ncolumn];
                for (int j = 0; j < ncolumn; j++)
                {
                    jaggedArray[i][j] = new Exam();
                }
            }
            // Замер 1: Одномерный массив
            int start1 = Environment.TickCount;
            for (int i = 0; i < totalElements; i++)
            {
                oneDimArray[i].Mark = 10;
            }
            int time1 = Environment.TickCount - start1;
            // Замер 2: Двумерный прямоугольный массив
            int start2 = Environment.TickCount;
            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    rectArray[i, j].Mark = 10;
                }
            }
            int time2 = Environment.TickCount - start2;
            // Замер 3: Двумерный ступенчатый массив
            int start3 = Environment.TickCount;
            for (int i = 0; i < nrow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    jaggedArray[i][j].Mark = 10;
                }
            }
            int time3 = Environment.TickCount - start3;
            Console.WriteLine($"\nРезультаты для nrow = {nrow}, ncolumn = {ncolumn} (всего элементов: {totalElements}):");
            Console.WriteLine($"Одномерный массив:              {time1} мс");
            Console.WriteLine($"Двумерный прямоугольный массив: {time2} мс");
            Console.WriteLine($"Двумерный ступенчатый массив:   {time3} мс");
        }
    }
}