using System;
using UnityEngine;

// Token: 0x020002C4 RID: 708
public class SM_randoMMoveInBox : MonoBehaviour
{
	// Token: 0x0600155A RID: 5466 RVA: 0x00081784 File Offset: 0x0007F984
	public void Start()
	{
		base.transform.localPosition = new Vector3(0f, 0f, 0f);
		this.xspeed += (float)UnityEngine.Random.Range(-1, 1) * this.speedDeviation;
		this.yspeed += (float)UnityEngine.Random.Range(-1, 1) * this.speedDeviation;
		this.zspeed += (float)UnityEngine.Random.Range(-1, 1) * this.speedDeviation;
	}

	// Token: 0x0600155B RID: 5467 RVA: 0x00081804 File Offset: 0x0007FA04
	public void Update()
	{
		base.transform.Translate(new Vector3(this.xspeed, this.yspeed, this.zspeed) * Time.deltaTime);
		if (base.transform.localPosition.x > this.xDim)
		{
			this.xspeed = -Mathf.Abs(this.xspeed);
		}
		if (base.transform.localPosition.x < -this.xDim)
		{
			this.xspeed = Mathf.Abs(this.xspeed);
		}
		if (base.transform.localPosition.y > this.yDim)
		{
			this.yspeed = -Mathf.Abs(this.yspeed);
		}
		if (base.transform.localPosition.y < -this.yDim)
		{
			this.yspeed = Mathf.Abs(this.yspeed);
		}
		if (base.transform.localPosition.z > this.zDim)
		{
			this.zspeed = -Mathf.Abs(this.zspeed);
		}
		if (base.transform.localPosition.z < -this.zDim)
		{
			this.zspeed = Mathf.Abs(this.zspeed);
		}
	}

	// Token: 0x04000FD8 RID: 4056
	public float xspeed = 1f;

	// Token: 0x04000FD9 RID: 4057
	public float yspeed = 1.5f;

	// Token: 0x04000FDA RID: 4058
	public float zspeed = 2f;

	// Token: 0x04000FDB RID: 4059
	public float speedDeviation;

	// Token: 0x04000FDC RID: 4060
	public float xDim = 0.3f;

	// Token: 0x04000FDD RID: 4061
	public float yDim = 0.3f;

	// Token: 0x04000FDE RID: 4062
	public float zDim = 0.3f;
}
