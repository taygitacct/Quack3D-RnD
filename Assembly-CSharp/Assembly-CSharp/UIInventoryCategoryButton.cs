using System;
using UnityEngine;

// Token: 0x02000755 RID: 1877
public class UIInventoryCategoryButton : MonoBehaviour
{
	// Token: 0x06003662 RID: 13922 RVA: 0x0017E4C4 File Offset: 0x0017C6C4
	public void Disable()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06003663 RID: 13923 RVA: 0x0017E4D2 File Offset: 0x0017C6D2
	public void ShowNewIcon(bool show)
	{
		this.NewIcon.SetActive(show);
	}

	// Token: 0x04003455 RID: 13397
	public UIButton Button;

	// Token: 0x04003456 RID: 13398
	public GameObject NewIcon;

	// Token: 0x04003457 RID: 13399
	public UITexture Texture;
}
