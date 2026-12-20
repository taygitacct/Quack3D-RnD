using System;
using UnityEngine;

// Token: 0x02000216 RID: 534
[RequireComponent(typeof(UIWidget))]
[AddComponentMenu("NGUI/Tween/Tween Height")]
public class TweenHeight : UITweener
{
	// Token: 0x1700011F RID: 287
	// (get) Token: 0x06000C47 RID: 3143 RVA: 0x00047C0F File Offset: 0x00045E0F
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

	// Token: 0x17000120 RID: 288
	// (get) Token: 0x06000C48 RID: 3144 RVA: 0x00047C31 File Offset: 0x00045E31
	// (set) Token: 0x06000C49 RID: 3145 RVA: 0x00047C39 File Offset: 0x00045E39
	[Obsolete("Use 'value' instead")]
	public int height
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

	// Token: 0x17000121 RID: 289
	// (get) Token: 0x06000C4A RID: 3146 RVA: 0x00047C42 File Offset: 0x00045E42
	// (set) Token: 0x06000C4B RID: 3147 RVA: 0x00047C4F File Offset: 0x00045E4F
	public int value
	{
		get
		{
			return this.cachedWidget.height;
		}
		set
		{
			this.cachedWidget.height = value;
		}
	}

	// Token: 0x06000C4C RID: 3148 RVA: 0x00047C60 File Offset: 0x00045E60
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

	// Token: 0x06000C4D RID: 3149 RVA: 0x00047CDC File Offset: 0x00045EDC
	public static TweenHeight Begin(UIWidget widget, float duration, int height)
	{
		TweenHeight tweenHeight = UITweener.Begin<TweenHeight>(widget.gameObject, duration, 0f);
		tweenHeight.from = widget.height;
		tweenHeight.to = height;
		if (duration <= 0f)
		{
			tweenHeight.Sample(1f, true);
			tweenHeight.enabled = false;
		}
		return tweenHeight;
	}

	// Token: 0x06000C4E RID: 3150 RVA: 0x00047D2A File Offset: 0x00045F2A
	[ContextMenu("Set 'From' to current value")]
	public override void SetStartToCurrentValue()
	{
		this.from = this.value;
	}

	// Token: 0x06000C4F RID: 3151 RVA: 0x00047D38 File Offset: 0x00045F38
	[ContextMenu("Set 'To' to current value")]
	public override void SetEndToCurrentValue()
	{
		this.to = this.value;
	}

	// Token: 0x06000C50 RID: 3152 RVA: 0x00047D46 File Offset: 0x00045F46
	[ContextMenu("Assume value of 'From'")]
	private void SetCurrentValueToStart()
	{
		this.value = this.from;
	}

	// Token: 0x06000C51 RID: 3153 RVA: 0x00047D54 File Offset: 0x00045F54
	[ContextMenu("Assume value of 'To'")]
	private void SetCurrentValueToEnd()
	{
		this.value = this.to;
	}

	// Token: 0x04000986 RID: 2438
	public int from = 100;

	// Token: 0x04000987 RID: 2439
	public int to = 100;

	// Token: 0x04000988 RID: 2440
	public bool updateTable;

	// Token: 0x04000989 RID: 2441
	private UIWidget mWidget;

	// Token: 0x0400098A RID: 2442
	private UITable mTable;
}
