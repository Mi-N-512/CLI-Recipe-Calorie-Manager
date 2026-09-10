using System;

namespace RecipeCreatorApp.Util
{
    public static class ExceptionHandler
    {
        // Method to handle invalid menu choice errors
        public static void ErrorMenu()
        {
            Console.WriteLine("Invalid menu choice. Please enter a valid option.");
        }

        // Method to handle errors when no recipes are available
        public static void ErrorRecipe()
        {
            Console.WriteLine("No recipes available. Please create a recipe first.");
        }

        // Overloaded method to handle generic errors with a customizable message
        public static void ErrorMenu(string message = "An error occurred. Please try again.")
        {
            Console.WriteLine(message);
        }
    }//end of class
}//end of namespace

/*
Bibliography
Doyle, B., 2016. C# PROGRAMMING: FROM PROBLEM ANALYSIS TO PROGRAM DESIGN. 5th ed. Boston: Cengage.
Farrell, J., 2017. Microsoft® Visual C#® 2017. 7th ed. Boston: Cengage.
Perkins, B., Hammer, J. V. & Reid, J. D., 2017. BEGINNING C# 7 Programming with Visual Studio 2017. Indianapolis: John Wiley & Sons, Inc.
*/