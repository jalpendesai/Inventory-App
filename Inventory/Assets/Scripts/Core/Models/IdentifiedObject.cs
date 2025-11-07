namespace Inventory.Core.Models
{
    public class IdentifiedObject
    {
        public string Name { get; }
        public int Quantity { get; }

        public IdentifiedObject(string name, int quantity)
        {
            Name = name;
            Quantity = quantity;
        }
    }
}
