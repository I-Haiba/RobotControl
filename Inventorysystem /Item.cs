namespace InventorySystem
{
    public class Item
    {
        public string Name { get; set; }
        public decimal PricePerUnit { get; set; }
        public uint InventoryLocation { get; set; } // box position (1=a, 2=b, 3=c)
    }
}