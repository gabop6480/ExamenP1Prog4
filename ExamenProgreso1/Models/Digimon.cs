using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ExamenProgreso1.Models
{
    public class Digimon
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
        [Required]
        public string Nivel { get; set; }
        [Required]
        public string Tipo { get; set; }
        [Required]
        public string Elemento { get; set; }

        public virtual ICollection<Ataque> Ataques { get; set; }
    }
}