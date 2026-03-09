using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotNetDz4
{
    public class Company
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string CEO { get; set; }
        public decimal Capital { get; set; }
        public ICollection<Phone> Phones { get; set; }
    }
}
