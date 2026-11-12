namespace ShoeStore.Entities
{
    public class Manufacturer
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;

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
