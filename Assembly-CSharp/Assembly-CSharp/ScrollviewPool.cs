using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020006BC RID: 1724
public class ScrollviewPool<T> where T : class
{
	// Token: 0x060031AB RID: 12715 RVA: 0x0015D444 File Offset: 0x0015B644
	public void Init(UIPooledScrollview uiPooledScrollview, Action<T, int, GameObject> onInitialize, Action<T, GameObject> onRelease, int poolSize)
	{
		this.poolSize = poolSize;
		this.uiPooledScrollview = uiPooledScrollview;
		this.onInitialize = onInitialize;
		this.onRelease = onRelease;
		this.pool = new List<ScrollviewPool<T>.PoolEntry>(poolSize);
		uiPooledScrollview.Init(new Action<int>(this.OnGetNewSelection), poolSize);
		for (int i = 0; i < poolSize; i++)
		{
			ScrollviewPool<T>.PoolEntry item = new ScrollviewPool<T>.PoolEntry(uiPooledScrollview.TemplateGO, uiPooledScrollview.PoolRoot);
			this.pool.Add(item);
		}
		this.PoolObjects = from x in this.pool
		select x.gameObject;
		this.PoolEntries = from x in this.pool
		select new ValueTuple<T, GameObject, int>(x.data, x.gameObject, x.index);
	}

	// Token: 0x060031AC RID: 12716 RVA: 0x0015D51C File Offset: 0x0015B71C
	public void SetDataCache(Dictionary<int, T> datas, int listSize, int itemOffset = 0)
	{
		this.ClearPool();
		bool flag = false;
		if (this.listSize == 0)
		{
			flag = true;
		}
		this.listSize = listSize;
		if (this.datas != null)
		{
			this.datas = datas;
			this.uiPooledScrollview.UpdateWidgetSize(listSize, itemOffset);
		}
		else
		{
			this.datas = datas;
			this.uiPooledScrollview.UpdateWidgetSize(listSize, itemOffset);
			this.uiPooledScrollview.StartRefreshOnUpdate();
		}
		this.uiPooledScrollview.scrollView.RestrictWithinBounds(true);
		if (flag)
		{
			this.uiPooledScrollview.scrollView.ResetPosition();
		}
	}

	// Token: 0x060031AD RID: 12717 RVA: 0x0015D5A4 File Offset: 0x0015B7A4
	private void ClearPool()
	{
		foreach (ScrollviewPool<T>.PoolEntry poolEntry in this.pool)
		{
			poolEntry.isAvailable = true;
			GameObject gameObject = poolEntry.gameObject;
			if (gameObject != null)
			{
				gameObject.SetActive(false);
			}
		}
		this.currentSelection = null;
	}

	// Token: 0x060031AE RID: 12718 RVA: 0x0015D610 File Offset: 0x0015B810
	private GameObject GetAvailableGameObject(T data, int index)
	{
		ScrollviewPool<T>.PoolEntry poolEntry = this.pool.First((ScrollviewPool<T>.PoolEntry x) => x.isAvailable);
		poolEntry.data = data;
		poolEntry.isAvailable = false;
		poolEntry.index = index;
		return poolEntry.gameObject;
	}

	// Token: 0x060031AF RID: 12719 RVA: 0x0015D664 File Offset: 0x0015B864
	private ScrollviewPool<T>.PoolEntry GetPoolEntry(T data)
	{
		return this.pool.FirstOrDefault((ScrollviewPool<T>.PoolEntry x) => x.data == data);
	}

	// Token: 0x060031B0 RID: 12720 RVA: 0x0015D698 File Offset: 0x0015B898
	private ScrollviewPool<T>.PoolEntry GetPoolEntry(int index)
	{
		return this.pool.FirstOrDefault((ScrollviewPool<T>.PoolEntry x) => x.index == index);
	}

	// Token: 0x060031B1 RID: 12721 RVA: 0x0015D6C9 File Offset: 0x0015B8C9
	private void ReleasePoolEntry(ScrollviewPool<T>.PoolEntry entry)
	{
		entry.isAvailable = true;
		entry.gameObject.SetActive(false);
	}

	// Token: 0x060031B2 RID: 12722 RVA: 0x0015D6E0 File Offset: 0x0015B8E0
	private void OnGetNewSelection(int lowerBound)
	{
		int num = lowerBound - this.listSize + this.poolSize;
		int num2;
		if (num > 0)
		{
			num2 = this.poolSize - num;
		}
		else
		{
			num2 = this.poolSize;
		}
		if (num2 < 0)
		{
			return;
		}
		IEnumerable<int> inner = Enumerable.Range(lowerBound, num2);
		IEnumerable<ValueTuple<int, T>> enumerable = from dEntry in this.datas
		join key in inner on dEntry.Key equals key
		select new ValueTuple<int, T>(key, dEntry.Value);
		IEnumerable<ValueTuple<int, T>> enumerable2;
		if (this.currentSelection != null)
		{
			foreach (int index in (from x in this.currentSelection
			select x.Item1).Except(from y in enumerable
			select y.Item1))
			{
				ScrollviewPool<T>.PoolEntry poolEntry = this.GetPoolEntry(index);
				if (poolEntry != null)
				{
					Action<T, GameObject> action = this.onRelease;
					if (action != null)
					{
						action(poolEntry.data, poolEntry.gameObject);
					}
					this.ReleasePoolEntry(poolEntry);
				}
				else
				{
					Debug.LogWarning("Didn't release because the entry was null!");
				}
			}
			enumerable2 = enumerable.Except(this.currentSelection);
		}
		else
		{
			enumerable2 = enumerable;
		}
		try
		{
			foreach (ValueTuple<int, T> valueTuple in enumerable2)
			{
				GameObject availableGameObject = this.GetAvailableGameObject(valueTuple.Item2, valueTuple.Item1);
				this.uiPooledScrollview.MoveObjectToIndexLocation(availableGameObject, valueTuple.Item1);
				Action<T, int, GameObject> action2 = this.onInitialize;
				if (action2 != null)
				{
					action2(valueTuple.Item2, valueTuple.Item1, availableGameObject);
				}
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		this.currentSelection = enumerable;
	}

	// Token: 0x04002F9C RID: 12188
	public IEnumerable<GameObject> PoolObjects;

	// Token: 0x04002F9D RID: 12189
	public IEnumerable<ValueTuple<T, GameObject, int>> PoolEntries;

	// Token: 0x04002F9E RID: 12190
	private int poolSize;

	// Token: 0x04002F9F RID: 12191
	private int listSize;

	// Token: 0x04002FA0 RID: 12192
	private UIPooledScrollview uiPooledScrollview;

	// Token: 0x04002FA1 RID: 12193
	private List<ScrollviewPool<T>.PoolEntry> pool;

	// Token: 0x04002FA2 RID: 12194
	private Dictionary<int, T> datas;

	// Token: 0x04002FA3 RID: 12195
	private IEnumerable<ValueTuple<int, T>> currentSelection;

	// Token: 0x04002FA4 RID: 12196
	private Action<T, int, GameObject> onInitialize;

	// Token: 0x04002FA5 RID: 12197
	private Action<T, GameObject> onRelease;

	// Token: 0x02000DAD RID: 3501
	private class PoolEntry
	{
		// Token: 0x06004C7D RID: 19581 RVA: 0x001CB42C File Offset: 0x001C962C
		public PoolEntry(GameObject templateGO, Transform parent)
		{
			this.gameObject = UnityEngine.Object.Instantiate<GameObject>(templateGO, parent);
			this.gameObject.transform.position = templateGO.transform.position;
			this.isAvailable = true;
		}

		// Token: 0x0400519F RID: 20895
		public T data;

		// Token: 0x040051A0 RID: 20896
		public int index = -1;

		// Token: 0x040051A1 RID: 20897
		public bool isAvailable;

		// Token: 0x040051A2 RID: 20898
		public GameObject gameObject;
	}
}
