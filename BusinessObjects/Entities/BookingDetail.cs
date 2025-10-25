using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace BusinessObjects.Entities
{
    [Table("BookingDetail")]
    [PrimaryKey(nameof(BookingReservationId), nameof(RoomId))] // ✅ composite key
    public partial class BookingDetail
    {
        [Column("BookingReservationID")]
        public int BookingReservationId { get; set; }

        [Column("RoomID")]
        public int RoomId { get; set; }

        public DateOnly? StartDate { get; set; }
        public DateOnly? EndDate { get; set; }
        [Column(TypeName = "money")]
        public decimal? ActualPrice { get; set; }

        // 🔹 Relationship: BookingDetail → BookingReservation
        [ForeignKey(nameof(BookingReservationId))]
        [InverseProperty(nameof(BookingReservation.BookingDetails))]
        public virtual BookingReservation? BookingReservation { get; set; }

        // 🔹 Relationship: BookingDetail → RoomInformation
        [ForeignKey(nameof(RoomId))]
        [InverseProperty(nameof(RoomInformation.BookingDetails))]
        public virtual RoomInformation? Room { get; set; }
    }
}
