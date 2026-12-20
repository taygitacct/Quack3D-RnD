using System;
using System.Collections;
using UnityEngine;

// Token: 0x020002B5 RID: 693
public class ScaleMe : MonoBehaviour
{
	// Token: 0x0600152A RID: 5418 RVA: 0x000807CB File Offset: 0x0007E9CB
	private void Awake()
	{
		this.origScale = base.transform.localScale;
		this.interval = 1;
		base.StartCoroutine("ScaleIt");
	}

	// Token: 0x0600152B RID: 5419 RVA: 0x000807F1 File Offset: 0x0007E9F1
	public IEnumerator ScaleIt()
	{
		yield return new WaitForSeconds(this.delay);
		while (this.interval > 0)
		{
			base.transform.localScale = new Vector3(this.origScale.x + this.multiplier.x * (float)this.interval, this.origScale.y + this.multiplier.y * (float)this.interval, this.origScale.z + this.multiplier.z * (float)this.interval);
			this.interval++;
			yield return new WaitForFixedUpdate();
		}
		yield break;
	}

	// Token: 0x04000F75 RID: 3957
	public Vector3 multiplier = new Vector3(1f, 1f, 1f);

	// Token: 0x04000F76 RID: 3958
	public float delay;

	// Token: 0x04000F77 RID: 3959
	private Vector3 origScale;

	// Token: 0x04000F78 RID: 3960
	private int interval;
}
