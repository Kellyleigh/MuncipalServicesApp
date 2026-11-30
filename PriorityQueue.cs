using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MuncipalServicesApp_ST10088764_PROG7312
{
    using System;
    using System.Collections.Generic;

    public class PriorityQueue<T>
    {
        private List<(T item, int priority)> elements = new List<(T, int)>();

        // Add an item with a given priority
        public void Enqueue(T item, int priority)
        {
            elements.Add((item, priority));
            // Sort the elements based on priority (higher priority first)
            elements.Sort((x, y) => y.priority.CompareTo(x.priority));
        }

        // Remove and return the item with the highest priority
        public T Dequeue()
        {
            if (IsEmpty)
                throw new InvalidOperationException("The priority queue is empty.");

            // Get the first item (highest priority) and remove it
            var highestPriorityItem = elements[0];
            elements.RemoveAt(0);
            return highestPriorityItem.item;
        }

        // Peek at the item with the highest priority without removing it
        public T Peek()
        {
            if (IsEmpty)
                throw new InvalidOperationException("The priority queue is empty.");

            return elements[0].item;
        }

        // Check if the queue is empty
        public bool IsEmpty => elements.Count == 0;

        // Get the number of items in the queue
        public int Count => elements.Count;
    }


}
