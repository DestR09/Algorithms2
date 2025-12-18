using System;

class Program
{
    static void Main()
    {
        Task1();
        Task2();
        Task3();
    }

    // 1. Проверка: входит ли цифра в число
    static void Task1()
    {
        int number = 12345;
        int digit = 4;

        int temp = Math.Abs(number);
        bool found = false;

        while (temp > 0)
        {
            if (temp % 10 == digit)
            {
                found = true;
                break;
            }
            temp /= 10;
        }

        Console.WriteLine(found
            ? "Цифра входит в число"
            : "Цифра не входит в число");
    }

    // 2. Число с цифрами в обратном порядке
    static void Task2()
    {
        int number = 12345;
        int reversed = 0;
        int temp = Math.Abs(number);

        while (temp > 0)
        {
            reversed = reversed * 10 + temp % 10;
            temp /= 10;
        }

        Console.WriteLine("Обратное число: " + reversed);
    }

    // 3. Проверка: число Фибоначчи
    static void Task3()
    {
        int n = 21;

        if (n <= 0)
        {
            Console.WriteLine("Не является числом Фибоначчи");
            return;
        }

        int a = 1;
        int b = 1;

        if (n == 1)
        {
            Console.WriteLine("Является числом Фибоначчи");
            return;
        }

        int c = a + b;

        while (c < n)
        {
            a = b;
            b = c;
            c = a + b;
        }

        Console.WriteLine(c == n
            ? "Является числом Фибоначчи"
            : "Не является числом Фибоначчи");
    }
}
