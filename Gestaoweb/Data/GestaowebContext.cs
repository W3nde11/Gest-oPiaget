using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Gestaoweb.Models;

namespace Gestaoweb.Data
{
    public class GestaowebContext : DbContext
    {
        public GestaowebContext (DbContextOptions<GestaowebContext> options)
            : base(options)
        {
        }

        public DbSet<Gestaoweb.Models.Aluno> Aluno { get; set; } = default!;
    }
}
