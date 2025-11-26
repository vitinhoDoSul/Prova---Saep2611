using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProvaSaep27.Models;

namespace ProvaSaep27.Data
{
    public class AplicationDbcontext : IdentityDbContext
    {
        public AplicationDbcontext(DbContextOptions<AplicationDbcontext> options)
            : base(options) { }

        public DbSet<Produto> Produtos { get; set; }
    }
}