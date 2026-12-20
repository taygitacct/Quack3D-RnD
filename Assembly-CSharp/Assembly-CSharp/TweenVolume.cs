using System;
using UnityEngine;

// Token: 0x0200021D RID: 541
[RequireComponent(typeof(AudioSource))]
[AddComponentMenu("NGUI/Tween/Tween Volume")]
public class TweenVolume : UITweener
{
	// Token: 0x1700012E RID: 302
	// (get) Token: 0x06000C92 RID: 3218 RVA: 0x00048B80 File Offset: 0x00046D80
	public AudioSource audioSource
	{
		get
		{
			if (this.mSource == null)
			{
				this.mSource = base.GetComponent<AudioSource>();
				if (this.mSource == null)
				{
					this.mSource = base.GetComponent<AudioSource>();
					if (this.mSource == null)
					{
						Debug.LogError("TweenVolume needs an AudioSource to work with", this);
						base.enabled = false;
					}
				}
			}
			return this.mSource;
		}
	}

	// Token: 0x1700012F RID: 303
	// (get) Token: 0x06000C93 RID: 3219 RVA: 0x00048BE7 File Offset: 0x00046DE7
	// (set) Token: 0x06000C94 RID: 3220 RVA: 0x00048BEF File Offset: 0x00046DEF
	[Obsolete("Use 'value' instead")]
	public float volume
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

	// Token: 0x17000130 RID: 304
	// (get) Token: 0x06000C95 RID: 3221 RVA: 0x00048BF8 File Offset: 0x00046DF8
	// (set) Token: 0x06000C96 RID: 3222 RVA: 0x00048C19 File Offset: 0x00046E19
	public float value
	{
		get
		{
			if (!(this.audioSource != null))
			{
				return 0f;
			}
			return this.mSource.volume;
		}
		set
		{
			if (this.audioSource != null)
			{
				this.mSource.volume = value;
			}
		}
	}

	// Token: 0x06000C97 RID: 3223 RVA: 0x00048C35 File Offset: 0x00046E35
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = this.from * (1f - factor) + this.to * factor;
		this.mSource.enabled = (this.mSource.volume > 0.01f);
	}

	// Token: 0x06000C98 RID: 3224 RVA: 0x00048C74 File Offset: 0x00046E74
	public static TweenVolume Begin(GameObject go, float duration, float targetVolume)
	{
		TweenVolume tweenVolume = UITweener.Begin<TweenVolume>(go, duration, 0f);
		tweenVolume.from = tweenVolume.value;
		tweenVolume.to = targetVolume;
		if (targetVolume > 0f)
		{
			AudioSource audioSource = tweenVolume.audioSource;
			audioSource.enabled = true;
			audioSource.Play();
		}
		return tweenVolume;
	}

	// Token: 0x06000C99 RID: 3225 RVA: 0x00048CBC File Offset: 0x00046EBC
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000C9A RID: 3226 RVA: 0x00048CCA File Offset: 0x00046ECA
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x040009AA RID: 2474
	[Range(0f, 1f)]
	public float from = 1f;

	// Token: 0x040009AB RID: 2475
	[Range(0f, 1f)]
	public float to = 1f;

	// Token: 0x040009AC RID: 2476
	private AudioSource mSource;
}
