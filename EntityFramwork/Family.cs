namespace BinarryAss.EntityFramwork
{
    public class Family
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? age { get; set; }


        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Age: {age}";
        }
    }
}