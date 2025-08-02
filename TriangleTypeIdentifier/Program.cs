using System;

namespace TriangleTypeIdentifier
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Triangle Type Identifier ===");
            Console.WriteLine("Enter three sides of a triangle to determine its type\n");
            Console.WriteLine("Triangle Types:");
            Console.WriteLine("• Equilateral: All three sides are equal");
            Console.WriteLine("• Isosceles: Two sides are equal");
            Console.WriteLine("• Scalene: No sides are equal\n");

            while (true)
            {
                try
                {
                    // Get the three sides from user
                    double side1 = GetSideInput("first");
                    if (side1 == -1) continue; // Invalid input, retry

                    double side2 = GetSideInput("second");
                    if (side2 == -1) continue; // Invalid input, retry

                    double side3 = GetSideInput("third");
                    if (side3 == -1) continue; // Invalid input, retry

                    // Validate triangle inequality
                    if (!IsValidTriangle(side1, side2, side3))
                    {
                        Console.WriteLine("\nError: These sides cannot form a valid triangle!");
                        Console.WriteLine("Triangle Inequality Rule: The sum of any two sides must be greater than the third side.");
                        Console.WriteLine($"Check: {side1} + {side2} = {side1 + side2} > {side3} ? {side1 + side2 > side3}");
                        Console.WriteLine($"Check: {side1} + {side3} = {side1 + side3} > {side2} ? {side1 + side3 > side2}");
                        Console.WriteLine($"Check: {side2} + {side3} = {side2 + side3} > {side1} ? {side2 + side3 > side1}");
                        Console.WriteLine();
                        continue;
                    }

                    // Determine triangle type
                    string triangleType = DetermineTriangleType(side1, side2, side3);
                    
                    // Display result
                    Console.WriteLine($"\nTriangle Sides: {side1}, {side2}, {side3}");
                    Console.WriteLine($"Triangle Type: {triangleType}");
                    
                    // Display additional information
                    DisplayTriangleInfo(side1, side2, side3, triangleType);

                    // Ask if user wants to continue
                    Console.Write("\nWould you like to identify another triangle? (y/n): ");
                    string continueInput = Console.ReadLine()?.ToLower();
                    
                    if (continueInput != "y" && continueInput != "yes")
                    {
                        Console.WriteLine("\nThank you for using Triangle Type Identifier!");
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
        /// Gets a side input from the user with validation
        /// </summary>
        /// <param name="sideNumber">Which side (first, second, third)</param>
        /// <returns>Valid side length, or -1 if invalid input</returns>
        static double GetSideInput(string sideNumber)
        {
            Console.Write($"Enter the {sideNumber} side length: ");
            string input = Console.ReadLine();

            // Validate input is not empty
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Error: Please enter a valid number.\n");
                return -1;
            }

            // Parse the side length
            if (!double.TryParse(input, out double side))
            {
                Console.WriteLine("Error: Please enter a valid numerical value.\n");
                return -1;
            }

            // Validate side is positive
            if (side <= 0)
            {
                Console.WriteLine("Error: Side length must be greater than zero.\n");
                return -1;
            }

            return side;
        }

        /// <summary>
        /// Validates if three sides can form a valid triangle using triangle inequality theorem
        /// </summary>
        /// <param name="side1">First side</param>
        /// <param name="side2">Second side</param>
        /// <param name="side3">Third side</param>
        /// <returns>True if valid triangle, false otherwise</returns>
        static bool IsValidTriangle(double side1, double side2, double side3)
        {
            // Triangle inequality: sum of any two sides must be greater than the third
            return (side1 + side2 > side3) && 
                   (side1 + side3 > side2) && 
                   (side2 + side3 > side1);
        }

        /// <summary>
        /// Determines the type of triangle based on side lengths
        /// </summary>
        /// <param name="side1">First side</param>
        /// <param name="side2">Second side</param>
        /// <param name="side3">Third side</param>
        /// <returns>Triangle type (Equilateral, Isosceles, or Scalene)</returns>
        static string DetermineTriangleType(double side1, double side2, double side3)
        {
            // Use small epsilon for floating point comparison
            const double epsilon = 1e-10;

            bool side1EqualsSide2 = Math.Abs(side1 - side2) < epsilon;
            bool side1EqualsSide3 = Math.Abs(side1 - side3) < epsilon;
            bool side2EqualsSide3 = Math.Abs(side2 - side3) < epsilon;

            // Check for equilateral (all sides equal)
            if (side1EqualsSide2 && side1EqualsSide3)
            {
                return "Equilateral";
            }
            // Check for isosceles (exactly two sides equal)
            else if (side1EqualsSide2 || side1EqualsSide3 || side2EqualsSide3)
            {
                return "Isosceles";
            }
            // All sides different
            else
            {
                return "Scalene";
            }
        }

        /// <summary>
        /// Displays additional information about the triangle
        /// </summary>
        /// <param name="side1">First side</param>
        /// <param name="side2">Second side</param>
        /// <param name="side3">Third side</param>
        /// <param name="triangleType">Type of triangle</param>
        static void DisplayTriangleInfo(double side1, double side2, double side3, string triangleType)
        {
            // Calculate perimeter
            double perimeter = side1 + side2 + side3;
            Console.WriteLine($"Perimeter: {perimeter:F2}");

            // Calculate area using Heron's formula
            double semiPerimeter = perimeter / 2;
            double area = Math.Sqrt(semiPerimeter * (semiPerimeter - side1) * 
                                  (semiPerimeter - side2) * (semiPerimeter - side3));
            Console.WriteLine($"Area: {area:F2}");

            // Display triangle type description
            string description = triangleType switch
            {
                "Equilateral" => "All three sides are equal - this is the most symmetric triangle!",
                "Isosceles" => "Two sides are equal - this triangle has a line of symmetry!",
                "Scalene" => "All sides are different lengths - this is the most general triangle type!",
                _ => "Unknown triangle type"
            };
            
            Console.WriteLine($"Description: {description}");
        }
    }
}