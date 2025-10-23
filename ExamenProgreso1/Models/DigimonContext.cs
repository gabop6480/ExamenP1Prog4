using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace ExamenProgreso1.Models
{
    public class DigimonContext : DbContext
    {
        public DigimonContext() : base("name=DigimonContext") { }

        public DbSet<Digimon> Digimones { get; set; }
        public DbSet<Ataque> Ataques { get; set; }
    }
}