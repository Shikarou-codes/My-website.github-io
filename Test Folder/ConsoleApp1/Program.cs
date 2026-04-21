



using System.Diagnostics.CodeAnalysis;

double m,s,i,f,avg;

Console.WriteLine("Enter math Grades:");
m = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter science Grades:");
s = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter ict Grades:");
i = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter filipino Grades:");
f = Convert.ToDouble(Console.ReadLine());

avg = (m+s+i+f)/4;

if (avg>= 94.55&&avg<=100)
{
    Console.WriteLine(avg +" = OutStanding ");
}
else if (avg>=89.5&&avg<94.5)
{
    Console.WriteLine(avg +" = Very Saticfactory ");
}
else if (avg>=84.5&&avg<89.5)
{
    Console.WriteLine(avg +" = Satisfactory ");
}
else if (avg>=79.5&&avg<84.5)
{
    Console.WriteLine(avg +" = Very Good");
}
else if (avg>=74.5&&avg<79.5)
{
    Console.WriteLine(avg +" = Good ");
}
else if (avg<74.5)
{
    Console.WriteLine(avg +" = Needs Improvement ");
}
else
{
    Console.WriteLine("Invalid Computed Grades ");
}