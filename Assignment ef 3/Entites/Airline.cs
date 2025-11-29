using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_ef_3.Entites
{
    internal class Airline
    {
        public int AirlineId { get; set; }
        [Required]
        public string Name { get; set; }
        public string ContactPerson { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public string Address { get; set; }


        public List<Aircraft> Aircrafts { get; set; }
        public List<Employee> Employees { get; set; }
        public List<Transaction> Transactions { get; set; }
    }
}
