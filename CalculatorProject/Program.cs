// SDC220L - Object-Oriented Programming Using C#
// Week 3 Project: Arrays and Lists
// Student: Letti

using System;
using System.Collections.Generic;

namespace CalculatorProject
{
    class MemoryManager
    {
        // Single value memory
        private double? singleMemory = null;

        // Collection of up to 10 integers
        private List<int> intCollection = new List<int>();

        // --- Single Memory Methods ---

        /// <summary>Stores a single numeric value in memory.</summary>
        public void StoreValue(double value)
        {
            singleMemory = value;
            Console.WriteLine($"Value {value} stored in memory.");
        }

        /// <summary>Retrieves the single value from memory.</summary>
        public void RetrieveValue()
        {
            if (singleMemory.HasValue)
                Console.WriteLine($"Memory value: {singleMemory}");
            else
                Console.WriteLine("Memory is empty.");
        }

        /// <summary>Clears the single memory value.</summary>
        public void ClearValue()
        {
            singleMemory = null;
            Console.WriteLine("Memory cleared.");
        }

        /// <summary>Replaces the single memory value with a new one.</summary>
        public void ReplaceValue(double newValue)
        {
            double? old = singleMemory;
            singleMemory = newValue;
            Console.WriteLine($"Memory updated from {(old.HasValue ? old.ToString() : "empty")} to {newValue}.");
        }

        // --- Integer Collection Methods ---

        /// <summary>Adds an integer to the collection if there is room.</summary>
        public void AddToCollection(int value)
        {
            if (intCollection.Count >= 10)
            {
                Console.WriteLine("Collection is full (10 values). Remove a value before adding more.");
                return;
            }
            intCollection.Add(value);
            Console.WriteLine($"{value} added to collection.");
        }

        /// <summary>Displays all values in the collection.</summary>
        public void DisplayCollection()
        {
            if (intCollection.Count == 0)
            {
                Console.WriteLine("Collection is empty.");
                return;
            }
            Console.Write("Stored values: ");
            Console.WriteLine(string.Join(", ", intCollection));
        }

        /// <summary>Displays the count of values in the collection.</summary>
        public void DisplayCount()
        {
            Console.WriteLine($"Number of values stored: {intCollection.Count}");
        }

        /// <summary>Removes a value at the specified index (1-based).</summary>
        public void RemoveFromCollection(int index)
        {
            if (intCollection.Count == 0)
            {
                Console.WriteLine("Collection is empty.");
                return;
            }
            int zeroIndex = index - 1;
            if (zeroIndex < 0 || zeroIndex >= intCollection.Count)
            {
                Console.WriteLine($"Invalid index. Enter a number between 1 and {intCollection.Count}.");
                return;
            }
            int removed = intCollection[zeroIndex];
            intCollection.RemoveAt(zeroIndex);
            Console.WriteLine($"Removed value: {removed}");
        }

        /// <summary>Displays the sum of all values in the collection.</summary>
        public void DisplaySum()
        {
            if (intCollection.Count == 0)
            {
                Console.WriteLine("Collection is empty.");
                return;
            }
            int sum = 0;
            foreach (int v in intCollection)
                sum += v;
            Console.WriteLine($"Sum of all values: {sum}");
        }

        /// <summary>Displays the average of all values in the collection.</summary>
        public void DisplayAverage()
        {
            if (intCollection.Count == 0)
            {
                Console.WriteLine("Collection is empty.");
                return;
            }
            int sum = 0;
            foreach (int v in intCollection)
                sum += v;
            double avg = (double)sum / intCollection.Count;
            Console.WriteLine($"Average of all values: {avg:F2}");
        }

        /// <summary>Displays the difference between the first and last values in the collection.</summary>
        public void DisplayDifference()
        {
            if (intCollection.Count < 2)
            {
                Console.WriteLine("Need at least 2 values to calculate a difference.");
                return;
            }
            int diff = intCollection[0] - intCollection[intCollection.Count - 1];
            Console.WriteLine($"Difference (first - last): {intCollection[0]} - {intCollection[intCollection.Count - 1]} = {diff}");
        }

        /// <summary>Returns true if the collection has room for more values.</summary>
        public bool CollectionHasRoom() => intCollection.Count < 10;
    }

    class Program
    {
        static MemoryManager memory = new MemoryManager();

        static void Main(string[] args)
        {
            // Header line
            Console.WriteLine("============================================================");
            Console.WriteLine("  Week 3 Project | Arrays and Lists Calculator | Letti");
            Console.WriteLine("============================================================");
            Console.WriteLine();

            // Welcome message
            Console.WriteLine("Welcome to the Calculator Memory Manager!");
            Console.WriteLine("This application lets you store and work with values in memory.");
            Console.WriteLine("Use the menus below to get started.");
            Console.WriteLine();

            bool running = true;
            while (running)
            {
                ShowMainMenu();
                string choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        SingleMemoryMenu();
                        break;
                    case "2":
                        CollectionMenu();
                        break;
                    case "3":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please enter 1, 2, or 3.");
                        break;
                }
                Console.WriteLine();
            }

            // Closing message
            Console.WriteLine("============================================================");
            Console.WriteLine("  Thank you for using the Calculator Memory Manager!");
            Console.WriteLine("  Have a great day!");
            Console.WriteLine("============================================================");
        }

        /// <summary>Displays the main menu.</summary>
        static void ShowMainMenu()
        {
            Console.WriteLine("--- Main Menu ---");
            Console.WriteLine("1. Single Value Memory");
            Console.WriteLine("2. Integer Collection Memory");
            Console.WriteLine("3. Quit");
            Console.Write("Select an option: ");
        }

        /// <summary>Handles the single memory submenu.</summary>
        static void SingleMemoryMenu()
        {
            bool inMenu = true;
            while (inMenu)
            {
                Console.WriteLine("--- Single Value Memory ---");
                Console.WriteLine("1. Store a value");
                Console.WriteLine("2. Retrieve the value");
                Console.WriteLine("3. Replace the value");
                Console.WriteLine("4. Clear the value");
                Console.WriteLine("5. Back to Main Menu");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter a numeric value to store: ");
                        if (double.TryParse(Console.ReadLine(), out double val))
                            memory.StoreValue(val);
                        else
                            Console.WriteLine("Invalid input. Please enter a number.");
                        break;
                    case "2":
                        memory.RetrieveValue();
                        break;
                    case "3":
                        Console.Write("Enter a new value to replace current memory: ");
                        if (double.TryParse(Console.ReadLine(), out double newVal))
                            memory.ReplaceValue(newVal);
                        else
                            Console.WriteLine("Invalid input. Please enter a number.");
                        break;
                    case "4":
                        memory.ClearValue();
                        break;
                    case "5":
                        inMenu = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please enter 1-5.");
                        break;
                }
                Console.WriteLine();
            }
        }

        /// <summary>Handles the integer collection submenu.</summary>
        static void CollectionMenu()
        {
            bool inMenu = true;
            while (inMenu)
            {
                Console.WriteLine("--- Integer Collection Memory ---");
                Console.WriteLine("1. Add a value to the collection");
                Console.WriteLine("2. Display all values");
                Console.WriteLine("3. Display count of values");
                Console.WriteLine("4. Remove a value by position");
                Console.WriteLine("5. Get sum of all values");
                Console.WriteLine("6. Get average of all values");
                Console.WriteLine("7. Get difference (first - last)");
                Console.WriteLine("8. Back to Main Menu");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine()?.Trim();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        if (!memory.CollectionHasRoom())
                        {
                            Console.WriteLine("Collection is full (10 values). Remove a value before adding more.");
                        }
                        else
                        {
                            Console.Write("Enter an integer value to add: ");
                            if (int.TryParse(Console.ReadLine(), out int addVal))
                                memory.AddToCollection(addVal);
                            else
                                Console.WriteLine("Invalid input. Please enter a whole number.");
                        }
                        break;
                    case "2":
                        memory.DisplayCollection();
                        break;
                    case "3":
                        memory.DisplayCount();
                        break;
                    case "4":
                        Console.Write("Enter the position number to remove (1-based): ");
                        if (int.TryParse(Console.ReadLine(), out int idx))
                            memory.RemoveFromCollection(idx);
                        else
                            Console.WriteLine("Invalid input. Please enter a whole number.");
                        break;
                    case "5":
                        memory.DisplaySum();
                        break;
                    case "6":
                        memory.DisplayAverage();
                        break;
                    case "7":
                        memory.DisplayDifference();
                        break;
                    case "8":
                        inMenu = false;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Please enter 1-8.");
                        break;
                }
                Console.WriteLine();
            }
        }
    }
}