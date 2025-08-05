namespace BloodBank.Models
{
    public class UserPost
    {
        public User  User { get; set; }
        public Posts Posts { get; set; }

        public Blood Blood { get; set; }    
    }
}
