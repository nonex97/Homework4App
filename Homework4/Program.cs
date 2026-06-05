

// App needs to ask user their name and age. If their name is Bob or Sue, address them as Profressor.
// If the person is under 21, recommend they wait X years to start this class.

int courseAge = 21;
string? formattedName = null;

Console.Write("Welcome! Please enter your first name: ");
string? firstName = Console.ReadLine();

Console.Write("Please enter your age: ");
string? ageString = Console.ReadLine();

bool isValidAge = int.TryParse(ageString, out int userAge);

if (!isValidAge)
{
    Console.WriteLine("Invalid value for age!");
    return; // Exits the program since we are in the Main method.
}

if (firstName.ToLower() == "bob" || firstName.ToLower() == "sue")
{
    formattedName = $"Professor {firstName}";
}
else
{
    formattedName = firstName;
}

if (userAge < 21)
{
    if (courseAge - userAge == 1)
    {
        Console.WriteLine($"You should wait {courseAge - userAge} year to start this class {formattedName}.");
    }
    else
    {
        Console.WriteLine($"You should wait {courseAge - userAge} years to start this class {formattedName}.");
    }
}
else
{
    Console.WriteLine($"Welcome to class {formattedName}.");
}