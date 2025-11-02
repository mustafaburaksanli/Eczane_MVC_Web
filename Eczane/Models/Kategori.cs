using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eczane.Models
{
    [Table("Kategori")]
    public class Kategori
    {
        [Key]
        public int KategoriID { get; set; }

        [Required, StringLength(50)]
        public string KategoriAdi { get; set; }

        public virtual ICollection<Ilac> Ilaclar { get; set; }  
    }
}
