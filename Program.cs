using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Topic_6___Loops_Assignment
{
    class Program
    {
        static void Main(string[] args)
        {
            string choice = "";

            while (choice != "q")
            {
                Console.Clear();
                Console.WriteLine("Welcome to my Loops Assignment.  Please select an option:");
                Console.WriteLine();
                Console.WriteLine("1 - Range Program");
                Console.WriteLine("2 - Bank of Blorb");
                Console.WriteLine("3 - Dice Roller");
                Console.WriteLine("Q - Quit");
                Console.WriteLine();
                choice = Console.ReadLine().ToLower().Trim();
                Console.WriteLine();

                if (choice == "1")
                {
                    Console.WriteLine("You chose Range Program");
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    int max, min, num;
                    min = 0;

                    Console.WriteLine("Please enter a minimum value");

                    while (!Int32.TryParse(Console.ReadLine(), out min))
                    {
                        Console.WriteLine("Invalid input. Please enter an integer");
                    }

                    Console.WriteLine("Please enter a maximum value");

                    while (!Int32.TryParse(Console.ReadLine(), out max) || max < min)
                    {
                        Console.WriteLine("Invalid input. Please enter an integer greater than the minimum you previously entered");
                    }


                    Console.WriteLine("Please enter a number within your range");

                    while (!Int32.TryParse(Console.ReadLine(), out num) || num < min || num > max)
                    {
                        Console.WriteLine("Invalid input. Please enter an integer within the range you gave");

                    }

                    Console.WriteLine($"Great! Your minimum was {min} your maximum number was {max} and the number you chose was {num}");
                    Console.WriteLine();

                    Console.WriteLine("Press ENTER to return to menu");
                    Console.ReadLine();
                }
                else if (choice == "2")
                {

                    Console.WriteLine("You chose Bank of Blorb");
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    double balance = 150;
                    string response;
                    double deposit, withdrawal, billsDue;

                    bool done = false;
                    billsDue = 68.56;



                    while (!done)
                    {


                        Console.Clear();
                        Console.WriteLine("Welcome to Bank Of Blorb!");
                        Console.WriteLine("Please enter one of the following options");
                        Console.WriteLine("1. View Balance");
                        Console.WriteLine("2. Deposit");
                        Console.WriteLine("3. Withdrawal");
                        Console.WriteLine("4. Bill payment");
                        Console.WriteLine("5. Quit");

                        response = Console.ReadLine();
                        response = response.ToUpper();



                        if (response == "1" || response == "VIEW BALANCE")
                        {

                            Console.WriteLine("$0.75 transaction fee deducted");
                            balance = balance - 0.75;
                            Console.WriteLine($"Your current balance is {balance.ToString("C")}");
                            Console.WriteLine("Press ENTER to return to BoB menu");
                            Console.ReadLine();
                        }

                        if (response == "2" || response == "DEPOSIT")
                        {

                            Console.WriteLine("$0.75 transaction fee deducted");
                            balance = balance - 0.75;


                            Console.WriteLine($"How much would you like to deposit?");
                            if (!double.TryParse(Console.ReadLine(), out deposit) || deposit < 0)
                            {
                                Console.WriteLine("Invalid input! Please enter a valid positive numerical input");
                                balance = balance - 0.75;
                                Console.WriteLine("$0.75 transaction fee deducted");
                                Console.WriteLine("Please try again");

                            }

                            balance = balance - 0.75;
                            balance = balance + deposit;
                            Console.WriteLine($"You deposited {deposit.ToString("C")}. Your new balance is {balance.ToString("C")}");

                            Console.WriteLine("Press ENTER to return to BoB menu");
                            Console.ReadLine();
                        }


                        if (response == "3" || response == "WITHDRAWAL")
                        {
                            Console.WriteLine("$0.75 transaction fee deducted");
                            balance = balance - 0.75;

                            Console.WriteLine("How much would you like to withdrawal?");
                            if (!double.TryParse(Console.ReadLine(), out withdrawal) || withdrawal > balance)
                            {
                                Console.WriteLine("Invalid input! You either entered an invalid input or have insufficient funds to withdrawal");
                                balance = balance - 0.75;
                                Console.WriteLine("$0.75 transaction fee deducted");

                            }



                            if (balance >= withdrawal)
                            {

                                balance = balance - withdrawal;
                                Console.WriteLine($"You withdrew {withdrawal.ToString("C")}. Your new balance is {balance.ToString("C")}");



                            }

                            Console.WriteLine("Press ENTER to return to BoB menu");
                            Console.ReadLine();
                        }

                        if (response == "4" || response == "BILL PAYMENT")
                        {
                            Console.WriteLine("$0.75 transaction fee deducted");
                            balance = balance - 0.75;

                            Console.WriteLine($"You currently owe {billsDue.ToString("C")}");
                            Console.WriteLine("Enter any key to pay what you owe");
                            Console.ReadLine();

                            if (balance < billsDue)
                            {
                                Console.WriteLine("Insufficient funds to pay bills");
                            }

                            else if (balance >= billsDue)
                            {
                                balance = balance - billsDue;
                                Console.WriteLine($"You paid off all your bills. Your new balance is {balance.ToString("C")}");
                                billsDue = 0;
                            }
                            Console.WriteLine("Press ENTER to return to BoB menu");
                            Console.ReadLine();
                        }

                        if (response == "5" || response == "QUIT")
                        {
                            Console.WriteLine("Thank you for using Bank of Blorb");
                            done = true;
                            Console.WriteLine("Press ENTER to return to menu");
                            Console.ReadLine();
                        }

                        if (balance < 0.75)
                        {
                            Console.WriteLine("Insufficent funds to pay transaction fee. Unable to use machine");
                            Console.WriteLine("Enter YES to make a deposit or enter anything else to quit. If you choose to make a deposit and invalid input will result in exiting the program");
                            if (Console.ReadLine().ToUpper() == "YES")
                            {
                                Console.WriteLine("How much would you like to deposit?");
                                if (!double.TryParse(Console.ReadLine(), out deposit) || deposit < 0.75 - balance)
                                {
                                    Console.WriteLine("Invalid input! Program ending");
                                    done = true;
                                    Console.WriteLine("Press ENTER to return to menu");
                                    Console.ReadLine();
                                }

                                else
                                {
                                    balance += deposit;
                                    balance = balance - 0.75;
                                    Console.WriteLine("$0.75 transaction fee deducted");
                                    Console.WriteLine($"You deposited {deposit.ToString("C")}. Your new balance is {balance.ToString("C")}");
                                }

                            }
                            else
                            {
                                done = true;
                                Console.WriteLine("Press ENTER to return to menu");
                                Console.ReadLine();
                            }




                        }

                    }

                }

                else if (choice == "3")
                {
                    Console.WriteLine("You chose Dice Roller");
                    Console.WriteLine("Hit ENTER to continue.");
                    Console.ReadLine();
                    int rolls = 0;

                    Die die1, die2;


                    die1 = new Die(ConsoleColor.Blue);
                    die2 = new Die(ConsoleColor.Magenta);

                    Console.WriteLine("Press any key to roll dice");
                    Console.ReadLine();


                    die1.RollDie();
                    die1.DrawRoll();
                    die2.RollDie();
                    die2.DrawRoll();
                    Console.WriteLine();
                    Console.WriteLine();
                    Console.WriteLine();

                    while (die1.Roll != die2.Roll)
                    {
                        Console.WriteLine("Not doubles. Press ENTER to roll again.");
                        Console.ReadLine();

                        rolls += 1;
                        die1.RollDie();
                        die1.DrawRoll();
                        die2.RollDie();
                        die2.DrawRoll();
                        Console.WriteLine();
                        Console.WriteLine();
                        Console.WriteLine();

                    }

                    if (die1.Roll == die2.Roll)
                    {
                        Console.ForegroundColor = ConsoleColor.Gray;
                        rolls += 1;
                        Console.WriteLine($"Doubles Rolled! It took {rolls} rolls to get doubles");
                    }

                    Console.WriteLine("Press ENTER to return to menu");
                    Console.ReadLine();
                }

                else
                {
                    Console.WriteLine("Invalid choice, press ENTER to continue.");
                    Console.ReadLine();
                }
            }
        }
    }
}