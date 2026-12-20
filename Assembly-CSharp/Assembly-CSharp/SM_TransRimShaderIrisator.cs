using System;
using UnityEngine;

// Token: 0x020002B9 RID: 697
public class SM_TransRimShaderIrisator : MonoBehaviour
{
	// Token: 0x06001539 RID: 5433 RVA: 0x00080BA6 File Offset: 0x0007EDA6
	public void RandomizeSpeed()
	{
		this.speed = UnityEngine.Random.Range(this.minSpeed, this.maxSpeed);
	}

	// Token: 0x0600153A RID: 5434 RVA: 0x00080BBF File Offset: 0x0007EDBF
	public void Start()
	{
		this.r = base.GetComponent<Renderer>();
		this.timeGoes = this.botStr;
		this.speed = UnityEngine.Random.Range(this.minSpeed, this.maxSpeed);
	}

	// Token: 0x0600153B RID: 5435 RVA: 0x00080BF0 File Offset: 0x0007EDF0
	public void Update()
	{
		if (this.timeGoes > this.topStr)
		{
			this.timeGoesUp = false;
			this.RandomizeSpeed();
		}
		if (this.timeGoes < this.botStr)
		{
			this.timeGoesUp = true;
			this.RandomizeSpeed();
		}
		if (this.timeGoesUp)
		{
			this.timeGoes += Time.deltaTime * this.speed;
		}
		if (!this.timeGoesUp)
		{
			this.timeGoes -= Time.deltaTime * this.speed;
		}
		float value = this.timeGoes;
		if (this.r != null && this.r.isVisible)
		{
			RendererPropertyBlock.SetFloat(this.r, 0, SM_TransRimShaderIrisator.AllPowerId, value);
		}
	}

	// Token: 0x04000F8F RID: 3983
	public float topStr = 2f;

	// Token: 0x04000F90 RID: 3984
	public float botStr = 1f;

	// Token: 0x04000F91 RID: 3985
	public float minSpeed = 1f;

	// Token: 0x04000F92 RID: 3986
	public float maxSpeed = 1f;

	// Token: 0x04000F93 RID: 3987
	private float speed;

	// Token: 0x04000F94 RID: 3988
	private float timeGoes;

	// Token: 0x04000F95 RID: 3989
	private bool timeGoesUp = true;

	// Token: 0x04000F96 RID: 3990
	private static readonly int AllPowerId = Shader.PropertyToID("_AllPower");

	// Token: 0x04000F97 RID: 3991
	private Renderer r;
}
