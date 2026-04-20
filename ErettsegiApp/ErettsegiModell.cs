using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ErettsegiApp
{
    public class ErettsegiContext : DbContext
    {
        public DbSet<Tantargy> Tantargyak { get; set; }
        public DbSet<Tetel> Tetelyek { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
            => options.UseSqlite("Data Source=errettsegi.db");
    }

    public class Tantargy
    {
        public int Id { get; set; }
        public string Nev { get; set; } = string.Empty;
        public int IrasbeliPont { get; set; }
        public List<Tetel> Tetelyek { get; set; } = new List<Tetel>();
    }

    public class Tetel
    {
        public int Id { get; set; }
        public int TantargyId { get; set; }
        public int Sorszam { get; set; }
        public string Cim { get; set; } = string.Empty;
        public string Leiras { get; set; } = string.Empty;
        public bool Megtanulva { get; set; }
        public DateTime? MegtanulvaDatuma { get; set; }
    }
}