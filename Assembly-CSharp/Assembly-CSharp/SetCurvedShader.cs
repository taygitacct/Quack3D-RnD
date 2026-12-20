using System;
using UnityEngine;

// Token: 0x02000715 RID: 1813
public class SetCurvedShader : MonoBehaviour
{
	// Token: 0x06003474 RID: 13428 RVA: 0x00170953 File Offset: 0x0016EB53
	private void Start()
	{
	}

	// Token: 0x06003475 RID: 13429 RVA: 0x00170958 File Offset: 0x0016EB58
	private void Update()
	{
		Shader.SetGlobalFloat("_SPREAD", this.spread);
		Shader.SetGlobalFloat("_ATTENUATEX", this.attenuatex);
		Shader.SetGlobalFloat("_ATTENUATEY", this.attenuatey);
		Shader.SetGlobalFloat("_HORIZON", this.horizonOffset);
		if (this.moveCurve)
		{
			if (this.currentTime <= this.timeToMove)
			{
				this.currentTime += Time.deltaTime;
				this.attenuatex = Mathf.Lerp(this.lastattenuatex, this.newattenuatex, this.currentTime / this.timeToMove);
				this.attenuatey = Mathf.Lerp(this.lastattenuatey, this.newattenuatey, this.currentTime / this.timeToMove);
			}
			else
			{
				this.lastattenuatex = this.newattenuatex;
				this.lastattenuatey = this.newattenuatey;
				this.currentTime = 0f;
				this.newattenuatex = UnityEngine.Random.Range(this.attenuateXfloor, this.attenuateXceiling);
				this.newattenuatey = UnityEngine.Random.Range(this.attenuateYfloor, this.attenuateYceiling);
				this.timeToMove = UnityEngine.Random.Range(0.5f, 10f);
				this.moveCurve = false;
			}
		}
		if (!this.moveCurve)
		{
			if (this.currentTime <= this.timePause)
			{
				this.currentTime += Time.deltaTime;
				return;
			}
			this.timePause = UnityEngine.Random.Range(0.5f, 10f);
			this.currentTime = 0f;
			this.moveCurve = true;
		}
	}

	// Token: 0x06003476 RID: 13430 RVA: 0x00170AD8 File Offset: 0x0016ECD8
	private void selectattenuations()
	{
		if (this.SecondsNow > this.SecondsTilNextChange)
		{
			this.SecondsNow = 0f;
			this.SecondsTilNextChange = UnityEngine.Random.Range(10f, 30f);
			Debug.Log("Seconds " + this.SecondsNow.ToString() + ":" + this.SecondsTilNextChange.ToString());
			this.lastattenuatex = this.newattenuatex;
			this.lastattenuatey = this.newattenuatey;
			this.newattenuatex = UnityEngine.Random.Range(this.attenuateXfloor, this.attenuateXceiling);
			this.newattenuatey = UnityEngine.Random.Range(this.attenuateYfloor, this.attenuateYceiling);
			Debug.Log("attX - " + this.newattenuatex.ToString() + ": attY -" + this.newattenuatey.ToString());
			return;
		}
		this.SecondsNow += Time.deltaTime;
	}

	// Token: 0x04003244 RID: 12868
	[Range(-0.005f, 0.005f)]
	public float attenuateXfloor = -0.005f;

	// Token: 0x04003245 RID: 12869
	[Range(-0.005f, 0.005f)]
	public float attenuateXceiling = 0.005f;

	// Token: 0x04003246 RID: 12870
	[Range(-0.005f, 0.005f)]
	public float attenuateYfloor = -0.005f;

	// Token: 0x04003247 RID: 12871
	[Range(-0.005f, 0.005f)]
	public float attenuateYceiling = 0.005f;

	// Token: 0x04003248 RID: 12872
	public bool randomize = true;

	// Token: 0x04003249 RID: 12873
	[Range(-0.005f, 0.005f)]
	public float attenuatex;

	// Token: 0x0400324A RID: 12874
	[Range(-0.005f, 0.005f)]
	public float attenuatey;

	// Token: 0x0400324B RID: 12875
	public float horizonOffset;

	// Token: 0x0400324C RID: 12876
	public float spread = 1f;

	// Token: 0x0400324D RID: 12877
	public bool moveCurve;

	// Token: 0x0400324E RID: 12878
	private float SecondsTilNextChange;

	// Token: 0x0400324F RID: 12879
	private float SecondsNow;

	// Token: 0x04003250 RID: 12880
	private float newattenuatex;

	// Token: 0x04003251 RID: 12881
	private float newattenuatey;

	// Token: 0x04003252 RID: 12882
	private float lastattenuatex;

	// Token: 0x04003253 RID: 12883
	private float lastattenuatey;

	// Token: 0x04003254 RID: 12884
	public float smooth = 0.5f;

	// Token: 0x04003255 RID: 12885
	private float currentTime;

	// Token: 0x04003256 RID: 12886
	public float timeToMove = 0.35f;

	// Token: 0x04003257 RID: 12887
	public float timePause = 0.75f;
}
