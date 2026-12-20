using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001F1 RID: 497
[ExecuteInEditMode]
[RequireComponent(typeof(UIToggle))]
[AddComponentMenu("NGUI/Interaction/Toggled Components")]
public class UIToggledComponents : MonoBehaviour
{
	// Token: 0x0600099E RID: 2462 RVA: 0x000324A8 File Offset: 0x000306A8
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

	// Token: 0x0600099F RID: 2463 RVA: 0x00032530 File Offset: 0x00030730
	public void Toggle()
	{
		if (base.enabled)
		{
			for (int i = 0; i < this.activate.Count; i++)
			{
				this.activate[i].enabled = UIToggle.current.value;
			}
			for (int j = 0; j < this.deactivate.Count; j++)
			{
				this.deactivate[j].enabled = !UIToggle.current.value;
			}
		}
	}

	// Token: 0x04000831 RID: 2097
	public List<MonoBehaviour> activate;

	// Token: 0x04000832 RID: 2098
	public List<MonoBehaviour> deactivate;

	// Token: 0x04000833 RID: 2099
	[HideInInspector]
	[SerializeField]
	private MonoBehaviour target;

	// Token: 0x04000834 RID: 2100
	[HideInInspector]
	[SerializeField]
	private bool inverse;
}
