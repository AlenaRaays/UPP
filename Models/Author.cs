using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UPP.Models
{
    public class Author
    {
        [Key, Required] public int AuthorID { get; set; }

        [Required] public string? AuthorName { get; set; }
        [Required]  public string? Login { get; set; }
        [Required] public string? Password { get; set; }
        public DateOnly? BirthDate { get; set; }
        [StringLength(10)] public double? Experience { get; set; }
        public string? MailAddress { get; set; }
        [StringLength(12)] public string? PhoneNumber { get; set; }

        public ICollection<Recipe>? Recipes { get; set; }

        public Author() { }

        public Author
        (
            string name, string login, string password,
            DateOnly birthdate, double experience, 
            string email, string phonenumber
        )
        {
            AuthorName = name; 
            Login = login; 
            Password = password; 
            BirthDate = birthdate;
            Experience = experience;
            MailAddress = email;
            PhoneNumber = phonenumber;
        }

    }


}
