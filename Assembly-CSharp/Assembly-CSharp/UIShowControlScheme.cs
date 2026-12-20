using System;
using UnityEngine;

// Token: 0x020001EC RID: 492
public class UIShowControlScheme : MonoBehaviour
{
	// Token: 0x06000973 RID: 2419 RVA: 0x000313B7 File Offset: 0x0002F5B7
	private void OnEnable()
	{
		UICamera.onSchemeChange = (UICamera.OnSchemeChange)Delegate.Combine(UICamera.onSchemeChange, new UICamera.OnSchemeChange(this.OnScheme));
		this.OnScheme();
	}

	// Token: 0x06000974 RID: 2420 RVA: 0x000313DF File Offset: 0x0002F5DF
	private void OnDisable()
	{
		UICamera.onSchemeChange = (UICamera.OnSchemeChange)Delegate.Remove(UICamera.onSchemeChange, new UICamera.OnSchemeChange(this.OnScheme));
	}

	// Token: 0x06000975 RID: 2421 RVA: 0x00031404 File Offset: 0x0002F604
	private void OnScheme()
	{
		if (this.target != null)
		{
			UICamera.ControlScheme currentScheme = UICamera.currentScheme;
			if (currentScheme == UICamera.ControlScheme.Mouse)
			{
				this.target.SetActive(this.mouse);
				return;
			}
			if (currentScheme == UICamera.ControlScheme.Touch)
			{
				this.target.SetActive(this.touch);
				return;
			}
			if (currentScheme == UICamera.ControlScheme.Controller)
			{
				this.target.SetActive(this.controller);
			}
		}
	}

	// Token: 0x04000808 RID: 2056
	public GameObject target;

	// Token: 0x04000809 RID: 2057
	public bool mouse;

	// Token: 0x0400080A RID: 2058
	public bool touch;

	// Token: 0x0400080B RID: 2059
	public bool controller = true;
}
