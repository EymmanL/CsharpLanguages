namespace UrbanSilogRemake
{
    public sealed class InventoryProduct(string name, string description, string category, decimal price, int stock, int reorderLevel)
    {
        public string Name { get; set; } = name;
        public string Description { get; set; } = description;
        public string Category { get; set; } = category;
        public decimal Price { get; set; } = price;
        public int Stock { get; set; } = stock;
        public int ReorderLevel { get; set; } = reorderLevel;
        public string StockStatus => Stock <= ReorderLevel ? "Low stock" : "In stock";
    }
}
