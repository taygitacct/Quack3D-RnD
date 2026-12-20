using System;
using UnityEngine;

// Token: 0x020003C6 RID: 966
public class SetRegionPanel : MonoBehaviour
{
	// Token: 0x06001F69 RID: 8041 RVA: 0x000C0F90 File Offset: 0x000BF190
	private void Start()
	{
		this.myPanel = base.GetComponent<UIDragObject>();
		UIPanel component = base.transform.parent.GetComponent<UIPanel>();
		this.myPanel.panelRegion = component;
		base.transform.name = this.myName;
	}

	// Token: 0x06001F6A RID: 8042 RVA: 0x000C0FD7 File Offset: 0x000BF1D7
	private void Update()
	{
	}

	// Token: 0x040018AB RID: 6315
	private UIDragObject myPanel;

	// Token: 0x040018AC RID: 6316
	public string myName;
}
