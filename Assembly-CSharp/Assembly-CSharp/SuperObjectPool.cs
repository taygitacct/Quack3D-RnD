using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200071B RID: 1819
public class SuperObjectPool<T>
{
	// Token: 0x1700050B RID: 1291
	// (get) Token: 0x06003489 RID: 13449 RVA: 0x001714BA File Offset: 0x0016F6BA
	public int Size
	{
		get
		{
			return this.NumBorrowed + this.NumReturned;
		}
	}

	// Token: 0x1700050C RID: 1292
	// (get) Token: 0x0600348A RID: 13450 RVA: 0x001714C9 File Offset: 0x0016F6C9
	// (set) Token: 0x0600348B RID: 13451 RVA: 0x001714D1 File Offset: 0x0016F6D1
	public int NumBorrowed { get; private set; }

	// Token: 0x1700050D RID: 1293
	// (get) Token: 0x0600348C RID: 13452 RVA: 0x001714DA File Offset: 0x0016F6DA
	public int NumReturned
	{
		get
		{
			return this.pool.Count;
		}
	}

	// Token: 0x1700050E RID: 1294
	// (get) Token: 0x0600348D RID: 13453 RVA: 0x001714E7 File Offset: 0x0016F6E7
	// (set) Token: 0x0600348E RID: 13454 RVA: 0x001714EF File Offset: 0x0016F6EF
	public int MinSize { get; private set; }

	// Token: 0x1700050F RID: 1295
	// (get) Token: 0x0600348F RID: 13455 RVA: 0x001714F8 File Offset: 0x0016F6F8
	// (set) Token: 0x06003490 RID: 13456 RVA: 0x00171500 File Offset: 0x0016F700
	public int MaxSize { get; private set; }

	// Token: 0x17000510 RID: 1296
	// (get) Token: 0x06003491 RID: 13457 RVA: 0x00171509 File Offset: 0x0016F709
	// (set) Token: 0x06003492 RID: 13458 RVA: 0x00171511 File Offset: 0x0016F711
	public int MaxQueueSize { get; private set; }

	// Token: 0x06003493 RID: 13459 RVA: 0x0017151A File Offset: 0x0016F71A
	public SuperObjectPool() : this(0, int.MaxValue)
	{
	}

	// Token: 0x06003494 RID: 13460 RVA: 0x00171528 File Offset: 0x0016F728
	public SuperObjectPool(int size) : this(size, size)
	{
	}

	// Token: 0x06003495 RID: 13461 RVA: 0x00171532 File Offset: 0x0016F732
	public SuperObjectPool(int minSize, int maxSize) : this(minSize, maxSize, maxSize)
	{
	}

	// Token: 0x06003496 RID: 13462 RVA: 0x00171540 File Offset: 0x0016F740
	public SuperObjectPool(int minSize, int maxSize, int maxQueueSize)
	{
		this.MinSize = minSize;
		this.MaxSize = maxSize;
		this.MaxQueueSize = maxQueueSize;
		this.borrowCallback = null;
		this.returnCallback = null;
		try
		{
			this.generate = new Func<T>(Activator.CreateInstance<T>);
		}
		catch
		{
			this.generate = (() => default(T));
		}
	}

	// Token: 0x06003497 RID: 13463 RVA: 0x001715D0 File Offset: 0x0016F7D0
	public T Borrow()
	{
		if (!this.init)
		{
			this.init = true;
			for (int i = 0; i < this.MinSize; i++)
			{
				this.pool.Enqueue(this.generate());
			}
		}
		int numBorrowed = this.NumBorrowed;
		this.NumBorrowed = numBorrowed + 1;
		T t = default(T);
		if (this.pool.Count == 0)
		{
			if (this.Size <= this.MaxSize)
			{
				t = this.generate();
			}
			else
			{
				numBorrowed = this.NumBorrowed;
				this.NumBorrowed = numBorrowed - 1;
			}
		}
		else
		{
			t = this.pool.Dequeue();
		}
		if (this.borrowCallback != null && t != null)
		{
			if (this.CheckForUnityNull(t))
			{
				return this.Borrow();
			}
			this.borrowCallback(t);
		}
		return t;
	}

	// Token: 0x06003498 RID: 13464 RVA: 0x001716A4 File Offset: 0x0016F8A4
	public void Return(T item)
	{
		int numBorrowed = this.NumBorrowed;
		this.NumBorrowed = numBorrowed - 1;
		if (this.pool.Count != this.MaxQueueSize - 1)
		{
			Action<T> action = this.returnCallback;
			if (action != null)
			{
				action(item);
			}
			this.pool.Enqueue(item);
			return;
		}
		Action<T> action2 = this.disposeCallback;
		if (action2 == null)
		{
			return;
		}
		action2(item);
	}

	// Token: 0x06003499 RID: 13465 RVA: 0x00171708 File Offset: 0x0016F908
	private bool CheckForUnityNull(T item)
	{
		MonoBehaviour monoBehaviour = item as MonoBehaviour;
		if (monoBehaviour != null && monoBehaviour == null)
		{
			item = default(T);
			return true;
		}
		return false;
	}

	// Token: 0x0600349A RID: 13466 RVA: 0x00171738 File Offset: 0x0016F938
	public SuperObjectPool<T> SetOnBorrow(Action<T> onBorrow)
	{
		this.borrowCallback = onBorrow;
		return this;
	}

	// Token: 0x0600349B RID: 13467 RVA: 0x00171742 File Offset: 0x0016F942
	public SuperObjectPool<T> SetOnReturn(Action<T> onReturn)
	{
		this.returnCallback = onReturn;
		return this;
	}

	// Token: 0x0600349C RID: 13468 RVA: 0x0017174C File Offset: 0x0016F94C
	public SuperObjectPool<T> SetGenerate(Func<T> generate)
	{
		this.generate = generate;
		return this;
	}

	// Token: 0x0600349D RID: 13469 RVA: 0x00171756 File Offset: 0x0016F956
	public SuperObjectPool<T> SetDispose(Action<T> dispose)
	{
		this.disposeCallback = dispose;
		return this;
	}

	// Token: 0x0600349E RID: 13470 RVA: 0x00171760 File Offset: 0x0016F960
	public void Dispose()
	{
		this.pool.Clear();
		this.returnCallback = null;
		this.borrowCallback = null;
		this.generate = null;
	}

	// Token: 0x04003267 RID: 12903
	private Func<T> generate;

	// Token: 0x04003268 RID: 12904
	private Action<T> disposeCallback;

	// Token: 0x04003269 RID: 12905
	private Action<T> borrowCallback;

	// Token: 0x0400326A RID: 12906
	private Action<T> returnCallback;

	// Token: 0x0400326B RID: 12907
	private Queue<T> pool = new Queue<T>();

	// Token: 0x0400326C RID: 12908
	private bool init;
}
