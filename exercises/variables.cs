int number;
string FirstName;
double price;
float weight;

number = 10;
FirstName = "Cheirma Durai";
price = 99.99;
weight = 75.5f;

Console.WriteLine("Number: " + number);
Console.WriteLine("First Name: " + FirstName);
Console.WriteLine("Price: " + price);
Console.WriteLine("Weight: " + weight);
Console.WriteLine("First character of name: " + FirstName[0]);

// Array is non-primitive type (i.e: referency type)
string[] ArrName = FirstName.Split(" ");
foreach(var item in ArrName)
{
    Console.WriteLine("Original Arr Name: " + item);
}

string[] ArrName1 = ArrName;
ArrName1[1] = "Cheirmadurai";
foreach(var item in ArrName)
{
    Console.WriteLine("Arr Name: " + item);
}

foreach(var item in ArrName1)
{
    Console.WriteLine("Arr Name 1: " + item);
}
