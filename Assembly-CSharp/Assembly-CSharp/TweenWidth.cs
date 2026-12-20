using System;
using UnityEngine;

// Token: 0x0200021E RID: 542
[RequireComponent(typeof(UIWidget))]
[AddComponentMenu("NGUI/Tween/Tween Width")]
public class TweenWidth : UITweener
{
	// Token: 0x17000131 RID: 305
	// (get) Token: 0x06000C9C RID: 3228 RVA: 0x00048CF6 File Offset: 0x00046EF6
	public UIWidget cachedWidget
	{
		get
		{
			if (this.mWidget == null)
			{
				this.mWidget = base.GetComponent<UIWidget>();
			}
			return this.mWidget;
		}
	}

	// Token: 0x17000132 RID: 306
	// (get) Token: 0x06000C9D RID: 3229 RVA: 0x00048D18 File Offset: 0x00046F18
	// (set) Token: 0x06000C9E RID: 3230 RVA: 0x00048D20 File Offset: 0x00046F20
	[Obsolete("Use 'value' instead")]
	public int width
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

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x06000C9F RID: 3231 RVA: 0x00048D29 File Offset: 0x00046F29
	// (set) Token: 0x06000CA0 RID: 3232 RVA: 0x00048D36 File Offset: 0x00046F36
	public int value
	{
		get
		{
			return this.cachedWidget.width;
		}
		set
		{
			this.cachedWidget.width = value;
		}
	}

	// Token: 0x06000CA1 RID: 3233 RVA: 0x00048D44 File Offset: 0x00046F44
	protected override void OnUpdate(float factor, bool isFinished)
	{
		this.value = Mathf.RoundToInt((float)this.from * (1f - factor) + (float)this.to * factor);
		if (this.updateTable)
		{
			if (this.mTable == null)
			{
				this.mTable = NGUITools.FindInParents<UITable>(base.gameObject);
				if (this.mTable == null)
				{
					this.updateTable = false;
					return;
				}
			}
			this.mTable.repositionNow = true;
		}
	}

	// Token: 0x06000CA2 RID: 3234 RVA: 0x00048DC0 File Offset: 0x00046FC0
	public static TweenWidth Begin(UIWidget widget, float duration, int width)
	{
		TweenWidth tweenWidth = UITweener.Begin<TweenWidth>(widget.gameObject, duration, 0f);
		tweenWidth.from = widget.width;
		tweenWidth.to = width;
		if (duration <= 0f)
		{
			tweenWidth.Sample(1f, true);
			tweenWidth.enabled = false;
		}
		return tweenWidth;
	}

	// Token: 0x06000CA3 RID: 3235 RVA: 0x00048E0E File Offset: 0x0004700E
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000CA4 RID: 3236 RVA: 0x00048E1C File Offset: 0x0004701C
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x06000CA5 RID: 3237 RVA: 0x00048E2A File Offset: 0x0004702A
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x06000CA6 RID: 3238 RVA: 0x00048E38 File Offset: 0x00047038
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x040009AD RID: 2477
	public int from = 100;

	// Token: 0x040009AE RID: 2478
	public int to = 100;

	// Token: 0x040009AF RID: 2479
	public bool updateTable;

	// Token: 0x040009B0 RID: 2480
	private UIWidget mWidget;

	// Token: 0x040009B1 RID: 2481
	private UITable mTable;
}
