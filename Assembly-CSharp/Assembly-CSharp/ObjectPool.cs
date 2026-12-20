using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200070E RID: 1806
public sealed class ObjectPool<T> where T : UnityEngine.Object
{
	// Token: 0x06003456 RID: 13398 RVA: 0x0016FCC0 File Offset: 0x0016DEC0
	public ObjectPool(T refObj, int startingPoolSize = 0)
	{
		if (refObj == null)
		{
			string str = "Object pool reference object is null! Type: ";
			Type typeFromHandle = typeof(T);
			Debug.LogError(str + ((typeFromHandle != null) ? typeFromHandle.ToString() : null));
		}
		this.refObj = refObj;
		this.available = new List<T>();
		this.used = new List<T>();
		for (int i = 0; i < startingPoolSize; i++)
		{
			T item = UnityEngine.Object.Instantiate<T>(refObj);
			this.available.Add(item);
		}
	}

	// Token: 0x06003457 RID: 13399 RVA: 0x0016FD44 File Offset: 0x0016DF44
	public T Get()
	{
		if (this.available.Count > 0)
		{
			T t = this.available[0];
			this.available.RemoveAt(0);
			if (t != null)
			{
				this.used.Add(t);
				return t;
			}
		}
		return this.CreateNewObject();
	}

	// Token: 0x06003458 RID: 13400 RVA: 0x0016FD9C File Offset: 0x0016DF9C
	public void Release(T obj)
	{
		this.used.Remove(obj);
		this.available.Add(obj);
		GameObject gameObject = obj as GameObject;
		if (gameObject != null)
		{
			gameObject.transform.SetAsLastSibling();
			gameObject.SetActive(false);
		}
	}

	// Token: 0x06003459 RID: 13401 RVA: 0x0016FDEC File Offset: 0x0016DFEC
	private T CreateNewObject()
	{
		T t = UnityEngine.Object.Instantiate<T>(this.refObj);
		this.used.Add(t);
		return t;
	}

	// Token: 0x04003214 RID: 12820
	private readonly T refObj;

	// Token: 0x04003215 RID: 12821
	private readonly List<T> available;

	// Token: 0x04003216 RID: 12822
	private readonly List<T> used;
}
