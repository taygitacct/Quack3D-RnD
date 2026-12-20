using System;
using UnityEngine;

// Token: 0x02000669 RID: 1641
public class UIEmotesSectionButton : MonoBehaviour
{
	// Token: 0x06002C13 RID: 11283 RVA: 0x00118196 File Offset: 0x00116396
	public void HighlightMe()
	{
		if (!this.ButtonCheck())
		{
			return;
		}
		this.button.defaultColor = new Color(1f, 1f, 1f, 1f);
		this.button.UpdateColor(true);
	}

	// Token: 0x06002C14 RID: 11284 RVA: 0x001181D1 File Offset: 0x001163D1
	public void HighlightEnd()
	{
		if (!this.ButtonCheck())
		{
			return;
		}
		this.button.defaultColor = new Color(1f, 1f, 1f, 0f);
		this.button.UpdateColor(true);
	}

	// Token: 0x06002C15 RID: 11285 RVA: 0x0011820C File Offset: 0x0011640C
	public bool ButtonCheck()
	{
		if (this.button == null)
		{
			this.button = base.GetComponent<UIButton>();
		}
		return this.button != null;
	}

	// Token: 0x040029EE RID: 10734
	public UIEmotesSection targetEmotesSection;

	// Token: 0x040029EF RID: 10735
	public UIButton button;
}
