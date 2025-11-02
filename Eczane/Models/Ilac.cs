using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eczane.Models
{
    [Table("Ilac")]
    public class Ilac
    {
        [Key]
        public int IlacID { get; set; }

        [Required, StringLength(100)]
        public string IlacAdi { get; set; }

        public int KategoriID { get; set; }  

        [ForeignKey("KategoriID")]
        public virtual Kategori Kategori { get; set; }  

        public int StokMiktari { get; set; }

        [Column(TypeName = "money")]
        public decimal IlacFiyati { get; set; }

        public DateTime SonKullanmaTarihi { get; set; }  

        public virtual ICollection<ReceteDetay> ReceteDetaylar { get; set; }
    }
}
