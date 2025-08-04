using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using AlunoApi4.Models;

namespace AlunoApi4.Data
{
    public class AlunoApi4Context : DbContext
    {
        public AlunoApi4Context (DbContextOptions<AlunoApi4Context> options)
            : base(options)
        {
        }

        public DbSet<AlunoApi4.Models.Aluno> Aluno { get; set; } = default!;
    }
}
