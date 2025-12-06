namespace TypesDemo;

class Program
{
    static void Main(string[] args)
    {
        // this is a comment, for humans to read, does not get read by compiler.
        
        // Variables
        
        // type - name - value
        
        // Word types

        string setName = "Aaron Tanguma";

        char middleInit = 'E';

        Console.WriteLine(setName);
        
        // Number types

        int setAge = 40; // int must be a whole number

        double average = 97.5;  // double can be a decimal

        decimal currency = 500.00m; // annotated with m to differentiate decimal type from double type, used in currency, most accurate for math, takes a lot of memory

        Console.WriteLine(average);
        
        // Fact type

        bool hasMoney = true;
        
        Console.WriteLine(hasMoney);
        
        // Value and Reference types section
        
        // Value types

        int a = 1;
        int b = 5;

        a = 500;
        
        Console.WriteLine(a);
        Console.WriteLine(b);
        
        // Reference types

        Point p1 = new Point();
        
        p1.X = 1;

        Point p2 = p1;
        
        p2.X = 500;
        
        Console.WriteLine(p1.X);
        Console.WriteLine(p2.X);
    }
}