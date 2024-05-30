using System;

namespace RecipeCreatorApp.Util
{
    public static class PrintUtil
    {
        // Method to display the welcome message
        public static void DisplayWelcomeMessage()
        {
            Console.WriteLine(RecipeBookConstants.WELCOME_MESSAGE);
        }

        // Method to display a message prompting the user to enter the amount of ingredients
        public static void DisplayEnterAmountIngredients()
        {
            Console.WriteLine(RecipeBookConstants.ENTER_AMOUNT_INGREDIENT);
        }

        // Method to display a message prompting the user to enter the amount of steps
        public static void DisplayEnterAmountSteps()
        {
            Console.WriteLine(RecipeBookConstants.ENTER_AMOUNT_STEPS);
        }

        // Method to display a message prompting the user to enter the current step
        public static void DisplayEnterCurrentStep()
        {
            Console.WriteLine(RecipeBookConstants.ENTER_CURRENT_STEP);
        }

        // Method to display the main menu options
        public static void DisplayMenuOptions()
        {
            Console.WriteLine(RecipeBookConstants.BEAUTIFY);
            DisplayWelcomeMessage();
            Console.WriteLine(RecipeBookConstants.BEAUTIFY);
            Console.WriteLine("1.Enter new recipe");
            Console.WriteLine("2.Display all recipes");
            Console.WriteLine("3.Delete recipe");
            Console.WriteLine("4.Display scaling menu");
            Console.WriteLine("5.Display current recipe");
            Console.WriteLine("6.Exit");
            Console.WriteLine(RecipeBookConstants.BEAUTIFY);
            Console.Write("Enter your choice: ");
        }

        // Method to display the scaling menu options
        public static void DisplayScalingMenuOptions()
        {
            Console.WriteLine("");
            Console.WriteLine("1.Half (0.5)");
            Console.WriteLine("2.Double (2)");
            Console.WriteLine("3.Triple (3)");
            Console.WriteLine("4.Exit");
            Console.WriteLine(RecipeBookConstants.BEAUTIFY);
            Console.Write("Enter your choice: ");
            Console.WriteLine("");
        }

    } // end of class
} // end of namespace 


/*
Bibliography
Doyle, B., 2016. C# PROGRAMMING: FROM PROBLEM ANALYSIS TO PROGRAM DESIGN. 5th ed. Boston: Cengage.
Farrell, J., 2017. Microsoft® Visual C#® 2017. 7th ed. Boston: Cengage.
Perkins, B., Hammer, J. V. & Reid, J. D., 2017. BEGINNING C# 7 Programming with Visual Studio 2017. Indianapolis: John Wiley & Sons, Inc.
*/