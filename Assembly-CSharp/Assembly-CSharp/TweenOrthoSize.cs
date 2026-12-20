using System;
using UnityEngine;

// Token: 0x02000218 RID: 536
[RequireComponent(typeof(Camera))]
[AddComponentMenu("NGUI/Tween/Tween Orthographic Size")]
public class TweenOrthoSize : UITweener
{
	// Token: 0x17000122 RID: 290
	// (get) Token: 0x06000C5E RID: 3166 RVA: 0x0004836E File Offset: 0x0004656E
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

	// Token: 0x17000123 RID: 291
	// (get) Token: 0x06000C5F RID: 3167 RVA: 0x00048390 File Offset: 0x00046590
	// (set) Token: 0x06000C60 RID: 3168 RVA: 0x00048398 File Offset: 0x00046598
	[Obsolete("Use 'value' instead")]
	public float orthoSize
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

	// Token: 0x17000124 RID: 292
	// (get) Token: 0x06000C61 RID: 3169 RVA: 0x000483A1 File Offset: 0x000465A1
	// (set) Token: 0x06000C62 RID: 3170 RVA: 0x000483AE File Offset: 0x000465AE
	public float value
	{
		get
		{
			return this.cachedCamera.orthographicSize;
		}
		set
		{
			this.cachedCamera.orthographicSize = value;
		}
	}

	// Token: 0x06000C63 RID: 3171 RVA: 0x000483BC File Offset: 0x000465BC
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
	}

	// Token: 0x06000C64 RID: 3172 RVA: 0x000483DC File Offset: 0x000465DC
	public static TweenOrthoSize Begin(GameObject go, float duration, float to)
	{
		TweenOrthoSize tweenOrthoSize = UITweener.Begin<TweenOrthoSize>(go, duration, 0f);
		tweenOrthoSize.from = tweenOrthoSize.value;
		tweenOrthoSize.to = to;
		if (duration <= 0f)
		{
			tweenOrthoSize.Sample(1f, true);
			tweenOrthoSize.enabled = false;
		}
		return tweenOrthoSize;
	}

	// Token: 0x06000C65 RID: 3173 RVA: 0x00048425 File Offset: 0x00046625
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000C66 RID: 3174 RVA: 0x00048433 File Offset: 0x00046633
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x04000992 RID: 2450
	public float from = 1f;

	// Token: 0x04000993 RID: 2451
	public float to = 1f;

	// Token: 0x04000994 RID: 2452
	private Camera mCam;
}
