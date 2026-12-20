using System;
using UnityEngine;

// Token: 0x02000214 RID: 532
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/Tween/Tween Field of View")]
public class TweenFOV : UITweener
{
	// Token: 0x1700011B RID: 283
	// (get) Token: 0x06000C33 RID: 3123 RVA: 0x000479F7 File Offset: 0x00045BF7
	public Camera cachedCamera
	{
		get
		{
			if (this.mCam == null)
			{
				this.mCam = base.GetComponent<Camera>();
			}
			return this.mCam;
		}
	}

	// Token: 0x1700011C RID: 284
	// (get) Token: 0x06000C34 RID: 3124 RVA: 0x00047A19 File Offset: 0x00045C19
	// (set) Token: 0x06000C35 RID: 3125 RVA: 0x00047A21 File Offset: 0x00045C21
	[Obsolete("Use 'value' instead")]
	public float fov
	{
		get
		{
			return this.value;
		}
		set
		{
			this.value = value;
		}
	}

	// Token: 0x1700011D RID: 285
	// (get) Token: 0x06000C36 RID: 3126 RVA: 0x00047A2A File Offset: 0x00045C2A
	// (set) Token: 0x06000C37 RID: 3127 RVA: 0x00047A37 File Offset: 0x00045C37
	public float value
	{
		get
		{
			return this.cachedCamera.fieldOfView;
		}
		set
		{
			this.cachedCamera.fieldOfView = value;
		}
	}

	// Token: 0x06000C38 RID: 3128 RVA: 0x00047A45 File Offset: 0x00045C45
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x06000C39 RID: 3129 RVA: 0x00047A64 File Offset: 0x00045C64
	public static TweenFOV Begin(GameObject go, float duration, float to)
	{
		TweenFOV tweenFOV = UITweener.Begin<TweenFOV>(go, duration, 0f);
		tweenFOV.from = tweenFOV.value;
		tweenFOV.to = to;
		if (duration <= 0f)
		{
			tweenFOV.Sample(1f, true);
			tweenFOV.enabled = false;
		}
		return tweenFOV;
	}

	// Token: 0x06000C3A RID: 3130 RVA: 0x00047AAD File Offset: 0x00045CAD
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000C3B RID: 3131 RVA: 0x00047ABB File Offset: 0x00045CBB
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x06000C3C RID: 3132 RVA: 0x00047AC9 File Offset: 0x00045CC9
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x06000C3D RID: 3133 RVA: 0x00047AD7 File Offset: 0x00045CD7
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x0400097F RID: 2431
	public float from = 45f;

	// Token: 0x04000980 RID: 2432
	public float to = 45f;

	// Token: 0x04000981 RID: 2433
	private Camera mCam;
}
