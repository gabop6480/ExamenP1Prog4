using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ExamenProgreso1.Models
{
    public class Ataque
    {
        [Key]
        public int IdAtaque { get; set; }
        [Required]
        public string NombreAtaque { get; set; }
        [Required]
        public string TipoAtaque { get; set; }
        [Required]
        public int PoderBase { get; set; }

        public int DigimonId { get; set; }
        
    }

}