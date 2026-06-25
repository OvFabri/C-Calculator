using System;

class AreaCalculator
{
    public double CalculateArea(double length, double width)
    {
        return length * width;
    }

    public double AreaSquare(double side)
    {
        return side * side;
    }

    public double AreaCircle(double radius)
    {
        return Math.PI * radius * radius;
    }

    public double AreaTriangle(double baseLength, double height)
    {
        return 0.5 * baseLength * height;
    }

    public double AreaRectangle(double length, double width)
    {
        return length * width;
    }

    public void DisplayMenu()
    {
        Console.WriteLine("Area Calculator Menu:");
        Console.WriteLine("1. Calculate area of a square");
        Console.WriteLine("2. Calculate area of a circle");
        Console.WriteLine("3. Calculate area of a triangle");
        Console.WriteLine("4. Calculate area of a rectangle");
        Console.WriteLine("5. Exit");
    }

    static void Main(string[] args)
    {
        while (true)
        {
            AreaCalculator calculator = new AreaCalculator();
            calculator.DisplayMenu();

            Console.Write("Enter your choice (1-5): ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter the side length of the square: ");
                    double squareSide = Convert.ToDouble(Console.ReadLine());
                    double squareArea = calculator.AreaSquare(squareSide);
                    Console.WriteLine($"Area of the square: {squareArea}");
                    break;

                case "2":
                    Console.Write("Enter the radius of the circle: ");
                    double circleRadius = Convert.ToDouble(Console.ReadLine());
                    double circleArea = calculator.AreaCircle(circleRadius);
                    Console.WriteLine($"Area of the circle: {circleArea}");
                    break;

                case "3":
                    Console.Write("Enter the base length of the triangle: ");
                    double triangleBase = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Enter the height of the triangle: ");
                    double triangleHeight = Convert.ToDouble(Console.ReadLine());
                    double triangleArea = calculator.AreaTriangle(triangleBase, triangleHeight);
                    Console.WriteLine($"Area of the triangle: {triangleArea}");
                    break;

                case "4":
                    Console.Write("Enter the length of the rectangle: ");
                    double rectangleLength = Convert.ToDouble(Console.ReadLine());
                    Console.Write("Enter the width of the rectangle: ");
                    double rectangleWidth = Convert.ToDouble(Console.ReadLine());
                    double rectangleArea = calculator.AreaRectangle(rectangleLength, rectangleWidth);
                    Console.WriteLine($"Area of the rectangle: {rectangleArea}");
                    break;

                case "5":
                    Console.WriteLine("Exiting...");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

            Console.WriteLine();
        }
    }
}