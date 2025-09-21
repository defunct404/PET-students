namespace PET_students.Models.Entities
{
    public class Student
    {
        public Guid Id { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }
        public int Year { get; set; }
        public bool Scholarship { get; set; }
    }
}
