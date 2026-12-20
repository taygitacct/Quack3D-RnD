using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200059F RID: 1439
public class StaticCombiner : MonoBehaviour
{
	// Token: 0x06002404 RID: 9220 RVA: 0x000D4E20 File Offset: 0x000D3020
	private void Start()
	{
		foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>())
		{
			if (!renderer.GetComponent<NonStatic>())
			{
				if (this.staticBatchGroups.ContainsKey(renderer.sharedMaterial))
				{
					this.staticBatchGroups[renderer.sharedMaterial].Add(renderer.gameObject);
				}
				else
				{
					this.staticBatchGroups.Add(renderer.sharedMaterial, new List<GameObject>
					{
						renderer.gameObject
					});
				}
			}
		}
	}

	// Token: 0x06002405 RID: 9221 RVA: 0x000D4EA8 File Offset: 0x000D30A8
	private void Update()
	{
		if (this.batch)
		{
			foreach (KeyValuePair<Material, List<GameObject>> keyValuePair in this.staticBatchGroups)
			{
				GameObject staticBatchRoot = new GameObject(keyValuePair.Key.name);
				StaticBatchingUtility.Combine(keyValuePair.Value.ToArray(), staticBatchRoot);
			}
			this.batch = false;
		}
	}

	// Token: 0x04002240 RID: 8768
	public bool batch;

	// Token: 0x04002241 RID: 8769
	public GameObject[] roots;

	// Token: 0x04002242 RID: 8770
	private Dictionary<Material, List<GameObject>> staticBatchGroups = new Dictionary<Material, List<GameObject>>();
}
