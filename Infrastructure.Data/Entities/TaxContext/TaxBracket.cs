using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Infrastructure.Data.Entities.TaxContext
{
    public class TaxBracket
    {
        [Key]
        [Required]
        [Description("Unique identifier for the tax bracket.")]
        public int PkTaxBracketId { get; set; }

        [Required]
        [Description("Foreign key referencing the country for which the tax bracket applies.")]
        public int FkCountryId { get; set; }

        [Required]
        [MaxLength(10)]
        [Description("Code representing the tax bracket.")]
        public string Code { get; set; }

    }
}