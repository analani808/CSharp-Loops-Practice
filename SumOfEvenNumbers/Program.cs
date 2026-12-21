Console.Write("Enter a number: ");
int number = int.Parse(Console.ReadLine());

int sum = 0;

for (int i = 2; i <= number; i += 2)
{
    sum += i;
}

Console.WriteLine($"Sum of even numbers: {sum}");
