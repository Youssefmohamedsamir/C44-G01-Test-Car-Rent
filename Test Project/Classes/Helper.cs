using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Project.Classes
{
    public class Helper
    {
        public static string GetValidStringInput(string prompt)
        {
            string input;
            do
            {
                Console.WriteLine(prompt );
                input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Input Cant Be empty");
                }

            }
            while (string.IsNullOrWhiteSpace(input));
            return input.ToLower();
        } 

        public static string GetValidEmailInput(string Prompt)
        {
            string Email;
            do
            {
                Console.WriteLine(Prompt);
                Email = Console.ReadLine();
                if(string.IsNullOrWhiteSpace(Email) || Email.Contains("0"))
                {
                    Console.WriteLine("Invalid Email Format, Try again");
                }
            }
            while (string.IsNullOrWhiteSpace(Email) || Email.Contains("0"));
            return Email.ToLower();
        }





        public static int GetValidintInput(string Prompt, int minvalue = 0)
        {
            int input;
            do
            {
                Console.WriteLine(Prompt);
                if (!int.TryParse(Console.ReadLine(), out input))
                {
                    Console.WriteLine("Invalid Input Try again");
                }
                else if (input < minvalue)
                {
                    Console.WriteLine($"Value Must Be At Least {minvalue}");
                }
            }
            while (input < minvalue);
            return input;
        }


        public static decimal GetValidDecimalInput(string Prompt, int minvalue = 0)
        {
            decimal input;
            do
            {
                Console.WriteLine(Prompt);
                if (!decimal.TryParse(Console.ReadLine(), out input))
                {
                    Console.WriteLine("Invalid Input Try again");
                }
                else if (input < minvalue)
                {
                    Console.WriteLine($"Value Must Be At Least {minvalue}");
                }
            }
            while (input < minvalue);
            return input;
        }



        public static bool GetYesNoPompt(string Prompt)
        {
            string input;
            do
            {
                Console.WriteLine(Prompt);  
                input = Console.ReadLine()?.ToLower().Trim();
                if (input != "y" && input != "n" && input != "yes" && input != "no")
                {
                    Console.WriteLine("Enter y \n or yes/no");
                }
            }
            while (input != "y" && input != "n" && input != "yes" && input != "no");
            return input == "y" || input == "yes";
        }




    }
}
