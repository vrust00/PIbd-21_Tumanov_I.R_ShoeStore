using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStore.Entities
{
    public class ShoeArrival
    {
        public int Id { get; private set; }
        public int EmployeeId { get; private set; }
        public DateTime DateReceipt { get; private set; }
        public IEnumerable<ShoeArrivalItem> Items { get; private set; } = [];

        public static ShoeArrival CreateOperation(int id, int employeeId, IEnumerable<ShoeArrivalItem> items)
        {
            return new ShoeArrival
            {
                Id = id,
                EmployeeId = employeeId,
                DateReceipt = DateTime.Now,
                Items = items
            };
        }
    }
}
