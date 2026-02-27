using System;

namespace Clones
{
    public class MyImmutableStack<T>
    {
        private sealed class Node
        {
            public readonly T Value;
            public readonly Node Next;

            public Node(T value, Node next)
            {
                Value = value;
                Next = next;
            }
        }

        private readonly Node _head;

        public bool IsEmpty => _head == null;

        public MyImmutableStack()
            => _head = null!;

        private MyImmutableStack(Node head)
            => _head = head;

        public MyImmutableStack<T> Push(T value)
            => new MyImmutableStack<T>(new Node(value, _head));

        public MyImmutableStack<T> Pop()
        {
            if (IsEmpty) throw new InvalidOperationException();
            return new MyImmutableStack<T>(_head.Next);
        }

        public T Peek()
        {
            if (IsEmpty) throw new InvalidOperationException();
            return _head.Value;
        }
    }
}
