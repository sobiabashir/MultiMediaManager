using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MultiMediaStore.Entities {
    public class MediaLeased : DefaultEntity {

        public string? LeaserId { get; set; }
        //[ForeignKey(nameof(LeaserId))]
        //public User? Leaser { get; set; }

        [DisplayName("Customer Name")]
        [Required]
        public string? CustomerName { get; set; }

        [DisplayName("Customer Contact")]
        [Required]
        public string? CustomerContact { get; set; }
        public string? Notes { get; set; }

        [DisplayName("Lease For Days")]
        [Required]
        public long LeaseForDays { get; set; }

        [DisplayName("Leased On")]
        [Required]
        public DateTime? LeasedOn { get; set; }

        [DisplayName("Leased Till")]
        public DateTime? LeasedTill 
        {
            get 
            {
                return LeasedOn.Value.AddDays(LeaseForDays);
            }
        }

        [DisplayName("Lease Rate Per Day Percentage")]
        [Required]
        public long LeaseRatePerDayPercentage { get; set; }

        public long MediaId { get; set; }
        [ForeignKey(nameof(MediaId))]
        public Media? Media { get; set; }


        public decimal TotalLeasePrice {
            get {
                decimal price = 0;
                if (LeaseRatePerDayPercentage > 0 && LeaseForDays > 0) {
                    decimal unitPrice = Media?.UnitPrice ?? 0;
                    var perDayAmount = (unitPrice / 100) * LeaseRatePerDayPercentage;
                    price = ((long)perDayAmount) * LeaseForDays;
                }
                return price;
            }
        }
    }
}
