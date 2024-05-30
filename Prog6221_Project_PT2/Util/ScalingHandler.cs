using RecipeCreatorApp.Model;
using System.Collections.Generic; 

namespace RecipeCreatorApp.Util
{
    public static class ScalingHandler
    {
        // Method to scale the quantities of ingredients in a list of recipes by a specified scale factor
        public static void ScaleRecipe(List<Recipe> recipes, double scale)
        {
            // Iterate through each recipe in the list
            foreach (Recipe recipe in recipes)
            {
                // Iterate through each ingredient in the recipe
                foreach (var ingredient in recipe.Ingredients)
                {
                    // Scale the quantity of the ingredient by the given scale factor
                    ingredient.Quantity = (int)(ingredient.Quantity * scale);
                }
            }
        }

    } // end of class

} // end of namespace


/*
Bibliography
Doyle, B., 2016. C# PROGRAMMING: FROM PROBLEM ANALYSIS TO PROGRAM DESIGN. 5th ed. Boston: Cengage.
Farrell, J., 2017. Microsoft® Visual C#® 2017. 7th ed. Boston: Cengage.
Perkins, B., Hammer, J. V. & Reid, J. D., 2017. BEGINNING C# 7 Programming with Visual Studio 2017. Indianapolis: John Wiley & Sons, Inc.
*/