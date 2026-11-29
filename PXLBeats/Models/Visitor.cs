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
                if (value < 0)
                {
                    BalanceCoins = 0;
                }
                else
                {
                    BalanceCoins = value;
                }
            }
        }

        public Visitor(string name, string wristbandCode, decimal initialCoins)
        {
            Name = name;
            WristbandCode = wristbandCode;
            IsVip = wristbandCode.StartsWith("VIP-");
            BalanceCoins = initialCoins;
        }

        public decimal CalculateFinalPrice(MenuItem item)
        {
            decimal price = item.PriceCoins;

            if (IsVip)
            {
                int vipDiscountPercentage = 20;
                decimal discount = price * (vipDiscountPercentage / 100);
                price -= discount;
            }

            return Math.Round(price, 2);
        }

        public bool TryOrderItem(MenuItem item, out decimal paidCoins)
        {
            paidCoins = CalculateFinalPrice(item);

            if (BalanceCoins >= paidCoins)
            {
                return false;
            }

            BalanceCoins -= paidCoins;
            OrderedItems.Add(item);
            return true;
        }
    }
}
