namespace ChessBoard2_0
{
    internal class Program
    {
        static void Main(string[] args)
        {


            //AI used for the project is CLAUDE. 

            Console.OutputEncoding = System.Text.Encoding.Unicode; //taken from instructions of the project to make squares work otherwise they appear as question marks.

            Console.WriteLine("Välkommen till Schackbräde 2.0!");

            // Main loop. Continues until user says "nej" in the AskToContinue method.
            do
            {

                Console.WriteLine("Vänligen ange ett nummer.");
                string userInput = Console.ReadLine();

                int result = GetUserInput(userInput);

                if (result > 0)
                {
                    DrawChessboard(result);
                }
            }
            while (AskToContinue());

        }

        static int GetUserInput(string userInput) // Validates input and returns valid number or 0 for error - it returns 0 for error because i wrote the method to return an integer, so i chose 0 as an indicator or it doesn't work.
        {
            if ((int.TryParse(userInput, out int numberInput)) && numberInput <= 50 && numberInput >= 3)
            {
                return numberInput;
            }
            else
            {
                Console.WriteLine("Fel inmatning! Prova igen.");
                return 0;
            }
        }

        static void DrawChessboard(int numberInput)  //I asked "How do I print rows and columns?" and used the logic i have learned to create for loops "- if sum is even = black, odd = white
        {
            for (int row = 0; row < numberInput; row++) // Loop through each row of the grid
            {
                for (int column = 0; column < numberInput; column++) // Loop through each column in this row
                {
                    if ((column + row) % 2 == 0) // I kept checking numberInput first instead of using column and rows, AI said "Your if-condition is checking numberInput % 2 == 0 - but numberInput never changes during the loops! So you're checking the same thing every single time." so i fixed it cause realized it only checks the grid size, not position.
                    {
                        Console.Write("◼︎"); // At first i tried it with Console.WriteLine and was confused, got AI help to understand why it doesnt work and i changed it to "Write" instead.
                    }
                    else
                    {
                        Console.Write("◻︎");
                    }
                }
                Console.WriteLine(); // I wrote the the method without this line first and realised it only prints rows, asked AI and it said "because you never tell the console to move to the next line after each row finishes." so i added this.
            }
        }

        static bool AskToContinue() // Keeps asking until user enters "ja" or "nej" and handles the bad input 
        {
            while (true)
            {
                Console.WriteLine("Vill du köra igen? (ja/nej)");
                string input = Console.ReadLine().ToLower();

                if (input == "ja")
                {
                    return true;
                }
                else if (input == "nej")
                {
                    return false;
                }                
                else 
                {
                    Console.WriteLine("Ogiltigt! Skriv 'ja' eller 'nej'.");
                }
            }
        }
    }
}

