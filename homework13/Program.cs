using static Program;

delegate void ScoreInfo(Student student);

class Program
{
    public class Student
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime Birthday { get; set; }
        public float Score { get; set; }

        public Student(string name, string surname, DateTime birthday, float score)
        {
            Name = name;
            Surname = surname;
            Birthday = birthday;
            Score = score;
        }

        public Student()
        {
            Name = "No name";
            Surname = "No Surname";
            Birthday = new DateTime();
            Score = 0;
        }

        public override string ToString() => $@"Name:{Name}
Surname:{Surname}
Birthday:{Birthday.ToShortDateString()}
Score:{Score}";
    }

    public class ScoreFunctor
    {
        public float Sum { get; set; }
        public int Count { get; set; }
        public float Min { get; set; }
        public float Max { get; set; }

        public void Collect(Student student)
        {
            Count++;
            Sum += student.Score;

            if (student.Score < Min)
            {
                Min = student.Score;
            }
            if (student.Score > Max)
            {
                Max = student.Score;
            }
        }

        public (float Average, float Max, float Min) Call(List<Student> students)
        {
            Sum = 0;
            Count = 0;
            Min = float.MaxValue;
            Max = float.MinValue;

            ScoreInfo si = Collect;
            students.ForEach(s => si(s));

            return (Sum / Count, Max, Min);
        }
    }

    static void Main(string[] args)
    {
        List<Student> students = new List<Student>()
            {
                new Student("Nazim","Nazimli",new DateTime(1997,4,3),5),
                new Student("Nazim", "Nazimli", new DateTime(1997, 4, 3), 5),
                new Student("Elvin", "Memmedov", new DateTime(1998, 7, 12), 4),
                new Student("Rashad", "Aliyev", new DateTime(1996, 2, 21), 3),
                new Student("Nigar", "Hasanova", new DateTime(2000, 5, 15), 5),
                new Student("Aysel", "Huseynova", new DateTime(1999, 9, 8), 4),
                new Student("Orxan", "Quliyev", new DateTime(1997, 11, 23), 3),
                new Student("Murad", "Ibrahimov", new DateTime(1995, 6, 17), 5),
                new Student("Leyla", "Mammadova", new DateTime(2001, 3, 29), 4),
                new Student("Kamran", "Ismayilov", new DateTime(1998, 8, 14), 2),
                new Student("Gunel", "Abdullayeva", new DateTime(1999, 12, 5), 5),
                new Student("Tural", "Hasanov", new DateTime(1996, 4, 19), 3),
                new Student("Amin", "Rustamov", new DateTime(2000, 10, 11), 4),
                new Student("Samir", "Karimov", new DateTime(1997, 1, 26), 5),
                new Student("Lala", "Jafarova", new DateTime(2002, 6, 9), 3),
                new Student("Farid", "Suleymanov", new DateTime(1995, 9, 30), 4),
                new Student("Aygun", "Mammadli", new DateTime(1998, 12, 16), 2),
                new Student("Rauf", "Tagiyev", new DateTime(1999, 7, 4), 5),
                new Student("Sevda", "Aliyeva", new DateTime(2001, 2, 18), 4),
                new Student("Emin", "Veliyev", new DateTime(1996, 5, 22), 3),
                new Student("Emin", "Veliyev", new DateTime(1996, 5, 22), 3),
                new Student("Zaur", "Babayev", new DateTime(1997, 10, 7), 1),
                new Student("Zaur", "Babayev", new DateTime(1997, 10, 7), 1)
            };

        ScoreFunctor functor = new ScoreFunctor();
        var result = functor.Call(students);

        Console.WriteLine("Average score: " + result.Average);
        Console.WriteLine("Max score: " + result.Max);
        Console.WriteLine("Min score: " + result.Min);
    }
}