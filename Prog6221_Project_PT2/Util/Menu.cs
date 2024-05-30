using RecipeCreatorApp.Model;
using RecipeCreatorApp.Util;
using System;
using System.Collections.Generic;

namespace RecipeCreatorApp.Util
{
    public class Menu
    {
        // Delegate for handling calorie notification events
        public delegate void CalorieNotificationHandler(string message);

        public Func<int, bool> CheckTotalCal = (cal) =>
        {
            return (cal > 300);
        };

        // Event triggered when the calorie limit is exceeded
        public event CalorieNotificationHandler OnCalorieLimitExceeded;

        // Method to display the menu and handle user input
        public void DisplayMenu()
        {
            List<Recipe> recipes = new List<Recipe>();
            Recipe currentRecipe = null;

            OnCalorieLimitExceeded += NotifyCalorieLimitExceeded;

            while (true)
            {
                PrintUtil.DisplayMenuOptions();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter recipe name: ");
                        string recipeName = Console.ReadLine();
                        currentRecipe = new Recipe(recipeName);
                        recipes.Add(currentRecipe);
                        AddIngredients(currentRecipe);
                        AddSteps(currentRecipe);
                        break;
                    case "2":
                        DisplayRecipes(recipes);
                        break;
                    case "3":
                        DeleteRecipe(recipes);
                        break;
                    case "4":
                        DisplayScalingMenu(currentRecipe);
                        break;
                    case "5":
                        DisplayOriginalRecipe(currentRecipe);
                        break;
                    case "6":
                        return;
                    default:
                        ExceptionHandler.ErrorMenu();
                        break;
                }
            }
        }

        // Method to add ingredients to a recipe
        private void AddIngredients(Recipe recipe)
        {
            Console.WriteLine(RecipeBookConstants.ENTER_AMOUNT_INGREDIENT);
            int ingredientCount = int.Parse(Console.ReadLine());

            for (int i = 0; i < ingredientCount; i++)
            {
                Console.Write("Enter ingredient name: ");
                string name = Console.ReadLine();
                Console.Write("Enter ingredient quantity: ");
                int quantity = int.Parse(Console.ReadLine());
                Console.Write("Enter ingredient unit number (1.CUP/S , 2.TABLESPOON/S , 3.TEASPOON/S): ");
                string unit = Console.ReadLine();
                switch (unit)
                {
                    case "1":
                        unit = RecipeBookConstants.CUP;
                        break;
                    case "2":
                        unit = RecipeBookConstants.TABLESPOON;
                        break;
                    case "3":
                        unit = RecipeBookConstants.TEASPOON;
                        break;
                    default:
                        Console.WriteLine("Invalid unit number. Please enter a valid number.");
                        break;
                }
                Console.Write("Enter ingredient calories: ");
                int calories = int.Parse(Console.ReadLine());
                string foodGroup = SelectFoodGroup();

                recipe.AddIngredient(name, quantity, unit, calories, foodGroup);

                // Check if the total calories exceed the limit and notify if necessary
                if (recipe.CheckCalorieLimit(300))
                {
                    OnCalorieLimitExceeded?.Invoke($"Warning: The recipe '{recipe.Name}' exceeds 300 calories.");
                }
            }

            Console.WriteLine($"Total Calories for '{recipe.Name}': {recipe.GetTotalCalories()}");
        }

        // Method to select a food group from a predefined list
        public string SelectFoodGroup()
        {
            while (true)
            {
                Console.WriteLine("Select the food group by inputting the number:");
                for (int i = 0; i < RecipeBookConstants.FOOD_GROUPS.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {RecipeBookConstants.FOOD_GROUPS[i]}");
                }

                string input = Console.ReadLine();
                if (int.TryParse(input, out int choice) && choice >= 1 && choice <= RecipeBookConstants.FOOD_GROUPS.Count)
                {
                    return RecipeBookConstants.FOOD_GROUPS[choice - 1];
                }
                else
                {
                    ExceptionHandler.ErrorMenu("Invalid selection. Please choose a valid number.");
                }
            }
        }

        // Method to add steps to a recipe
        private void AddSteps(Recipe recipe)
        {
            Console.WriteLine(RecipeBookConstants.ENTER_AMOUNT_STEPS);
            int stepCount = int.Parse(Console.ReadLine());

            for (int i = 0; i < stepCount; i++)
            {
                Console.Write("Enter step description: ");
                string stepDescription = Console.ReadLine();
                recipe.AddStep(stepDescription);
            }
        }

        // Method to display all recipes
        private void DisplayRecipes(List<Recipe> recipes)
        {
            if (recipes == null || recipes.Count == 0)
            {
                Console.WriteLine("No recipes to display.");
                return;
            }

            // Sort recipes by name
            recipes.Sort((x, y) => string.Compare(x.Name, y.Name));

            // Display each recipe
            foreach (var recipe in recipes)
            {
                recipe.DisplayRecipe();
                Console.WriteLine($"Total Calories: {recipe.GetTotalCalories()}");

                // Check if the total calories exceed the limit and notify if necessary
                if (recipe.CheckCalorieLimit(300))
                {
                    OnCalorieLimitExceeded?.Invoke($"Warning: The recipe '{recipe.Name}' exceeds 300 calories.");
                }

                // Beautify output
                Console.WriteLine(RecipeBookConstants.BEAUTIFY);
            }
        }

        // Method to delete a recipe by name
        private void DeleteRecipe(List<Recipe> recipes)
        {
            Console.Write("Enter recipe name to delete: ");
            string recipeName = Console.ReadLine();
            Recipe recipeToDelete = recipes.FirstOrDefault(r => r.Name == recipeName);
            if (recipeToDelete != null)
            {
                recipes.Remove(recipeToDelete);
                Console.WriteLine($"Recipe '{recipeName}' deleted.");
            }
            else
            {
                Console.WriteLine("Recipe not found.");
            }
        }

        // Method to display the scaling menu and scale the recipe
        private void DisplayScalingMenu(Recipe currentRecipe)
        {
            if (currentRecipe == null)
            {
                Console.WriteLine("Please create a recipe first.");
                return;
            }

            PrintUtil.DisplayScalingMenuOptions();
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ScalingHandler.ScaleRecipe(new List<Recipe> { currentRecipe }, 0.5);
                    break;
                case "2":
                    ScalingHandler.ScaleRecipe(new List<Recipe> { currentRecipe }, 2.0);
                    break;
                case "3":
                    ScalingHandler.ScaleRecipe(new List<Recipe> { currentRecipe }, 3.0);
                    break;
                case "4":
                    Console.WriteLine("Exiting the recipe scaling menu...");
                    return;
                default:
                    ExceptionHandler.ErrorMenu();
                    break;
            }

            currentRecipe.DisplayRecipe();
        }

        // Method to display the original recipe
        private void DisplayOriginalRecipe(Recipe currentRecipe)
        {
            if (currentRecipe == null)
            {
                Console.WriteLine("Please create a recipe first.");
                return;
            }

            currentRecipe.DisplayRecipe();
        }

        // Method to handle the calorie limit exceeded notification
        private void NotifyCalorieLimitExceeded(string message)
        {
            Console.WriteLine(message);
        }
    } // end of class
} // end of namespace



/*
Bibliography
Doyle, B., 2016. C# PROGRAMMING: FROM PROBLEM ANALYSIS TO PROGRAM DESIGN. 5th ed. Boston: Cengage.
Farrell, J., 2017. Microsoft® Visual C#® 2017. 7th ed. Boston: Cengage.
Perkins, B., Hammer, J. V. & Reid, J. D., 2017. BEGINNING C# 7 Programming with Visual Studio 2017. Indianapolis: John Wiley & Sons, Inc.
*/