using System;
using UnityEngine;

// Token: 0x020001E1 RID: 481
[AddComponentMenu("NGUI/UI/Image Button")]
public class UIImageButton : MonoBehaviour
{
	// Token: 0x17000079 RID: 121
	// (get) Token: 0x06000899 RID: 2201 RVA: 0x0002B404 File Offset: 0x00029604
	// (set) Token: 0x0600089A RID: 2202 RVA: 0x0002B430 File Offset: 0x00029630
	public bool isEnabled
	{
		get
		{
			Collider component = base.gameObject.GetComponent<Collider>();
			return component && component.enabled;
		}
		set
		{
			Collider component = base.gameObject.GetComponent<Collider>();
			if (!component)
			{
				return;
			}
			if (component.enabled != value)
			{
				component.enabled = value;
				this.UpdateImage();
			}
		}
	}

	// Token: 0x0600089B RID: 2203 RVA: 0x0002B468 File Offset: 0x00029668
	private void OnEnable()
	{
		if (this.target == null)
		{
			this.target = base.GetComponentInChildren<UISprite>();
		}
		this.UpdateImage();
	}

	// Token: 0x0600089C RID: 2204 RVA: 0x0002B48C File Offset: 0x0002968C
	private void OnValidate()
	{
		if (this.target != null)
		{
			if (string.IsNullOrEmpty(this.normalSprite))
			{
				this.normalSprite = this.target.spriteName;
			}
			if (string.IsNullOrEmpty(this.hoverSprite))
			{
				this.hoverSprite = this.target.spriteName;
			}
			if (string.IsNullOrEmpty(this.pressedSprite))
			{
				this.pressedSprite = this.target.spriteName;
			}
			if (string.IsNullOrEmpty(this.disabledSprite))
			{
				this.disabledSprite = this.target.spriteName;
			}
		}
	}

	// Token: 0x0600089D RID: 2205 RVA: 0x0002B520 File Offset: 0x00029720
	private void UpdateImage()
	{
		if (this.target != null)
		{
			if (this.isEnabled)
			{
				this.SetSprite(UICamera.IsHighlighted(base.gameObject) ? this.hoverSprite : this.normalSprite);
				return;
			}
			this.SetSprite(this.disabledSprite);
		}
	}

	// Token: 0x0600089E RID: 2206 RVA: 0x0002B571 File Offset: 0x00029771
	private void OnHover(bool isOver)
	{
		if (this.isEnabled && this.target != null)
		{
			this.SetSprite(isOver ? this.hoverSprite : this.normalSprite);
		}
	}

	// Token: 0x0600089F RID: 2207 RVA: 0x0002B5A0 File Offset: 0x000297A0
	private void OnPress(bool pressed)
	{
		if (pressed)
		{
			this.SetSprite(this.pressedSprite);
			return;
		}
		this.UpdateImage();
	}

	// Token: 0x060008A0 RID: 2208 RVA: 0x0002B5B8 File Offset: 0x000297B8
	private void SetSprite(string sprite)
	{
		if (string.IsNullOrEmpty(sprite))
		{
			return;
		}
		INGUIAtlas atlas = this.target.atlas;
		if (atlas == null)
		{
			return;
		}
		INGUIAtlas inguiatlas = atlas;
		if (inguiatlas == null || inguiatlas.GetSprite(sprite) == null)
		{
			return;
		}
		this.target.spriteName = sprite;
		if (this.pixelSnap)
		{
			this.target.MakePixelPerfect();
		}
	}

	// Token: 0x0400075B RID: 1883
	public UISprite target;

	// Token: 0x0400075C RID: 1884
	public string normalSprite;

	// Token: 0x0400075D RID: 1885
	public string hoverSprite;

	// Token: 0x0400075E RID: 1886
	public string pressedSprite;

	// Token: 0x0400075F RID: 1887
	public string disabledSprite;

	// Token: 0x04000760 RID: 1888
	public bool pixelSnap = true;
}
