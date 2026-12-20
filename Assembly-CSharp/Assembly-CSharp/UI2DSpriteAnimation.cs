using System;
using UnityEngine;

// Token: 0x02000225 RID: 549
public class UI2DSpriteAnimation : MonoBehaviour
{
	// Token: 0x17000176 RID: 374
	// (get) Token: 0x06000D51 RID: 3409 RVA: 0x0004B597 File Offset: 0x00049797
	public bool isPlaying
	{
		get
		{
			return base.enabled;
		}
	}

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x06000D52 RID: 3410 RVA: 0x0004B59F File Offset: 0x0004979F
	// (set) Token: 0x06000D53 RID: 3411 RVA: 0x0004B5A7 File Offset: 0x000497A7
	public int framesPerSecond
	{
		get
		{
			return this.framerate;
		}
		set
		{
			this.framerate = value;
		}
	}

	// Token: 0x06000D54 RID: 3412 RVA: 0x0004B5B0 File Offset: 0x000497B0
	public void Play()
	{
		if (this.frames != null && this.frames.Length != 0)
		{
			if (!base.enabled && !this.loop)
			{
				int num = (this.framerate > 0) ? (this.frameIndex + 1) : (this.frameIndex - 1);
				if (num < 0 || num >= this.frames.Length)
				{
					this.frameIndex = ((this.framerate < 0) ? (this.frames.Length - 1) : 0);
				}
			}
			base.enabled = true;
			this.UpdateSprite();
		}
	}

	// Token: 0x06000D55 RID: 3413 RVA: 0x0004B632 File Offset: 0x00049832
	public void Pause()
	{
		base.enabled = false;
	}

	// Token: 0x06000D56 RID: 3414 RVA: 0x0004B63B File Offset: 0x0004983B
	public void ResetToBeginning()
	{
		this.frameIndex = ((this.framerate < 0) ? (this.frames.Length - 1) : 0);
		this.UpdateSprite();
	}

	// Token: 0x06000D57 RID: 3415 RVA: 0x0004B65F File Offset: 0x0004985F
	private void Start()
	{
		this.Play();
	}

	// Token: 0x06000D58 RID: 3416 RVA: 0x0004B668 File Offset: 0x00049868
	private void Update()
	{
		if (this.frames == null || this.frames.Length == 0)
		{
			base.enabled = false;
			return;
		}
		if (this.framerate != 0)
		{
			float num = this.ignoreTimeScale ? RealTime.time : Time.time;
			if (this.mUpdate < num)
			{
				this.mUpdate = num;
				int num2 = (this.framerate > 0) ? (this.frameIndex + 1) : (this.frameIndex - 1);
				if (!this.loop && (num2 < 0 || num2 >= this.frames.Length))
				{
					base.enabled = false;
					return;
				}
				this.frameIndex = NGUIMath.RepeatIndex(num2, this.frames.Length);
				this.UpdateSprite();
			}
		}
	}

	// Token: 0x06000D59 RID: 3417 RVA: 0x0004B710 File Offset: 0x00049910
	private void UpdateSprite()
	{
		if (this.mUnitySprite == null && this.mNguiSprite == null)
		{
			this.mUnitySprite = base.GetComponent<SpriteRenderer>();
			this.mNguiSprite = base.GetComponent<UI2DSprite>();
			if (this.mUnitySprite == null && this.mNguiSprite == null)
			{
				base.enabled = false;
				return;
			}
		}
		float num = this.ignoreTimeScale ? RealTime.time : Time.time;
		if (this.framerate != 0)
		{
			this.mUpdate = num + Mathf.Abs(1f / (float)this.framerate);
		}
		if (this.mUnitySprite != null)
		{
			this.mUnitySprite.sprite = this.frames[this.frameIndex];
			return;
		}
		if (this.mNguiSprite != null)
		{
			this.mNguiSprite.nextSprite = this.frames[this.frameIndex];
		}
	}

	// Token: 0x040009DF RID: 2527
	public int frameIndex;

	// Token: 0x040009E0 RID: 2528
	[SerializeField]
	protected int framerate = 20;

	// Token: 0x040009E1 RID: 2529
	public bool ignoreTimeScale = true;

	// Token: 0x040009E2 RID: 2530
	public bool loop = true;

	// Token: 0x040009E3 RID: 2531
	public Sprite[] frames;

	// Token: 0x040009E4 RID: 2532
	private SpriteRenderer mUnitySprite;

	// Token: 0x040009E5 RID: 2533
	private UI2DSprite mNguiSprite;

	// Token: 0x040009E6 RID: 2534
	private float mUpdate;
}
