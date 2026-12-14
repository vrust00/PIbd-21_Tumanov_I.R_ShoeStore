using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoeStore.Entities
{
    public class ShoeArrival
    {
        [Key]
        public int Id { get; internal set; }

        [ForeignKey(nameof(Employee))]
        [Column("employee_id")]
        public int EmployeeId { get; internal set; }

        [Column("date_receipt")]
        public DateTime DateReceipt { get; internal set; }

        [Browsable(false)]
        public Employee? Employee { get; internal set; }

        public IEnumerable<ShoeArrivalItem> Items { get; internal set; } = new List<ShoeArrivalItem>();

        public ShoeArrival() { }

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
