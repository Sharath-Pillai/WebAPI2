using Microsoft.EntityFrameworkCore;

namespace WebAPI2.Models
{
    public class FitnessDBCONTEXT:DbContext
    {
        public FitnessDBCONTEXT(DbContextOptions<FitnessDBCONTEXT> options) : base(options)
        {

        }
       public  DbSet<Fitness> FitnessTable { get; set; }
    }
}
