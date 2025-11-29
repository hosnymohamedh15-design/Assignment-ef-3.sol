using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_ef_3.Entites
{
    internal class Aircraft
    {
        public int AircraftId { get; set; }
        public string Model { get; set; }
        public int Capacity { get; set; }


        public int AirlineId { get; set; }
        public Airline Airline { get; set; }


        public List<RouteAssignment> RouteAssignments { get; set; }
    }
}
