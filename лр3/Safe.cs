using System;
using SafeApp;

class Program
{
    static void Main()
    {
        // Создание трёх объектов
        Safe safe1 = new Safe("Иванов", "123456");
        Safe safe2 = new Safe("Петров", "654321");
        Safe safe3 = new Safe("Сидоров", "111111");

        // Вывод информации
        Console.WriteLine("=== ИНФОРМАЦИЯ О СЕЙФАХ ===");
        safe1.PrintInfo();
        safe2.PrintInfo();
        safe3.PrintInfo();

        // Проверка кода: успешная попытка
        Console.WriteLine("=== ПРОВЕРКА КОДОВ ===");
        safe1.TryOpen("123456"); // верный код

        // Проверка кода: неверные попытки
        safe2.TryOpen("000000"); // неверно, 1-я попытка
        safe2.TryOpen("111111"); // неверно, 2-я попытка

        // Сравнение сейфов
        safe1.CompareWith(safe2);

        // Проверка блокировки
        safe2.TryOpen("222222"); // 3-я неверная попытка — блокировка
        safe2.TryOpen("654321"); // попытка на заблокированном

        // Сброс попыток
        safe2.ResetAttempts();
        safe2.TryOpen("654321"); // теперь верный код

        // Итоговая задача: какой сейф надёжнее (меньше попыток использовано)
        Console.WriteLine("\n=== ИТОГОВАЯ ЗАДАЧА ===");
        Safe[] safes = { safe1, safe2, safe3 };
        Safe mostReliable = safes[0];
        foreach (Safe s in safes)
        {
            if (s.Attempts < mostReliable.Attempts)
                mostReliable = s;
        }
        Console.WriteLine($"Самый надёжный сейф: {mostReliable.Owner} (использовано попыток: {mostReliable.Attempts})");

        // Статистика
        Console.WriteLine("\n=== СТАТИСТИКА ===");
        int totalAttempts = 0;
        foreach (Safe s in safes) totalAttempts += s.Attempts;
        Console.WriteLine($"Общее количество использованных попыток: {totalAttempts}");
        Console.WriteLine($"Всего сейфов: {safes.Length}");
    }
}