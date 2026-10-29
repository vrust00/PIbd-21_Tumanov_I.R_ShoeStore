using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStore.Entities
{
    public class ShoeSale
    {
        public int Id { get; private set; }
        public int ShoeId { get; private set; }
        public int EmployeeId { get; private set; }
        public DateTime SaleDate { get; private set; }
        public int Size { get; private set; }
        public int Count { get; private set; }

        public static ShoeSale CreateOperation(int id, int shoeId, int employeeId, int size, int count)
        {
            return new ShoeSale
            {
                Id = id,
                ShoeId = shoeId,
                EmployeeId = employeeId,
                SaleDate = DateTime.Now,
                Size = size,
                Count = count
            };
        }
    }
}
