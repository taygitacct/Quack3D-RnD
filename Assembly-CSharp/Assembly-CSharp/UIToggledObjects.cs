using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001F2 RID: 498
[AddComponentMenu("NGUI/Interaction/Toggled Objects")]
public class UIToggledObjects : MonoBehaviour
{
	// Token: 0x060009A1 RID: 2465 RVA: 0x000325B4 File Offset: 0x000307B4
	private void Awake()
	{
		if (this.target != null)
		{
			if (this.activate.Count == 0 && this.deactivate.Count == 0)
			{
				if (this.inverse)
				{
					this.deactivate.Add(this.target);
				}
				else
				{
					this.activate.Add(this.target);
				}
			}
			else
			{
				this.target = null;
			}
		}
		EventDelegate.Add(base.GetComponent<UIToggle>().onChange, new EventDelegate.Callback(this.Toggle));
	}

	// Token: 0x060009A2 RID: 2466 RVA: 0x0003263C File Offset: 0x0003083C
	public void Toggle()
	{
		bool value = UIToggle.current.value;
		if (base.enabled)
		{
			for (int i = 0; i < this.activate.Count; i++)
			{
				this.Set(this.activate[i], value);
			}
			for (int j = 0; j < this.deactivate.Count; j++)
			{
				this.Set(this.deactivate[j], !value);
			}
		}
	}

	// Token: 0x060009A3 RID: 2467 RVA: 0x000326B1 File Offset: 0x000308B1
	private void Set(GameObject go, bool state)
	{
		if (go != null)
		{
			NGUITools.SetActive(go, state);
		}
	}

	// Token: 0x04000835 RID: 2101
	public List<GameObject> activate;

	// Token: 0x04000836 RID: 2102
	public List<GameObject> deactivate;

	// Token: 0x04000837 RID: 2103
	[HideInInspector]
	[SerializeField]
	private GameObject target;

	// Token: 0x04000838 RID: 2104
	[HideInInspector]
	[SerializeField]
	private bool inverse;
}
