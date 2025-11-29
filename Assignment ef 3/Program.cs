using Assignment_ef_3.Dbcontext;
using Assignment_ef_3.Entites;

namespace Assignment_ef_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using AirlineContext dbcontext = new AirlineContext();
//            #region 1
//            var a = new Airline()
//            {
//                Name = "EgyptAir",
//                ContactPerson = "Ahmed Ali",
//                Phone1 = "0123456789",
//                Phone2 = "0113654789",
//                Address = "Cairo"
//            };
//            dbcontext.Airlines.Add(a);
//            dbcontext.SaveChanges();
//            #endregion
//            #region 2
//            var air = dbcontext.Airlines.FirstOrDefault(x => x.Name == "EgyptAir");

//            var ac = new Aircraft()
//            {
//                Model = "Model01",
//                Capacity = 180,
//                AirlineId = air.AirlineId
//            };
//            dbcontext.Aircrafts.Add(ac);
//            dbcontext.SaveChanges();
//            #endregion
//            #region 3
//            var air2 = dbcontext.Airlines.FirstOrDefault(x => x.Name == "EgyptAir");

//            var t = new Transaction()
//            {
//                Amount = 50000,
//                Description = "Tickets",
//                Date = DateTime.Now,
//                AirlineId = air2.AirlineId
//            };

//            dbcontext.Transactions.Add(t);
//            dbcontext.SaveChanges();
//            #endregion
//            #region 4
//            var emps = dbcontext.Employees
//.Where(e => e.Airline.Name == "EgyptAir")
//.ToList();

//            foreach (var e in emps)
//            {
//                Console.WriteLine(e.FullName + " - " + e.Position);
//            }
//            #endregion
//            #region 5
//            var trs = dbcontext.Transactions
//.Where(x => x.Airline.Name == "EgyptAir")
//.Select(x => new { x.TransactionId, x.Description, x.Amount })
//.ToList();

//            foreach (var x in trs)
//            {
//                Console.WriteLine($"{x.TransactionId}  {x.Description}  {x.Amount}");
//            }
//            #endregion
//            #region 6
//            var result = dbcontext.Airlines
//            .Select(a => new
//            {
//            AirlineName = a.Name,
//            Count = a.Employees.Count()
//            })
//            .ToList();

//            foreach (var rk in result)
//            {
//                Console.WriteLine($"{rk.AirlineName} : {rk.Count}");
//            }
//            #endregion
//            #region 7
//            var plane = dbcontext.Aircrafts.FirstOrDefault(x => x.Model == "Model01");

//            if (plane != null)
//            {
//                plane.Capacity = 200;
//                dbcontext.SaveChanges();
//            }
//            #endregion
//            #region 8
//            var oldTx = dbcontext.Transactions
//.Where(t => t.Date.Year < 2020)
//.ToList();

//            dbcontext.Transactions.RemoveRange(oldTx);
//            dbcontext.SaveChanges();
//            #endregion
//            #region 9
//            var route = new Route()
//            {
//                From = "Cairo",
//                To = "Dubai",
//                Classification = "International",
//                DistanceKm = 2400
//            };

//            dbcontext.Routes.Add(route);
//            dbcontext.SaveChanges();
//            #endregion
//            #region 10
//            var r = dbcontext.Routes
//.FirstOrDefault(x => x.From == "Cairo" && x.To == "Dubai");

//            var model01 = dbcontext.Aircrafts.FirstOrDefault(x => x.Model == "Model01");

//            var ra = new RouteAssignment()
//            {
//                RouteId = r.RouteId,
//                AircraftId = model01.AircraftId,
//                Duration = TimeSpan.FromHours(4),
//                Price = 3000
//            };

//            dbcontext.RouteAssignments.Add(ra);
//            dbcontext.SaveChanges(); 
//            #endregion


















        }
    }
}
