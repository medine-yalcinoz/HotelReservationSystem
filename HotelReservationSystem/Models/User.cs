using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HotelReservationSystem.Models
{
    public class User
    {
        public int Id { get; set; }

        [Display(Name = "user full name")]
        [Required(ErrorMessage = "Enter the user's full name.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters.")]
        public string FullName { get; set; }


        [Display(Name = "Enter your password")]
        [Required(ErrorMessage = "Enter a valid password.")]
        [StringLength(50, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 50 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Select your role")]
        [Required(ErrorMessage = "User role is required.")]


        public UserRole Role { get; set; }
    }
}