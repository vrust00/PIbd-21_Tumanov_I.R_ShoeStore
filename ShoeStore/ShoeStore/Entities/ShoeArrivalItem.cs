using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoeStore.Entities
{
    public class ShoeArrivalItem
    {
        public int Id { get; private set; }
        public int ShoeId { get; private set; }
        public int Size { get; private set; }
        public int Count { get; private set; }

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
