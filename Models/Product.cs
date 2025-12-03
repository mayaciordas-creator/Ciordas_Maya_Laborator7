using System;
using System.Collections.Generic;
using SQLite;
using SQLiteNetExtensions.Attributes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ciordas_Maya_Laborator7.Models
{
     public class Product
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }

        public string? Description { get; set; }

        [OneToMany]
        public List<ListProduct>? ListProducts { get; set; }
    }
}
