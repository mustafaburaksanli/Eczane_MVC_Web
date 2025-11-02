using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eczane.Models
{
    [Table("Recete")]
    public class Recete
    {
        [Key]
        public int ReceteID { get; set; }

        [ForeignKey("Hasta")]
        public int HastaID { get; set; }

        [Required, StringLength(50)]
        public string DoktorAdi { get; set; }

        public DateTime Tarih { get; set; }

        public virtual Hasta Hasta { get; set; }
        public virtual ICollection<ReceteDetay> ReceteDetaylar { get; set; }
    }
}
