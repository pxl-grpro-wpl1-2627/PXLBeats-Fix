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
                //BUG-09
                //if (Array.IndexOf(_allowedCategories, value) == -1)
                if (Array.IndexOf(_allowedCategories, value) != -1)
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
            //BUG-08: Initialise property instead of parameter
            Name = name;
            Category = category;
            //PriceCoins = priceCoins => Missing semicolon
            PriceCoins = priceCoins;
        }

        //BUG-08: override ToString to display MenuItem-objects in console
        public override string ToString()
        {
            return $"{Name} [{Category}] - {PriceCoins:F2} Coins";
        }
    }
}
