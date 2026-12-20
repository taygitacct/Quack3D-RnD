using System;
using System.Collections;
using System.Collections.Generic;

namespace PigeonCoopToolkit.Utillities
{
	// Token: 0x0200082C RID: 2092
	public class CircularBuffer<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x0600398B RID: 14731 RVA: 0x0018B06A File Offset: 0x0018926A
		public CircularBuffer(int capacity)
		{
			if (capacity <= 0)
			{
				throw new ArgumentException("Must be greater than zero", "capacity");
			}
			this.Capacity = capacity;
			this._buffer = new T[capacity];
		}

		// Token: 0x1700055B RID: 1371
		public T this[int index]
		{
			get
			{
				if (index < 0 || index >= this.Count)
				{
					throw new IndexOutOfRangeException();
				}
				int num = (this._position - this.Count + index) % this.Capacity;
				return this._buffer[num];
			}
			set
			{
				this.Insert(index, value);
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x0600398E RID: 14734 RVA: 0x0018B0E9 File Offset: 0x001892E9
		// (set) Token: 0x0600398F RID: 14735 RVA: 0x0018B0F1 File Offset: 0x001892F1
		public int Capacity { get; private set; }

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06003990 RID: 14736 RVA: 0x0018B0FA File Offset: 0x001892FA
		// (set) Token: 0x06003991 RID: 14737 RVA: 0x0018B102 File Offset: 0x00189302
		public int Count { get; private set; }

		// Token: 0x06003992 RID: 14738 RVA: 0x0018B10C File Offset: 0x0018930C
		public void Add(T item)
		{
			T[] buffer = this._buffer;
			int num = this._position;
			this._position = num + 1;
			buffer[num % this.Capacity] = item;
			if (this.Count < this.Capacity)
			{
				num = this.Count;
				this.Count = num + 1;
			}
			this._version += 1L;
		}

		// Token: 0x06003993 RID: 14739 RVA: 0x0018B16C File Offset: 0x0018936C
		public void Clear()
		{
			for (int i = 0; i < this.Count; i++)
			{
				this._buffer[i] = default(T);
			}
			this._position = 0;
			this.Count = 0;
			this._version += 1L;
		}

		// Token: 0x06003994 RID: 14740 RVA: 0x0018B1BC File Offset: 0x001893BC
		public bool Contains(T item)
		{
			return this.IndexOf(item) != -1;
		}

		// Token: 0x06003995 RID: 14741 RVA: 0x0018B1CC File Offset: 0x001893CC
		public void CopyTo(T[] array, int arrayIndex)
		{
			for (int i = 0; i < this.Count; i++)
			{
				array[i + arrayIndex] = this._buffer[(this._position - this.Count + i) % this.Capacity];
			}
		}

		// Token: 0x06003996 RID: 14742 RVA: 0x0018B214 File Offset: 0x00189414
		public IEnumerator<T> GetEnumerator()
		{
			long version = this._version;
			int num;
			for (int i = 0; i < this.Count; i = num + 1)
			{
				if (version != this._version)
				{
					throw new InvalidOperationException("Collection changed");
				}
				yield return this[i];
				num = i;
			}
			yield break;
		}

		// Token: 0x06003997 RID: 14743 RVA: 0x0018B224 File Offset: 0x00189424
		public int IndexOf(T item)
		{
			for (int i = 0; i < this.Count; i++)
			{
				T t = this._buffer[(this._position - this.Count + i) % this.Capacity];
				if (item == null && t == null)
				{
					return i;
				}
				if (item != null && item.Equals(t))
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06003998 RID: 14744 RVA: 0x0018B298 File Offset: 0x00189498
		public void Insert(int index, T item)
		{
			if (index < 0 || index > this.Count)
			{
				throw new IndexOutOfRangeException();
			}
			if (index == this.Count)
			{
				this.Add(item);
				return;
			}
			int num = Math.Min(this.Count, this.Capacity - 1) - index;
			int num2 = (this._position - this.Count + index) % this.Capacity;
			for (int i = num2 + num; i > num2; i--)
			{
				int num3 = i % this.Capacity;
				int num4 = (i - 1) % this.Capacity;
				this._buffer[num3] = this._buffer[num4];
			}
			this._buffer[num2] = item;
			if (this.Count < this.Capacity)
			{
				int count = this.Count;
				this.Count = count + 1;
				this._position++;
			}
			this._version += 1L;
		}

		// Token: 0x06003999 RID: 14745 RVA: 0x0018B37C File Offset: 0x0018957C
		public bool Remove(T item)
		{
			int num = this.IndexOf(item);
			if (num == -1)
			{
				return false;
			}
			this.RemoveAt(num);
			return true;
		}

		// Token: 0x0600399A RID: 14746 RVA: 0x0018B3A0 File Offset: 0x001895A0
		public void RemoveAt(int index)
		{
			if (index < 0 || index >= this.Count)
			{
				throw new IndexOutOfRangeException();
			}
			for (int i = index; i < this.Count - 1; i++)
			{
				int num = (this._position - this.Count + i) % this.Capacity;
				int num2 = (this._position - this.Count + i + 1) % this.Capacity;
				this._buffer[num] = this._buffer[num2];
			}
			int num3 = (this._position - 1) % this.Capacity;
			this._buffer[num3] = default(T);
			this._position--;
			int count = this.Count;
			this.Count = count - 1;
			this._version += 1L;
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x0600399B RID: 14747 RVA: 0x0018B470 File Offset: 0x00189670
		bool ICollection<!0>.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600399C RID: 14748 RVA: 0x0018B473 File Offset: 0x00189673
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040038DC RID: 14556
		private T[] _buffer;

		// Token: 0x040038DD RID: 14557
		private int _position;

		// Token: 0x040038DE RID: 14558
		private long _version;
	}
}
