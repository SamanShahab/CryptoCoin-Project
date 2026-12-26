using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class Mydbcontext : DbContext
    {
        public Mydbcontext(DbContextOptions op) : base(op)
        {

        }
        public DbSet<UsersModel> Users { get; set; }
        public DbSet<TransactionModel> Transaction { get; set; }
    }
}

