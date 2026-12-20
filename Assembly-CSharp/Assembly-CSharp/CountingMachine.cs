using System;
using UnityEngine;

// Token: 0x02000194 RID: 404
[AddComponentMenu("Interactivity/Machines/Counting Machine")]
public class CountingMachine : Machine
{
	// Token: 0x06000685 RID: 1669 RVA: 0x0001DD3E File Offset: 0x0001BF3E
	public override void Init(ComMachine comMachine)
	{
		if (comMachine != null)
		{
			this.count = comMachine.Count;
			base.Init(comMachine);
		}
		UICountingMachine.Refresh();
	}

	// Token: 0x06000686 RID: 1670 RVA: 0x0001DD5B File Offset: 0x0001BF5B
	public override void SetState(byte state, int entityId)
	{
		base.SetState(state, entityId);
		UICountingMachine.Refresh();
	}

	// Token: 0x06000687 RID: 1671 RVA: 0x0001DD6C File Offset: 0x0001BF6C
	public void SetCount(int newCount)
	{
		bool flag = newCount != this.count;
		this.count = newCount;
		UICountingMachine.Refresh();
		if (flag && !this.alwaysShowText && this.IsTextEligible() && Game.Instance != null)
		{
			Game.Instance.Notify(this.DisplayText(), GameNotificationType.Both);
		}
	}

	// Token: 0x06000688 RID: 1672 RVA: 0x0001DDC1 File Offset: 0x0001BFC1
	public override void OnDestroy()
	{
		base.OnDestroy();
		UICountingMachine.Refresh();
	}

	// Token: 0x06000689 RID: 1673 RVA: 0x0001DDCE File Offset: 0x0001BFCE
	public bool ShouldDisplay()
	{
		return this.alwaysShowText && this.IsTextEligible();
	}

	// Token: 0x0600068A RID: 1674 RVA: 0x0001DDE0 File Offset: 0x0001BFE0
	private bool IsTextEligible()
	{
		return this.State == 1 && (this.count > 0 || !this.hideAtZero);
	}

	// Token: 0x0600068B RID: 1675 RVA: 0x0001DE04 File Offset: 0x0001C004
	public string DisplayText()
	{
		return string.Concat(new string[]
		{
			this.count.ToString(),
			"/",
			this.maxCount.ToString(),
			" ",
			this.countText
		});
	}

	// Token: 0x0400054A RID: 1354
	public int maxCount;

	// Token: 0x0400054B RID: 1355
	public string countText = "";

	// Token: 0x0400054C RID: 1356
	public bool hideAtZero;

	// Token: 0x0400054D RID: 1357
	public bool alwaysShowText = true;

	// Token: 0x0400054E RID: 1358
	[NonSerialized]
	public int count;
}
