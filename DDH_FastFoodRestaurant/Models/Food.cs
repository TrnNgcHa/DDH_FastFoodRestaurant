namespace DDH_FastFoodRestaurant.Models
{
    public class Food
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public decimal Price { get; set; }
        public int Calories { get; set; }
        public int ProteinInGrams { get; set; }
        public int FatInGrams { get; set; }

    }
}
