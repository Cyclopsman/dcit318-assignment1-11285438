using System;

namespace TicketPriceCalculator
{
    class Program
    {
        // Constants for ticket prices
        private const decimal REGULAR_PRICE = 10.00m;
        private const decimal DISCOUNTED_PRICE = 7.00m;
        private const int SENIOR_AGE_THRESHOLD = 65;
        private const int CHILD_AGE_THRESHOLD = 12;

        static void Main(string[] args)
        {
            Console.WriteLine("=== Movie Theater Ticket Price Calculator ===");
            Console.WriteLine("Regular Price: GHC 10.00");
            Console.WriteLine("Discounted Price: GHC 7.00 (Seniors 65+ or Children 12 & under)\n");

            while (true)
            {
                try
                {
                    // Get age input from user
                    Console.Write("Enter your age: ");
                    string input = Console.ReadLine();

                    // Validate input is not empty
                    if (string.IsNullOrWhiteSpace(input))
                    {
                        Console.WriteLine("Error: Please enter a valid age.\n");
                        continue;
                    }

                    // Parse the age
                    if (!int.TryParse(input, out int age))
                    {
                        Console.WriteLine("Error: Please enter a valid whole number for age.\n");
                        continue;
                    }

                    // Validate age is non-negative
                    if (age < 0)
                    {
                        Console.WriteLine("Error: Age cannot be negative.\n");
                        continue;
                    }

                    // Validate reasonable age range (optional safety check)
                    if (age > 150)
                    {
                        Console.WriteLine("Error: Please enter a realistic age.\n");
                        continue;
                    }

                    // Calculate ticket price
                    decimal ticketPrice = CalculateTicketPrice(age);
                    string customerType = GetCustomerType(age);
                    
                    // Display result
                    Console.WriteLine($"\nAge: {age}");
                    Console.WriteLine($"Customer Type: {customerType}");
                    Console.WriteLine($"Ticket Price: GHC {ticketPrice:F2}");
                    
                    // Display savings if applicable
                    if (ticketPrice == DISCOUNTED_PRICE)
                    {
                        decimal savings = REGULAR_PRICE - DISCOUNTED_PRICE;
                        Console.WriteLine($"You saved: GHC {savings:F2}!");
                    }

                    // Ask if user wants to continue
                    Console.Write("\nWould you like to calculate another ticket price? (y/n): ");
                    string continueInput = Console.ReadLine()?.ToLower();
                    
                    if (continueInput != "y" && continueInput != "yes")
                    {
                        Console.WriteLine("\nThank you for using the Ticket Price Calculator!");
                        break;
                    }
                    
                    Console.WriteLine(); // Add spacing
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An unexpected error occurred: {ex.Message}\n");
                }
            }
        }

        /// <summary>
        /// Calculates the ticket price based on customer age
        /// </summary>
        /// <param name="age">Customer's age</param>
        /// <returns>Ticket price in GHC</returns>
        static decimal CalculateTicketPrice(int age)
        {
            // Check if customer qualifies for discount
            if (IsChild(age) || IsSenior(age))
            {
                return DISCOUNTED_PRICE;
            }
            else
            {
                return REGULAR_PRICE;
            }
        }

        /// <summary>
        /// Determines if the customer is a child (12 and under)
        /// </summary>
        /// <param name="age">Customer's age</param>
        /// <returns>True if child, false otherwise</returns>
        static bool IsChild(int age)
        {
            return age <= CHILD_AGE_THRESHOLD;
        }

        /// <summary>
        /// Determines if the customer is a senior (65 and above)
        /// </summary>
        /// <param name="age">Customer's age</param>
        /// <returns>True if senior, false otherwise</returns>
        static bool IsSenior(int age)
        {
            return age >= SENIOR_AGE_THRESHOLD;
        }

        /// <summary>
        /// Gets the customer type description based on age
        /// </summary>
        /// <param name="age">Customer's age</param>
        /// <returns>Customer type description</returns>
        static string GetCustomerType(int age)
        {
            if (IsChild(age))
                return "Child (12 & under)";
            else if (IsSenior(age))
                return "Senior (65+)";
            else
                return "Regular Customer";
        }
    }
}