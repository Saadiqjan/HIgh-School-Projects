// Author: Saadiq Shahsamand
// File Name: Program.cs
// Project Name: ShahsamandSPass1
// Creation Date: Sept. 15 2023
// Modified Date: Sept. 25 2023
// Description: This program will allow two players to play ultimate tic-tac-toe with each other
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace UltimateTTT
{
    class Program
    {
        //Store possible menu choices for the user as constants
        const int MENU = 0;
        const int GAMEPLAY = 1;
        const int GAME_STATS = 2;
        const int EXIT = 3;

        //Store the y position of the title when displayed
        const int TITLE_YPOS = 3;

        //Store the y position of the menu options when displayed
        const int MENU_YPOS = 12;

        //Store the y position of the statistics table when displayed
        const int STAT_YPOS = 5;

        //Store the position of the spots on the board
        const int ROW_POS = 2;
        const int ROW_OFFSET1 = 2;
        const int ROW_OFFSET2 = 6;
        const int COL_POS = 9;
        const int COL_OFFSET1 = 4;
        const int COL_OFFSET2 = 12;

        //Store the positions of the spots on the side board
        const int ROW_POS2 = 8;
        const int ROW_OFFSET3 = 2;
        const int COL_POS2 = 54;
        const int COL_OFFSET3 = 4;

        //Store ints representing each type of data stored in the game stats array
        const int X_WINS = 0;
        const int O_WINS = 1;
        const int TIES = 2;

        //Store integer values for each player
        const int xPlayerInt = 1;
        const int oPlayerInt = 2;

        //Setup objects for reading from and writing to files
        static StreamWriter outFile;
        static StreamReader inFile;

        //Store the length of the tic tac toe board
        const int BOARD_LENGTH = 3;

        //Store the tic tac toe board
        static string[,][,] board = new string[BOARD_LENGTH, BOARD_LENGTH][,];

        //Store the win status of each big board
        static string[,] boardStatus = { {" ", " ", " "}, {" ", " ", " "}, {" ", " ", " "} };

        //Store the board and spot selected by the user
        static int[] boardSelected = new int[2];
        static int[] spotSelected = new int[2];

        //Store the statistics of the game
        static int[] gameStats = new int[3];

        //Store the total number of games player
        static int gamesPlayed = 0;

        //Store game state choice of user
        static int userChoice = 0;

        //Store the winner of the game last played
        static string gameWinner;

        //Store how many times X or O has won
        static int[] winsCount = new int[] { 0, 0 };

        //Keep track of if the game or match is done or not
        static bool gameDone = false;
        static bool matchDone = false;

        static void Main(string[] args)
        {
            //Read in and store game statistics
            ReadGameStats();

            //Calculate the total number of games played
            gamesPlayed = gameStats[X_WINS] + gameStats[O_WINS] + gameStats[TIES];

            //Execute while game is not done
            while (!gameDone)
            {
                //Execute code corresponding with the users choice
                switch (userChoice)
                {
                    case MENU:
                        //Get input from the user for the meni
                        GetMenuInput();
                        break;
                    case GAMEPLAY:
                        //Clear the console
                        Console.Clear();

                        //Setup the game
                        SetupGame();

                        //Display the game to the user
                        DisplayGame();

                        //Execute the gameplay logic
                        PlayGame();
                        break;
                    case GAME_STATS:
                        //Display the stats to the user
                        DisplayStats();
                        break;
                    case EXIT:
                        //Set gameDone to true in order to end program
                        gameDone = true;
                        break;
                }
            }
        }

        //Pre: None
        //Post: None
        //Desc: Get input from the user for the menu
        static private void GetMenuInput()
        {
            //Keep track of whether the users input was valid or not
            bool validInput = false;

            //Execute while the user's input is invalid
            while (!validInput)
            {
                //Display the menu to the user
                DisplayMenu();

                //Attempt to get user input and catch any errors that occur
                try
                {
                    //Read and store user's menu choice
                    userChoice = Convert.ToInt32(Console.ReadLine());

                    //Check if user input is between 1 and 3
                    if (userChoice > 0 && userChoice < 4)
                    {
                        //Set valid input to true
                        validInput = true;
                    }
                    else
                    {
                        //Display error message to user
                        Console.WriteLine("ERROR: invalid input. Press ENTER to try again");
                        Console.ReadLine();

                        //Clear the console
                        Console.Clear();
                    }
                }
                catch (FormatException fe)
                {
                    //Display error message to the user
                    Console.WriteLine("ERROR: invalid input. Press ENTER to try again");
                    Console.ReadLine();

                    //Clear the console
                    Console.Clear();
                }
            }
        }

        //Pre: text string to display, a colour for the text, the y position for the text
        //Post: None
        //Desc: align text to be in the center of the screen
        static private void WriteCenterText(string text, ConsoleColor colour, int yPos)
        {
            //Set the cursor position
            Console.SetCursorPosition((Console.WindowWidth / 2 - text.Length / 2), yPos);

            //Change the text colour
            Console.ForegroundColor = colour;

            //Display the text
            Console.WriteLine(text);

            //Reset the text colour
            Console.ResetColor();
        }

        //Pre: text string to display, a colour for the text, the x position for the text, the y position for the text
        //Post: None
        //Desc: Display text at a specific position
        static private void WriteText(string text, ConsoleColor colour, int xPos, int yPos)
        {
            //Set the cursor position
            Console.ForegroundColor = colour;
            
            //Change the text colour
            Console.SetCursorPosition(xPos, yPos);

            //Display the text
            Console.WriteLine(text);

            //Reset the text colour
            Console.ResetColor();
        }

        //Pre: None
        //Post: None
        //Desc: Display the menu to the user
        static private void DisplayMenu()
        {
            //Display the title
            WriteCenterText(@"___________.__               ___________                     ___________           ", ConsoleColor.Red, TITLE_YPOS);
            WriteCenterText(@" \__    ___/|__| ____         \__    ___/____    ____         \__    ___/___   ____ ", ConsoleColor.Red, TITLE_YPOS + 1);
            WriteCenterText(@"   |    |   |  |/ ___\   ______ |    |  \__  \ _/ ___\   ______ |    | /  _ \_/ __ \ ", ConsoleColor.Red, TITLE_YPOS + 2);
            WriteCenterText(@"   |    |   |  \  \___  /_____/ |    |   / __ \\  \___  /_____/ |    |(  <_> )  ___/ ", ConsoleColor.Red, TITLE_YPOS + 3);
            WriteCenterText(@"   |____|   |__|\___  >         |____|  (____  /\___  >         |____| \____/ \___  >", ConsoleColor.Red, TITLE_YPOS + 4);
            WriteCenterText(@"                    \/                       \/     \/                            \/ ", ConsoleColor.Red, TITLE_YPOS + 5);

            //Display the menu options
            WriteCenterText("1) Play", ConsoleColor.Gray, MENU_YPOS);
            WriteCenterText("2) Stat", ConsoleColor.Gray, MENU_YPOS + 2);
            WriteCenterText("3) Exit", ConsoleColor.Gray, MENU_YPOS + 4);

            //Display the cursor showing where the users text will show
            WriteCenterText(">>", ConsoleColor.Yellow, MENU_YPOS + 6);
            
            //Set the cursor position to be next to the cursor
            Console.SetCursorPosition((Console.BufferWidth / 2 + 2), MENU_YPOS + 6);
        }

        //Pre: None
        //Post: None
        //Desc: Display the game statistics to the user
        static private void DisplayStats()
        {
            //Clear the console
            Console.Clear();

            //Display the table for the game statistics
            WriteCenterText("Game Statistics", ConsoleColor.White, STAT_YPOS);
            WriteCenterText("╔══════════════╦════════╦════════╦══════╗", ConsoleColor.Yellow, STAT_YPOS + 1);
            WriteCenterText("║ Games Played ║ X wins ║ O wins ║ Ties ║", ConsoleColor.Yellow, STAT_YPOS + 2);
            WriteCenterText("╠══════════════╬════════╬════════╬══════╣", ConsoleColor.Yellow, STAT_YPOS + 3);
            WriteCenterText("║              ║        ║        ║      ║", ConsoleColor.Yellow, STAT_YPOS + 4);
            WriteCenterText("╚══════════════╩════════╩════════╩══════╝", ConsoleColor.Yellow, STAT_YPOS + 5);

            //Display the statistics of the game in the table
            WriteText(Convert.ToString(gamesPlayed), ConsoleColor.Gray, 42, STAT_YPOS + 4);
            WriteText(Convert.ToString(gameStats[X_WINS]), ConsoleColor.Blue, 57, STAT_YPOS + 4);
            WriteText(Convert.ToString(gameStats[O_WINS]), ConsoleColor.Green, 66, STAT_YPOS + 4);
            WriteText(Convert.ToString(gameStats[TIES]), ConsoleColor.DarkCyan, 75, STAT_YPOS + 4);

            //Display a message informing the user how to return to the menu
            WriteCenterText("Press ENTER to return to menu", ConsoleColor.Green, STAT_YPOS + 7);
            Console.ReadLine();

            //Clear the console
            Console.Clear();

            //Set user choice to menu
            userChoice = MENU;
        }

        //Pre: None
        //Post: None
        //Desc: Setup the spots on each board to be numbered 1 through 9
        static private void SetupGame()
        {
            //Store
            int count;

            //Loop thorugh and initialize each small board while numbering the spots from 1-9
            for (int i = 0; i < BOARD_LENGTH; i++)
            {
                //Loop through each col of the big board
                for (int j = 0; j < BOARD_LENGTH; j++)
                {
                    //Initalize that each spot of the array
                    board[i, j] = new string[BOARD_LENGTH, BOARD_LENGTH];

                    //Set count to 1
                    count = 1;

                    //Loop through each row of the small board
                    for (int k = 0; k < BOARD_LENGTH; k++)
                    {
                        //Loop through each col of the small board
                        for (int l = 0; l < BOARD_LENGTH; l++)
                        {
                            //Set the spot to count
                            board[i, j][k, l] = Convert.ToString(count);

                            //Increase count
                            count++;
                        }
                    }
                }
            }

            //Loop through and reset board status
            for (int i = 0; i < BOARD_LENGTH; i++)
            {
                for (int j = 0; j < BOARD_LENGTH; j++)
                {
                    boardStatus[i, j] = "0";
                }
            }

            //Reset game winner
            gameWinner = " ";

            //Reset win count
            winsCount[xPlayerInt - 1] = 0;
            winsCount[oPlayerInt - 1] = 0;

            //Reset board selected
            boardSelected[0] = 0;
            boardSelected[1] = 0;
        }

        //Pre: None
        //Post: None
        //Desc: Display the ultimate tic tac toe board
        static private void DisplayGame()
        {
            //Clear the console
            Console.Clear();

            //Display the board
            Console.WriteLine("\t     0           1           2\n");
            Console.WriteLine("\t   │   │   ║   │   │   ║   │   │   ");
            Console.WriteLine("\t───┼───┼───║───┼───┼───║───┼───┼───");
            Console.WriteLine("\t   │   │   ║   │   │   ║   │   │     0");
            Console.WriteLine("\t───┼───┼───║───┼───┼───║───┼───┼───");
            Console.WriteLine("\t   │   │   ║   │   │   ║   │   │   ");
            Console.WriteLine("\t═══════════╬═══════════╬═══════════");
            Console.WriteLine("\t   │   │   ║   │   │   ║   │   │                │   │   ");
            Console.WriteLine("\t───┼───┼───║───┼───┼───║───┼───┼───          ───┼───┼───");
            Console.WriteLine("\t   │   │   ║   │   │   ║   │   │     1          │   │   ");
            Console.WriteLine("\t───┼───┼───║───┼───┼───║───┼───┼───          ───┼───┼───");
            Console.WriteLine("\t   │   │   ║   │   │   ║   │   │                │   │   ");
            Console.WriteLine("\t═══════════╬═══════════╬═══════════");
            Console.WriteLine("\t   │   │   ║   │   │   ║   │   │   ");
            Console.WriteLine("\t───┼───┼───║───┼───┼───║───┼───┼───");
            Console.WriteLine("\t   │   │   ║   │   │   ║   │   │     2");
            Console.WriteLine("\t───┼───┼───║───┼───┼───║───┼───┼───");
            Console.WriteLine("\t   │   │   ║   │   │   ║   │   │   ");

            //Display the spots onto board
            DisplaySpots();
        }

        //Pre: None
        //Post: None
        //Desc: Execute the code for running the game
        static private void PlayGame()
        {
            //Store whether a small board has been selected or not
            bool smallBoardSelected = false;

            //Temporarily store user input
            string line;
            string[] data;

            //Store which turn it currently is
            int turn = xPlayerInt;

            //Store whether or not a user entered in a valid input
            bool validInput1 = false;
            bool validInput2 = false;

            //Store which spot the user selected
            string spot;

            //Execute while the match is not done
            while (!matchDone)
            {
                //Display which players turn it is
                WriteText("Player " + turn + "'s turn", ConsoleColor.Magenta, 0, 20);

                //Check if a small board is selected or not
                if (!smallBoardSelected || boardStatus[boardSelected[0], boardSelected[1]] == "X" || boardStatus[boardSelected[0], boardSelected[1]] == "O" || boardStatus[boardSelected[0], boardSelected[1]] == "T")
                {
                    //Set valid input to false
                    validInput1 = false;

                    //Execute while user has not entered in a valid input
                    while (!validInput1)
                    {
                        //Display instructions telling the user to pick a board to play
                        WriteText("Please select a board to play on using the displayed system (row,col)", ConsoleColor.Magenta, 0, 21);

                        //Attempt to store user input and catch any errors
                        try
                        {
                            //Store the user input
                            line = Console.ReadLine();

                            //Split user input into two elements
                            data = line.Split(',');

                            //Store each element
                            boardSelected[0] = Convert.ToInt32(data[1]);
                            boardSelected[1] = Convert.ToInt32(data[0]);

                            //Check if the board the user has chosen can be played on
                            if (boardStatus[boardSelected[0], boardSelected[1]] != "X" && boardStatus[boardSelected[0], boardSelected[1]] != "O" && boardStatus[boardSelected[0], boardSelected[1]] != "T")
                            {
                                //Set valid input to true
                                validInput1 = true;
                            }
                            else
                            {
                                //Write over any text below the board
                                for (int i = 0; i < 5; i++)
                                {
                                    WriteText("                                                                                      ", ConsoleColor.Magenta, 0, (21 + i));
                                }

                                //Display error message
                                WriteText("Invalid input: Board is not available. press ENTER to try again", ConsoleColor.Magenta, 0, 21);

                                //Pause code until user presses enter
                                Console.ReadLine();

                                //Write over text with nothing
                                WriteText("                                                                              ", ConsoleColor.Magenta, 0, 21);
                            }
                        }
                        catch (Exception e)
                        {
                            //Write over any text below
                            for (int i = 0; i < 5; i++)
                            {
                                WriteText("                                                                                         ", ConsoleColor.Magenta, 0, (21 + i));
                            }

                            //Display error message
                            WriteText("Invalid input: Incorrect format. press ENTER to try again", ConsoleColor.Magenta, 0, 21);

                            //Pause code until user presses enter
                            Console.ReadLine();

                            //Write over text with nothing
                            WriteText("                                                                              ", ConsoleColor.Magenta, 0, 21);
                        }
                    }

                    //Update the spots on the board
                    DisplaySpots();

                    //Instruct the user to pick a spot on the board
                    WriteText("Please select a spot on the board to play", ConsoleColor.Magenta, 0, 24);           
                }
                else
                {
                    //Instruct the user to pick a spot on the board
                    WriteText("Please select a spot on the board to play", ConsoleColor.Magenta, 0, 21);
                }

                //Execute while user has not given valid input
                while (!validInput2)
                {
                    //Attempt to store user input and catch any errors
                    try
                    {
                        //Store the spot the user chose
                        spot = Console.ReadLine();

                        //Loop through each row on the selected small board
                        for (int i = 0; i < BOARD_LENGTH; i++)
                        {
                            //Loop through each col of the small board
                            for (int j = 0; j < BOARD_LENGTH; j++)
                            {
                                //Check the spot and see if it matches with the spot the user selected
                                if (board[boardSelected[0], boardSelected[1]][i, j] == spot)
                                {
                                    //Store the row and col of the selected spot
                                    spotSelected[0] = i;
                                    spotSelected[1] = j;
                                }
                            }
                        }

                        //Check if the spot selected by the user is valid
                        if (board[boardSelected[0], boardSelected[1]][spotSelected[0], spotSelected[1]] != "X" && board[boardSelected[0], boardSelected[1]][spotSelected[0], spotSelected[1]] != "O" && Convert.ToInt32(spot) > 0 && Convert.ToInt32(spot) < 10)
                        {
                            validInput2 = true;
                        }
                        else if (Convert.ToInt32(spot) < 1 || Convert.ToInt32(spot) > 9)
                        {
                            //Write over any text below the board
                            for (int i = 0; i < 5; i++)
                            {
                                WriteText("                                                                              ", ConsoleColor.Magenta, 0, (21 + i));
                            }

                            //Display error message
                            WriteText("Invalid input: Spot does not exist. press ENTER to try again", ConsoleColor.Magenta, 0, 21);

                            //Pause code until user presses enter
                            Console.ReadLine();

                            //Write over text with nothing
                            WriteText("                                                                              ", ConsoleColor.Magenta, 0, 21);

                            //Display again instructions telling the user what to do
                            WriteText("Please select a spot on the board to play", ConsoleColor.Magenta, 0, 21);
                        }
                        else
                        {
                            //Write over any text below the board
                            for (int i = 0; i < 5; i++)
                            {
                                WriteText("                                                                              ", ConsoleColor.Magenta, 0, (21 + i));
                            }

                            //Display error message
                            WriteText("Invalid input: Occupied space. press ENTER to try again", ConsoleColor.Magenta, 0, 21);

                            //Pause code until user presses enter
                            Console.ReadLine();

                            //Write over text with nothing
                            WriteText("                                                                              ", ConsoleColor.Magenta, 0, 21);

                            //Display again instructions telling the user what to do
                            WriteText("Please select a spot on the board to play", ConsoleColor.Magenta, 0, 21);
                        }
                    }
                    catch (Exception e)
                    {
                        //Write over any text below the board
                        for (int i = 0; i < 5; i++)
                        {
                            WriteText("                                                                              ", ConsoleColor.Magenta, 0, (21 + i));
                        }

                        //Display error message
                        WriteText("Invalid input: Incorrect format. press ENTER to try again", ConsoleColor.Magenta, 0, 21);

                        //Pause code until user presses enter
                        Console.ReadLine();

                        //Write over text with nothing
                        WriteText("                                                                              ", ConsoleColor.Magenta, 0, 21);

                        //Display again instructions telling the user what to do
                        WriteText("Please select a spot on the board to play", ConsoleColor.Magenta, 0, 21);
                    }
                }

                //Check which users turn it is
                if (turn == xPlayerInt)
                {
                    //Set the spot the user selected to X
                    board[boardSelected[0], boardSelected[1]][spotSelected[0], spotSelected[1]] = "X";

                    //Set turn to player O's turn
                    turn = oPlayerInt;

                    //Store the users seleected spot as the next board to be played on
                    boardSelected[0] = spotSelected[1];
                    boardSelected[1] = spotSelected[0];

                    //Set board selected to true
                    smallBoardSelected = true;

                    //Set valid input 2 as false
                    validInput2 = false;
                }
                else if (turn == oPlayerInt)
                {
                    //Set the spot the user selected to O
                    board[boardSelected[0], boardSelected[1]][spotSelected[0], spotSelected[1]] = "O";

                    //Set turn to player X's turn
                    turn = xPlayerInt;

                    //Store the users seleected spot as the next board to be played on
                    boardSelected[0] = spotSelected[1];
                    boardSelected[1] = spotSelected[0];

                    //Set board selected to true
                    smallBoardSelected = true;

                    //Set valid input 2 as false
                    validInput2 = false;
                }

                //Check if any player has won
                CheckForWin("X", xPlayerInt);
                CheckForWin("O", oPlayerInt);

                //Check if x and o win count is the same
                if (winsCount[xPlayerInt - 1] == winsCount[oPlayerInt - 1])
                {
                    //Reset game winner
                    gameWinner = " ";

                    //Set match done to false
                    matchDone = false;
                }
                else if (winsCount[xPlayerInt - 1] >= winsCount[oPlayerInt - 1])
                {
                    //Set game winner to player X
                    gameWinner = "X";
                }
                else if (winsCount[xPlayerInt - 1] <= winsCount[oPlayerInt - 1])
                {
                    //Set game winner to player O
                    gameWinner = "O";
                }

                //Update the spots displayed on the board
                DisplaySpots();

                //Write over text under the board
                for (int i = 0; i < 5; i++)
                {
                    WriteText("                                                                              ", ConsoleColor.Magenta, 0, (21 + i));
                }
            }

            //Write over any text below
            for (int i = 0; i < 6; i++)
            {
                WriteText("                                                                                         ", ConsoleColor.Magenta, 0, (20 + i));
            }

            //Check who who won the match
            if (gameWinner == "X")
            {
                //Display win message
                WriteText("Player 1 Wins!!!", ConsoleColor.Magenta, 0, 21);
                WriteText("Press ENTER to continue", ConsoleColor.Magenta, 0, 22);

                //Pause code until user presses enter
                Console.ReadLine();

                //Increase X wins by 1
                gameStats[X_WINS]++;
            }
            else if (gameWinner == "O")
            {
                //Display win message
                WriteText("Player 2 Wins!!!", ConsoleColor.Magenta, 0, 21);
                WriteText("Press ENTER to continue", ConsoleColor.Magenta, 0, 22);

                //Pause code until user presses enter
                Console.ReadLine();

                //Increase O wins by 1
                gameStats[O_WINS]++;
            }
            else if (gameWinner == "T")
            {
                //Display win message
                WriteText("Its a Tie!!!", ConsoleColor.Magenta, 0, 21);
                WriteText("Press ENTER to continue", ConsoleColor.Magenta, 0, 22);

                //Pause code until user presses enter
                Console.ReadLine();

                //Increase number of ties by 1
                gameStats[TIES]++;
            }

            //Update game stats save file
            WriteGameStats();

            //Set match done to false
            matchDone = false;

            //Send user back to menu
            userChoice = MENU;

            //Clear console
            Console.Clear();
        }

        //Pre: None
        //Post: None
        //Desc: Display the board spots
        static private void DisplaySpots()
        { 
            //Loop through each row of the big board
            for (int i = 0; i < BOARD_LENGTH; i++)
            {
                //Loop through each col of the big board
                for (int j = 0; j < BOARD_LENGTH; j++)
                {
                    //Loop through each row of the small board
                    for (int k = 0; k < BOARD_LENGTH; k++)
                    {
                        //Loop through each col of the small board
                        for (int l = 0; l < BOARD_LENGTH; l++)
                        {
                            //Check what colour the spot should be
                            if (boardStatus[i, j] == "X")
                            {
                                //If the spot is won by X colour it blue
                                WriteText(board[i, j][k, l], ConsoleColor.Blue, COL_POS + COL_OFFSET1 * l + COL_OFFSET2 * i, ROW_POS + ROW_OFFSET1 * k + ROW_OFFSET2 * j);
                            }
                            else if (boardStatus[i, j] == "O")
                            {
                                //If the spot is won by O colour it green
                                WriteText(board[i, j][k, l], ConsoleColor.Green, COL_POS + COL_OFFSET1 * l + COL_OFFSET2 * i, ROW_POS + ROW_OFFSET1 * k + ROW_OFFSET2 * j);
                            }
                            else if (boardStatus[i, j] == "T")
                            {
                                //If the spot is a tie colour it gray
                                WriteText(board[i, j][k, l], ConsoleColor.Gray, COL_POS + COL_OFFSET1 * l + COL_OFFSET2 * i, ROW_POS + ROW_OFFSET1 * k + ROW_OFFSET2 * j);
                            }
                            else if (board[i, j][k, l] == "X")
                            { 
                                //If the spot was played by X colour it blue
                                WriteText(board[i, j][k, l], ConsoleColor.Blue, COL_POS + COL_OFFSET1 * l + COL_OFFSET2 * i, ROW_POS + ROW_OFFSET1 * k + ROW_OFFSET2 * j);
                            }
                            else if (board[i, j][k, l] == "O")
                            {
                                //If the spot was played by O colour it green
                                WriteText(board[i, j][k, l], ConsoleColor.Green, COL_POS + COL_OFFSET1 * l + COL_OFFSET2 * i, ROW_POS + ROW_OFFSET1 * k + ROW_OFFSET2 * j);
                            }
                            else if (board[i, j] == board[boardSelected[0], boardSelected[1]])
                            {
                                //If the spot is part of the selected board colour it magenta
                                WriteText(board[i, j][k, l], ConsoleColor.Magenta, COL_POS + COL_OFFSET1 * l + COL_OFFSET2 * i, ROW_POS + ROW_OFFSET1 * k + ROW_OFFSET2 * j);
                            }
                            else 
                            {
                                //All other spots are coloured yellow
                                WriteText(board[i, j][k, l], ConsoleColor.Yellow, COL_POS + COL_OFFSET1 * l + COL_OFFSET2 * i, ROW_POS + ROW_OFFSET1 * k + ROW_OFFSET2 * j);
                            }
                        }
                    }
                }
            }

            //Loop through each board row
            for (int i = 0; i < BOARD_LENGTH; i++)
            {
                //Loop through each board col
                for (int j = 0; j < BOARD_LENGTH; j++)
                {
                    //Check the status of each small board and colour it accordingly and display it on the side board
                    if (boardStatus[i, j] == "X")
                    {
                        //If the board is won by player X colour it blue
                        WriteText(boardStatus[i, j], ConsoleColor.Blue, COL_POS2 + COL_OFFSET3 * i, ROW_POS2 + ROW_OFFSET3 * j);
                    }
                    else if (boardStatus[i, j] == "O")
                    {
                        //If the board is won by player O colout it green
                        WriteText(boardStatus[i, j], ConsoleColor.Green, COL_POS2 + COL_OFFSET3 * i, ROW_POS2 + ROW_OFFSET3 * j);
                    }
                    else if (boardStatus[i, j] == "T")
                    {
                        //If the board is a tie colour it gray
                        WriteText(boardStatus[i, j], ConsoleColor.Gray, COL_POS2 + COL_OFFSET3 * i, ROW_POS2 + ROW_OFFSET3 * j);
                    }
                }
            }
        }

        //Pre: The player for which you are checking a win for
        //Post: None
        //Desc: check if a board or the whole game has been won
        static private void CheckForWin(string player, int playerIntVal)
        {
            //Store how many Xs and Os are on the board
            int xoCount = 0;

            //Decrease player integer value by one to be in bound of array
            playerIntVal--;

            //Loop through each row of the big board
            for (int i = 0; i < BOARD_LENGTH; i++)
            {
                //Loop through each col of the big board
                for (int j = 0; j < BOARD_LENGTH; j++)
                {
                    //Loop through the board length of each small board
                    for (int k = 0; k < BOARD_LENGTH; k++)
                    {
                        //Check for a win in the columns
                        if (board[i, j][k, 0] == player && board[i, j][k, 1] == player && board[i, j][k, 2] == player)
                        {
                            //Set the status the small board to the player that won it
                            boardStatus[i, j] = player;
                        }

                        //Check for a win the rows
                        if (board[i, j][0, k] == player && board[i, j][1, k] == player && board[i, j][2, k] == player)
                        {
                            //Set the status the small board to the player that won it
                            boardStatus[i, j] = player;
                        }
                    }

                    //Check for diagonal win
                    if (board[i, j][0, 0] == player && board[i, j][1, 1] == player && board[i, j][2, 2] == player)
                    {
                        //Set the status the small board to the player that won it
                        boardStatus[i, j] = player;
                    }

                    //Check for diagonal win
                    if (board[i, j][0, 2] == player && board[i, j][1, 1] == player && board[i, j][2, 0] == player)
                    {
                        //Set the status the small board to the player that won it
                        boardStatus[i, j] = player;
                    }

                    //Reset x and o count
                    xoCount = 0;

                    //Loop through each row of the small board
                    for (int k = 0; k < BOARD_LENGTH; k++)
                    {
                        //Loop through each col of the small board
                        for (int l = 0; l < BOARD_LENGTH; l++)
                        {
                            //Check if the chosen spot is an X or an O
                            if (board[i, j][l, k] == "X" || board[i, j][l, k] == "O")
                            {
                                //Increase X and O count by 1
                                xoCount++;
                            }
                        }
                    }

                    //Check if X and O count is equal to 9
                    if (xoCount == 9)
                    {
                        //Set the status the small board to a tie
                        boardStatus[i, j] = "T";
                    }
                }
            }
            
            //Loop through the length of the board
            for (int i = 0; i < BOARD_LENGTH; i++)
            {
                //Check for match win in columns
                if ((boardStatus[i, 0] == player || boardStatus[i,0] == "T") && (boardStatus[i, 1] == player || boardStatus[i, 1] == "T") && (boardStatus[i, 2] == player || boardStatus[i, 2] == "T"))
                {
                    //Check that at least one of the small boards has been won by the player
                    if (boardStatus[i, 0] == player || boardStatus[i, 1] == player || boardStatus[i, 2] == player)
                    {
                        //Set game winner to according player
                        gameWinner = player;

                        //Increase number of player wins by one
                        winsCount[playerIntVal]++;

                        //Set match done to true
                        matchDone = true;
                    }             
                }

                //Check for match win in rows
                if ((boardStatus[0, i] == player || boardStatus[0, i] == "T") && (boardStatus[1, i] == player || boardStatus[1, i] == "T") && (boardStatus[2, i] == player || boardStatus[2, i] == "T"))
                {
                    //Check that at least one of the small boards has been won by the player
                    if (boardStatus[0, i] == player || boardStatus[1, i] == player || boardStatus[2, i] == player)
                    {
                        //Set game winner to according player
                        gameWinner = player;

                        //Increase number of player wins by one
                        winsCount[playerIntVal]++;

                        //Set match done to true
                        matchDone = true;
                    }
                }
            }

            //Check for match win across diagonals
            if ((boardStatus[0, 0] == player || boardStatus[0, 0] == "T") && (boardStatus[1, 1] == player || boardStatus[1, 1] == "T") && (boardStatus[2, 2] == player || boardStatus[2, 2] == "T"))
            {
                //Check that at least one of the small boards has been won by the player
                if (boardStatus[0, 0] == player || boardStatus[1, 1] == player || boardStatus[2, 2] == player)
                {
                    //Set game winner to according player
                    gameWinner = player;

                    //Increase number of player wins by one
                    winsCount[playerIntVal]++;

                    //Set match done to true
                    matchDone = true;
                }
            }

            //Check for match win across diagonals
            if ((boardStatus[0, 2] == player || boardStatus[0, 2] == "T") && (boardStatus[1, 1] == player || boardStatus[1, 1] == "T") && (boardStatus[2, 0] == player || boardStatus[2, 0] == "T"))
            {
                //Check that at least one of the small boards has been won by the player
                if (boardStatus[0, 2] == player || boardStatus[1, 1] == player || boardStatus[2, 0] == player)
                {
                    //Set game winner to according player
                    gameWinner = player;

                    //Increase number of player wins by one
                    winsCount[playerIntVal]++;

                    //Set match done to true
                    matchDone = true;
                }
            }

            //Reset x and o count
            xoCount = 0;

            //Loop through each row of the big board
            for (int i = 0; i < BOARD_LENGTH; i++)
            {
                //Loop through each col of the big board
                for (int j = 0; j < BOARD_LENGTH; j++)
                {
                    //Check if the chosen spot is an X or an O
                    if (boardStatus[i, j] == "X" || boardStatus[i, j] == "O" || boardStatus[i, j] == "T")
                    {
                        //Increase X and O count by 1
                        xoCount++;
                    }
                }
            }

            //Check if X and O count is equal to 9
            if (xoCount == 9)
            {
                //Set the status the small board to a tie
                gameWinner = "T";

                //Set match done to true
                matchDone = true;
            }
        }

        //Pre: None
        //Post: None
        //Desc: Write game statistics to a save file
        static private void WriteGameStats()
        {
            //Attempt to save data and catch errors that occur
            try
            {
                //Open file to write text over it
                outFile = File.CreateText("GameStats.txt");

                //Write the game statistics to the save file
                outFile.WriteLine(gameStats[X_WINS] + "," + gameStats[O_WINS] + "," + gameStats[TIES]);
            }
            catch (FileNotFoundException fnf)
            {
                //Display Error Message
                WriteCenterText("ERROR: File Not Found", ConsoleColor.Red, MENU_YPOS + 26);
            }
            catch (Exception e)
            {
                //Display Error Message
                WriteCenterText("ERROR: Unknown Error Occured", ConsoleColor.Red, MENU_YPOS + 8);
            }
            finally
            {
                //Check if file is opened
                if (outFile != null)
                {
                    //Close File
                    outFile.Close();
                }
            }
        }

        //Pre: None
        //Post: None
        //Desc: Read save file data
        static private void ReadGameStats()
        {
            //Temporary store data read in from save file
            string line;
            string[] data;

            //Attempt to read and store save data and catch errors that occur
            try
            {
                //Open save file to be read
                inFile = File.OpenText("GameStats.txt");

                //Read and store data
                line = inFile.ReadLine();

                //Split up the pieces of data into elements of an array
                data = line.Split(',');
                
                //Loop through each element of game stats array
                for (int i = 0; i < gameStats.Length; i++)
                {
                    //Store data from save file into game stats array
                    gameStats[i] = Convert.ToInt32(data[i]);
                } 
            }
            catch (FormatException fe)
            {
                //Display Error Message
                WriteCenterText("ERROR: Data Was Not In Correct Format", ConsoleColor.Red, MENU_YPOS + 8);
            }
            catch (FileNotFoundException fnf)
            {
                //Display Error Message
                WriteCenterText("ERROR: File Not Found", ConsoleColor.Red, MENU_YPOS + 8);
            }
            catch (Exception e)
            {
                //Display Error Message
                WriteCenterText("ERROR: Unknown Error Occured", ConsoleColor.Red, MENU_YPOS + 8);
            }
            finally
            {
                //Check if file is opened
                if (inFile != null)
                {
                    //Close File
                    inFile.Close();
                }
            }
        }
    }
}
