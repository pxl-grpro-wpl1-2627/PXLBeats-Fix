namespace PXLBeats.Models
{
    public class FoodTruck
    {
        public string Name { get; set; }
        public string Cuisine { get; set; }
        public List<MenuItem> Menu { get; set; }

        public FoodTruck(string name, string cuisine, List<MenuItem> menu)
        {
            Name = name;
            Cuisine = cuisine;
            Menu = menu;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string Describe()
        {
            //return $"{Name} ({Cuisine}) - {Menu.Count} gerechten" => missing semicolon
            return $"{Name} ({Cuisine}) - {Menu.Count} gerechten";
        }
    }
}
