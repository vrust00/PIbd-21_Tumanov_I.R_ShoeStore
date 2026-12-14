using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ShoeStore.Entities.Enums;

namespace ShoeStore.Entities
{
    public class Shoe
    {
        [Key]
        public int Id { get; internal set; }

        [ForeignKey(nameof(Manufacturer))]
        [Column("manufacturer_id")]
        public int ManufacturerId { get; internal set; }

        [Required]
        [Column("name")]
        public string Name { get; internal set; } = string.Empty;

        [Column("price", TypeName = "numeric(18,2)")]
        public decimal Price { get; internal set; }

        [Required]
        public ShoeCategory Category { get; internal set; }

        [Browsable(false)]
        public Manufacturer? Manufacturer { get; internal set; }

        [Browsable(false)]
        public List<ShoeArrivalItem> ArrivalItems { get; internal set; } = [];

        [Browsable(false)]
        public List<ShoeSale> ShoeSales { get; internal set; } = [];

        public Shoe() { }

        public static Shoe CreateEntity(int id, int manufacturerId, string name, decimal price, ShoeCategory category)
        {
            return new Shoe
            {
                Id = id,
                ManufacturerId = manufacturerId,
                Name = name ?? string.Empty,
                Price = price,
                Category = category
            };
        }
    }
}
