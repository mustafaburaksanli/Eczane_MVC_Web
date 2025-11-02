using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eczane.Models
{
    [Table("Hasta")]
    public class Hasta
    {
        [Key]
        public int HastaID { get; set; }

        [Required, StringLength(50)]
        public string Ad { get; set; }

        [Required, StringLength(50)]
        public string Soyad { get; set; }

        [StringLength(15)]
        public string Telefon { get; set; }

        [Required, StringLength(11)]
        public string TcNo { get; set; }

        public string Adres { get; set; }

        public virtual ICollection<Recete> Receteler { get; set; }
    }
}
