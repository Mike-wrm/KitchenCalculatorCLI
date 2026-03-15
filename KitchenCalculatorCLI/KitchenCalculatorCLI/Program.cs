using System;

namespace KitchenCalculatorCLI
{
	internal class Program
	{
		private const string optionsStr = "Select an option:\n\t1. Convert\n\t2.List ingredients\n\t3.List conversion factors\n\t4.Add or edit an ingredient\n\t5. Quit";
		private enum mainOptions
		{
			Convert = 1,
			ListIngredients,
			ListConversions,
			EditIngredient,
			Quit
		}

		static void Main(string[] args)
		{
			MainLoop();
		}

		private static void MainLoop()
		{
			while (true)
			{
				Console.WriteLine(optionsStr);
				string? input = Console.ReadLine();


				if (!int.TryParse(input.Trim(), out int userChoice) || userChoice < (int)mainOptions.Convert || userChoice > (int)mainOptions.Quit)
				{
					Console.WriteLine($"Invalid selection! Please enter a number between {mainOptions.Convert} and {mainOptions.Quit}");
					continue;
				}


				switch ((mainOptions)userChoice)
				{
					case mainOptions.Convert:
						ConvertChoice();
						break;
					case mainOptions.ListIngredients:

						break;
					case mainOptions.ListConversions:

						break;
					case mainOptions.EditIngredient:

						break;
					case mainOptions.Quit:

						return;
				}
			}
		}

		private static void ConvertChoice()
		{


		}

		/* Helper function. Returns a trimmed, non-blank string from the user. */
		private static string GetUserInput(string prompt)
		{
			string userInput;
			do
			{
				Console.WriteLine(prompt);
				userInput = Console.ReadLine() ?? string.Empty;
				if (userInput == string.Empty)
				{
					Console.WriteLine("ERROR: please enter a value");
				}
			} while (userInput == string.Empty);


			return userInput;
		}
	}
}
