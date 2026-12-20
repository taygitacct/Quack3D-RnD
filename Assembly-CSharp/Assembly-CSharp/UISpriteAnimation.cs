using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000234 RID: 564
[ExecuteInEditMode]
[RequireComponent(typeof(UISprite))]
[AddComponentMenu("NGUI/UI/Sprite Animation")]
public class UISpriteAnimation : MonoBehaviour
{
	// Token: 0x1700021D RID: 541
	// (get) Token: 0x06000F43 RID: 3907 RVA: 0x00059A30 File Offset: 0x00057C30
	public int frames
	{
		get
		{
			return this.mSpriteNames.Count;
		}
	}

	// Token: 0x1700021E RID: 542
	// (get) Token: 0x06000F44 RID: 3908 RVA: 0x00059A3D File Offset: 0x00057C3D
	// (set) Token: 0x06000F45 RID: 3909 RVA: 0x00059A45 File Offset: 0x00057C45
	public int framesPerSecond
	{
		get
		{
			return this.mFPS;
		}
		set
		{
			this.mFPS = value;
		}
	}

	// Token: 0x1700021F RID: 543
	// (get) Token: 0x06000F46 RID: 3910 RVA: 0x00059A4E File Offset: 0x00057C4E
	// (set) Token: 0x06000F47 RID: 3911 RVA: 0x00059A56 File Offset: 0x00057C56
	public string namePrefix
	{
		get
		{
			return this.mPrefix;
		}
		set
		{
			if (this.mPrefix != value)
			{
				this.mPrefix = value;
				this.RebuildSpriteList();
			}
		}
	}

	// Token: 0x17000220 RID: 544
	// (get) Token: 0x06000F48 RID: 3912 RVA: 0x00059A73 File Offset: 0x00057C73
	// (set) Token: 0x06000F49 RID: 3913 RVA: 0x00059A7B File Offset: 0x00057C7B
	public bool loop
	{
		get
		{
			return this.mLoop;
		}
		set
		{
			this.mLoop = value;
		}
	}

	// Token: 0x17000221 RID: 545
	// (get) Token: 0x06000F4A RID: 3914 RVA: 0x00059A84 File Offset: 0x00057C84
	public bool isPlaying
	{
		get
		{
			return this.mActive;
		}
	}

	// Token: 0x06000F4B RID: 3915 RVA: 0x00059A8C File Offset: 0x00057C8C
	protected virtual void Start()
	{
		this.RebuildSpriteList();
	}

	// Token: 0x06000F4C RID: 3916 RVA: 0x00059A94 File Offset: 0x00057C94
	protected virtual void Update()
	{
		if (this.mActive && this.mSpriteNames.Count > 1 && Application.isPlaying && this.mFPS > 0)
		{
			this.mDelta += Mathf.Min(1f, RealTime.deltaTime);
			float num = 1f / (float)this.mFPS;
			while (num < this.mDelta)
			{
				this.mDelta = ((num > 0f) ? (this.mDelta - num) : 0f);
				int num2 = this.frameIndex + 1;
				this.frameIndex = num2;
				if (num2 >= this.mSpriteNames.Count)
				{
					this.frameIndex = 0;
					this.mActive = this.mLoop;
				}
				if (this.mActive)
				{
					this.mSprite.spriteName = this.mSpriteNames[this.frameIndex];
					if (this.mSnap)
					{
						this.mSprite.MakePixelPerfect();
					}
				}
			}
		}
	}

	// Token: 0x06000F4D RID: 3917 RVA: 0x00059B94 File Offset: 0x00057D94
	public void RebuildSpriteList()
	{
		if (this.mSprite == null)
		{
			this.mSprite = base.GetComponent<UISprite>();
		}
		this.mSpriteNames.Clear();
		if (this.mSprite != null)
		{
			INGUIAtlas atlas = this.mSprite.atlas;
			if (atlas != null)
			{
				List<UISpriteData> spriteList = atlas.spriteList;
				int i = 0;
				int count = spriteList.Count;
				while (i < count)
				{
					UISpriteData uispriteData = spriteList[i];
					if (string.IsNullOrEmpty(this.mPrefix) || uispriteData.name.StartsWith(this.mPrefix))
					{
						this.mSpriteNames.Add(uispriteData.name);
					}
					i++;
				}
				this.mSpriteNames.Sort();
			}
		}
	}

	// Token: 0x06000F4E RID: 3918 RVA: 0x00059C44 File Offset: 0x00057E44
	public void Play()
	{
		this.mActive = true;
	}

	// Token: 0x06000F4F RID: 3919 RVA: 0x00059C4D File Offset: 0x00057E4D
	public void Pause()
	{
		this.mActive = false;
	}

	// Token: 0x06000F50 RID: 3920 RVA: 0x00059C58 File Offset: 0x00057E58
	public void ResetToBeginning()
	{
		this.mActive = true;
		this.frameIndex = 0;
		if (this.mSprite != null && this.mSpriteNames.Count > 0)
		{
			this.mSprite.spriteName = this.mSpriteNames[this.frameIndex];
			if (this.mSnap)
			{
				this.mSprite.MakePixelPerfect();
			}
		}
	}

	// Token: 0x04000B2B RID: 2859
	public int frameIndex;

	// Token: 0x04000B2C RID: 2860
	[HideInInspector]
	[SerializeField]
	protected int mFPS = 30;

	// Token: 0x04000B2D RID: 2861
	[HideInInspector]
	[SerializeField]
	protected string mPrefix = "";

	// Token: 0x04000B2E RID: 2862
	[HideInInspector]
	[SerializeField]
	protected bool mLoop = true;

	// Token: 0x04000B2F RID: 2863
	[HideInInspector]
	[SerializeField]
	protected bool mSnap = true;

	// Token: 0x04000B30 RID: 2864
	protected UISprite mSprite;

	// Token: 0x04000B31 RID: 2865
	protected float mDelta;

	// Token: 0x04000B32 RID: 2866
	protected bool mActive = true;

	// Token: 0x04000B33 RID: 2867
	protected List<string> mSpriteNames = new List<string>();
}
