using System.Collections.Generic;

namespace Pizza_Bushuev.Classes
{
    public class Dish
    {
        public int id;
        public string name;
        public List<Sizes> sizes = new List<Sizes>();
        public string img;
        public List<Ingredient> ingredients = new List<Ingredient>();
        public string description;
        public int activeSize = 0;
        
    }
}