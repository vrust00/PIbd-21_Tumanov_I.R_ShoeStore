using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoeStore.Entities
{
    public class ShoeSale
    {
        [Key]
        public int Id { get; internal set; }

        [ForeignKey(nameof(Shoe))]
        [Column("shoe_id")]
        public int ShoeId { get; internal set; }

        [ForeignKey(nameof(Employee))]
        [Column("employee_id")]
        public int EmployeeId { get; internal set; }

        [Column("sale_date")]
        public DateTime SaleDate { get; internal set; }

        [Column("size")]
        public int Size { get; internal set; }

        [Column("count")]
        public int Count { get; internal set; }

        [Browsable(false)]
        public Shoe? Shoe { get; internal set; }

        [Browsable(false)]
        public Employee? Employee { get; internal set; }

        public ShoeSale() { }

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
