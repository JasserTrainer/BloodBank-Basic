namespace BloodBank.Models
{
    public class UserOperation
    {
        public User User { get; set; }  
        public Operation Operation { get; set; }
        public Blood Blood { get; set; }
    }
}
