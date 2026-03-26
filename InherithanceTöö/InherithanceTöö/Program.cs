namespace InherithanceTöö
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("InherithanceTöö RÜHM 2");

            Student student = new Student();
            Student student2 = new Student();

            student2.HairColor = "Green";
            student2.Age = 16;

            Teacher teacher = new Teacher();
            Teacher teacher2 = new Teacher();

            teacher2.HairColor = "Blue";
            teacher2.Age = 40;

            student2.Human();
            teacher2.Human();

        }
    }
}
