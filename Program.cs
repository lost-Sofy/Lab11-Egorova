// int[] recordBooks = { 1071, 1055, 1043, 1095, 1067 };
// int target = 2000;
// bool found = false;

// foreach (int number in recordBooks)
// {
//     if (number == target)
//     {
//         found = true;
//         break;
//     }
// }

// Console.WriteLine(found ? "Студент найден" : "Студент не найден");

// /* Шаг 2 */
// Console.WriteLine();
// int variant = 1;
// bool isPrime = true;

// if (variant == 1) {
//     Console.WriteLine("Номер варианта ни составной ни простой");
// } else { 
//     for (int divisor = 2; divisor < variant; divisor++) {
//         if (variant % divisor == 0) {
//             isPrime = false;
//             break;
//         }
//     }

//     Console.WriteLine(isPrime ? "Номер варианта простой" : "Номер варианта составной");
// }

/* Шаг 3  */
using System.Drawing;

int[] pointsPerLab = { 8, -1, 10, -1, 7, 9 };
int sum = 0;
int count = 0;

foreach (int points in pointsPerLab) {
    if (points < 0) {
        continue; //-1 это не сданная работа
    }
    sum += points;
    count++;
}

Console.WriteLine($"Сумма баллов за сданные работы: {sum}\nКоличество сданных работ: {count}");

/* Шаг 4 */
Console.WriteLine();
int[] groupIds = { 101, 104, 105, 104, 110 };
bool hasDuplicates = false;

for (int i = 0; i < groupIds.Length; i++) {
    for (int j = i + 1; j < groupIds.Length; j++) {
        if (groupIds[i] == groupIds[j]) {
            hasDuplicates = true;
            Console.WriteLine($"Совпадающие номера: {groupIds[i]}");
            break;
        }
    }
}

Console.WriteLine(hasDuplicates ? "Есть повторяющиеся номера" : "Все номера уникальны");

