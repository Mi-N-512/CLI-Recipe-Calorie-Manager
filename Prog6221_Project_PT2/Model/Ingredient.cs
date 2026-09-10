namespace RecipeCreatorApp.Model
{
    public class Ingredient
    {
        // Generic to hold the name of the ingredient
        public string Name { get; set; }

        // Generic to hold the quantity of the ingredient
        public int Quantity { get; set; }

        // Generic to hold the unit of measurement for the quantity
        public string UnitOfMeasurement { get; set; }

        // Generic to hold the number of calories in the ingredient
        public int Calories { get; set; }

        // Generic to hold the food group of the ingredient (e.g., vegetable, protein)
        public string FoodGroup { get; set; }

        // Constructor to initialize a new instance of the Ingredient class with specified values
        public Ingredient(string name, int quantity, string unitOfMeasurement, int calories, string foodGroup)
        {
            Name = name;
            Quantity = quantity;
            UnitOfMeasurement = unitOfMeasurement;
            Calories = calories;
            FoodGroup = foodGroup;
        }
    }// end of class
}//end of namespace



/*
Bibliography
Doyle, B., 2016. C# PROGRAMMING: FROM PROBLEM ANALYSIS TO PROGRAM DESIGN. 5th ed. Boston: Cengage.
Farrell, J., 2017. Microsoft® Visual C#® 2017. 7th ed. Boston: Cengage.
Perkins, B., Hammer, J. V. & Reid, J. D., 2017. BEGINNING C# 7 Programming with Visual Studio 2017. Indianapolis: John Wiley & Sons, Inc.
*/