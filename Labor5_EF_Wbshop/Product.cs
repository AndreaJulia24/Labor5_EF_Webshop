using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using System.ComponentModel.DataAnnotations;


namespace Labor5_EF_Wbshop
{
    public class Product
    {
        public int id { get; set; }
        [Required]
        [MaxLength(30)]
        public string name { get; set; }
        [MaxLength(500)]
        public string description { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime ExpireDate { get; set; }
        public int Quantity { get; set; }   

    }

    class WebshopContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public WebshopContext() : base("name=WebshopDBConnectionString")
        {
        }
    }
}
