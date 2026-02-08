using System;
using System.Threading;

namespace ThreadSyncExample
{
    class Program
    {
        // Общие переменные для синхронизации
        private static readonly object lockObject = new object();
        private static bool isThread2Blocked = false;
        private static bool criticalValueReached = false;
        private static int currentValue = 0;

        // Поток 1: Генерирует геометрическую прогрессию
        static void Thread1Worker()
        {
            int a = 2; // начальное значение
            int r = 2; // знаменатель прогрессии
            int n = 1; // номер элемента

            while (!criticalValueReached)
            {
                int value = a * (int)Math.Pow(r, n - 1); // формула геометрической прогрессии
                n++;

                lock (lockObject)
                {
                    currentValue = value;
                    Console.WriteLine($"Поток 1 сгенерировал: {value}");

                    // Если достигли значения для блокировки потока 2 (например, 32)
                    if (value == 32 && !isThread2Blocked)
                    {
                        Console.WriteLine("Поток 1: Достигнуто значение 32, блокируем Поток 2 на 3 секунды.");
                        isThread2Blocked = true;
                    }

                    // Если достигли критического значения (например, 256)
                    if (value >= 256)
                    {
                        Console.WriteLine("Поток 1: Критическое значение достигнуто (>=256). Сигнал к аварийному завершению.");
                        criticalValueReached = true;
                    }
                }

                Thread.Sleep(500); // Задержка между генерацией значений
            }
            Console.WriteLine("Поток 1 завершён.");
        }

        // Поток 2: Выводит значения, полученные от потока 1
        static void Thread2Worker()
        {
            while (!criticalValueReached)
            {
                lock (lockObject)
                {
                    if (isThread2Blocked)
                    {
                        Console.WriteLine("Поток 2 заблокирован на 3 секунды...");
                        // Имитация блокировки: освобождаем lock и ждём
                        Monitor.Wait(lockObject, 3000); // Блокировка на 3 секунды
                        isThread2Blocked = false;
                        Console.WriteLine("Поток 2 возобновлён.");
                    }

                    if (currentValue != 0)
                    {
                        Console.WriteLine($"Поток 2 выводит: {currentValue}");
                        currentValue = 0; // Сбрасываем после вывода
                    }
                }

                Thread.Sleep(300); // Небольшая задержка
            }
            Console.WriteLine("Поток 2 завершён.");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("=== Запуск взаимосвязанных потоков ===\n");

            // Создание и запуск потоков
            Thread t1 = new Thread(Thread1Worker);
            Thread t2 = new Thread(Thread2Worker);

            t1.Start();
            t2.Start();

            // Ожидание завершения потоков
            t1.Join();
            t2.Join();

            Console.WriteLine("\n=== Оба потока завершены ===");
            Console.ReadKey();
        }
    }
}