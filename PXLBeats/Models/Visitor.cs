namespace PXLBeats.Models
{
    public class Visitor
    {
        private decimal _balanceCoins;

        public string Name { get; set; }
        public string WristbandCode { get; set; }
        public bool IsVip { get; set; }
        public List<MenuItem> OrderedItems { get; set; }

        public decimal BalanceCoins
        {
            get { return _balanceCoins; }
            set
            {
                //BUG-04: set _balanceCoins field instead of property
                if (value < 0)
                {
                    _balanceCoins = 0; 
                }
                else
                {
                    _balanceCoins = value;
                }
            }
        }

        public Visitor(string name, string wristbandCode, decimal initialCoins)
        {
            Name = name;
            WristbandCode = wristbandCode;
            IsVip = wristbandCode.StartsWith("VIP-");
            BalanceCoins = initialCoins;
            //BUG-12: Initialise list before using it
            OrderedItems = new List<MenuItem>(); 
        }

        public decimal CalculateFinalPrice(MenuItem item)
        {
            decimal price = item.PriceCoins;

            if (IsVip)
            {
                int vipDiscountPercentage = 20;
                decimal discount = price * (vipDiscountPercentage / 100M); //BUG-11: use a decimal instead of an integer for the division
                price -= discount;
            }

            return Math.Round(price, 2);
        }

        /// <summary>
        /// Probeer een MenuItem toe te voegen aan de bestaande bestelling
        /// </summary>
        /// <param name="item">Het gekozen menuitem</param>
        /// <param name="paidCoins">Te betalen coins</param>
        /// <returns></returns>
        public bool TryOrderItem(MenuItem item, out decimal paidCoins)
        {
            paidCoins = CalculateFinalPrice(item);

            //BUG-10: use less then instead of greater then
            if (BalanceCoins < paidCoins)
            {
                return false;
            }

            BalanceCoins -= paidCoins;
            OrderedItems.Add(item);
            return true;
        }
    }
}
