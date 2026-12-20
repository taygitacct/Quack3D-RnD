using System;
using System.Collections;
using UnityEngine;

// Token: 0x020000BA RID: 186
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Set Light Properties")]
public class CTASetLightProperties : ClientTriggerAction
{
	// Token: 0x1700003A RID: 58
	// (get) Token: 0x06000357 RID: 855 RVA: 0x00012918 File Offset: 0x00010B18
	public Light GetTargetLight
	{
		get
		{
			if (this.TargetLight == null)
			{
				this.TargetLight = UniqueID.Get(this.TargetID).GetComponent<Light>();
			}
			return this.TargetLight;
		}
	}

	// Token: 0x06000358 RID: 856 RVA: 0x00012944 File Offset: 0x00010B44
	protected override void OnExecute()
	{
		Light getTargetLight = this.GetTargetLight;
		getTargetLight.enabled = !this.Disable;
		getTargetLight.shadows = this.ShadowType;
		getTargetLight.flare = this.Flare;
		getTargetLight.renderMode = this.RenderMode;
		getTargetLight.cullingMask = this.CullingMask;
		base.StartCoroutine(this.LerpFogProperties());
	}

	// Token: 0x06000359 RID: 857 RVA: 0x000129A7 File Offset: 0x00010BA7
	private IEnumerator LerpFogProperties()
	{
		Light light = this.GetTargetLight;
		Color startColor = light.color;
		Color endColor = this.Color;
		float startIntensity = light.intensity;
		float endIntensity = this.Intensity;
		float startIndirectMultiplier = light.bounceIntensity;
		float endIndirectMultiplier = this.IndirectMultiplier;
		Quaternion startRotation = light.transform.localRotation;
		Quaternion endRotation = Quaternion.Euler(this.LocalRotation);
		float timeElapsed = 0f;
		while (timeElapsed < this.LerpTime)
		{
			timeElapsed += Time.deltaTime;
			float t = timeElapsed / this.LerpTime;
			light.color = Color.Lerp(startColor, endColor, t);
			light.intensity = Mathf.Lerp(startIntensity, endIntensity, t);
			light.bounceIntensity = Mathf.Lerp(startIndirectMultiplier, endIndirectMultiplier, t);
			light.transform.localRotation = Quaternion.Lerp(startRotation, endRotation, t);
			yield return new WaitForEndOfFrame();
		}
		light.color = endColor;
		light.intensity = endIntensity;
		light.bounceIntensity = endIndirectMultiplier;
		light.transform.localRotation = endRotation;
		yield break;
	}

	// Token: 0x040002B0 RID: 688
	public string TargetID;

	// Token: 0x040002B1 RID: 689
	public Light TargetLight;

	// Token: 0x040002B2 RID: 690
	public float LerpTime = 1f;

	// Token: 0x040002B3 RID: 691
	public bool Disable;

	// Token: 0x040002B4 RID: 692
	public Color Color;

	// Token: 0x040002B5 RID: 693
	public float Intensity;

	// Token: 0x040002B6 RID: 694
	public float IndirectMultiplier;

	// Token: 0x040002B7 RID: 695
	public LightShadows ShadowType;

	// Token: 0x040002B8 RID: 696
	public bool DrawHalo;

	// Token: 0x040002B9 RID: 697
	public Flare Flare;

	// Token: 0x040002BA RID: 698
	public LightRenderMode RenderMode;

	// Token: 0x040002BB RID: 699
	public LayerMask CullingMask;

	// Token: 0x040002BC RID: 700
	public Vector3 LocalRotation;
}
