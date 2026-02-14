using cruduserexe.Enums;

namespace cruduserexe.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int PhoneNumber { get; set; }
        public Gender Gender { get; set; }
        public  int Age { get; set; }
        public bool IsActive { get; set; }
    }
}
