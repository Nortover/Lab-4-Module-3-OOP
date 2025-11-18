using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_4_Module_3_OOP
{
    internal class Queue
    {
        private Queue<string> internalQueue;

        public event QueueClearedHandler QueueCleared;
        public Queue()
        {
            internalQueue = new Queue<string>();
        }
        public void AddItem(string item)
        {
            internalQueue.Enqueue(item);
            Console.WriteLine($"[Черга] Додано: {item}. (Всього: {internalQueue.Count})");
        }
        public string RemoveItem()
        {
            if (internalQueue.Count > 0)
            {
                string item = internalQueue.Dequeue();
                Console.WriteLine($"[Черга] Видалено: {item}. (Залишилось: {internalQueue.Count})");
                return item;
            }
            Console.WriteLine("[Черга] Черга вже порожня.");
            return null;
        }
        public void ClearAll()
        {
            Console.WriteLine("[Черга] ...Виконується очищення...");
            internalQueue.Clear();
            OnQueueCleared();
        }
        public void OnQueueCleared()
        {
            if (QueueCleared != null)
            {
                QueueCleared();
            }
        }
    }
}
