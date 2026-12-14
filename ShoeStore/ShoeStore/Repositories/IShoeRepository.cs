using ShoeStore.Entities;

namespace ShoeStore.Repositories;

public interface IShoeRepository
{
    IEnumerable<Shoe> ReadShoes();
    Shoe ReadShoeById(int id);
    void CreateShoe(Shoe shoe);
    void UpdateShoe(Shoe shoe);
    void DeleteShoe(int id);
}