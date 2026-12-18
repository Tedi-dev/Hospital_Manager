using System.ComponentModel.DataAnnotations;

namespace Hospital_Manager.ViewModels.User
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "First name is reqired"), StringLength(100, MinimumLength = 2)]
        public string FirstName
        {
            get; set;
        } = string.Empty;
        [Required(ErrorMessage = "Last name is reqired"), StringLength(100, MinimumLength = 2)]
        public string LastName
        {
            get; set;
        } = string.Empty;
        [Required(ErrorMessage = "User name is reqired")]
        public string UserName
        {
            get; set;
        } = string.Empty;
        [Required(ErrorMessage = "Email is reqired"), EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email
        {
            get; set;
        } = string.Empty;
        [Required(ErrorMessage = "Password is reqired"), DataType(DataType.Password)]
        public string Password
        {
            get; set;
        } = string.Empty;
        [Required(ErrorMessage = "Confirm password is reqired"), DataType(DataType.Password)] 
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword
        {
            get; set;
        } = string.Empty;
        [Required(ErrorMessage = "You have to have a role")]
        public string Role { set; get; } = string.Empty;
        [Required, Phone]
        public string PhoneNumber {  get; set; } = string.Empty;
        public string Specialty {  get; set; } = string.Empty;
        public string HospitalId { get; set; }
    }
}
