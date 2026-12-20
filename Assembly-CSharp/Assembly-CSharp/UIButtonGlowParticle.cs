using System;
using UnityEngine;

// Token: 0x02000647 RID: 1607
public class UIButtonGlowParticle : MonoBehaviour
{
	// Token: 0x060029A8 RID: 10664 RVA: 0x000F33B4 File Offset: 0x000F15B4
	private void Start()
	{
		if (this.Sprite == null)
		{
			UISprite component = base.transform.parent.GetComponent<UISprite>();
			this.GlowScaleX = (float)(component.width / 50);
			this.GlowScaleY = (float)(component.height / 50);
		}
		else
		{
			this.GlowScaleX = (float)(this.Sprite.width / 50);
			this.GlowScaleY = (float)(this.Sprite.height / 50);
		}
		base.transform.localScale = new Vector3(this.GlowScaleX, this.GlowScaleY, 1f);
	}

	// Token: 0x060029A9 RID: 10665 RVA: 0x000F344D File Offset: 0x000F164D
	private void Update()
	{
	}

	// Token: 0x04002752 RID: 10066
	private float GlowScaleX;

	// Token: 0x04002753 RID: 10067
	private float GlowScaleY;

	// Token: 0x04002754 RID: 10068
	public UISprite Sprite;
}
