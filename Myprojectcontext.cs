using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;

namespace hardware
{
    public class Myprojectcontext : DbContext
    {
        public Myprojectcontext(): base("firstconn")
        {
            
        }
        public DbSet<item> items { get; set; }

    }
}
