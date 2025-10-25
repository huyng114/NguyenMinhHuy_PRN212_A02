using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessObjects.Entities
{
    [Table("RoomInformation")]
    public partial class RoomInformation
    {
        [Key]
        [Column("RoomID")]
        public int RoomId { get; set; }

        public string? RoomNumber { get; set; }
        public string? RoomDetailDescription { get; set; }
        public int? RoomMaxCapacity { get; set; }

        [Column("RoomTypeID")]
        public int? RoomTypeId { get; set; }

        public byte? RoomStatus { get; set; }

        [Column(TypeName = "money")]
        public decimal? RoomPricePerDay { get; set; }

        // ✅ THÊM navigation property này
        [ForeignKey(nameof(RoomTypeId))]
        [InverseProperty(nameof(RoomType.RoomInformations))]
        public virtual RoomType? RoomType { get; set; }

        // ✅ Quan hệ với BookingDetail (nếu chưa có)
        [InverseProperty(nameof(BookingDetail.Room))]
        public virtual ICollection<BookingDetail> BookingDetails { get; set; } = new List<BookingDetail>();
    }
}
