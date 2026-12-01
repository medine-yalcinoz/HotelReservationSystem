using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace HotelReservationSystem.Models
{
    public class Reservation
    {
        public class Reservation
        {
            public int Id { get; set; }

            [Display(Name = "Room")]
            [Required(ErrorMessage = "Please select a room.")]
            public int RoomId { get; set; }

            [Display(Name = "Customer")]
            [Required(ErrorMessage = "Please select a customer.")]
            public int CustomerId { get; set; }

            [Display(Name = "Check-In Date")]
            [Required(ErrorMessage = "Please enter the check-in date.")]
            [DataType(DataType.Date)]
            public DateTime CheckInDate { get; set; }

            [Display(Name = "Check-Out Date")]
            [Required(ErrorMessage = "Please enter the check-out date.")]
            [DataType(DataType.Date)]
            public DateTime CheckOutDate { get; set; }

            [Display(Name = "Total Price")]
            public decimal TotalPrice { get; set; }

            [Display(Name = "Status")]
            public ReservationStatus Status { get; set; } = ReservationStatus.Confirmed;

            public virtual Room Room { get; set; }
            public virtual Customer Customer { get; set; }
        }
    }
}