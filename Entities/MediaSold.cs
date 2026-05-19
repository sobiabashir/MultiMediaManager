using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MultiMediaStore.Entities {
    public class MediaSold :DefaultEntity {
        public string? Seller { get; set; }

        [DisplayName("Customer Name")]
        [Required]
        public string? CustomerName { get; set; }

        [DisplayName("Unit Sale Price")]
        [Required]
        public decimal UnitSalePrice { get; set; }

        [DisplayName("Media Name")]
        public long MediaId { get; set; }
        [ForeignKey(nameof(MediaId))]
        public Media? Media { get; set; }
    }
}
