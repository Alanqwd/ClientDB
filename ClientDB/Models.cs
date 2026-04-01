using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace ClientDB
{
      public class Phone 
    { 
        public int Id { get; set; } 
        public string Title { get; set; } = null!; 
        public int CompanyId { get; set; } 
        public decimal Price { get; set; }
        public Company? Company { get; set; } 

    }
    public class Company 
    { 
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string CEO { get; set; } = null!;
        public decimal Capital { get; set; } 
        public List<Phone> Phones { get; set; } = new(); 

    }
}
