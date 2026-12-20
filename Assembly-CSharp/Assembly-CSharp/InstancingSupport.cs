using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000392 RID: 914
public class InstancingSupport : MonoBehaviour
{
	// Token: 0x06001EB2 RID: 7858 RVA: 0x000BD3B8 File Offset: 0x000BB5B8
	private void Awake()
	{
		if (SystemInfo.supportsInstancing)
		{
			for (int i = 0; i < this.instancedGameObjects.Count; i++)
			{
				this.instancedGameObjects[i].SetActive(true);
			}
			for (int j = 0; j < this.nonInstancedGameObjects.Count; j++)
			{
				this.nonInstancedGameObjects[j].SetActive(false);
			}
			return;
		}
		for (int k = 0; k < this.instancedGameObjects.Count; k++)
		{
			this.instancedGameObjects[k].SetActive(false);
		}
		for (int l = 0; l < this.nonInstancedGameObjects.Count; l++)
		{
			this.nonInstancedGameObjects[l].SetActive(true);
		}
	}

	// Token: 0x040017E2 RID: 6114
	[Tooltip("The list of game objects that will be used if instancing is supported. It is recommend to wrap as many instanced game objects into one game object to cut down on the list size.")]
	public List<GameObject> instancedGameObjects;

	// Token: 0x040017E3 RID: 6115
	[Tooltip("The list of game objects that will be used if instancing is NOT supported. It is recommended to wrap as many non-instanced game objects into one game object to cut down on the list size.")]
	public List<GameObject> nonInstancedGameObjects;
}
