using System;
using System.Collections;
using UnityEngine;

// Token: 0x020000B9 RID: 185
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Set Fog Properties")]
public class CTASetFogProperties : ClientTriggerAction
{
	// Token: 0x06000353 RID: 851 RVA: 0x000128C4 File Offset: 0x00010AC4
	private void Start()
	{
		this.main = Camera.main;
	}

	// Token: 0x06000354 RID: 852 RVA: 0x000128D1 File Offset: 0x00010AD1
	protected override void OnExecute()
	{
		RenderSettings.fog = this.Fog;
		RenderSettings.fogMode = this.FogMode;
		base.StartCoroutine(this.LerpFogProperties());
	}

	// Token: 0x06000355 RID: 853 RVA: 0x000128F6 File Offset: 0x00010AF6
	private IEnumerator LerpFogProperties()
	{
		Color startFogColor = RenderSettings.fogColor;
		Color endFogColor = this.FogColor;
		float startFogDensity = RenderSettings.fogDensity;
		float endFogDensity = this.FogDensity;
		float startFogStartDistance = RenderSettings.fogStartDistance;
		float endFogStartDistance = this.FogStartDistance;
		float startFogEndDistance = RenderSettings.fogEndDistance;
		float endFogEndDistance = this.FogEndDistance;
		float timeElapsed = 0f;
		while (timeElapsed < this.LerpTime)
		{
			timeElapsed += Time.deltaTime;
			float t = timeElapsed / this.LerpTime;
			RenderSettings.fogColor = Color.Lerp(startFogColor, endFogColor, t);
			RenderSettings.fogDensity = Mathf.Lerp(startFogDensity, endFogDensity, t);
			RenderSettings.fogStartDistance = Mathf.Lerp(startFogStartDistance, endFogStartDistance, t);
			RenderSettings.fogEndDistance = Mathf.Lerp(startFogEndDistance, endFogEndDistance, t);
			this.main.backgroundColor = RenderSettings.fogColor;
			yield return new WaitForEndOfFrame();
		}
		RenderSettings.fogColor = endFogColor;
		RenderSettings.fogDensity = endFogDensity;
		RenderSettings.fogStartDistance = endFogStartDistance;
		RenderSettings.fogEndDistance = endFogEndDistance;
		this.main.backgroundColor = RenderSettings.fogColor;
		yield break;
	}

	// Token: 0x040002A8 RID: 680
	public float LerpTime = 1f;

	// Token: 0x040002A9 RID: 681
	public bool Fog;

	// Token: 0x040002AA RID: 682
	public FogMode FogMode;

	// Token: 0x040002AB RID: 683
	public Color FogColor;

	// Token: 0x040002AC RID: 684
	public float FogDensity;

	// Token: 0x040002AD RID: 685
	public float FogStartDistance;

	// Token: 0x040002AE RID: 686
	public float FogEndDistance;

	// Token: 0x040002AF RID: 687
	private Camera main;
}
