using System;
using System.Linq;
namespace Lab_4_Module_3_OOP
{
    class Program
    {
        public delegate bool StringCheck(string text);

        public static void HandleQueueClear()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Спрацювала подія 'Очищення черги!'");
            Console.ResetColor();
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Завдання 1: Лямбда-вираз");

            StringCheck hasLetters = (text) => text.Any(c => char.IsLetter(c));

            string testStr1 = "1234567890";
            string testStr2 = "123 Test 456";

            Console.WriteLine($"Рядок '{testStr1}' містить літери: {hasLetters(testStr1)}");
            Console.WriteLine($"Рядок '{testStr2}' містить літери: {hasLetters(testStr2)}");

            Console.WriteLine("\nЗавдання 2 і 3: Компонент 'Черга' та Подія");

            Queue queueComponent = new Queue();

            queueComponent.QueueCleared += HandleQueueClear;

            queueComponent.AddItem("Перший елемент");
            queueComponent.AddItem("Другий елемент");
            queueComponent.RemoveItem();

            Console.WriteLine("\nЗараз відбудеться очищення черги...");
            queueComponent.ClearAll();
            Console.WriteLine("Очищення завершено.\n");

            //queueComponent.QueueCleared -= HandleQueueClear;

            //queueComponent.AddItem("Третій елемент");
            //Console.WriteLine("...Друге очищення (обробник відписано)...");
            //queueComponent.ClearAll();
        }
    }
}