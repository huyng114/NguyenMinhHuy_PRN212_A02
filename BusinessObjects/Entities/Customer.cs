using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities
{
    [Table("Customer")]
    public partial class Customer
    {
        [Column("CustomerID")]
        public int CustomerId { get; set; }

        public string? CustomerFullName { get; set; }
        public string? Telephone { get; set; }
        public string? EmailAddress { get; set; }
        public DateOnly? CustomerBirthday { get; set; }
        public byte CustomerStatus { get; set; }
        public string? Password { get; set; }

        [InverseProperty(nameof(BookingReservation.Customer))]
        public virtual ICollection<BookingReservation> BookingReservations { get; set; } = new List<BookingReservation>();
    }
}
