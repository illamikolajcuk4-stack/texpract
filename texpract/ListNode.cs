using System;

namespace texpract
{
    public class ListNode
    {
        public FitnessActivity Data { get; set; }
        public ListNode Next { get; set; }
        public ListNode Previous { get; set; }

        public ListNode(FitnessActivity data)
        {
            Data = data ?? throw new ArgumentNullException(nameof(data), "Дані вузла не можуть бути null.");
            Next = null;
            Previous = null;
        }
    }
}