int[] recordBooks = { 1071, 1055, 1043, 1095, 1067 };
int target = 2000;
bool found = false;

foreach (int number in recordBooks)
{
    if (number == target)
    {
        found = true;
        break;
    }
}

Console.WriteLine(found ? "Студент найден" : "Студент не найден");

/* Шаг 2 */
Console.WriteLine();
int variant = 1;
bool isPrime = true;

if (variant == 1) {
    Console.WriteLine("Номер варианта ни составной ни простой");
} else { 
    for (int divisor = 2; divisor < variant; divisor++) {
        if (variant % divisor == 0) {
            isPrime = false;
            break;
        }
    }

    Console.WriteLine(isPrime ? "Номер варианта простой" : "Номер варианта составной");
}
