using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x02000238 RID: 568
[AddComponentMenu("NGUI/UI/Text List")]
public class UITextList : MonoBehaviour
{
	// Token: 0x1700022B RID: 555
	// (get) Token: 0x06000F81 RID: 3969 RVA: 0x0005B408 File Offset: 0x00059608
	protected BetterList<UITextList.Paragraph> paragraphs
	{
		get
		{
			if (this.mParagraphs == null && !UITextList.mHistory.TryGetValue(base.name, out this.mParagraphs))
			{
				this.mParagraphs = new BetterList<UITextList.Paragraph>();
				UITextList.mHistory.Add(base.name, this.mParagraphs);
			}
			return this.mParagraphs;
		}
	}

	// Token: 0x1700022C RID: 556
	// (get) Token: 0x06000F82 RID: 3970 RVA: 0x0005B45C File Offset: 0x0005965C
	public int paragraphCount
	{
		get
		{
			return this.paragraphs.size;
		}
	}

	// Token: 0x1700022D RID: 557
	// (get) Token: 0x06000F83 RID: 3971 RVA: 0x0005B469 File Offset: 0x00059669
	public bool isValid
	{
		get
		{
			return this.textLabel != null && this.textLabel.ambigiousFont != null;
		}
	}

	// Token: 0x1700022E RID: 558
	// (get) Token: 0x06000F84 RID: 3972 RVA: 0x0005B48C File Offset: 0x0005968C
	// (set) Token: 0x06000F85 RID: 3973 RVA: 0x0005B494 File Offset: 0x00059694
	public float scrollValue
	{
		get
		{
			return this.mScroll;
		}
		set
		{
			value = Mathf.Clamp01(value);
			if (this.isValid && this.mScroll != value)
			{
				if (this.scrollBar != null)
				{
					this.scrollBar.value = value;
					return;
				}
				this.mScroll = value;
				this.UpdateVisibleText();
			}
		}
	}

	// Token: 0x1700022F RID: 559
	// (get) Token: 0x06000F86 RID: 3974 RVA: 0x0005B4E2 File Offset: 0x000596E2
	protected float lineHeight
	{
		get
		{
			if (!(this.textLabel != null))
			{
				return 20f;
			}
			return (float)this.textLabel.fontSize + this.textLabel.effectiveSpacingY;
		}
	}

	// Token: 0x17000230 RID: 560
	// (get) Token: 0x06000F87 RID: 3975 RVA: 0x0005B510 File Offset: 0x00059710
	protected int scrollHeight
	{
		get
		{
			if (!this.isValid)
			{
				return 0;
			}
			int num = Mathf.FloorToInt((float)this.textLabel.height / this.lineHeight);
			return Mathf.Max(0, this.mTotalLines - num);
		}
	}

	// Token: 0x06000F88 RID: 3976 RVA: 0x0005B54E File Offset: 0x0005974E
	public void Clear()
	{
		this.paragraphs.Clear();
		this.UpdateVisibleText();
	}

	// Token: 0x06000F89 RID: 3977 RVA: 0x0005B564 File Offset: 0x00059764
	private void Start()
	{
		if (this.textLabel == null)
		{
			this.textLabel = base.GetComponentInChildren<UILabel>();
		}
		if (this.scrollBar != null)
		{
			EventDelegate.Add(this.scrollBar.onChange, new EventDelegate.Callback(this.OnScrollBar));
		}
		this.textLabel.overflowMethod = UILabel.Overflow.ClampContent;
		if (this.style == UITextList.Style.Chat)
		{
			this.textLabel.pivot = UIWidget.Pivot.BottomLeft;
			this.scrollValue = 1f;
			return;
		}
		this.textLabel.pivot = UIWidget.Pivot.TopLeft;
		this.scrollValue = 0f;
	}

	// Token: 0x06000F8A RID: 3978 RVA: 0x0005B5FA File Offset: 0x000597FA
	private void Update()
	{
		if (this.isValid && (this.textLabel.width != this.mLastWidth || this.textLabel.height != this.mLastHeight))
		{
			this.Rebuild();
		}
	}

	// Token: 0x06000F8B RID: 3979 RVA: 0x0005B630 File Offset: 0x00059830
	public void OnScroll(float val)
	{
		int scrollHeight = this.scrollHeight;
		if (scrollHeight != 0)
		{
			val *= this.lineHeight;
			this.scrollValue = this.mScroll - val / (float)scrollHeight;
		}
	}

	// Token: 0x06000F8C RID: 3980 RVA: 0x0005B664 File Offset: 0x00059864
	public void OnDrag(Vector2 delta)
	{
		int scrollHeight = this.scrollHeight;
		if (scrollHeight != 0)
		{
			float num = delta.y / this.lineHeight;
			this.scrollValue = this.mScroll + num / (float)scrollHeight;
		}
	}

	// Token: 0x06000F8D RID: 3981 RVA: 0x0005B69A File Offset: 0x0005989A
	private void OnScrollBar()
	{
		this.mScroll = UIProgressBar.current.value;
		this.UpdateVisibleText();
	}

	// Token: 0x06000F8E RID: 3982 RVA: 0x0005B6B2 File Offset: 0x000598B2
	public void Add(string text)
	{
		this.Add(text, true);
	}

	// Token: 0x06000F8F RID: 3983 RVA: 0x0005B6BC File Offset: 0x000598BC
	protected void Add(string text, bool updateVisible)
	{
		UITextList.Paragraph paragraph;
		if (this.paragraphs.size < this.paragraphHistory)
		{
			paragraph = new UITextList.Paragraph();
		}
		else
		{
			paragraph = this.mParagraphs.buffer[0];
			this.mParagraphs.RemoveAt(0);
		}
		paragraph.text = text;
		this.mParagraphs.Add(paragraph);
		this.Rebuild();
	}

	// Token: 0x06000F90 RID: 3984 RVA: 0x0005B71C File Offset: 0x0005991C
	protected void Rebuild()
	{
		if (this.isValid)
		{
			this.mLastWidth = this.textLabel.width;
			this.mLastHeight = this.textLabel.height;
			this.textLabel.UpdateNGUIText();
			NGUIText.rectHeight = 1000000;
			NGUIText.regionHeight = 1000000;
			this.mTotalLines = 0;
			for (int i = 0; i < this.paragraphs.size; i++)
			{
				UITextList.Paragraph paragraph = this.mParagraphs.buffer[i];
				string text;
				NGUIText.WrapText(paragraph.text, out text, false, true, false);
				paragraph.lines = text.Split('\n', StringSplitOptions.None);
				this.mTotalLines += paragraph.lines.Length;
			}
			this.mTotalLines = 0;
			int j = 0;
			int size = this.mParagraphs.size;
			while (j < size)
			{
				this.mTotalLines += this.mParagraphs.buffer[j].lines.Length;
				j++;
			}
			if (this.scrollBar != null)
			{
				UIScrollBar uiscrollBar = this.scrollBar as UIScrollBar;
				if (uiscrollBar != null)
				{
					uiscrollBar.barSize = ((this.mTotalLines == 0) ? 1f : (1f - (float)this.scrollHeight / (float)this.mTotalLines));
				}
			}
			this.UpdateVisibleText();
		}
	}

	// Token: 0x06000F91 RID: 3985 RVA: 0x0005B870 File Offset: 0x00059A70
	protected void UpdateVisibleText()
	{
		if (this.isValid)
		{
			if (this.mTotalLines == 0)
			{
				this.textLabel.text = "";
				return;
			}
			int num = Mathf.FloorToInt((float)this.textLabel.height / this.lineHeight);
			int num2 = Mathf.Max(0, this.mTotalLines - num);
			int num3 = Mathf.RoundToInt(this.mScroll * (float)num2);
			if (num3 < 0)
			{
				num3 = 0;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num4 = 0;
			int size = this.paragraphs.size;
			while (num > 0 && num4 < size)
			{
				UITextList.Paragraph paragraph = this.mParagraphs.buffer[num4];
				int num5 = 0;
				int num6 = paragraph.lines.Length;
				while (num > 0 && num5 < num6)
				{
					string value = paragraph.lines[num5];
					if (num3 > 0)
					{
						num3--;
					}
					else
					{
						if (stringBuilder.Length > 0)
						{
							stringBuilder.Append("\n");
						}
						stringBuilder.Append(value);
						num--;
					}
					num5++;
				}
				num4++;
			}
			this.textLabel.text = stringBuilder.ToString();
		}
	}

	// Token: 0x04000B5C RID: 2908
	public UILabel textLabel;

	// Token: 0x04000B5D RID: 2909
	public UIProgressBar scrollBar;

	// Token: 0x04000B5E RID: 2910
	public UITextList.Style style;

	// Token: 0x04000B5F RID: 2911
	public int paragraphHistory = 100;

	// Token: 0x04000B60 RID: 2912
	protected char[] mSeparator = new char[]
	{
		'\n'
	};

	// Token: 0x04000B61 RID: 2913
	protected float mScroll;

	// Token: 0x04000B62 RID: 2914
	protected int mTotalLines;

	// Token: 0x04000B63 RID: 2915
	protected int mLastWidth;

	// Token: 0x04000B64 RID: 2916
	protected int mLastHeight;

	// Token: 0x04000B65 RID: 2917
	private BetterList<UITextList.Paragraph> mParagraphs;

	// Token: 0x04000B66 RID: 2918
	private static Dictionary<string, BetterList<UITextList.Paragraph>> mHistory = new Dictionary<string, BetterList<UITextList.Paragraph>>();

	// Token: 0x020009B4 RID: 2484
	[DoNotObfuscateNGUI]
	public enum Style
	{
		// Token: 0x04003E13 RID: 15891
		Text,
		// Token: 0x04003E14 RID: 15892
		Chat
	}

	// Token: 0x020009B5 RID: 2485
	protected class Paragraph
	{
		// Token: 0x04003E15 RID: 15893
		public string text;

		// Token: 0x04003E16 RID: 15894
		public string[] lines;
	}
}
