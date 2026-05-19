using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;

namespace MultiMediaStore.Entities {
    public class Media : DefaultEntity {
        [DisplayName("Media Name")]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [DisplayName("Image")]
        public string? MediaImage { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }

        [DisplayName("Media Type")]
        public MediaTypes MediaType { get; set; }

        [DisplayName("Unit Price")]
        public decimal UnitPrice { get; set; }

        public ICollection<MediaLeased>? Leases { get; set; }
        public ICollection<MediaSold>? Sold { get; set; }
    }
}
