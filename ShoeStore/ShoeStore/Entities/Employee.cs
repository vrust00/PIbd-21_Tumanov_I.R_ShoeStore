using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ShoeStore.Entities.Enums;

namespace ShoeStore.Entities
{
    public class Employee
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [Column("first_name")]
        public string FirstName { get; internal set; } = string.Empty;

        [Required]
        [Column("last_name")]
        public string LastName { get; internal set; } = string.Empty;

        [Required]
        public EmployeePost Post { get; internal set; }

        [Browsable(false)]
        public List<ShoeArrival> ShoeArrivals { get; internal set; } = [];

        [Browsable(false)]
        public List<ShoeSale> ShoeSales { get; internal set; } = [];

        public Employee() { }

        public static Employee CreateEntity(int id, string firstName, string lastName, EmployeePost post)
        {
            return new Employee
            {
                Id = id,
                FirstName = firstName ?? string.Empty,
                LastName = lastName ?? string.Empty,
                Post = post
            };
        }
    }
}
