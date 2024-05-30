using RecipeCreatorApp.Util;
using System;
using System.Collections.Generic;

namespace RecipeCreatorApp.Model
{
    // Class representing a recipe
    public class Recipe
    {
        Menu menu = new Menu();

        // Generic to hold the list of ingredients in the recipe
        public List<Ingredient> Ingredients { get; set; }

        // Generic to hold the list of steps to prepare the recipe
        public List<string> Steps { get; set; }

        // Generic to hold the name of the recipe
        public string Name { get; set; }

        // Default constructor initializing the lists of ingredients and steps
        public Recipe()
        {
            Ingredients = new List<Ingredient>();
            Steps = new List<string>();
        }

        // Constructor that initializes the recipe name and calls the default constructor
        public Recipe(string name) : this()
        {
            Name = name;
        }

        // Method to add an ingredient to the recipe
        public void AddIngredient(string name, int quantity, string unitOfMeasurement, int calories, string foodGroup)
        {
            Ingredients.Add(new Ingredient(name, quantity, unitOfMeasurement, calories, foodGroup));
        }

        // Method to add a step to the recipe
        public void AddStep(string step)
        {
            Steps.Add(step);
        }

        // Method to check if the total calories of the recipe exceed a given limit
        public bool CheckCalorieLimit(int calorieLimit)
        {
            int totalCalories = 0;
            foreach (var ingredient in Ingredients)
            {
                totalCalories += ingredient.Calories;
            }
            return menu.CheckTotalCal(totalCalories);
        }

        // Method to display the recipe details including name, ingredients, and steps
        public void DisplayRecipe()
        {
            Console.WriteLine($"\nRecipe Name: {Name}");
            Console.WriteLine("Ingredients:");
            foreach (var ingredient in Ingredients)
            {
                Console.WriteLine($"- {ingredient.Name}, {ingredient.Quantity} {ingredient.UnitOfMeasurement}, {ingredient.Calories} calories, {ingredient.FoodGroup}");
            }
            Console.WriteLine("Steps:");
            for (int i = 0; i < Steps.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {Steps[i]}");
            }
        }

        // Method to calculate and return the total calories of the recipe
        public int GetTotalCalories()
        {
            int totalCalories = 0;
            foreach (var ingredient in Ingredients)
            {
                totalCalories += ingredient.Calories;
            }
            return totalCalories;
        }

    } // end of class

} // end of namespace


/*
Bibliography
Doyle, B., 2016. C# PROGRAMMING: FROM PROBLEM ANALYSIS TO PROGRAM DESIGN. 5th ed. Boston: Cengage.
Farrell, J., 2017. Microsoft® Visual C#® 2017. 7th ed. Boston: Cengage.
Perkins, B., Hammer, J. V. & Reid, J. D., 2017. BEGINNING C# 7 Programming with Visual Studio 2017. Indianapolis: John Wiley & Sons, Inc.
*/