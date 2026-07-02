using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MinHeap<T> where T: IComparable<T>
{
    private List<T> heap = new List<T>();
    public int count => heap.Count;


    public void Enqueue(T item)
    {
        heap.Add(item);
        int i = count - 1;
        while (i > 0)
        {
            int p = (i - 1) / 2;
            if (heap[i].CompareTo(heap[p]) >= 0)
            {
                break;
            }
            swap(i, p);
            i = p;

        }
    }

    public T Dequeue()
    {
        if (count == 0)
        {
            throw new InvalidOperationException("堆里面没有值");
        }
        T res = heap[0];
        int last = count - 1;
        heap[0] = heap[last];
        heap.RemoveAt(last);
        int i = 0;

        while (true)
        {
            int left = (i * 2) + 1;
            int right = (i * 2) + 2;
            if(left >= count)
            {
                break;
            }
            int min = (right < count&&heap[right].CompareTo(heap[left]) < 0) ? right : left;
            if (heap[i].CompareTo(heap[min]) <= 0)
            {
                break;
            }
            swap(i, min);
            i = min;
        }
        return res;
    }
    private void swap(int i,int j)
    {
        T s = heap[i];
        heap[i] = heap[j];
        heap[j] = s;
    }
}
