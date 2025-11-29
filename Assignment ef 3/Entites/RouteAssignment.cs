using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_ef_3.Entites
{
    internal class RouteAssignment
    {
        public int RouteAssignmentId { get; set; }


        public int RouteId { get; set; }
        public Route Route { get; set; }


        public int AircraftId { get; set; }
        public Aircraft Aircraft { get; set; }


        public TimeSpan Duration { get; set; }
        public decimal Price { get; set; }
    }
}
