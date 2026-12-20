using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

// Token: 0x020005A6 RID: 1446
public class TutorialEnumerator : IEnumerator<TutorialStep>, IEnumerator, IDisposable
{
	// Token: 0x0600243A RID: 9274 RVA: 0x000D5DFC File Offset: 0x000D3FFC
	public TutorialEnumerator(TutorialStep[] steps)
	{
		this.steps = (from x in steps
		orderby x.Order
		select x).ToArray<TutorialStep>();
	}

	// Token: 0x1700044D RID: 1101
	// (get) Token: 0x0600243B RID: 9275 RVA: 0x000D5E3B File Offset: 0x000D403B
	public TutorialStep Current
	{
		get
		{
			if (this.index >= 0 && this.index < this.steps.Length)
			{
				return this.steps[this.index];
			}
			return null;
		}
	}

	// Token: 0x1700044E RID: 1102
	// (get) Token: 0x0600243C RID: 9276 RVA: 0x000D5E65 File Offset: 0x000D4065
	object IEnumerator.Current
	{
		get
		{
			if (this.index >= 0 && this.index < this.steps.Length)
			{
				return this.steps[this.index];
			}
			return null;
		}
	}

	// Token: 0x0600243D RID: 9277 RVA: 0x000D5E8F File Offset: 0x000D408F
	public void Dispose()
	{
		this.steps = null;
	}

	// Token: 0x0600243E RID: 9278 RVA: 0x000D5E98 File Offset: 0x000D4098
	public bool MoveNext()
	{
		int num = this.index + 1;
		this.index = num;
		return num < this.steps.Length;
	}

	// Token: 0x0600243F RID: 9279 RVA: 0x000D5EC0 File Offset: 0x000D40C0
	public void Reset()
	{
		this.index = 0;
	}

	// Token: 0x04002265 RID: 8805
	private TutorialStep[] steps;

	// Token: 0x04002266 RID: 8806
	private int index = -1;
}
