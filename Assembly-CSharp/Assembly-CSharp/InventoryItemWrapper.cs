using System;
using UnityEngine;

// Token: 0x020005BA RID: 1466
public class InventoryItemWrapper
{
	// Token: 0x17000451 RID: 1105
	// (get) Token: 0x0600248A RID: 9354 RVA: 0x000D69FD File Offset: 0x000D4BFD
	public bool HasObject
	{
		get
		{
			return this.GameObject != null;
		}
	}

	// Token: 0x0600248B RID: 9355 RVA: 0x000D6A0B File Offset: 0x000D4C0B
	public InventoryItemWrapper(InventoryItem inventoryItem = null, GameObject gameObject = null, float position = 0f)
	{
		this.GameObject = gameObject;
		this.Position = position;
		this.InventoryItem = inventoryItem;
	}

	// Token: 0x040022C4 RID: 8900
	public InventoryItem InventoryItem;

	// Token: 0x040022C5 RID: 8901
	public GameObject GameObject;

	// Token: 0x040022C6 RID: 8902
	public float Position;

	// Token: 0x040022C7 RID: 8903
	public bool Locked;
}
