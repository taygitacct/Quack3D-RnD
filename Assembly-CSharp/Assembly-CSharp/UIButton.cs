using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020001CC RID: 460
[AddComponentMenu("NGUI/Interaction/Button")]
public class UIButton : UIButtonColor
{
	// Token: 0x1700006E RID: 110
	// (get) Token: 0x060007D5 RID: 2005 RVA: 0x000270BC File Offset: 0x000252BC
	// (set) Token: 0x060007D6 RID: 2006 RVA: 0x00027108 File Offset: 0x00025308
	public override bool isEnabled
	{
		get
		{
			if (!base.enabled)
			{
				return false;
			}
			Collider component = base.gameObject.GetComponent<Collider>();
			if (component && component.enabled)
			{
				return true;
			}
			Collider2D component2 = base.GetComponent<Collider2D>();
			return component2 && component2.enabled;
		}
		set
		{
			if (this.isEnabled != value)
			{
				Collider component = base.gameObject.GetComponent<Collider>();
				if (component != null)
				{
					component.enabled = value;
					UIButton[] components = base.GetComponents<UIButton>();
					for (int i = 0; i < components.Length; i++)
					{
						components[i].SetState(value ? UIButtonColor.State.Normal : UIButtonColor.State.Disabled, false);
					}
					return;
				}
				Collider2D component2 = base.GetComponent<Collider2D>();
				if (component2 != null)
				{
					component2.enabled = value;
					UIButton[] components = base.GetComponents<UIButton>();
					for (int i = 0; i < components.Length; i++)
					{
						components[i].SetState(value ? UIButtonColor.State.Normal : UIButtonColor.State.Disabled, false);
					}
					return;
				}
				base.enabled = value;
			}
		}
	}

	// Token: 0x1700006F RID: 111
	// (get) Token: 0x060007D7 RID: 2007 RVA: 0x000271A7 File Offset: 0x000253A7
	// (set) Token: 0x060007D8 RID: 2008 RVA: 0x000271C0 File Offset: 0x000253C0
	public string normalSprite
	{
		get
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			return this.mNormalSprite;
		}
		set
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			if (this.mSprite != null && !string.IsNullOrEmpty(this.mNormalSprite) && this.mNormalSprite == this.mSprite.spriteName)
			{
				this.mNormalSprite = value;
				this.SetSprite(value);
				NGUITools.SetDirty(this.mSprite, "last change");
				return;
			}
			this.mNormalSprite = value;
			if (this.mState == UIButtonColor.State.Normal)
			{
				this.SetSprite(value);
			}
		}
	}

	// Token: 0x17000070 RID: 112
	// (get) Token: 0x060007D9 RID: 2009 RVA: 0x00027243 File Offset: 0x00025443
	// (set) Token: 0x060007DA RID: 2010 RVA: 0x0002725C File Offset: 0x0002545C
	public Sprite normalSprite2D
	{
		get
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			return this.mNormalSprite2D;
		}
		set
		{
			if (!this.mInitDone)
			{
				this.OnInit();
			}
			if (this.mSprite2D != null && this.mNormalSprite2D == this.mSprite2D.sprite2D)
			{
				this.mNormalSprite2D = value;
				this.SetSprite(value);
				NGUITools.SetDirty(this.mSprite, "last change");
				return;
			}
			this.mNormalSprite2D = value;
			if (this.mState == UIButtonColor.State.Normal)
			{
				this.SetSprite(value);
			}
		}
	}

	// Token: 0x060007DB RID: 2011 RVA: 0x000272D4 File Offset: 0x000254D4
	protected override void OnInit()
	{
		base.OnInit();
		this.mSprite = (this.mWidget as UISprite);
		this.mSprite2D = (this.mWidget as UI2DSprite);
		if (this.mSprite != null)
		{
			this.mNormalSprite = this.mSprite.spriteName;
		}
		if (this.mSprite2D != null)
		{
			this.mNormalSprite2D = this.mSprite2D.sprite2D;
		}
	}

	// Token: 0x060007DC RID: 2012 RVA: 0x00027347 File Offset: 0x00025547
	protected override void OnEnable()
	{
		if (this.isEnabled)
		{
			if (this.mInitDone)
			{
				this.OnHover(UICamera.hoveredObject == base.gameObject);
				return;
			}
		}
		else
		{
			this.SetState(UIButtonColor.State.Disabled, true);
		}
	}

	// Token: 0x060007DD RID: 2013 RVA: 0x00027378 File Offset: 0x00025578
	protected override void OnDragOver()
	{
		if (this.isEnabled && (this.dragHighlight || UICamera.currentTouch.pressed == base.gameObject))
		{
			base.OnDragOver();
		}
	}

	// Token: 0x060007DE RID: 2014 RVA: 0x000273A7 File Offset: 0x000255A7
	protected override void OnDragOut()
	{
		if (this.isEnabled && (this.dragHighlight || UICamera.currentTouch.pressed == base.gameObject))
		{
			base.OnDragOut();
		}
	}

	// Token: 0x060007DF RID: 2015 RVA: 0x000273D6 File Offset: 0x000255D6
	protected virtual void OnClick()
	{
		if (UIButton.current == null && this.isEnabled && UICamera.currentTouchID != -2 && UICamera.currentTouchID != -3)
		{
			UIButton.current = this;
			EventDelegate.Execute(this.onClick);
			UIButton.current = null;
		}
	}

	// Token: 0x060007E0 RID: 2016 RVA: 0x00027418 File Offset: 0x00025618
	public override void SetState(UIButtonColor.State state, bool immediate)
	{
		base.SetState(state, immediate);
		if (!(this.mSprite != null))
		{
			if (this.mSprite2D != null)
			{
				switch (state)
				{
				case UIButtonColor.State.Normal:
					this.SetSprite(this.mNormalSprite2D);
					return;
				case UIButtonColor.State.Hover:
					this.SetSprite((this.hoverSprite2D == null) ? this.mNormalSprite2D : this.hoverSprite2D);
					return;
				case UIButtonColor.State.Pressed:
					this.SetSprite(this.pressedSprite2D);
					return;
				case UIButtonColor.State.Disabled:
					this.SetSprite(this.disabledSprite2D);
					break;
				default:
					return;
				}
			}
			return;
		}
		switch (state)
		{
		case UIButtonColor.State.Normal:
			this.SetSprite(this.mNormalSprite);
			return;
		case UIButtonColor.State.Hover:
			this.SetSprite(string.IsNullOrEmpty(this.hoverSprite) ? this.mNormalSprite : this.hoverSprite);
			return;
		case UIButtonColor.State.Pressed:
			this.SetSprite(this.pressedSprite);
			return;
		case UIButtonColor.State.Disabled:
			this.SetSprite(this.disabledSprite);
			return;
		default:
			return;
		}
	}

	// Token: 0x060007E1 RID: 2017 RVA: 0x0002750C File Offset: 0x0002570C
	protected void SetSprite(string sp)
	{
		if (this.mSprite != null && !string.IsNullOrEmpty(sp) && this.mSprite.spriteName != sp)
		{
			this.mSprite.spriteName = sp;
			if (this.pixelSnap)
			{
				this.mSprite.MakePixelPerfect();
			}
		}
	}

	// Token: 0x060007E2 RID: 2018 RVA: 0x00027564 File Offset: 0x00025764
	protected void SetSprite(Sprite sp)
	{
		if (sp != null && this.mSprite2D != null && this.mSprite2D.sprite2D != sp)
		{
			this.mSprite2D.sprite2D = sp;
			if (this.pixelSnap)
			{
				this.mSprite2D.MakePixelPerfect();
			}
		}
	}

	// Token: 0x040006AC RID: 1708
	public static UIButton current;

	// Token: 0x040006AD RID: 1709
	public bool dragHighlight;

	// Token: 0x040006AE RID: 1710
	public string hoverSprite;

	// Token: 0x040006AF RID: 1711
	public string pressedSprite;

	// Token: 0x040006B0 RID: 1712
	public string disabledSprite;

	// Token: 0x040006B1 RID: 1713
	public Sprite hoverSprite2D;

	// Token: 0x040006B2 RID: 1714
	public Sprite pressedSprite2D;

	// Token: 0x040006B3 RID: 1715
	public Sprite disabledSprite2D;

	// Token: 0x040006B4 RID: 1716
	public bool pixelSnap;

	// Token: 0x040006B5 RID: 1717
	public List<EventDelegate> onClick = new List<EventDelegate>();

	// Token: 0x040006B6 RID: 1718
	[NonSerialized]
	private UISprite mSprite;

	// Token: 0x040006B7 RID: 1719
	[NonSerialized]
	private UI2DSprite mSprite2D;

	// Token: 0x040006B8 RID: 1720
	[NonSerialized]
	private string mNormalSprite;

	// Token: 0x040006B9 RID: 1721
	[NonSerialized]
	private Sprite mNormalSprite2D;
}
