using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace hardware
{
    public class item
    {
      
        public int Id { get; set; }
        public string name { get; set; }
        public double price { get; set; }
    }
}
