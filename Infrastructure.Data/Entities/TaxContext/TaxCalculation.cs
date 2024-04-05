using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Infrastructure.Data.Entities.TaxContext
{
    public class TaxCalculation
    {
        [Key]
        [Required]
        [Description("Unique identifier for the tax calculation.")]
        public int PkTaxCalculationId { get; set; }

        [Required]
        [Description("Foreign key referencing the country for which the tax calculation applies.")]
        public int FkCountryId { get; set; }

        [Required]
        [Description("Income value for the tax calculation.")]
        public decimal Income { get; set; }

        [Description("Calculated tax amount.")]
        public decimal? CalculatedTax { get; set; }

        [Description("Net pay amount after tax.")]
        public decimal? NetPay { get; set; }

        [Description("Indicates whether the tax calculation is calculated.")]
        public bool? IsCalculated { get; set; }

        [Description("Indicates whether the tax calculation is audited and approved.")]
        public bool? IsAudited{ get; set; }
    }
}