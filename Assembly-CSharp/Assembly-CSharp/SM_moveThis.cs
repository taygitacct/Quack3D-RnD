using System;
using UnityEngine;

// Token: 0x020002C2 RID: 706
public class SM_moveThis : MonoBehaviour
{
	// Token: 0x06001554 RID: 5460 RVA: 0x00081484 File Offset: 0x0007F684
	public void Start()
	{
		this.increment = new Vector3(this.translationSpeedX, this.translationSpeedY, this.translationSpeedZ);
	}

	// Token: 0x06001555 RID: 5461 RVA: 0x000814A4 File Offset: 0x0007F6A4
	public void Update()
	{
		if (this.local)
		{
			base.transform.Translate(this.increment * Time.deltaTime);
			return;
		}
		base.transform.Translate(this.increment * Time.deltaTime, Space.World);
	}

	// Token: 0x04000FBD RID: 4029
	public float translationSpeedX;

	// Token: 0x04000FBE RID: 4030
	public float translationSpeedY = 1f;

	// Token: 0x04000FBF RID: 4031
	public float translationSpeedZ;

	// Token: 0x04000FC0 RID: 4032
	public bool local = true;

	// Token: 0x04000FC1 RID: 4033
	private Vector3 increment;
}
