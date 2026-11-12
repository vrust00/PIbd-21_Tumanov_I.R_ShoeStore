using ShoeStore.Entities;
using ShoeStore.Entities.Enums;
using ShoeStore.Repositories;

namespace ShoeStore.Repositories.Implementations
{
    internal class ShoeRepository : IShoeRepository
    {
        public void CreateShoe(Shoe shoe) { }
        public void DeleteShoe(int id) { }
        public void UpdateShoe(Shoe shoe) { }
        public IEnumerable<Shoe> ReadShoes() => [];

        public Shoe ReadShoeById(int id)
        {
            return Shoe.CreateEntity(0, 0, string.Empty, 0, ShoeCategory.None);
        }
    }
}