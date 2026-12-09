using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoeStore.Entities
{
    public class ShoeArrivalItem
    {
        [Key]
        public int Id { get; internal set; }

        [ForeignKey(nameof(ShoeArrival))]
        [Column("shoe_arrival_id")]
        public int ShoeArrivalId { get; internal set; }

        [ForeignKey(nameof(Shoe))]
        [Column("shoe_id")]
        public int ShoeId { get; internal set; }

        [Column("size")]
        public int Size { get; internal set; }

        [Column("count")]
        public int Count { get; internal set; }

        [Browsable(false)]
        public ShoeArrival? ShoeArrival { get; internal set; }

        [Browsable(false)]
        public Shoe? Shoe { get; internal set; }

        public ShoeArrivalItem() { }

        public static ShoeArrivalItem CreateElement(int id, int shoeId, int size, int count)
        {
            return new ShoeArrivalItem
            {
                Id = id,
                ShoeId = shoeId,
                Size = size,
                Count = count
            };
        }
    }
}
