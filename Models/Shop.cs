using SQLite;
using SQLiteNetExtensions.Attributes;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TimarMirunaLab7.Models
{
    public class Shop
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string ShopName { get; set; }
        public string Adress { get; set; }
        public string ShopDetails { get { return ShopName + "" + Adress; } }
        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<ShopList> ShopList { get; set; }
    }
}
