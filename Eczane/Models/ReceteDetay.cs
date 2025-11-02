using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eczane.Models
{
    [Table("ReceteDetay")]
    public class ReceteDetay
    {
        [Key]
        public int DetayID { get; set; }

        [ForeignKey("Recete")]
        public int ReceteID { get; set; }

        [ForeignKey("Ilac")]
        public int IlacID { get; set; }

        public int Miktar { get; set; }

        public virtual Recete Recete { get; set; }
        public virtual Ilac Ilac { get; set; }
    }
}
