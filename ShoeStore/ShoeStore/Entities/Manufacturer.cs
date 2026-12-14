using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoeStore.Entities
{
    public class Manufacturer
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [Column("name")]
        public string Name { get; internal set; } = string.Empty;

        [Browsable(false)]
        public List<Shoe> Shoes { get; internal set; } = [];

        public Manufacturer() { }

        public static Manufacturer CreateEntity(int id, string name)
        {
            return new Manufacturer
            {
                Id = id,
                Name = name ?? string.Empty
            };
        }
    }
}
