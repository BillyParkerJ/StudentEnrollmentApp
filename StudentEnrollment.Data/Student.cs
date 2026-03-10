namespace StudentEnrollment.Data
{
    public class Student :BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime BirthDate { get; set; }
        public string ID_Number { get; set; }
        public string Picture { get; set; }
    }
}
