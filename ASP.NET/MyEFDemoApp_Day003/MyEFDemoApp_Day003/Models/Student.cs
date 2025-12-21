namespace MyEFDemoApp_Day003.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string? StudentName { get; set; }

        public List<Course> Cources { get; set; } = new List<Course>();
    }
}
