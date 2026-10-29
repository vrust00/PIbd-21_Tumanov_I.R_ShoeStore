using ShoeStore.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStore.Entities
{
    public class Shoe
    {
        public int Id { get; private set; }
        public int ManufacturerId { get; private set; }
        public string Name { get;    private set; } = string.Empty;
        public decimal Price { get; private set; }
        public ShoeCategory Category { get; private set; }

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
