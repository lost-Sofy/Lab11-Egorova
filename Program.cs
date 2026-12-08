// // // int[] recordBooks = { 1071, 1055, 1043, 1095, 1067 };
// // // int target = 2000;
// // // bool found = false;

// // // foreach (int number in recordBooks)
// // // {
// // //     if (number == target)
// // //     {
// // //         found = true;
// // //         break;
// // //     }
// // // }

// // // Console.WriteLine(found ? "Студент найден" : "Студент не найден");

// // // /* Шаг 2 */
// // // Console.WriteLine();
// // // int variant = 1;
// // // bool isPrime = true;

// // // if (variant == 1) {
// // //     Console.WriteLine("Номер варианта ни составной ни простой");
// // // } else { 
// // //     for (int divisor = 2; divisor < variant; divisor++) {
// // //         if (variant % divisor == 0) {
// // //             isPrime = false;
// // //             break;
// // //         }
// // //     }

// // //     Console.WriteLine(isPrime ? "Номер варианта простой" : "Номер варианта составной");
// // // }

// // /* Шаг 3  */
// // using System.Drawing;

// // int[] pointsPerLab = { 8, -1, 10, -1, 7, 9 };
// // int sum = 0;
// // int count = 0;

// // foreach (int points in pointsPerLab) {
// //     if (points < 0) {
// //         continue; //-1 это не сданная работа
// //     }
// //     sum += points;
// //     count++;
// // }

// // Console.WriteLine($"Сумма баллов за сданные работы: {sum}\nКоличество сданных работ: {count}");

// // /* Шаг 4 */
// // Console.WriteLine();
// // int[] groupIds = { 101, 104, 105, 104, 110 };
// // bool hasDuplicates = false;

// // for (int i = 0; i < groupIds.Length; i++) {
// //     for (int j = i + 1; j < groupIds.Length; j++) {
// //         if (groupIds[i] == groupIds[j]) {
// //             hasDuplicates = true;
// //             Console.WriteLine($"Совпадающие номера: {groupIds[i]}");
// //             break;
// //         }
// //     }
// // }

// // Console.WriteLine(hasDuplicates ? "Есть повторяющиеся номера" : "Все номера уникальны");

// /* Шаг 5 */
// int days = 5;
// int lessonsPerDay = 6;
// bool found = false;

// for (int day = 1; day <= days && !found; day++) {
//     for (int lesson = 1; lesson <= lessonsPerDay; lesson++) {
//         bool isFree = (day == 3 && lesson == 4); //Заглушка

//         if (isFree) {
//             Console.WriteLine($"Свободный слот: день {day}, урок {lesson}");
//             found = true;
//             break;
//         }
//     }
// }

// if (!found) {
//     Console.WriteLine("Свободных слотов нет");
// }

// /* Задание А */
// Console.WriteLine();
// int[] numbers = { 3, 4, 5, 2, 8 };
// int foundIndex = 0;
// bool isNumber = false;

// for (int i = 0; i < numbers.Length; i++) {
//     if (numbers[i] == 4) {
//         isNumber = true;
//         foundIndex = i;
//         break;
//     }
// }

// Console.WriteLine(isNumber ? $"Индекс искомого числа: {foundIndex}" : "Искомого числа нет");

// /* Задание Г */
// Console.WriteLine();
// int[] prices = { 1011, 1232, 1232, 1000 };
// bool isDuplicates = false;

// for (int i = 0; i < prices.Length && !isDuplicates; i++) {
//     for (int j = i + 1; j < prices.Length; j++) {
//         if (prices[i] == prices[j]) {
//             isDuplicates = true;
//             break;
//         }
//     }
// }

// Console.WriteLine(isDuplicates ? "Есть повторяющиеся элементы" : "Повторяющихся элементов нет");

// /*
// Console.Write("Введите свою фамилию: ");
// string surname = Console.ReadLine()!.Trim();

// if (string.IsNullOrEmpty(surname)) {
//     Console.WriteLine("Фамилия не введена. Завершение работы.");
//     return;
// }

// Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);

// var assigned = Enumerable.Range(1, 10)
//     .OrderBy(_ => rnd.Next())
//     .Take(2)
//     .OrderBy(x => x)
//     .ToList();

// Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");
// */

// /* Вариант 2 */
// Console.WriteLine();
// int inputNumber = 1;


// while (inputNumber != 0) {
//     Console.Write("Введите целое число, для завершения введите 0: ");
//     inputNumber = int.Parse(Console.ReadLine());
//     bool isPrimeNumber = true;

//     if (inputNumber == 0) {
//         break;
//     }
//     else if (inputNumber == 1 || inputNumber < 0) {
//         Console.WriteLine("Число ни простое, ни составное");
//         continue;
//     }

//     for (int i = 2; i < inputNumber; i++) {
//         if (inputNumber % i == 0) {
//             isPrimeNumber = false;
//             break;
//         }
//     }

//     Console.WriteLine(isPrimeNumber ? "Число простое" : "Число составное");
// }

// /* Вариант 6 */
// Console.WriteLine();
// int[] array = { 1, 2, 3, 3, 4 };
// bool isSorted = true;

// for (int i = 0; i < array.Length - 1; i++) {
//     if (array[i] > array[i + 1]) {
//         isSorted = false;
//         break;
//     }
// }

// if (isSorted) {
//     Console.WriteLine("Порядок соблюден");
// } else {
//     Console.WriteLine("Порядок не соблюден");
// }

/* Дополнительное задание */
int[] numbers = { 1, 6, 3, 7, 2, 0, 4 };
bool isTarget = false;
int target = 10;

for (int i = 0; i < numbers.Length - 1 && !isTarget; i++) {
    for (int j = i + 1; j < numbers.Length; j++) {
        if (numbers[i] + numbers[j] == target) {
            isTarget = true;
            Console.WriteLine($"Число с индексом [{i}] + число с индексом [{j}] = {target}");
            break;
        }
    }
}

if (!isTarget) {
    Console.WriteLine("Пара не найдена");
}
