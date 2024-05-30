using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeCreatorApp.Util
{
    public static class RecipeBookConstants
    {
        // Constant for the welcome message displayed to the user
        public const string WELCOME_MESSAGE = "Welcome to the Recipe Book!";

        // Constant for the message prompting the user to enter the number of ingredients
        public const string ENTER_AMOUNT_INGREDIENT = "Please enter the number of ingredients:";

        // Constant for the message prompting the user to enter the number of steps
        public const string ENTER_AMOUNT_STEPS = "Please enter the number of steps:";

        // Constant for the message prompting the user to enter the current step
        public const string ENTER_CURRENT_STEP = "Please enter the current step:";

        // Constant for a beautification line used in console output
        public const string BEAUTIFY = "==============================";

        // Constants for different units of measurement
        public const string CUP = "Cup(s)";
        public const string TABLESPOON = "Tablespoon(s)";
        public const string TEASPOON = "Teaspoon(s)";

        // List of predefined food groups
        public static readonly List<string> FOOD_GROUPS = new List<string>
        {
            "Starchy foods",
            "Vegetables and fruits",
            "Dry beans, peas, lentils and soya",
            "Chicken, fish, meat and eggs",
            "Milk and dairy products",
            "Fats and oil",
            "Water"
        };
    } // end of class
} // end of namespace




/*
Bibliography
Doyle, B., 2016. C# PROGRAMMING: FROM PROBLEM ANALYSIS TO PROGRAM DESIGN. 5th ed. Boston: Cengage.
Farrell, J., 2017. Microsoft® Visual C#® 2017. 7th ed. Boston: Cengage.
Perkins, B., Hammer, J. V. & Reid, J. D., 2017. BEGINNING C# 7 Programming with Visual Studio 2017. Indianapolis: John Wiley & Sons, Inc.
*/