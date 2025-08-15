using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using WebApplication1_Sozial_Media02.Models;

namespace WebApplication1_Sozial_Media02.Data
{
    public class WebApplication1_Sozial_Media02Context : DbContext
    {
        public WebApplication1_Sozial_Media02Context (DbContextOptions<WebApplication1_Sozial_Media02Context> options)
            : base(options)
        {
        }

        public DbSet<WebApplication1_Sozial_Media02.Models.User> User { get; set; } = default!;
        public DbSet<WebApplication1_Sozial_Media02.Models.Peep> Peep { get; set; } = default!;
        public DbSet<WebApplication1_Sozial_Media02.Models.Chirp> Chirp { get; set; } = default!;
    }
}
