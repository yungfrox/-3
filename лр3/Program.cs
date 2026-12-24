using System;

namespace SafeApp
{
    public class Safe
    {
        // Приватные поля (инкапсуляция)
        private string _code;
        private int _attempts;
        private bool _isLocked;
        private string _owner;

        // Конструктор
        public Safe(string owner, string code)
        {
            _owner = owner;
            _attempts = 0;
            _isLocked = false;
            Code = code; // через сеттер с валидацией
        }

        // === ГЕТТЕРЫ ===
        public string Owner => _owner;
        public int Attempts => _attempts;
        public bool IsLocked => _isLocked;

        // === СЕТТЕР С ИНВАРИАНТОМ ===
        public string Code
        {
            get => _code;
            set
            {
                // Инвариант: код — ровно 6 цифр
                if (string.IsNullOrEmpty(value) || value.Length != 6)
                    throw new ArgumentException("Код должен состоять ровно из 6 цифр!");
                foreach (char c in value)
                {
                    if (!char.IsDigit(c))
                        throw new ArgumentException("Код должен содержать только цифры!");
                }
                _code = value;
            }
        }

        // Метод проверки кода (вычислительный + изменение состояния)
        public bool TryOpen(string inputCode)
        {
            if (_isLocked)
            {
                Console.WriteLine($"Сейф '{_owner}' заблокирован! Попытки исчерпаны.");
                return false;
            }

            _attempts++;

            if (inputCode == _code)
            {
                Console.WriteLine($"Сейф '{_owner}' открыт! Код верный.");
                _attempts = 0; // сброс при успехе
                return true;
            }
            else
            {
                // Инвариант: максимум 3 попытки
                if (_attempts >= 3)
                {
                    _isLocked = true;
                    Console.WriteLine($"Неверный код! Сейф '{_owner}' заблокирован после {_attempts} попыток.");
                }
                else
                {
                    Console.WriteLine($"Неверный код! Осталось попыток: {3 - _attempts}");
                }
                return false;
            }
        }

        // Вычислительный метод: сколько попыток осталось
        public int RemainingAttempts()
        {
            if (_isLocked) return 0;
            return 3 - _attempts;
        }

        // Метод изменения состояния — сброс попыток
        public void ResetAttempts()
        {
            _attempts = 0;
            _isLocked = false;
            Console.WriteLine($"Счётчик попыток сброшен. Сейф '{_owner}' разблокирован.");
        }

        // Метод изменения кода (только после успешного открытия)
        public void ChangeCode(string oldCode, string newCode)
        {
            if (!TryOpen(oldCode))
            {
                Console.WriteLine("Нельзя изменить код: старый код неверен.");
                return;
            }
            Code = newCode; // через сеттер с валидацией
            Console.WriteLine($"Код сейфа '{_owner}' успешно изменён.");
        }

        // Метод взаимодействия: сравнение с другим сейфом по количеству попыток
        public void CompareWith(Safe other)
        {
            Console.WriteLine($"\n--- Сравнение: {_owner} vs {other._owner} ---");
            Console.WriteLine($"{_owner}: попыток использовано {_attempts}, осталось {RemainingAttempts()}");
            Console.WriteLine($"{other._owner}: попыток использовано {other._attempts}, осталось {other.RemainingAttempts()}");

            if (_attempts < other._attempts)
                Console.WriteLine($"{_owner} использовал меньше попыток — он надёжнее!");
            else if (_attempts > other._attempts)
                Console.WriteLine($"{other._owner} использовал меньше попыток — он надёжнее!");
            else
                Console.WriteLine("Оба сейфа использовали одинаковое количество попыток.");
        }

        // Вывод информации
        public void PrintInfo()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine($"Владелец: {_owner}");
            Console.WriteLine($"Код: {new string('*', _code.Length)} (скрыт)");
            Console.WriteLine($"Попыток использовано: {_attempts} / 3");
            Console.WriteLine($"Осталось попыток: {RemainingAttempts()}");
            Console.WriteLine($"Заблокирован: {(_isLocked ? "да" : "нет")}");
            Console.WriteLine("=========================================");
        }
    }
}