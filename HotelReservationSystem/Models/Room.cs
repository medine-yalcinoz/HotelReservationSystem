using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HotelReservationSystem.Models
{
    public class Room
    {
        public int Id { get; set; }

        [Display(Name = "Room Number")]
        [Required(ErrorMessage = "Enter the room number.")]
        public string RoomNumber { get; set; }

        [Display(Name = "Room Type")]
        [Required(ErrorMessage = "Enter the room type.")]
        public RoomType RoomType { get; set; }

        [Display(Name = "Price Per Night")]
        [Required(ErrorMessage = "Enter the price per night.")]
        [Range(1, 100000, ErrorMessage = "Price must be between 1 and 100,000.")]

        public decimal PricePerNight { get; set; }

        [Display(Name = "Capacity")]
        [Required(ErrorMessage = "Enter the room capacity.")]
        [Range(1, 10, ErrorMessage = "Capacity must be between 1 and 10.")]
        public int Capacity { get; set; }

        [Display(Name = "Is Available")]
        public bool IsAvailable { get; set; } = true;
    }
}
}