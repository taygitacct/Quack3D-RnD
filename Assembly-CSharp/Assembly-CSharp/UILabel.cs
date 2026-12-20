using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200022E RID: 558
[ExecuteInEditMode]
[AddComponentMenu("NGUI/UI/Label")]
public class UILabel : UIWidget
{
	// Token: 0x170001B9 RID: 441
	// (get) Token: 0x06000E3A RID: 3642 RVA: 0x00053BAF File Offset: 0x00051DAF
	public int finalFontSize
	{
		get
		{
			if (this.trueTypeFont)
			{
				return Mathf.RoundToInt(this.mScale * (float)this.mFinalFontSize);
			}
			return Mathf.RoundToInt((float)this.mFontSize * this.mScale);
		}
	}

	// Token: 0x170001BA RID: 442
	// (get) Token: 0x06000E3B RID: 3643 RVA: 0x00053BE5 File Offset: 0x00051DE5
	// (set) Token: 0x06000E3C RID: 3644 RVA: 0x00053BED File Offset: 0x00051DED
	private bool shouldBeProcessed
	{
		get
		{
			return this.mShouldBeProcessed;
		}
		set
		{
			if (value)
			{
				this.mChanged = true;
				this.mShouldBeProcessed = true;
				return;
			}
			this.mShouldBeProcessed = false;
		}
	}

	// Token: 0x170001BB RID: 443
	// (get) Token: 0x06000E3D RID: 3645 RVA: 0x00053C08 File Offset: 0x00051E08
	public override bool isAnchoredHorizontally
	{
		get
		{
			return base.isAnchoredHorizontally || this.mOverflow == UILabel.Overflow.ResizeFreely;
		}
	}

	// Token: 0x170001BC RID: 444
	// (get) Token: 0x06000E3E RID: 3646 RVA: 0x00053C1D File Offset: 0x00051E1D
	public override bool isAnchoredVertically
	{
		get
		{
			return base.isAnchoredVertically || this.mOverflow == UILabel.Overflow.ResizeFreely || this.mOverflow == UILabel.Overflow.ResizeHeight;
		}
	}

	// Token: 0x170001BD RID: 445
	// (get) Token: 0x06000E3F RID: 3647 RVA: 0x00053C3C File Offset: 0x00051E3C
	// (set) Token: 0x06000E40 RID: 3648 RVA: 0x00053C8A File Offset: 0x00051E8A
	public override Material material
	{
		get
		{
			if (this.mMat != null)
			{
				return this.mMat;
			}
			INGUIFont bitmapFont = this.bitmapFont;
			if (bitmapFont != null)
			{
				return bitmapFont.material;
			}
			if (this.mTrueTypeFont != null)
			{
				return this.mTrueTypeFont.material;
			}
			return null;
		}
		set
		{
			base.material = value;
		}
	}

	// Token: 0x170001BE RID: 446
	// (get) Token: 0x06000E41 RID: 3649 RVA: 0x00053C94 File Offset: 0x00051E94
	// (set) Token: 0x06000E42 RID: 3650 RVA: 0x00053CDD File Offset: 0x00051EDD
	public override Texture mainTexture
	{
		get
		{
			INGUIFont bitmapFont = this.bitmapFont;
			if (bitmapFont != null)
			{
				return bitmapFont.texture;
			}
			if (this.mTrueTypeFont != null)
			{
				Material material = this.mTrueTypeFont.material;
				if (material != null)
				{
					return material.mainTexture;
				}
			}
			return null;
		}
		set
		{
			base.mainTexture = value;
		}
	}

	// Token: 0x170001BF RID: 447
	// (get) Token: 0x06000E43 RID: 3651 RVA: 0x00053CE6 File Offset: 0x00051EE6
	// (set) Token: 0x06000E44 RID: 3652 RVA: 0x00053CF3 File Offset: 0x00051EF3
	[Obsolete("Use UILabel.bitmapFont instead")]
	public UnityEngine.Object font
	{
		get
		{
			return this.bitmapFont as UnityEngine.Object;
		}
		set
		{
			this.bitmapFont = (value as INGUIFont);
		}
	}

	// Token: 0x170001C0 RID: 448
	// (get) Token: 0x06000E45 RID: 3653 RVA: 0x00053D01 File Offset: 0x00051F01
	// (set) Token: 0x06000E46 RID: 3654 RVA: 0x00053D0E File Offset: 0x00051F0E
	public INGUIFont bitmapFont
	{
		get
		{
			return this.mFont as INGUIFont;
		}
		set
		{
			if (this.mFont as INGUIFont != value)
			{
				base.RemoveFromPanel();
				this.mFont = (value as UnityEngine.Object);
				this.mTrueTypeFont = null;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170001C1 RID: 449
	// (get) Token: 0x06000E47 RID: 3655 RVA: 0x00053D40 File Offset: 0x00051F40
	// (set) Token: 0x06000E48 RID: 3656 RVA: 0x00053D60 File Offset: 0x00051F60
	public INGUIAtlas atlas
	{
		get
		{
			INGUIFont bitmapFont = this.bitmapFont;
			if (bitmapFont != null)
			{
				return bitmapFont.atlas;
			}
			return null;
		}
		set
		{
			INGUIFont bitmapFont = this.bitmapFont;
			if (bitmapFont != null)
			{
				bitmapFont.atlas = value;
			}
		}
	}

	// Token: 0x170001C2 RID: 450
	// (get) Token: 0x06000E49 RID: 3657 RVA: 0x00053D80 File Offset: 0x00051F80
	// (set) Token: 0x06000E4A RID: 3658 RVA: 0x00053DB4 File Offset: 0x00051FB4
	public Font trueTypeFont
	{
		get
		{
			if (this.mTrueTypeFont != null)
			{
				return this.mTrueTypeFont;
			}
			INGUIFont bitmapFont = this.bitmapFont;
			if (bitmapFont != null)
			{
				return bitmapFont.dynamicFont;
			}
			return null;
		}
		set
		{
			if (this.mTrueTypeFont != value)
			{
				this.SetActiveFont(null);
				base.RemoveFromPanel();
				this.mTrueTypeFont = value;
				this.shouldBeProcessed = true;
				this.mFont = null;
				this.SetActiveFont(value);
				this.ProcessAndRequest();
				if (this.mActiveTTF != null)
				{
					base.MarkAsChanged();
				}
			}
		}
	}

	// Token: 0x170001C3 RID: 451
	// (get) Token: 0x06000E4B RID: 3659 RVA: 0x00053E12 File Offset: 0x00052012
	// (set) Token: 0x06000E4C RID: 3660 RVA: 0x00053E30 File Offset: 0x00052030
	public UnityEngine.Object ambigiousFont
	{
		get
		{
			if (!(this.mFont != null))
			{
				return this.mTrueTypeFont;
			}
			return this.mFont;
		}
		set
		{
			INGUIFont inguifont = value as INGUIFont;
			if (inguifont != null)
			{
				this.bitmapFont = inguifont;
				return;
			}
			this.trueTypeFont = (value as Font);
		}
	}

	// Token: 0x170001C4 RID: 452
	// (get) Token: 0x06000E4D RID: 3661 RVA: 0x00053E5B File Offset: 0x0005205B
	// (set) Token: 0x06000E4E RID: 3662 RVA: 0x00053E64 File Offset: 0x00052064
	public string text
	{
		get
		{
			return this.mText;
		}
		set
		{
			if (this.mText == value)
			{
				return;
			}
			if (string.IsNullOrEmpty(value))
			{
				if (!string.IsNullOrEmpty(this.mText))
				{
					this.mText = "";
					this.MarkAsChanged();
					this.ProcessAndRequest();
					if (this.autoResizeBoxCollider)
					{
						base.ResizeCollider();
						return;
					}
				}
			}
			else if (this.mText != value)
			{
				this.mText = value;
				this.MarkAsChanged();
				this.ProcessAndRequest();
				if (this.autoResizeBoxCollider)
				{
					base.ResizeCollider();
				}
			}
		}
	}

	// Token: 0x170001C5 RID: 453
	// (get) Token: 0x06000E4F RID: 3663 RVA: 0x00053EEC File Offset: 0x000520EC
	public int defaultFontSize
	{
		get
		{
			if (this.trueTypeFont != null)
			{
				return this.mFontSize;
			}
			INGUIFont bitmapFont = this.bitmapFont;
			if (bitmapFont != null)
			{
				return bitmapFont.defaultSize;
			}
			return 16;
		}
	}

	// Token: 0x170001C6 RID: 454
	// (get) Token: 0x06000E50 RID: 3664 RVA: 0x00053F21 File Offset: 0x00052121
	// (set) Token: 0x06000E51 RID: 3665 RVA: 0x00053F29 File Offset: 0x00052129
	public int fontSize
	{
		get
		{
			return this.mFontSize;
		}
		set
		{
			value = Mathf.Clamp(value, 0, 256);
			if (this.mFontSize != value)
			{
				this.mFontSize = value;
				this.shouldBeProcessed = true;
				this.ProcessAndRequest();
			}
		}
	}

	// Token: 0x170001C7 RID: 455
	// (get) Token: 0x06000E52 RID: 3666 RVA: 0x00053F56 File Offset: 0x00052156
	// (set) Token: 0x06000E53 RID: 3667 RVA: 0x00053F5E File Offset: 0x0005215E
	public FontStyle fontStyle
	{
		get
		{
			return this.mFontStyle;
		}
		set
		{
			if (this.mFontStyle != value)
			{
				this.mFontStyle = value;
				this.shouldBeProcessed = true;
				this.ProcessAndRequest();
			}
		}
	}

	// Token: 0x170001C8 RID: 456
	// (get) Token: 0x06000E54 RID: 3668 RVA: 0x00053F7D File Offset: 0x0005217D
	// (set) Token: 0x06000E55 RID: 3669 RVA: 0x00053F85 File Offset: 0x00052185
	public NGUIText.Alignment alignment
	{
		get
		{
			return this.mAlignment;
		}
		set
		{
			if (this.mAlignment != value)
			{
				this.mAlignment = value;
				this.shouldBeProcessed = true;
				this.ProcessAndRequest();
			}
		}
	}

	// Token: 0x170001C9 RID: 457
	// (get) Token: 0x06000E56 RID: 3670 RVA: 0x00053FA4 File Offset: 0x000521A4
	// (set) Token: 0x06000E57 RID: 3671 RVA: 0x00053FAC File Offset: 0x000521AC
	public bool applyGradient
	{
		get
		{
			return this.mApplyGradient;
		}
		set
		{
			if (this.mApplyGradient != value)
			{
				this.mApplyGradient = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170001CA RID: 458
	// (get) Token: 0x06000E58 RID: 3672 RVA: 0x00053FC4 File Offset: 0x000521C4
	// (set) Token: 0x06000E59 RID: 3673 RVA: 0x00053FCC File Offset: 0x000521CC
	public Color gradientTop
	{
		get
		{
			return this.mGradientTop;
		}
		set
		{
			if (this.mGradientTop != value)
			{
				this.mGradientTop = value;
				if (this.mApplyGradient)
				{
					this.MarkAsChanged();
				}
			}
		}
	}

	// Token: 0x170001CB RID: 459
	// (get) Token: 0x06000E5A RID: 3674 RVA: 0x00053FF1 File Offset: 0x000521F1
	// (set) Token: 0x06000E5B RID: 3675 RVA: 0x00053FF9 File Offset: 0x000521F9
	public Color gradientBottom
	{
		get
		{
			return this.mGradientBottom;
		}
		set
		{
			if (this.mGradientBottom != value)
			{
				this.mGradientBottom = value;
				if (this.mApplyGradient)
				{
					this.MarkAsChanged();
				}
			}
		}
	}

	// Token: 0x170001CC RID: 460
	// (get) Token: 0x06000E5C RID: 3676 RVA: 0x0005401E File Offset: 0x0005221E
	// (set) Token: 0x06000E5D RID: 3677 RVA: 0x00054026 File Offset: 0x00052226
	public int spacingX
	{
		get
		{
			return this.mSpacingX;
		}
		set
		{
			if (this.mSpacingX != value)
			{
				this.mSpacingX = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170001CD RID: 461
	// (get) Token: 0x06000E5E RID: 3678 RVA: 0x0005403E File Offset: 0x0005223E
	// (set) Token: 0x06000E5F RID: 3679 RVA: 0x00054046 File Offset: 0x00052246
	public int spacingY
	{
		get
		{
			return this.mSpacingY;
		}
		set
		{
			if (this.mSpacingY != value)
			{
				this.mSpacingY = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170001CE RID: 462
	// (get) Token: 0x06000E60 RID: 3680 RVA: 0x0005405E File Offset: 0x0005225E
	// (set) Token: 0x06000E61 RID: 3681 RVA: 0x00054066 File Offset: 0x00052266
	public bool useFloatSpacing
	{
		get
		{
			return this.mUseFloatSpacing;
		}
		set
		{
			if (this.mUseFloatSpacing != value)
			{
				this.mUseFloatSpacing = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170001CF RID: 463
	// (get) Token: 0x06000E62 RID: 3682 RVA: 0x0005407F File Offset: 0x0005227F
	// (set) Token: 0x06000E63 RID: 3683 RVA: 0x00054087 File Offset: 0x00052287
	public float floatSpacingX
	{
		get
		{
			return this.mFloatSpacingX;
		}
		set
		{
			if (!Mathf.Approximately(this.mFloatSpacingX, value))
			{
				this.mFloatSpacingX = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170001D0 RID: 464
	// (get) Token: 0x06000E64 RID: 3684 RVA: 0x000540A4 File Offset: 0x000522A4
	// (set) Token: 0x06000E65 RID: 3685 RVA: 0x000540AC File Offset: 0x000522AC
	public float floatSpacingY
	{
		get
		{
			return this.mFloatSpacingY;
		}
		set
		{
			if (!Mathf.Approximately(this.mFloatSpacingY, value))
			{
				this.mFloatSpacingY = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170001D1 RID: 465
	// (get) Token: 0x06000E66 RID: 3686 RVA: 0x000540C9 File Offset: 0x000522C9
	public float effectiveSpacingY
	{
		get
		{
			if (!this.mUseFloatSpacing)
			{
				return (float)this.mSpacingY;
			}
			return this.mFloatSpacingY;
		}
	}

	// Token: 0x170001D2 RID: 466
	// (get) Token: 0x06000E67 RID: 3687 RVA: 0x000540E1 File Offset: 0x000522E1
	public float effectiveSpacingX
	{
		get
		{
			if (!this.mUseFloatSpacing)
			{
				return (float)this.mSpacingX;
			}
			return this.mFloatSpacingX;
		}
	}

	// Token: 0x170001D3 RID: 467
	// (get) Token: 0x06000E68 RID: 3688 RVA: 0x000540F9 File Offset: 0x000522F9
	// (set) Token: 0x06000E69 RID: 3689 RVA: 0x00054101 File Offset: 0x00052301
	public bool overflowEllipsis
	{
		get
		{
			return this.mOverflowEllipsis;
		}
		set
		{
			if (this.mOverflowEllipsis != value)
			{
				this.mOverflowEllipsis = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170001D4 RID: 468
	// (get) Token: 0x06000E6A RID: 3690 RVA: 0x00054119 File Offset: 0x00052319
	// (set) Token: 0x06000E6B RID: 3691 RVA: 0x00054121 File Offset: 0x00052321
	public int overflowWidth
	{
		get
		{
			return this.mOverflowWidth;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			if (this.mOverflowWidth != value)
			{
				this.mOverflowWidth = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170001D5 RID: 469
	// (get) Token: 0x06000E6C RID: 3692 RVA: 0x00054140 File Offset: 0x00052340
	// (set) Token: 0x06000E6D RID: 3693 RVA: 0x00054148 File Offset: 0x00052348
	public int overflowHeight
	{
		get
		{
			return this.mOverflowHeight;
		}
		set
		{
			if (value < 0)
			{
				value = 0;
			}
			if (this.mOverflowHeight != value)
			{
				this.mOverflowHeight = value;
				this.MarkAsChanged();
			}
		}
	}

	// Token: 0x170001D6 RID: 470
	// (get) Token: 0x06000E6E RID: 3694 RVA: 0x00054167 File Offset: 0x00052367
	private bool keepCrisp
	{
		get
		{
			return this.trueTypeFont != null && this.keepCrispWhenShrunk != UILabel.Crispness.Never;
		}
	}

	// Token: 0x170001D7 RID: 471
	// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00054182 File Offset: 0x00052382
	// (set) Token: 0x06000E70 RID: 3696 RVA: 0x0005418A File Offset: 0x0005238A
	public bool supportEncoding
	{
		get
		{
			return this.mEncoding;
		}
		set
		{
			if (this.mEncoding != value)
			{
				this.mEncoding = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170001D8 RID: 472
	// (get) Token: 0x06000E71 RID: 3697 RVA: 0x000541A3 File Offset: 0x000523A3
	// (set) Token: 0x06000E72 RID: 3698 RVA: 0x000541AB File Offset: 0x000523AB
	public NGUIText.SymbolStyle symbolStyle
	{
		get
		{
			return this.mSymbols;
		}
		set
		{
			if (this.mSymbols != value)
			{
				this.mSymbols = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170001D9 RID: 473
	// (get) Token: 0x06000E73 RID: 3699 RVA: 0x000541C4 File Offset: 0x000523C4
	// (set) Token: 0x06000E74 RID: 3700 RVA: 0x000541CC File Offset: 0x000523CC
	public UILabel.Overflow overflowMethod
	{
		get
		{
			return this.mOverflow;
		}
		set
		{
			if (this.mOverflow != value)
			{
				this.mOverflow = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170001DA RID: 474
	// (get) Token: 0x06000E75 RID: 3701 RVA: 0x000541E5 File Offset: 0x000523E5
	// (set) Token: 0x06000E76 RID: 3702 RVA: 0x000541ED File Offset: 0x000523ED
	[Obsolete("Use 'width' instead")]
	public int lineWidth
	{
		get
		{
			return base.width;
		}
		set
		{
			base.width = value;
		}
	}

	// Token: 0x170001DB RID: 475
	// (get) Token: 0x06000E77 RID: 3703 RVA: 0x000541F6 File Offset: 0x000523F6
	// (set) Token: 0x06000E78 RID: 3704 RVA: 0x000541FE File Offset: 0x000523FE
	[Obsolete("Use 'height' instead")]
	public int lineHeight
	{
		get
		{
			return base.height;
		}
		set
		{
			base.height = value;
		}
	}

	// Token: 0x170001DC RID: 476
	// (get) Token: 0x06000E79 RID: 3705 RVA: 0x00054207 File Offset: 0x00052407
	// (set) Token: 0x06000E7A RID: 3706 RVA: 0x00054215 File Offset: 0x00052415
	public bool multiLine
	{
		get
		{
			return this.mMaxLineCount != 1;
		}
		set
		{
			if (this.mMaxLineCount != 1 != value)
			{
				this.mMaxLineCount = (value ? 0 : 1);
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170001DD RID: 477
	// (get) Token: 0x06000E7B RID: 3707 RVA: 0x0005423A File Offset: 0x0005243A
	public override Vector3[] localCorners
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText(false, true);
			}
			return base.localCorners;
		}
	}

	// Token: 0x170001DE RID: 478
	// (get) Token: 0x06000E7C RID: 3708 RVA: 0x00054252 File Offset: 0x00052452
	public override Vector3[] worldCorners
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText(false, true);
			}
			return base.worldCorners;
		}
	}

	// Token: 0x170001DF RID: 479
	// (get) Token: 0x06000E7D RID: 3709 RVA: 0x0005426A File Offset: 0x0005246A
	public override Vector4 drawingDimensions
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText(false, true);
			}
			return base.drawingDimensions;
		}
	}

	// Token: 0x170001E0 RID: 480
	// (get) Token: 0x06000E7E RID: 3710 RVA: 0x00054282 File Offset: 0x00052482
	// (set) Token: 0x06000E7F RID: 3711 RVA: 0x0005428A File Offset: 0x0005248A
	public int maxLineCount
	{
		get
		{
			return this.mMaxLineCount;
		}
		set
		{
			if (this.mMaxLineCount != value)
			{
				this.mMaxLineCount = Mathf.Max(value, 0);
				this.shouldBeProcessed = true;
				if (this.overflowMethod == UILabel.Overflow.ShrinkContent)
				{
					this.MakePixelPerfect();
				}
			}
		}
	}

	// Token: 0x170001E1 RID: 481
	// (get) Token: 0x06000E80 RID: 3712 RVA: 0x000542B7 File Offset: 0x000524B7
	// (set) Token: 0x06000E81 RID: 3713 RVA: 0x000542BF File Offset: 0x000524BF
	public UILabel.Effect effectStyle
	{
		get
		{
			return this.mEffectStyle;
		}
		set
		{
			if (this.mEffectStyle != value)
			{
				this.mEffectStyle = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170001E2 RID: 482
	// (get) Token: 0x06000E82 RID: 3714 RVA: 0x000542D8 File Offset: 0x000524D8
	// (set) Token: 0x06000E83 RID: 3715 RVA: 0x000542E0 File Offset: 0x000524E0
	public Color effectColor
	{
		get
		{
			return this.mEffectColor;
		}
		set
		{
			if (this.mEffectColor != value)
			{
				this.mEffectColor = value;
				if (this.mEffectStyle != UILabel.Effect.None)
				{
					this.shouldBeProcessed = true;
				}
			}
		}
	}

	// Token: 0x170001E3 RID: 483
	// (get) Token: 0x06000E84 RID: 3716 RVA: 0x00054306 File Offset: 0x00052506
	// (set) Token: 0x06000E85 RID: 3717 RVA: 0x0005430E File Offset: 0x0005250E
	public Vector2 effectDistance
	{
		get
		{
			return this.mEffectDistance;
		}
		set
		{
			if (this.mEffectDistance != value)
			{
				this.mEffectDistance = value;
				this.shouldBeProcessed = true;
			}
		}
	}

	// Token: 0x170001E4 RID: 484
	// (get) Token: 0x06000E86 RID: 3718 RVA: 0x0005432C File Offset: 0x0005252C
	public int quadsPerCharacter
	{
		get
		{
			if (this.mEffectStyle == UILabel.Effect.Shadow)
			{
				return 2;
			}
			if (this.mEffectStyle == UILabel.Effect.Outline)
			{
				return 5;
			}
			if (this.mEffectStyle == UILabel.Effect.Outline8)
			{
				return 9;
			}
			return 1;
		}
	}

	// Token: 0x170001E5 RID: 485
	// (get) Token: 0x06000E87 RID: 3719 RVA: 0x00054351 File Offset: 0x00052551
	// (set) Token: 0x06000E88 RID: 3720 RVA: 0x0005435C File Offset: 0x0005255C
	[Obsolete("Use 'overflowMethod == UILabel.Overflow.ShrinkContent' instead")]
	public bool shrinkToFit
	{
		get
		{
			return this.mOverflow == UILabel.Overflow.ShrinkContent;
		}
		set
		{
			if (value)
			{
				this.overflowMethod = UILabel.Overflow.ShrinkContent;
			}
		}
	}

	// Token: 0x170001E6 RID: 486
	// (get) Token: 0x06000E89 RID: 3721 RVA: 0x00054368 File Offset: 0x00052568
	public string processedText
	{
		get
		{
			if (this.mLastWidth != this.mWidth || this.mLastHeight != this.mHeight)
			{
				this.mLastWidth = this.mWidth;
				this.mLastHeight = this.mHeight;
				this.mShouldBeProcessed = true;
			}
			if (this.shouldBeProcessed)
			{
				this.ProcessText(false, true);
			}
			return this.mProcessedText;
		}
	}

	// Token: 0x170001E7 RID: 487
	// (get) Token: 0x06000E8A RID: 3722 RVA: 0x000543C6 File Offset: 0x000525C6
	public Vector2 printedSize
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText(false, true);
			}
			return this.mCalculatedSize;
		}
	}

	// Token: 0x170001E8 RID: 488
	// (get) Token: 0x06000E8B RID: 3723 RVA: 0x000543DE File Offset: 0x000525DE
	public override Vector2 localSize
	{
		get
		{
			if (this.shouldBeProcessed)
			{
				this.ProcessText(false, true);
			}
			return base.localSize;
		}
	}

	// Token: 0x170001E9 RID: 489
	// (get) Token: 0x06000E8C RID: 3724 RVA: 0x000543F6 File Offset: 0x000525F6
	private bool isValid
	{
		get
		{
			return this.mFont != null || this.mTrueTypeFont != null;
		}
	}

	// Token: 0x170001EA RID: 490
	// (get) Token: 0x06000E8D RID: 3725 RVA: 0x00054414 File Offset: 0x00052614
	// (set) Token: 0x06000E8E RID: 3726 RVA: 0x0005441C File Offset: 0x0005261C
	public UILabel.Modifier modifier
	{
		get
		{
			return this.mModifier;
		}
		set
		{
			if (this.mModifier != value)
			{
				this.mModifier = value;
				this.MarkAsChanged();
				this.ProcessAndRequest();
			}
		}
	}

	// Token: 0x06000E8F RID: 3727 RVA: 0x0005443A File Offset: 0x0005263A
	protected override void OnInit()
	{
		base.OnInit();
		UILabel.mList.Add(this);
		this.SetActiveFont(this.trueTypeFont);
	}

	// Token: 0x06000E90 RID: 3728 RVA: 0x00054459 File Offset: 0x00052659
	protected override void OnDisable()
	{
		this.SetActiveFont(null);
		UILabel.mList.Remove(this);
		base.OnDisable();
	}

	// Token: 0x06000E91 RID: 3729 RVA: 0x00054474 File Offset: 0x00052674
	protected void SetActiveFont(Font fnt)
	{
		if (this.mActiveTTF != fnt)
		{
			Font font = this.mActiveTTF;
			int num;
			if (font != null && UILabel.mFontUsage.TryGetValue(font, out num))
			{
				num = Mathf.Max(0, --num);
				if (num == 0)
				{
					UILabel.mFontUsage.Remove(font);
				}
				else
				{
					UILabel.mFontUsage[font] = num;
				}
			}
			this.mActiveTTF = fnt;
			if (fnt != null)
			{
				int num2 = 0;
				UILabel.mFontUsage[fnt] = num2 + 1;
			}
		}
	}

	// Token: 0x170001EB RID: 491
	// (get) Token: 0x06000E92 RID: 3730 RVA: 0x000544FC File Offset: 0x000526FC
	public string printedText
	{
		get
		{
			if (!string.IsNullOrEmpty(this.mText))
			{
				if (this.mModifier == UILabel.Modifier.None)
				{
					return this.mText;
				}
				if (this.mModifier == UILabel.Modifier.ToLowercase)
				{
					return this.mText.ToLower();
				}
				if (this.mModifier == UILabel.Modifier.ToUppercase)
				{
					return this.mText.ToUpper();
				}
				if (this.mModifier == UILabel.Modifier.Custom && this.customModifier != null)
				{
					return this.customModifier(this.mText);
				}
			}
			return this.mText;
		}
	}

	// Token: 0x06000E93 RID: 3731 RVA: 0x0005457C File Offset: 0x0005277C
	private static void OnFontChanged(Font font)
	{
		for (int i = 0; i < UILabel.mList.size; i++)
		{
			UILabel uilabel = UILabel.mList.buffer[i];
			if (uilabel != null)
			{
				Font trueTypeFont = uilabel.trueTypeFont;
				if (trueTypeFont == font)
				{
					trueTypeFont.RequestCharactersInTexture(uilabel.mText, uilabel.mFinalFontSize, uilabel.mFontStyle);
					uilabel.MarkAsChanged();
					if (uilabel.panel == null)
					{
						uilabel.CreatePanel();
					}
					if (UILabel.mTempDrawcalls == null)
					{
						UILabel.mTempDrawcalls = new BetterList<UIDrawCall>();
					}
					if (uilabel.drawCall != null && !UILabel.mTempDrawcalls.Contains(uilabel.drawCall))
					{
						UILabel.mTempDrawcalls.Add(uilabel.drawCall);
					}
				}
			}
		}
		if (UILabel.mTempDrawcalls != null)
		{
			int j = 0;
			int size = UILabel.mTempDrawcalls.size;
			while (j < size)
			{
				UIDrawCall uidrawCall = UILabel.mTempDrawcalls.buffer[j];
				if (uidrawCall.panel != null)
				{
					uidrawCall.panel.FillDrawCall(uidrawCall);
				}
				j++;
			}
			UILabel.mTempDrawcalls.Clear();
		}
	}

	// Token: 0x06000E94 RID: 3732 RVA: 0x00054697 File Offset: 0x00052897
	public override Vector3[] GetSides(Transform relativeTo)
	{
		if (this.shouldBeProcessed)
		{
			this.ProcessText(false, true);
		}
		return base.GetSides(relativeTo);
	}

	// Token: 0x06000E95 RID: 3733 RVA: 0x000546B0 File Offset: 0x000528B0
	protected override void UpgradeFrom265()
	{
		this.ProcessText(true, true);
		if (this.mShrinkToFit)
		{
			this.overflowMethod = UILabel.Overflow.ShrinkContent;
			this.mMaxLineCount = 0;
		}
		if (this.mMaxLineWidth != 0)
		{
			base.width = this.mMaxLineWidth;
			this.overflowMethod = ((this.mMaxLineCount > 0) ? UILabel.Overflow.ResizeHeight : UILabel.Overflow.ShrinkContent);
		}
		else
		{
			this.overflowMethod = UILabel.Overflow.ResizeFreely;
		}
		if (this.mMaxLineHeight != 0)
		{
			base.height = this.mMaxLineHeight;
		}
		if (this.mFont != null)
		{
			int defaultFontSize = this.defaultFontSize;
			if (base.height < defaultFontSize)
			{
				base.height = defaultFontSize;
			}
			this.fontSize = defaultFontSize;
		}
		this.mMaxLineWidth = 0;
		this.mMaxLineHeight = 0;
		this.mShrinkToFit = false;
		NGUITools.UpdateWidgetCollider(base.gameObject, true);
	}

	// Token: 0x06000E96 RID: 3734 RVA: 0x0005476C File Offset: 0x0005296C
	protected override void OnAnchor()
	{
		if (this.mOverflow == UILabel.Overflow.ResizeFreely)
		{
			if (base.isFullyAnchored)
			{
				this.mOverflow = UILabel.Overflow.ShrinkContent;
			}
		}
		else if (this.mOverflow == UILabel.Overflow.ResizeHeight && this.topAnchor.target != null && this.bottomAnchor.target != null)
		{
			this.mOverflow = UILabel.Overflow.ShrinkContent;
		}
		base.OnAnchor();
	}

	// Token: 0x06000E97 RID: 3735 RVA: 0x000547CF File Offset: 0x000529CF
	private void ProcessAndRequest()
	{
		if (this.ambigiousFont != null)
		{
			this.ProcessText(false, true);
		}
	}

	// Token: 0x06000E98 RID: 3736 RVA: 0x000547E7 File Offset: 0x000529E7
	protected override void OnEnable()
	{
		base.OnEnable();
		if (!UILabel.mTexRebuildAdded)
		{
			UILabel.mTexRebuildAdded = true;
			Font.textureRebuilt += UILabel.OnFontChanged;
		}
	}

	// Token: 0x06000E99 RID: 3737 RVA: 0x00054810 File Offset: 0x00052A10
	protected override void OnStart()
	{
		base.OnStart();
		if (this.mLineWidth > 0f)
		{
			this.mMaxLineWidth = Mathf.RoundToInt(this.mLineWidth);
			this.mLineWidth = 0f;
		}
		if (!this.mMultiline)
		{
			this.mMaxLineCount = 1;
			this.mMultiline = true;
		}
		this.mPremultiply = (this.material != null && this.material.shader != null && this.material.shader.name.Contains("Premultiplied"));
		this.ProcessAndRequest();
	}

	// Token: 0x06000E9A RID: 3738 RVA: 0x000548AC File Offset: 0x00052AAC
	public override void MarkAsChanged()
	{
		this.shouldBeProcessed = true;
		base.MarkAsChanged();
	}

	// Token: 0x06000E9B RID: 3739 RVA: 0x000548BC File Offset: 0x00052ABC
	public void ProcessText(bool legacyMode = false, bool full = true)
	{
		if (!this.isValid)
		{
			return;
		}
		this.mChanged = true;
		this.shouldBeProcessed = false;
		float num = this.mDrawRegion.z - this.mDrawRegion.x;
		float num2 = this.mDrawRegion.w - this.mDrawRegion.y;
		NGUIText.rectWidth = (legacyMode ? ((this.mMaxLineWidth != 0) ? this.mMaxLineWidth : 1000000) : base.width);
		NGUIText.rectHeight = (legacyMode ? ((this.mMaxLineHeight != 0) ? this.mMaxLineHeight : 1000000) : base.height);
		NGUIText.regionWidth = ((num != 1f) ? Mathf.RoundToInt((float)NGUIText.rectWidth * num) : NGUIText.rectWidth);
		NGUIText.regionHeight = ((num2 != 1f) ? Mathf.RoundToInt((float)NGUIText.rectHeight * num2) : NGUIText.rectHeight);
		this.mFinalFontSize = Mathf.Abs(legacyMode ? Mathf.RoundToInt(base.cachedTransform.localScale.x) : this.defaultFontSize);
		this.mScale = 1f;
		if (NGUIText.regionWidth < 1 || NGUIText.regionHeight < 0)
		{
			this.mProcessedText = "";
			return;
		}
		if (this.trueTypeFont != null && this.keepCrisp)
		{
			UIRoot root = base.root;
			if (root != null)
			{
				this.mDensity = ((root != null) ? root.pixelSizeAdjustment : 1f);
			}
		}
		else
		{
			this.mDensity = 1f;
		}
		if (full)
		{
			this.UpdateNGUIText();
		}
		if (this.mOverflow == UILabel.Overflow.ResizeFreely)
		{
			if (this.mOverflowWidth > 0)
			{
				NGUIText.rectWidth = this.mOverflowWidth;
				NGUIText.regionWidth = this.mOverflowWidth;
			}
			else
			{
				NGUIText.rectWidth = 1000000;
				NGUIText.regionWidth = 1000000;
			}
			if (this.mOverflowHeight > 0)
			{
				NGUIText.rectHeight = this.mOverflowHeight;
				NGUIText.regionHeight = this.mOverflowHeight;
			}
			else
			{
				NGUIText.rectHeight = 1000000;
				NGUIText.regionHeight = 1000000;
			}
		}
		else if (this.mOverflow == UILabel.Overflow.ResizeFreely || this.mOverflow == UILabel.Overflow.ResizeHeight)
		{
			NGUIText.rectHeight = 1000000;
			NGUIText.regionHeight = 1000000;
		}
		if (this.mFinalFontSize > 0)
		{
			bool keepCrisp = this.keepCrisp;
			for (int i = this.mFinalFontSize; i > 0; i--)
			{
				if (keepCrisp)
				{
					this.mFinalFontSize = i;
					NGUIText.fontSize = this.mFinalFontSize;
				}
				else
				{
					this.mScale = (float)i / (float)this.mFinalFontSize;
					if (this.bitmapFont != null)
					{
						NGUIText.fontScale = (float)this.mFontSize / (float)this.defaultFontSize * this.mScale;
					}
					else
					{
						NGUIText.fontScale = this.mScale;
					}
				}
				NGUIText.Update(false);
				bool flag = NGUIText.WrapText(this.printedText, out this.mProcessedText, false, false, this.mOverflow == UILabel.Overflow.ClampContent && this.mOverflowEllipsis);
				if (this.mOverflow == UILabel.Overflow.ShrinkContent && !flag)
				{
					if (--i <= 1)
					{
						break;
					}
				}
				else
				{
					if (this.mOverflow == UILabel.Overflow.ResizeFreely)
					{
						this.mCalculatedSize = NGUIText.CalculatePrintedSize(this.mProcessedText);
						if (!flag && this.mOverflowWidth > 0)
						{
							if (--i > 1)
							{
								goto IL_4A7;
							}
							break;
						}
						else
						{
							int num3 = Mathf.Max(this.minWidth, Mathf.RoundToInt(this.mCalculatedSize.x));
							if (num != 1f)
							{
								num3 = Mathf.RoundToInt((float)num3 / num);
							}
							int num4 = Mathf.Max(this.minHeight, Mathf.RoundToInt(this.mCalculatedSize.y));
							if (num2 != 1f)
							{
								num4 = Mathf.RoundToInt((float)num4 / num2);
							}
							if ((num3 & 1) == 1)
							{
								num3++;
							}
							if ((num4 & 1) == 1)
							{
								num4++;
							}
							if (this.mWidth != num3 || this.mHeight != num4)
							{
								this.mWidth = num3;
								this.mHeight = num4;
								if (this.onChange != null)
								{
									this.onChange();
								}
							}
						}
					}
					else if (this.mOverflow == UILabel.Overflow.ResizeHeight)
					{
						this.mCalculatedSize = NGUIText.CalculatePrintedSize(this.mProcessedText);
						int num5 = Mathf.Max(this.minHeight, Mathf.RoundToInt(this.mCalculatedSize.y));
						if (num2 != 1f)
						{
							num5 = Mathf.RoundToInt((float)num5 / num2);
						}
						if ((num5 & 1) == 1)
						{
							num5++;
						}
						if (this.mHeight != num5)
						{
							this.mHeight = num5;
							if (this.onChange != null)
							{
								this.onChange();
							}
						}
					}
					else
					{
						this.mCalculatedSize = NGUIText.CalculatePrintedSize(this.mProcessedText);
					}
					if (legacyMode)
					{
						base.width = Mathf.RoundToInt(this.mCalculatedSize.x);
						base.height = Mathf.RoundToInt(this.mCalculatedSize.y);
						base.cachedTransform.localScale = Vector3.one;
						break;
					}
					break;
				}
				IL_4A7:;
			}
		}
		else
		{
			base.cachedTransform.localScale = Vector3.one;
			this.mProcessedText = "";
			this.mScale = 1f;
		}
		if (full)
		{
			NGUIText.bitmapFont = null;
			NGUIText.dynamicFont = null;
		}
	}

	// Token: 0x06000E9C RID: 3740 RVA: 0x00054DB8 File Offset: 0x00052FB8
	public override void MakePixelPerfect()
	{
		if (!(this.ambigiousFont != null))
		{
			base.MakePixelPerfect();
			return;
		}
		Vector3 localPosition = base.cachedTransform.localPosition;
		localPosition.x = (float)Mathf.RoundToInt(localPosition.x);
		localPosition.y = (float)Mathf.RoundToInt(localPosition.y);
		localPosition.z = (float)Mathf.RoundToInt(localPosition.z);
		base.cachedTransform.localPosition = localPosition;
		base.cachedTransform.localScale = Vector3.one;
		if (this.mOverflow == UILabel.Overflow.ResizeFreely)
		{
			this.AssumeNaturalSize();
			return;
		}
		int width = base.width;
		int height = base.height;
		UILabel.Overflow overflow = this.mOverflow;
		if (overflow != UILabel.Overflow.ResizeHeight)
		{
			this.mWidth = 100000;
		}
		this.mHeight = 100000;
		this.mOverflow = UILabel.Overflow.ShrinkContent;
		this.ProcessText(false, true);
		this.mOverflow = overflow;
		int num = Mathf.RoundToInt(this.mCalculatedSize.x);
		int num2 = Mathf.RoundToInt(this.mCalculatedSize.y);
		num = Mathf.Max(num, base.minWidth);
		num2 = Mathf.Max(num2, base.minHeight);
		if ((num & 1) == 1)
		{
			num++;
		}
		if ((num2 & 1) == 1)
		{
			num2++;
		}
		this.mWidth = Mathf.Max(width, num);
		this.mHeight = Mathf.Max(height, num2);
		this.MarkAsChanged();
	}

	// Token: 0x06000E9D RID: 3741 RVA: 0x00054F14 File Offset: 0x00053114
	public void AssumeNaturalSize()
	{
		if (this.ambigiousFont != null)
		{
			this.mWidth = 100000;
			this.mHeight = 100000;
			this.ProcessText(false, true);
			this.mWidth = Mathf.RoundToInt(this.mCalculatedSize.x);
			this.mHeight = Mathf.RoundToInt(this.mCalculatedSize.y);
			if ((this.mWidth & 1) == 1)
			{
				this.mWidth++;
			}
			if ((this.mHeight & 1) == 1)
			{
				this.mHeight++;
			}
			this.MarkAsChanged();
		}
	}

	// Token: 0x06000E9E RID: 3742 RVA: 0x00054FB4 File Offset: 0x000531B4
	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int GetCharacterIndex(Vector3 worldPos)
	{
		return this.GetCharacterIndexAtPosition(worldPos, false);
	}

	// Token: 0x06000E9F RID: 3743 RVA: 0x00054FBE File Offset: 0x000531BE
	[Obsolete("Use UILabel.GetCharacterAtPosition instead")]
	public int GetCharacterIndex(Vector2 localPos)
	{
		return this.GetCharacterIndexAtPosition(localPos, false);
	}

	// Token: 0x06000EA0 RID: 3744 RVA: 0x00054FC8 File Offset: 0x000531C8
	public int GetCharacterIndexAtPosition(Vector3 worldPos, bool precise)
	{
		Vector2 localPos = base.cachedTransform.InverseTransformPoint(worldPos);
		return this.GetCharacterIndexAtPosition(localPos, precise);
	}

	// Token: 0x06000EA1 RID: 3745 RVA: 0x00054FF0 File Offset: 0x000531F0
	public int GetCharacterIndexAtPosition(Vector2 localPos, bool precise)
	{
		if (this.isValid)
		{
			string processedText = this.processedText;
			if (string.IsNullOrEmpty(processedText))
			{
				return 0;
			}
			this.UpdateNGUIText();
			if (precise)
			{
				NGUIText.PrintExactCharacterPositions(processedText, UILabel.mTempVerts, UILabel.mTempIndices);
			}
			else
			{
				NGUIText.PrintApproximateCharacterPositions(processedText, UILabel.mTempVerts, UILabel.mTempIndices);
			}
			if (UILabel.mTempVerts.Count > 0)
			{
				this.ApplyOffset(UILabel.mTempVerts, 0);
				int result = precise ? NGUIText.GetExactCharacterIndex(UILabel.mTempVerts, UILabel.mTempIndices, localPos) : NGUIText.GetApproximateCharacterIndex(UILabel.mTempVerts, UILabel.mTempIndices, localPos);
				UILabel.mTempVerts.Clear();
				UILabel.mTempIndices.Clear();
				NGUIText.bitmapFont = null;
				NGUIText.dynamicFont = null;
				return result;
			}
			NGUIText.bitmapFont = null;
			NGUIText.dynamicFont = null;
		}
		return 0;
	}

	// Token: 0x06000EA2 RID: 3746 RVA: 0x000550B4 File Offset: 0x000532B4
	public string GetWordAtPosition(Vector3 worldPos)
	{
		int characterIndexAtPosition = this.GetCharacterIndexAtPosition(worldPos, true);
		return this.GetWordAtCharacterIndex(characterIndexAtPosition);
	}

	// Token: 0x06000EA3 RID: 3747 RVA: 0x000550D4 File Offset: 0x000532D4
	public string GetWordAtPosition(Vector2 localPos)
	{
		int characterIndexAtPosition = this.GetCharacterIndexAtPosition(localPos, true);
		return this.GetWordAtCharacterIndex(characterIndexAtPosition);
	}

	// Token: 0x06000EA4 RID: 3748 RVA: 0x000550F4 File Offset: 0x000532F4
	public string GetWordAtCharacterIndex(int characterIndex)
	{
		string printedText = this.printedText;
		if (characterIndex != -1 && characterIndex < printedText.Length)
		{
			int num = printedText.LastIndexOfAny(new char[]
			{
				' ',
				'\n'
			}, characterIndex) + 1;
			int num2 = printedText.IndexOfAny(new char[]
			{
				' ',
				'\n',
				',',
				'.'
			}, characterIndex);
			if (num2 == -1)
			{
				num2 = printedText.Length;
			}
			if (num != num2)
			{
				int num3 = num2 - num;
				if (num3 > 0)
				{
					return NGUIText.StripSymbols(printedText.Substring(num, num3));
				}
			}
		}
		return null;
	}

	// Token: 0x06000EA5 RID: 3749 RVA: 0x0005516E File Offset: 0x0005336E
	public string GetUrlAtPosition(Vector3 worldPos)
	{
		return this.GetUrlAtCharacterIndex(this.GetCharacterIndexAtPosition(worldPos, true));
	}

	// Token: 0x06000EA6 RID: 3750 RVA: 0x0005517E File Offset: 0x0005337E
	public string GetUrlAtPosition(Vector2 localPos)
	{
		return this.GetUrlAtCharacterIndex(this.GetCharacterIndexAtPosition(localPos, true));
	}

	// Token: 0x06000EA7 RID: 3751 RVA: 0x00055190 File Offset: 0x00053390
	public string GetUrlAtCharacterIndex(int characterIndex)
	{
		string printedText = this.printedText;
		if (characterIndex != -1 && characterIndex < printedText.Length - 6)
		{
			int num;
			if (printedText[characterIndex] == '[' && printedText[characterIndex + 1] == 'u' && printedText[characterIndex + 2] == 'r' && printedText[characterIndex + 3] == 'l' && printedText[characterIndex + 4] == '=')
			{
				num = characterIndex;
			}
			else
			{
				num = printedText.LastIndexOf("[url=", characterIndex);
			}
			if (num == -1)
			{
				return null;
			}
			num += 5;
			int num2 = printedText.IndexOf("]", num);
			if (num2 == -1)
			{
				return null;
			}
			int num3 = printedText.IndexOf("[/url]", num2);
			if (num3 == -1 || characterIndex <= num3)
			{
				return printedText.Substring(num, num2 - num);
			}
		}
		return null;
	}

	// Token: 0x06000EA8 RID: 3752 RVA: 0x00055248 File Offset: 0x00053448
	public int GetCharacterIndex(int currentIndex, KeyCode key)
	{
		if (this.isValid)
		{
			string processedText = this.processedText;
			if (string.IsNullOrEmpty(processedText))
			{
				return 0;
			}
			int defaultFontSize = this.defaultFontSize;
			this.UpdateNGUIText();
			NGUIText.PrintApproximateCharacterPositions(processedText, UILabel.mTempVerts, UILabel.mTempIndices);
			if (UILabel.mTempVerts.Count > 0)
			{
				this.ApplyOffset(UILabel.mTempVerts, 0);
				int i = 0;
				int count = UILabel.mTempIndices.Count;
				while (i < count)
				{
					if (UILabel.mTempIndices[i] == currentIndex)
					{
						Vector2 pos = UILabel.mTempVerts[i];
						if (key == KeyCode.UpArrow)
						{
							pos.y += (float)defaultFontSize + this.effectiveSpacingY;
						}
						else if (key == KeyCode.DownArrow)
						{
							pos.y -= (float)defaultFontSize + this.effectiveSpacingY;
						}
						else if (key == KeyCode.Home)
						{
							pos.x -= 1000f;
						}
						else if (key == KeyCode.End)
						{
							pos.x += 1000f;
						}
						int approximateCharacterIndex = NGUIText.GetApproximateCharacterIndex(UILabel.mTempVerts, UILabel.mTempIndices, pos);
						if (approximateCharacterIndex != currentIndex)
						{
							UILabel.mTempVerts.Clear();
							UILabel.mTempIndices.Clear();
							return approximateCharacterIndex;
						}
						break;
					}
					else
					{
						i++;
					}
				}
				UILabel.mTempVerts.Clear();
				UILabel.mTempIndices.Clear();
			}
			NGUIText.bitmapFont = null;
			NGUIText.dynamicFont = null;
			if (key == KeyCode.UpArrow || key == KeyCode.Home)
			{
				return 0;
			}
			if (key == KeyCode.DownArrow || key == KeyCode.End)
			{
				return processedText.Length;
			}
		}
		return currentIndex;
	}

	// Token: 0x06000EA9 RID: 3753 RVA: 0x000553D4 File Offset: 0x000535D4
	public void PrintOverlay(int start, int end, UIGeometry caret, UIGeometry highlight, Color caretColor, Color highlightColor)
	{
		if (caret != null)
		{
			caret.Clear();
		}
		if (highlight != null)
		{
			highlight.Clear();
		}
		if (!this.isValid)
		{
			return;
		}
		string processedText = this.processedText;
		this.UpdateNGUIText();
		int count = caret.verts.Count;
		Vector2 item = new Vector2(0.5f, 0.5f);
		float finalAlpha = this.finalAlpha;
		if (highlight != null && start != end)
		{
			int count2 = highlight.verts.Count;
			NGUIText.PrintCaretAndSelection(processedText, start, end, caret.verts, highlight.verts);
			if (highlight.verts.Count > count2)
			{
				this.ApplyOffset(highlight.verts, count2);
				Color item2 = new Color(highlightColor.r, highlightColor.g, highlightColor.b, highlightColor.a * finalAlpha);
				int i = count2;
				int count3 = highlight.verts.Count;
				while (i < count3)
				{
					highlight.uvs.Add(item);
					highlight.cols.Add(item2);
					i++;
				}
			}
		}
		else
		{
			NGUIText.PrintCaretAndSelection(processedText, start, end, caret.verts, null);
		}
		this.ApplyOffset(caret.verts, count);
		Color item3 = new Color(caretColor.r, caretColor.g, caretColor.b, caretColor.a * finalAlpha);
		int j = count;
		int count4 = caret.verts.Count;
		while (j < count4)
		{
			caret.uvs.Add(item);
			caret.cols.Add(item3);
			j++;
		}
		NGUIText.bitmapFont = null;
		NGUIText.dynamicFont = null;
	}

	// Token: 0x170001EC RID: 492
	// (get) Token: 0x06000EAA RID: 3754 RVA: 0x0005556C File Offset: 0x0005376C
	private bool premultipliedAlphaShader
	{
		get
		{
			INGUIFont bitmapFont = this.bitmapFont;
			return bitmapFont != null && bitmapFont.premultipliedAlphaShader;
		}
	}

	// Token: 0x170001ED RID: 493
	// (get) Token: 0x06000EAB RID: 3755 RVA: 0x0005558C File Offset: 0x0005378C
	private bool packedFontShader
	{
		get
		{
			INGUIFont bitmapFont = this.bitmapFont;
			return bitmapFont != null && bitmapFont.packedFontShader;
		}
	}

	// Token: 0x06000EAC RID: 3756 RVA: 0x000555AC File Offset: 0x000537AC
	public override void OnFill(List<Vector3> verts, List<Vector2> uvs, List<Color> cols)
	{
		if (!this.isValid)
		{
			return;
		}
		int num = verts.Count;
		Color color = base.color;
		color.a = this.finalAlpha;
		if (this.premultipliedAlphaShader)
		{
			color = NGUITools.ApplyPMA(color);
		}
		string processedText = this.processedText;
		int count = verts.Count;
		this.UpdateNGUIText();
		NGUIText.tint = color;
		NGUIText.Print(processedText, verts, uvs, cols);
		NGUIText.bitmapFont = null;
		NGUIText.dynamicFont = null;
		Vector2 vector = this.ApplyOffset(verts, count);
		if (this.packedFontShader)
		{
			return;
		}
		if (this.effectStyle != UILabel.Effect.None)
		{
			int count2 = verts.Count;
			vector.x = this.mEffectDistance.x;
			vector.y = this.mEffectDistance.y;
			this.ApplyShadow(verts, uvs, cols, num, count2, vector.x, -vector.y);
			if (this.effectStyle == UILabel.Effect.Outline || this.effectStyle == UILabel.Effect.Outline8)
			{
				num = count2;
				count2 = verts.Count;
				this.ApplyShadow(verts, uvs, cols, num, count2, -vector.x, vector.y);
				num = count2;
				count2 = verts.Count;
				this.ApplyShadow(verts, uvs, cols, num, count2, vector.x, vector.y);
				num = count2;
				count2 = verts.Count;
				this.ApplyShadow(verts, uvs, cols, num, count2, -vector.x, -vector.y);
				if (this.effectStyle == UILabel.Effect.Outline8)
				{
					num = count2;
					count2 = verts.Count;
					this.ApplyShadow(verts, uvs, cols, num, count2, -vector.x, 0f);
					num = count2;
					count2 = verts.Count;
					this.ApplyShadow(verts, uvs, cols, num, count2, vector.x, 0f);
					num = count2;
					count2 = verts.Count;
					this.ApplyShadow(verts, uvs, cols, num, count2, 0f, vector.y);
					num = count2;
					count2 = verts.Count;
					this.ApplyShadow(verts, uvs, cols, num, count2, 0f, -vector.y);
				}
			}
		}
		if (NGUIText.symbolStyle == NGUIText.SymbolStyle.NoOutline)
		{
			int i = 0;
			int count3 = cols.Count;
			while (i < count3)
			{
				if (cols[i].r == -1f)
				{
					cols[i] = Color.white;
				}
				i++;
			}
		}
		if (this.onPostFill != null)
		{
			this.onPostFill(this, num, verts, uvs, cols);
		}
	}

	// Token: 0x06000EAD RID: 3757 RVA: 0x000557EC File Offset: 0x000539EC
	public Vector2 ApplyOffset(List<Vector3> verts, int start)
	{
		Vector2 pivotOffset = base.pivotOffset;
		float num = Mathf.Lerp(0f, (float)(-(float)this.mWidth), pivotOffset.x);
		float num2 = Mathf.Lerp((float)this.mHeight, 0f, pivotOffset.y) + Mathf.Lerp(this.mCalculatedSize.y - (float)this.mHeight, 0f, pivotOffset.y);
		num = Mathf.Round(num);
		num2 = Mathf.Round(num2);
		int i = start;
		int count = verts.Count;
		while (i < count)
		{
			Vector3 value = verts[i];
			value.x += num;
			value.y += num2;
			verts[i] = value;
			i++;
		}
		return new Vector2(num, num2);
	}

	// Token: 0x06000EAE RID: 3758 RVA: 0x000558B0 File Offset: 0x00053AB0
	public void ApplyShadow(List<Vector3> verts, List<Vector2> uvs, List<Color> cols, int start, int end, float x, float y)
	{
		Color color = this.mEffectColor;
		color.a *= this.finalAlpha;
		if (this.premultipliedAlphaShader)
		{
			color = NGUITools.ApplyPMA(color);
		}
		Color value = color;
		for (int i = start; i < end; i++)
		{
			verts.Add(verts[i]);
			uvs.Add(uvs[i]);
			cols.Add(cols[i]);
			Vector3 value2 = verts[i];
			value2.x += x;
			value2.y += y;
			verts[i] = value2;
			Color color2 = cols[i];
			if (color2.a == 1f)
			{
				cols[i] = value;
			}
			else
			{
				Color value3 = color;
				value3.a = color2.a * color.a;
				cols[i] = value3;
			}
		}
	}

	// Token: 0x06000EAF RID: 3759 RVA: 0x0005598D File Offset: 0x00053B8D
	public int CalculateOffsetToFit(string text)
	{
		this.UpdateNGUIText();
		NGUIText.encoding = false;
		NGUIText.symbolStyle = NGUIText.SymbolStyle.None;
		int result = NGUIText.CalculateOffsetToFit(text);
		NGUIText.bitmapFont = null;
		NGUIText.dynamicFont = null;
		return result;
	}

	// Token: 0x06000EB0 RID: 3760 RVA: 0x000559B4 File Offset: 0x00053BB4
	public void SetCurrentProgress()
	{
		if (UIProgressBar.current != null)
		{
			this.text = UIProgressBar.current.value.ToString("F");
		}
	}

	// Token: 0x06000EB1 RID: 3761 RVA: 0x000559EC File Offset: 0x00053BEC
	public void SetCurrentPercent()
	{
		if (UIProgressBar.current != null)
		{
			this.text = Mathf.RoundToInt(UIProgressBar.current.value * 100f).ToString() + "%";
		}
	}

	// Token: 0x06000EB2 RID: 3762 RVA: 0x00055A33 File Offset: 0x00053C33
	public void SetCurrentSelection()
	{
		if (UIPopupList.current != null)
		{
			this.text = (UIPopupList.current.isLocalized ? Localization.Get(UIPopupList.current.value, true) : UIPopupList.current.value);
		}
	}

	// Token: 0x06000EB3 RID: 3763 RVA: 0x00055A70 File Offset: 0x00053C70
	public bool Wrap(string text, out string final)
	{
		return this.Wrap(text, out final, 1000000);
	}

	// Token: 0x06000EB4 RID: 3764 RVA: 0x00055A7F File Offset: 0x00053C7F
	public bool Wrap(string text, out string final, int height)
	{
		this.UpdateNGUIText();
		NGUIText.rectHeight = height;
		NGUIText.regionHeight = height;
		bool result = NGUIText.WrapText(text, out final, false);
		NGUIText.bitmapFont = null;
		NGUIText.dynamicFont = null;
		return result;
	}

	// Token: 0x06000EB5 RID: 3765 RVA: 0x00055AA8 File Offset: 0x00053CA8
	public void UpdateNGUIText()
	{
		Font trueTypeFont = this.trueTypeFont;
		bool flag = trueTypeFont != null;
		NGUIText.fontSize = this.mFinalFontSize;
		NGUIText.fontStyle = this.mFontStyle;
		NGUIText.rectWidth = this.mWidth;
		NGUIText.rectHeight = this.mHeight;
		NGUIText.regionWidth = Mathf.RoundToInt((float)this.mWidth * (this.mDrawRegion.z - this.mDrawRegion.x));
		NGUIText.regionHeight = Mathf.RoundToInt((float)this.mHeight * (this.mDrawRegion.w - this.mDrawRegion.y));
		NGUIText.gradient = (this.mApplyGradient && !this.packedFontShader);
		NGUIText.gradientTop = this.mGradientTop;
		NGUIText.gradientBottom = this.mGradientBottom;
		NGUIText.encoding = this.mEncoding;
		NGUIText.premultiply = this.mPremultiply;
		NGUIText.symbolStyle = this.mSymbols;
		NGUIText.maxLines = this.mMaxLineCount;
		NGUIText.spacingX = this.effectiveSpacingX;
		NGUIText.spacingY = this.effectiveSpacingY;
		INGUIFont inguifont = this.bitmapFont;
		if (flag)
		{
			NGUIText.fontScale = this.mScale;
		}
		else if (inguifont != null)
		{
			inguifont = inguifont.finalFont;
			NGUIText.fontScale = (float)this.mFontSize / (float)inguifont.defaultSize * this.mScale;
		}
		else
		{
			NGUIText.fontScale = this.mScale;
		}
		if (inguifont != null)
		{
			if (trueTypeFont != null)
			{
				NGUIText.dynamicFont = trueTypeFont;
				NGUIText.bitmapFont = null;
			}
			else
			{
				NGUIText.dynamicFont = null;
				NGUIText.bitmapFont = inguifont;
			}
		}
		else
		{
			NGUIText.dynamicFont = trueTypeFont;
			NGUIText.bitmapFont = null;
		}
		if (flag && this.keepCrisp)
		{
			UIRoot root = base.root;
			if (root != null)
			{
				NGUIText.pixelDensity = ((root != null) ? root.pixelSizeAdjustment : 1f);
			}
		}
		else
		{
			NGUIText.pixelDensity = 1f;
		}
		if (this.mDensity != NGUIText.pixelDensity)
		{
			this.ProcessText(false, false);
			NGUIText.rectWidth = this.mWidth;
			NGUIText.rectHeight = this.mHeight;
			NGUIText.regionWidth = Mathf.RoundToInt((float)this.mWidth * (this.mDrawRegion.z - this.mDrawRegion.x));
			NGUIText.regionHeight = Mathf.RoundToInt((float)this.mHeight * (this.mDrawRegion.w - this.mDrawRegion.y));
		}
		if (this.alignment == NGUIText.Alignment.Automatic)
		{
			UIWidget.Pivot pivot = base.pivot;
			if (pivot == UIWidget.Pivot.Left || pivot == UIWidget.Pivot.TopLeft || pivot == UIWidget.Pivot.BottomLeft)
			{
				NGUIText.alignment = NGUIText.Alignment.Left;
			}
			else if (pivot == UIWidget.Pivot.Right || pivot == UIWidget.Pivot.TopRight || pivot == UIWidget.Pivot.BottomRight)
			{
				NGUIText.alignment = NGUIText.Alignment.Right;
			}
			else
			{
				NGUIText.alignment = NGUIText.Alignment.Center;
			}
		}
		else
		{
			NGUIText.alignment = this.alignment;
		}
		NGUIText.Update();
	}

	// Token: 0x06000EB6 RID: 3766 RVA: 0x00055D3B File Offset: 0x00053F3B
	private void OnApplicationPause(bool paused)
	{
		if (!paused && this.mTrueTypeFont != null)
		{
			this.Invalidate(false);
		}
	}

	// Token: 0x04000AB8 RID: 2744
	public UILabel.Crispness keepCrispWhenShrunk = UILabel.Crispness.OnDesktop;

	// Token: 0x04000AB9 RID: 2745
	[HideInInspector]
	[SerializeField]
	private Font mTrueTypeFont;

	// Token: 0x04000ABA RID: 2746
	[HideInInspector]
	[SerializeField]
	private UnityEngine.Object mFont;

	// Token: 0x04000ABB RID: 2747
	[Multiline(6)]
	[HideInInspector]
	[SerializeField]
	private string mText = "";

	// Token: 0x04000ABC RID: 2748
	[HideInInspector]
	[SerializeField]
	private int mFontSize = 16;

	// Token: 0x04000ABD RID: 2749
	[HideInInspector]
	[SerializeField]
	private FontStyle mFontStyle;

	// Token: 0x04000ABE RID: 2750
	[HideInInspector]
	[SerializeField]
	private NGUIText.Alignment mAlignment;

	// Token: 0x04000ABF RID: 2751
	[HideInInspector]
	[SerializeField]
	private bool mEncoding = true;

	// Token: 0x04000AC0 RID: 2752
	[HideInInspector]
	[SerializeField]
	private int mMaxLineCount;

	// Token: 0x04000AC1 RID: 2753
	[HideInInspector]
	[SerializeField]
	private UILabel.Effect mEffectStyle;

	// Token: 0x04000AC2 RID: 2754
	[HideInInspector]
	[SerializeField]
	private Color mEffectColor = Color.black;

	// Token: 0x04000AC3 RID: 2755
	[HideInInspector]
	[SerializeField]
	private NGUIText.SymbolStyle mSymbols = NGUIText.SymbolStyle.Normal;

	// Token: 0x04000AC4 RID: 2756
	[HideInInspector]
	[SerializeField]
	private Vector2 mEffectDistance = Vector2.one;

	// Token: 0x04000AC5 RID: 2757
	[HideInInspector]
	[SerializeField]
	private UILabel.Overflow mOverflow;

	// Token: 0x04000AC6 RID: 2758
	[HideInInspector]
	[SerializeField]
	private bool mApplyGradient;

	// Token: 0x04000AC7 RID: 2759
	[HideInInspector]
	[SerializeField]
	private Color mGradientTop = Color.white;

	// Token: 0x04000AC8 RID: 2760
	[HideInInspector]
	[SerializeField]
	private Color mGradientBottom = new Color(0.7f, 0.7f, 0.7f);

	// Token: 0x04000AC9 RID: 2761
	[HideInInspector]
	[SerializeField]
	private int mSpacingX;

	// Token: 0x04000ACA RID: 2762
	[HideInInspector]
	[SerializeField]
	private int mSpacingY;

	// Token: 0x04000ACB RID: 2763
	[HideInInspector]
	[SerializeField]
	private bool mUseFloatSpacing;

	// Token: 0x04000ACC RID: 2764
	[HideInInspector]
	[SerializeField]
	private float mFloatSpacingX;

	// Token: 0x04000ACD RID: 2765
	[HideInInspector]
	[SerializeField]
	private float mFloatSpacingY;

	// Token: 0x04000ACE RID: 2766
	[HideInInspector]
	[SerializeField]
	private bool mOverflowEllipsis;

	// Token: 0x04000ACF RID: 2767
	[HideInInspector]
	[SerializeField]
	private int mOverflowWidth;

	// Token: 0x04000AD0 RID: 2768
	[HideInInspector]
	[SerializeField]
	private int mOverflowHeight;

	// Token: 0x04000AD1 RID: 2769
	[HideInInspector]
	[SerializeField]
	private UILabel.Modifier mModifier;

	// Token: 0x04000AD2 RID: 2770
	[HideInInspector]
	[SerializeField]
	private bool mShrinkToFit;

	// Token: 0x04000AD3 RID: 2771
	[HideInInspector]
	[SerializeField]
	private int mMaxLineWidth;

	// Token: 0x04000AD4 RID: 2772
	[HideInInspector]
	[SerializeField]
	private int mMaxLineHeight;

	// Token: 0x04000AD5 RID: 2773
	[HideInInspector]
	[SerializeField]
	private float mLineWidth;

	// Token: 0x04000AD6 RID: 2774
	[HideInInspector]
	[SerializeField]
	private bool mMultiline = true;

	// Token: 0x04000AD7 RID: 2775
	[NonSerialized]
	private Font mActiveTTF;

	// Token: 0x04000AD8 RID: 2776
	[NonSerialized]
	private float mDensity = 1f;

	// Token: 0x04000AD9 RID: 2777
	[NonSerialized]
	private bool mShouldBeProcessed = true;

	// Token: 0x04000ADA RID: 2778
	[NonSerialized]
	private string mProcessedText;

	// Token: 0x04000ADB RID: 2779
	[NonSerialized]
	private bool mPremultiply;

	// Token: 0x04000ADC RID: 2780
	[NonSerialized]
	private Vector2 mCalculatedSize = Vector2.zero;

	// Token: 0x04000ADD RID: 2781
	[NonSerialized]
	private float mScale = 1f;

	// Token: 0x04000ADE RID: 2782
	[NonSerialized]
	private int mFinalFontSize;

	// Token: 0x04000ADF RID: 2783
	[NonSerialized]
	private int mLastWidth;

	// Token: 0x04000AE0 RID: 2784
	[NonSerialized]
	private int mLastHeight;

	// Token: 0x04000AE1 RID: 2785
	public UILabel.ModifierFunc customModifier;

	// Token: 0x04000AE2 RID: 2786
	private static BetterList<UILabel> mList = new BetterList<UILabel>();

	// Token: 0x04000AE3 RID: 2787
	private static Dictionary<Font, int> mFontUsage = new Dictionary<Font, int>();

	// Token: 0x04000AE4 RID: 2788
	[NonSerialized]
	private static BetterList<UIDrawCall> mTempDrawcalls;

	// Token: 0x04000AE5 RID: 2789
	private static bool mTexRebuildAdded = false;

	// Token: 0x04000AE6 RID: 2790
	private static List<Vector3> mTempVerts = new List<Vector3>();

	// Token: 0x04000AE7 RID: 2791
	private static List<int> mTempIndices = new List<int>();

	// Token: 0x020009A2 RID: 2466
	[DoNotObfuscateNGUI]
	public enum Effect
	{
		// Token: 0x04003DE1 RID: 15841
		None,
		// Token: 0x04003DE2 RID: 15842
		Shadow,
		// Token: 0x04003DE3 RID: 15843
		Outline,
		// Token: 0x04003DE4 RID: 15844
		Outline8
	}

	// Token: 0x020009A3 RID: 2467
	[DoNotObfuscateNGUI]
	public enum Overflow
	{
		// Token: 0x04003DE6 RID: 15846
		ShrinkContent,
		// Token: 0x04003DE7 RID: 15847
		ClampContent,
		// Token: 0x04003DE8 RID: 15848
		ResizeFreely,
		// Token: 0x04003DE9 RID: 15849
		ResizeHeight
	}

	// Token: 0x020009A4 RID: 2468
	[DoNotObfuscateNGUI]
	public enum Crispness
	{
		// Token: 0x04003DEB RID: 15851
		Never,
		// Token: 0x04003DEC RID: 15852
		OnDesktop,
		// Token: 0x04003DED RID: 15853
		Always
	}

	// Token: 0x020009A5 RID: 2469
	[DoNotObfuscateNGUI]
	public enum Modifier
	{
		// Token: 0x04003DEF RID: 15855
		None,
		// Token: 0x04003DF0 RID: 15856
		ToUppercase,
		// Token: 0x04003DF1 RID: 15857
		ToLowercase,
		// Token: 0x04003DF2 RID: 15858
		Custom = 255
	}

	// Token: 0x020009A6 RID: 2470
	// (Invoke) Token: 0x06003FB1 RID: 16305
	public delegate string ModifierFunc(string s);
}
