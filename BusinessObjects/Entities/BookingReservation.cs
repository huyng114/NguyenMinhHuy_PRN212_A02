using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities
{
    [Table("BookingReservation")]
    public partial class BookingReservation
    {
        [Key]
        [Column("BookingReservationID")]
        public int BookingReservationId { get; set; }

        public DateOnly? BookingDate { get; set; }

        [Column(TypeName = "money")]
        public decimal? TotalPrice { get; set; }

        [Column("CustomerID")]
        public int CustomerId { get; set; }

        public byte? BookingStatus { get; set; }

        // 🔹 Relationship: BookingReservation → Customer
        [ForeignKey(nameof(CustomerId))]
        [InverseProperty(nameof(Customer.BookingReservations))]
        public virtual Customer? Customer { get; set; }

        // 🔹 Relationship: BookingReservation → BookingDetail (1-n)
        [InverseProperty(nameof(BookingDetail.BookingReservation))]
        public virtual ICollection<BookingDetail> BookingDetails { get; set; } = new List<BookingDetail>();
    }
}
