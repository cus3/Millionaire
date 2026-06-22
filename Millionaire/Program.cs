namespace Millionaire
{
    using System;
    using System.IO;

    namespace MillionaireGame
    {
        // Holds the information for one contestant
        public struct Contestant
        {
            public string FirstName;
            public string LastName;
            public string Interest;
        }

        class Program
        {
            const string FILE_NAME = "Millionaire.txt";

            // Reads Millionaire.txt into an array of Contestants.
            // Every 3 lines in the file = 1 person.
            static Contestant[] LoadContestants()
            {
                string[] lines = File.ReadAllLines(FILE_NAME);
                int count = lines.Length / 3;
                Contestant[] people = new Contestant[count];

                int line = 0;
                for (int i = 0; i < count; i++)
                {
                    people[i].FirstName = lines[line];
                    people[i].LastName = lines[line + 1];
                    people[i].Interest = lines[line + 2];
                    line = line + 3;
                }

                return people;
            }

            // Writes the array back to the file
            static void SaveContestants(Contestant[] people)
            {
                StreamWriter sw = new StreamWriter(FILE_NAME);
                for (int i = 0; i < people.Length; i++)
                {
                    sw.WriteLine(people[i].FirstName);
                    sw.WriteLine(people[i].LastName);
                    sw.WriteLine(people[i].Interest);
                }
                sw.Close();
            }

            // Bubble sort by last name
            static void SortByLastName(Contestant[] people)
            {
                for (int i = 0; i < people.Length - 1; i++)
                {
                    for (int pos = 0; pos < people.Length - 1; pos++)
                    {
                        if (people[pos + 1].LastName.CompareTo(people[pos].LastName) < 0)
                        {
                            Contestant temp = people[pos + 1];
                            people[pos + 1] = people[pos];
                            people[pos] = temp;
                        }
                    }
                }
            }

            static void DisplayContestants(Contestant[] people)
            {
                SortByLastName(people);
                Console.WriteLine();
                for (int i = 0; i < people.Length; i++)
                {
                    Console.WriteLine((i + 1) + ". " + people[i].FirstName + " " + people[i].LastName + " - " + people[i].Interest);
                }
            }

            // Finds a contestant by last name and changes their interest
            static void UpdateInterest(Contestant[] people)
            {
                Console.Write("Enter the last name of the person to update: ");
                string wanted = Console.ReadLine();

                for (int i = 0; i < people.Length; i++)
                {
                    if (people[i].LastName == wanted)
                    {
                        Console.Write("Enter their new interest: ");
                        people[i].Interest = Console.ReadLine();
                        SaveContestants(people);
                        Console.WriteLine("Saved.");
                        return;
                    }
                }

                Console.WriteLine("Person not found.");
            }

            // Picks 10 different random contestant numbers
            // Two structures: a for loop and a nested while loop
            static int[] GenerateFinalists(int totalPeople)
            {
                Random rand = new Random();
                int[] finalists = new int[10];

                for (int i = 0; i < 10; i++)
                {
                    int candidate = rand.Next(totalPeople);
                    bool duplicate = true;

                    while (duplicate)
                    {
                        duplicate = false;
                        for (int j = 0; j < i; j++)
                        {
                            if (finalists[j] == candidate)
                            {
                                duplicate = true;
                            }
                        }
                        if (duplicate)
                        {
                            candidate = rand.Next(totalPeople);
                        }
                    }

                    finalists[i] = candidate;
                }

                return finalists;
            }

            static void DisplayFinalists(Contestant[] people, int[] finalists)
            {
                Console.WriteLine();
                Console.WriteLine("Today's 10 finalists:");
                for (int i = 0; i < finalists.Length; i++)
                {
                    int idx = finalists[i];
                    Console.WriteLine((i + 1) + ". " + people[idx].FirstName + " " + people[idx].LastName);
                }
            }

            // Randomly picks one finalist to be the player
            static Contestant SelectPlayer(Contestant[] people, int[] finalists)
            {
                Random rand = new Random();
                int pick = finalists[rand.Next(finalists.Length)];
                return people[pick];
            }

            // Asks the player 3 simple questions
            static void PlayGame(Contestant player)
            {
                string[] questions =
                {
                "What is the capital of New Zealand?",
                "How many continents are there?",
                "Who is our programming lecturer"
            };
                string[] options =
                {
                "A) Auckland  B) Wellington  C) Hamilton",
                "A) 5  B) 6  C) 7",
                "A) Vaughn  B) Krissi  C) Hamish"
            };
                char[] answers = { 'B', 'C', 'B' };

                Console.WriteLine();
                Console.WriteLine("Welcome " + player.FirstName + " " + player.LastName + "!");

                for (int i = 0; i < questions.Length; i++)
                {
                    Console.WriteLine();
                    Console.WriteLine("Question " + (i + 1) + ": " + questions[i]);
                    Console.WriteLine(options[i]);
                    Console.Write("Your answer: ");
                    char answer = Convert.ToChar(Console.ReadLine().ToUpper());

                    if (answer == answers[i])
                    {
                        Console.WriteLine("Correct!");
                    }
                    else
                    {
                        Console.WriteLine("Wrong! Game over.");
                        return;
                    }
                }

                Console.WriteLine("You answered everything correctly. You win!");
            }

            static void DisplayMenu()
            {
                Console.WriteLine();
                Console.WriteLine("1. List contestants");
                Console.WriteLine("2. Update a contestant's interest");
                Console.WriteLine("3. Generate 10 finalists");
                Console.WriteLine("4. Play the game");
                Console.WriteLine("0. Exit");
                Console.Write("Choice: ");
            }

            // Main method - the menu loop.
            // Two structures: a do..while loop and a switch statement.
            static void Main()
            {
                Contestant[] contestants = LoadContestants();
                int[] finalists = new int[10];
                string choice;

                do
                {
                    DisplayMenu();
                    choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            DisplayContestants(contestants);
                            break;
                        case "2":
                            UpdateInterest(contestants);
                            break;
                        case "3":
                            finalists = GenerateFinalists(contestants.Length);
                            DisplayFinalists(contestants, finalists);
                            break;
                        case "4":
                            Contestant player = SelectPlayer(contestants, finalists);
                            PlayGame(player);
                            break;
                        case "0":
                            Console.WriteLine("Goodbye!");
                            break;
                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }

                } while (choice != "0");
            }
        }
    }
}
