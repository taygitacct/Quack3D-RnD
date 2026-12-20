using System;
using UnityEngine;

// Token: 0x020006D6 RID: 1750
public class UISwapButton : MonoBehaviour
{
	// Token: 0x06003300 RID: 13056 RVA: 0x00167CA8 File Offset: 0x00165EA8
	private void Start()
	{
		this.rotationAmount = base.transform.rotation.eulerAngles;
		this.rotationAmount = new Vector3(this.rotationAmount.x, this.rotationAmount.y + 360f, this.rotationAmount.z);
		base.transform.rotation = Quaternion.Euler(this.rotationAmount);
	}

	// Token: 0x06003301 RID: 13057 RVA: 0x00167D16 File Offset: 0x00165F16
	private void OnClick()
	{
		iTween.RotateBy(base.gameObject, new Vector3(0f, 0f, 0.5f), 0.3f);
		this.spun = !this.spun;
	}

	// Token: 0x040030FA RID: 12538
	private bool spun;

	// Token: 0x040030FB RID: 12539
	private Vector3 rotationAmount;
}
