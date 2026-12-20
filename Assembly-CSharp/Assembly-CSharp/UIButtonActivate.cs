using System;
using UnityEngine;

// Token: 0x020001CD RID: 461
[AddComponentMenu("NGUI/Interaction/Button Activate")]
public class UIButtonActivate : MonoBehaviour
{
	// Token: 0x060007E4 RID: 2020 RVA: 0x000275CD File Offset: 0x000257CD
	private void OnClick()
	{
		if (this.target != null)
		{
			NGUITools.SetActive(this.target, this.state);
		}
	}

	// Token: 0x040006BA RID: 1722
	public GameObject target;

	// Token: 0x040006BB RID: 1723
	public bool state = true;
}
