// Author: Saadiq Shahsamand
// File Name: Program.cs
// Project Name: NerdWords
// Creation Date: Nov. 10 2023
// Modified Date: Nov. 15 2023
// Description: Determine if a sequence of characters is a nerd word
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Diagnostics;

namespace NerdWords
{
    class Program
    {
        //Track the execution time passed
        static Stopwatch stopWatch = new Stopwatch();

        static void Main(string[] args)
        {
            StreamReader inFile;
            StreamWriter outFile;
            string cheatCode;
            int validCount = 0;

            Console.Write("Enter a file name to test: ");
            inFile = File.OpenText(Console.ReadLine());
            outFile = File.CreateText("Shahsamand_S.txt");

            //Reset and start the timer
            stopWatch.Reset();
            stopWatch.Start();

            //Read in one cheat code at a time to be validated
            while (!inFile.EndOfStream)
            {
                cheatCode = inFile.ReadLine();

                //Insert your code here to validate cheatCode and write the results to the file
                if (IsNerdWord(cheatCode))
                {
                    cheatCode += ":YES";
                    validCount++;
                }
                else
                {
                    cheatCode += ":NO";
                }
                
                outFile.WriteLine(cheatCode);
            }

            //Stop the timer and display results on the screen
            stopWatch.Stop();
            Console.WriteLine(GetTimeOutput(stopWatch));
            Console.WriteLine("Valid Nerd-Words: " + validCount);

            //Close the files
            inFile.Close();
            outFile.Close();
            Console.ReadLine();
        }

        public static string GetTimeOutput(Stopwatch timer)
        {
            TimeSpan ts = timer.Elapsed;
            return "Time- Days:Hours:Minutes:Seconds.Milliseconds:" + ts.Days + ":" + ts.Hours + ":" + ts.Minutes + ":" + ts.Seconds + "." + ts.Milliseconds;
        }

        private static bool IsNerdWord(string word)
        {     
            if (IsCodeWord(word))
            {
                return true;
            }

            for (int i = 0; i < word.Length; i++)
            {
                if (word[i] == 'Y')
                {
                    if (IsCodeWord(word.Substring(0, i)) && IsNerdWord(word.Substring(i + 1)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool IsCodeWord(string word)
        {
            if (word == "X")
            {
                return true;
            }

            if (word.Length > 0 && word[0] == 'A' && word[word.Length - 1] == 'B')
            {
                return IsNerdWord(word.Substring(1, word.Length - 2));
            }

            return false;
        }
    }
}