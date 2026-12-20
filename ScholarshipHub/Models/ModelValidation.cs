using System.ComponentModel.DataAnnotations;

// Validation rules for the Entity Framework generated classes.
// They live here (not in the generated files) so regenerating the EDMX does not erase them.
// Max lengths match the database columns.
namespace ScholarshipHub.Models
{
    [MetadataType(typeof(UserMetadata))]
    public partial class User { }

    [MetadataType(typeof(OrganisationMetadata))]
    public partial class Organisation { }

    [MetadataType(typeof(OrganizationOfferMetadata))]
    public partial class OrganizationOffer { }

    [MetadataType(typeof(MessegeMetadata))]
    public partial class Messege { }

    [MetadataType(typeof(UniversityMetadata))]
    public partial class University { }

    [MetadataType(typeof(UniversityOfferMetadata))]
    public partial class UniversityOffer { }

    public class UserMetadata
    {
        [Required(ErrorMessage = "Please enter your username.")]
        [StringLength(50)]
        public string Username { get; set; }

        [Required(ErrorMessage = "Please enter your password.")]
        [StringLength(50)]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }

    public class OrganisationMetadata
    {
        [Required(ErrorMessage = "Organisation name is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Name must be 3 to 50 characters.")]
        [RegularExpression(@"^[A-Za-z0-9][A-Za-z0-9 .,&'()-]*$", ErrorMessage = "Name contains invalid characters.")]
        [Display(Name = "Organisation Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Username must be 4 to 50 characters.")]
        [RegularExpression(@"^[A-Za-z0-9_.]+$", ErrorMessage = "Use only letters, numbers, dot and underscore.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Password must be 6 to 50 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [StringLength(50, ErrorMessage = "Address can be at most 50 characters.")]
        [Display(Name = "Address Line")]
        public string AddressLine { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [StringLength(50)]
        public string City { get; set; }

        [Required(ErrorMessage = "Postal code is required.")]
        [RegularExpression(@"^[A-Za-z0-9 -]{3,10}$", ErrorMessage = "Enter a valid postal code (3-10 characters).")]
        [Display(Name = "Postal Code")]
        public string Postal { get; set; }

        [Required(ErrorMessage = "Please select a country.")]
        public string Country { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(50)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Contact number is required.")]
        [RegularExpression(@"^\+?[0-9]{7,15}$", ErrorMessage = "Enter a valid phone number (7-15 digits).")]
        [Display(Name = "Contact Number")]
        public string Contact { get; set; }

        [StringLength(2000, ErrorMessage = "Description can be at most 2000 characters.")]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; }
    }

    public class OrganizationOfferMetadata
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(50, ErrorMessage = "Title can be at most 50 characters.")]
        [Display(Name = "Scholarship Title")]
        public string title { get; set; }

        [Required(ErrorMessage = "Please select a degree.")]
        [Display(Name = "Degree")]
        public string degree { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        [Display(Name = "Start Date")]
        public string startdate { get; set; }

        [Required(ErrorMessage = "Deadline is required.")]
        [Display(Name = "Deadline")]
        public string deadline { get; set; }

        [Required(ErrorMessage = "Please select the scholarship percentage.")]
        [Display(Name = "Scholarship Percentage")]
        public string percentage { get; set; }

        [Required(ErrorMessage = "Please select a university.")]
        [Display(Name = "University")]
        public string universityName { get; set; }

        [Required(ErrorMessage = "Total seats is required.")]
        [RegularExpression(@"^[1-9][0-9]{0,5}$", ErrorMessage = "Seats must be a whole number of 1 or more.")]
        [Display(Name = "Total Seats")]
        public string totalseat { get; set; }
    }

    public class MessegeMetadata
    {
        [Required(ErrorMessage = "Recipient email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(50)]
        [Display(Name = "To")]
        public string ToUser { get; set; }

        [Display(Name = "From")]
        public string FromUser { get; set; }

        [Required(ErrorMessage = "Subject is required.")]
        [StringLength(50, ErrorMessage = "Subject can be at most 50 characters.")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Message cannot be empty.")]
        [StringLength(4000, ErrorMessage = "Message can be at most 4000 characters.")]
        [DataType(DataType.MultilineText)]
        public string Body { get; set; }
    }

    public class UniversityMetadata
    {
        [Required(ErrorMessage = "University name is required.")]
        [StringLength(50)]
        [Display(Name = "University Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Username is required.")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Username must be 4 to 50 characters.")]
        [RegularExpression(@"^[A-Za-z0-9_.]+$", ErrorMessage = "Use only letters, numbers, dot and underscore.")]
        [Display(Name = "Username")]
        public string username { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Password must be 6 to 50 characters.")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string password { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        [StringLength(50)]
        [Display(Name = "Email")]
        public string email { get; set; }

        [Required(ErrorMessage = "Contact number is required.")]
        [RegularExpression(@"^\+?[0-9]{7,14}$", ErrorMessage = "Enter a valid phone number (7-14 digits).")]
        [Display(Name = "Contact Number")]
        public string Contact { get; set; }

        [Required(ErrorMessage = "Address is required.")]
        [Display(Name = "Address")]
        public string AddressLine { get; set; }

        [Required(ErrorMessage = "Country is required.")]
        [StringLength(50)]
        [Display(Name = "Country")]
        public string Contry { get; set; }

        [Required(ErrorMessage = "City is required.")]
        [StringLength(50)]
        public string City { get; set; }

        [Required(ErrorMessage = "ZIP code is required.")]
        [StringLength(50)]
        [Display(Name = "ZIP Code")]
        public string Zip { get; set; }

        [Required(ErrorMessage = "Motto is required.")]
        [StringLength(500)]
        public string Motto { get; set; }

        [Required(ErrorMessage = "Mission is required.")]
        [StringLength(50, ErrorMessage = "Mission can be at most 50 characters.")]
        public string Mission { get; set; }

        [Required(ErrorMessage = "Vision is required.")]
        public string Vision { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [Display(Name = "Description")]
        public string descripton { get; set; }
    }

    public class UniversityOfferMetadata
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(500)]
        public string Title { get; set; }

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(50, ErrorMessage = "Description can be at most 50 characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Offered degree is required.")]
        [StringLength(50)]
        [Display(Name = "Offered Degree")]
        public string OfferedDegree { get; set; }

        [Required(ErrorMessage = "Requirements are required.")]
        [StringLength(50, ErrorMessage = "Requirements can be at most 50 characters.")]
        public string Requirements { get; set; }

        [Required(ErrorMessage = "Deadline is required.")]
        [DataType(DataType.Date)]
        public System.DateTime Deadline { get; set; }

        [Required(ErrorMessage = "Start date is required.")]
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        public System.DateTime StartDate { get; set; }
    }
}
