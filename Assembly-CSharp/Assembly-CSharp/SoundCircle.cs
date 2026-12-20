using System;
using UnityEngine;

// Token: 0x02000012 RID: 18
public class SoundCircle : MonoBehaviour
{
	// Token: 0x0600008F RID: 143 RVA: 0x00006720 File Offset: 0x00004920
	private void Update()
	{
		Player me = Entities.Instance.me;
		if (((me != null) ? me.wrapper : null) == null)
		{
			return;
		}
		if (this.AudioSource == null)
		{
			return;
		}
		Vector3 position = Entities.Instance.me.wrapper.transform.position;
		position.y = base.transform.position.y;
		Vector3 normalized = (position - base.transform.position).normalized;
		float sqrMagnitude = (position - base.transform.position).sqrMagnitude;
		if (sqrMagnitude > this.OuterRadius * this.OuterRadius && this.HasOuterRadius)
		{
			this.AudioSource.position = base.transform.position + normalized * this.OuterRadius;
			return;
		}
		if (sqrMagnitude > this.Radius * this.Radius)
		{
			this.AudioSource.position = position;
			return;
		}
		this.AudioSource.position = base.transform.position + normalized * this.Radius;
	}

	// Token: 0x0400007B RID: 123
	public Transform AudioSource;

	// Token: 0x0400007C RID: 124
	public float Radius;

	// Token: 0x0400007D RID: 125
	public float OuterRadius;

	// Token: 0x0400007E RID: 126
	public bool HasOuterRadius;
}
