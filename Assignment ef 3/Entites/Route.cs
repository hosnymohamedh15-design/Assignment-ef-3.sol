using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_ef_3.Entites
{
    internal class Route
    {
        public int RouteId { get; set; }
        public string origin { get; set; }
        public string From { get; set; }
        public string To { get; set; }
        public string Classification { get; set; }
        public int DistanceKm { get; set; }


        public List<RouteAssignment> RouteAssignments { get; set; }
    }
}
