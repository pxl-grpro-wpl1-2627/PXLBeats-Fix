namespace PXLBeats.Models
{
    public class MenuItem
    {
        private static readonly string[] _allowedCategories = { "Burger", "Snack", "Drink", "Dessert" };

        private string _category;

        public string Name { get; set; }
        public decimal PriceCoins { get; set; }

        public string Category
        {
            get { return _category; }
            set
            {
                if (Array.IndexOf(_allowedCategories, value) == -1)
                {
                    _category = value;
                }
                else
                {
                    _category = "Overig";
                }
            }
        }

        public MenuItem(string name, string category, decimal priceCoins)
        {
            name = name;
            Category = category;
            //PriceCoins = priceCoins => Missing semicolon
            PriceCoins = priceCoins;
        }
    }
}
