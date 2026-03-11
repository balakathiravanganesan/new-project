// abstract class CalculateArea
// {
//     public abstract void doublecalculate();
// }

// class Circle:CalculateArea
// {
//     int  radius = 5;
//     public override void doublecalculate()
//     {
//        double circleresult = 3.14 * radius * radius;
//        Console.WriteLine("Circle Value:"+circleresult);
//     }
// }

// class Rectangel : CalculateArea
// {
//     int length = 4;
//     int width = 6;
//     public override void doublecalculate()
//     {
//         int rectangleresult = length*width;
//         Console.WriteLine("Rectangle value:"+rectangleresult);
//     }
// }

// public class Result
// {
//     public static void Main()
//     {
//         CalculateArea circle = new Circle();
//         CalculateArea rectangle = new Rectangel();
//         circle.doublecalculate();
//         rectangle.doublecalculate();
//     }
// }


// 
abstract class CalculateArea
{
    public abstract double doublecalculate();
}

class Circle:CalculateArea
{
    int  radius = 5;
    public override double doublecalculate()
    {
       return  3.14 * radius * radius;
    }
}

class Rectangel : CalculateArea
{
    int length = 4;
    int width = 6;
    public override double doublecalculate()
    {
        return length*width;
      
    }
}

public class Result
{
    public static void Main()
    {
        CalculateArea circle = new Circle();
        CalculateArea rectangle = new Rectangel();
        Console.WriteLine("Circle value:"+circle.doublecalculate());
        Console.WriteLine("Reactangle value:"+rectangle.doublecalculate());
    }
}