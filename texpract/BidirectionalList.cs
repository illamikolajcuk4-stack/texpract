using System;
using System.Collections.Generic;

namespace texpract
{
    public class BidirectionalList
    {
        private ListNode head;
        private ListNode tail;
        private int count;
        private ListNode iteratorCurrent;

        public int Count => count;

        public FitnessActivity this[int index]
        {
            get
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException($"Індекс {index} поза межами списку (0..{count - 1}).");
                return GetNodeAt(index).Data;
            }
            set
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException($"Індекс {index} поза межами списку (0..{count - 1}).");
                if (value == null)
                    throw new ArgumentNullException(nameof(value));

                GetNodeAt(index).Data = value;
            }
        }

        private ListNode GetNodeAt(int index)
        {
            ListNode current;
            if (index < count / 2)
            {
                current = head;
                for (int i = 0; i < index; i++) current = current.Next;
            }
            else
            {
                current = tail;
                for (int i = count - 1; i > index; i--) current = current.Previous;
            }
            return current;
        }

        public void AddLast(FitnessActivity item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            ListNode newNode = new ListNode(item);
            if (head == null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Previous = tail;
                tail = newNode;
            }
            count++;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException($"Неможливо видалити: індекс {index} поза межами.");

            ListNode nodeToRemove = GetNodeAt(index);

            if (nodeToRemove.Previous != null)
                nodeToRemove.Previous.Next = nodeToRemove.Next;
            else
                head = nodeToRemove.Next;

            if (nodeToRemove.Next != null)
                nodeToRemove.Next.Previous = nodeToRemove.Previous;
            else
                tail = nodeToRemove.Previous;

            count--;
        }

        public void ResetIterator()
        {
            iteratorCurrent = head;
        }

        public FitnessActivity GetNext()
        {
            if (iteratorCurrent == null) return null;
            FitnessActivity data = iteratorCurrent.Data;
            iteratorCurrent = iteratorCurrent.Next;
            return data;
        }

        public BidirectionalList GetRotatedTripletsList()
        {
            BidirectionalList newList = new BidirectionalList();
            ListNode current = head;
            while (current != null)
            {
                newList.AddLast(new FitnessActivity(current.Data.Type, current.Data.CaloriesBurned, current.Data.IsOutdoor));
                current = current.Next;
            }

            for (int i = 0; i < newList.Count - 2; i += 3)
            {
                ListNode n0 = newList.GetNodeAt(i);
                ListNode n1 = newList.GetNodeAt(i + 1);
                ListNode n2 = newList.GetNodeAt(i + 2);

                FitnessActivity temp0 = n0.Data;
                FitnessActivity temp1 = n1.Data;
                FitnessActivity temp2 = n2.Data;

                n0.Data = temp2;
                n1.Data = temp0;
                n2.Data = temp1;
            }

            return newList;
        }

        public List<FitnessActivity> SearchIndoorHighCalorie()
        {
            List<FitnessActivity> results = new List<FitnessActivity>();
            ListNode current = head;
            while (current != null)
            {
                if (!current.Data.IsOutdoor && current.Data.CaloriesBurned > 300)
                {
                    results.Add(current.Data);
                }
                current = current.Next;
            }
            return results;
        }

        public void Clear()
        {
            head = null;
            tail = null;
            count = 0;
        }
    }
}