using System.ComponentModel.DataAnnotations;

namespace LastSimulation.ViewModels.UserViewModels
{
    public class RegisterVM
    {
        [Required, MinLength(3)]
        public string Fullname { get; set; }
        [Required, MinLength(3)]

        public string Username { get; set; }
        [Required, EmailAddress]

        public string Email { get; set; }
        [Required, DataType(DataType.Password)]
        public string Password { get; set; }
        [Required, DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
    }
}
