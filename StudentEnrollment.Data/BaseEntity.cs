namespace StudentEnrollment.Data
{
    public abstract class BaseEntity
    {
        public int ID { get; set; }
        public string Name { get; set; }

        public DateTime CreatedDate {  get; set; } = DateTime.Now;
        public DateTime ModifiedDate { get; set; } = DateTime.Now;

        public string CreatedBy {  get; set; } = string.Empty;
        public string ModifiedBy { get; set; } = string.Empty;


        public List<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }

}
