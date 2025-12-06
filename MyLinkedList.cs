using System.Diagnostics.Contracts;

public class MyLinkedList<T> : IList<T>, IComparable<MyLinkedList<T>>, ICloneable
{
    private Node<T> _head;

    private Node<T> _tail;

    private int _count;

    public MyLinkedList()
    {
        _head = null;
        _tail = null;
        _count = 0;
    }


    public MyLinkedList(IEnumerable<T> collection) : this()
    {
        if (collection == null)
            throw new ArgumentNullException("collection is empty");
        
        foreach (var item in collection)
        {
            Add(item);
        }
    }

    public void Add(T value)
    {
        Node<T> newNode = new Node<T>();
        newNode.Value = value;
        newNode.Next = null;
        newNode.Prev = null;
        if(this._head == null)
        {
            this._head = newNode;
            this._tail = newNode;
            
        }
        else
        {
            this._tail.Next = newNode;
            newNode.Prev = this._tail;
            this._tail = newNode;

        }
        this._count++;


    }
    public bool Remove(T item)
    {
        Node<T> curNode = this._head;
        if(curNode == null)
            return false;
        while(curNode != null)
        {

            if (curNode.Value.Equals(item))
            {
                if(curNode.Next == null)
                {
                    this._tail = curNode.Prev;
                    this._tail.Next = null;
                    this._count--;
                    return true;
                }
                else if(curNode.Prev == null)
                {
                    this._head = curNode.Next;
                    this._head.Prev = null;
                    this._count--;
                    return true;
                }
                else
                {
                    curNode.Prev.Next = curNode.Next;
                    curNode.Next.Prev = curNode.Prev;
                    this._count--;
                    return true;


                }
            }
            curNode = curNode.Next;

        }
        return false;
    }
    public void Clear()
    {
        _head = null;
        _tail = null;
        this._count = 0;
    }
    public int Count => _count;

    public bool IsReadOnly => false;

    public T this[int ind]
    {
        get
        {
            Node<T> temp;
            int curInd = 0;
            if(ind <= this._count- ind){
                temp = this._head;
                curInd = 0;
            }
            else{
                temp = this._tail;
                curInd = this._count - 1;

            }

            if(temp == null)
                throw new IndexOutOfRangeException("list is empty");
            
            if(ind < 0)
                throw new IndexOutOfRangeException("index must be > 0");

            while(temp != null)
            {
                if(curInd == ind)
                    return temp.Value;
                if(ind <= this._count- ind){
                    curInd++;
                    temp = temp.Next;
                }
                else{
                    curInd--;
                    temp = temp.Prev;
                }
                    
            }
            throw new IndexOutOfRangeException("index out of range of list");

        }
        set
        {
            Node<T> temp;
            int curInd = 0;
            if(ind <= this._count- ind){
                temp = this._head;
                curInd = 0;
            }
            else{
                temp = this._tail;
                curInd = this._count - 1;

            }
            if(temp == null)
                throw new IndexOutOfRangeException("list is empty");
            
            if(ind < 0)
                throw new IndexOutOfRangeException("index must be > 0");

                
            while(temp != null)
            {
                if(curInd == ind){
                    temp.Value = value;
                    return;
                }
                if(ind <= this._count- ind){
                    curInd++;
                    temp = temp.Next;
                }
                else{
                    curInd--;
                    temp = temp.Prev;
                }
                    
            }

            throw new IndexOutOfRangeException("index out of range of list");
            
        }
    }

    public int IndexOf(T item)
    {
        Node<T> temp = this._head;
        int curInd = 0;
        if(temp == null)
            return -1;
        while(temp != null)
        {
            if(temp.Value.Equals(item))
                return curInd;
            curInd++;
            temp = temp.Next;
        }
        return -1;
    }

    public void Insert(int index, T item)
    {
        Node<T> newNode = new Node<T>();
        Node<T> curNode = this._head;
        newNode.Value = item;
        newNode.Next = null;
        newNode.Prev = null;
        int curInd = 0;
        if(index < 0)
            throw new IndexOutOfRangeException("index must be > 0");
        if(curNode == null)
        {
            this._head = newNode;
            this._tail = newNode;
            return;
        }
        while(curNode != null)
        {
            if(curInd == index)
            {
                if(curNode.Prev == null)
                {
                    this._head = newNode;
                    newNode.Next = curNode;
                    curNode.Prev = newNode;
                    return;
                }
                else
                {
                    newNode.Prev = curNode.Prev;
                    newNode.Next = curNode;
                    curNode.Prev.Next = newNode;
                    curNode.Prev = newNode;
                    return;
                }
            }
            curInd++;
            curNode = curNode.Next;
        }
        throw new IndexOutOfRangeException("index out of range of list");
    }

    public void RemoveAt(int index)
    {
        Node<T> curNode;
        int curInd = 0;
        if(index <= this._count- index)
        {
            curNode = this._head;
            curInd = 0;
        }
        else{
            curNode = this._tail;
            curInd = this._count - 1;
        }
        
        if(curNode == null)
            throw new IndexOutOfRangeException("list is empty");
        if(index < 0)
            throw new IndexOutOfRangeException("index must be > 0");
        while(curNode != null)
        {
            if(curInd == index)
            {
                if(curNode.Next == null)
                {
                    this._tail = curNode.Prev;
                    this._tail.Next = null;
                    this._count--;
                    return;
                }
                else if(curNode.Prev == null)
                {
                    this._head = curNode.Next;
                    this._head.Prev = null;
                    this._count--;
                    return;
                }
                else
                {
                    curNode.Prev.Next = curNode.Next;
                    curNode.Next.Prev = curNode.Prev;
                    this._count--;
                    return;


                }
            }
            if(index <= this._count- index){
                curInd++;
                curNode = curNode.Next;
            }
            else{
                curInd--;
                curNode = curNode.Prev;
            }

        }
        throw new IndexOutOfRangeException("index out of range of list");
    }

    public bool Contains(T item)
    {
        Node<T> temp = this._head;
        if(temp == null)
            return false;
        while(temp != null)
        {
            if(temp.Value.Equals(item))
                return true;
            temp = temp.Next;
        }
        return false;

    }

    public void CopyTo(T[] array, int index)
    {
        if(array == null)
            throw new ArgumentNullException("array is empty");
        
        if(index < 0)
            throw new IndexOutOfRangeException("index must be > 0");

        if(array.Length - index < this._count)
            throw new ArgumentException("out of range of array");

        Node<T> temp = this._head;
        while(temp != null)
        {
            array[index++] = temp.Value;
            temp = temp.Next;
        }


    }

    public IEnumerator<T> GetEnumerator()
    {
        Node<T> current = _head;
        while (current != null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => GetEnumerator();

    public int CompareTo(MyLinkedList<T> other)
    {
        if(other == null)
            return 1;
        
        return this.Count - other.Count;

    }

    public object Clone()
    {
        MyLinkedList<T> clone = new MyLinkedList<T>();
        Node<T> current = _head;
        
        while (current != null)
        {
            clone.Add(current.Value);
            current = current.Next;
        }
        
        return clone;
    }

    public void Sort(IComparer<T> comparer = null)
    {
        if (_count <= 1) return;
        
        if (comparer == null)
            comparer = Comparer<T>.Default;

        bool swapped;
        do
        {
            swapped = false;
            Node<T> current = _head;
            
            while (current != null && current.Next != null)
            {
                if (comparer.Compare(current.Value, current.Next.Value) > 0)
                {
                    T temp = current.Value;
                    current.Value = current.Next.Value;
                    current.Next.Value = temp;
                    swapped = true;
                }
                current = current.Next;
            }
        } while (swapped);
    
    }

}

public class Node<T>
{
    public Node<T> Prev;
    public Node<T> Next;
    public T Value;
}


