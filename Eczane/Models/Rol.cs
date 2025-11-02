using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Eczane.Models
{
    [Table("Rol")]
    public class Rol
    {
        [Key]
        public int RolID { get; set; }

        [Required, StringLength(50)]
        public string RolAd { get; set; }

        public virtual ICollection<Kullanici> Kullanicilar { get; set; } = new List<Kullanici>();
    }
}
