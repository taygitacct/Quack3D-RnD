using System;
using System.Collections;
using UnityEngine;

// Token: 0x020005A8 RID: 1448
public abstract class TutorialStep : ScriptableObject
{
	// Token: 0x140000C7 RID: 199
	// (add) Token: 0x0600244A RID: 9290 RVA: 0x000D6160 File Offset: 0x000D4360
	// (remove) Token: 0x0600244B RID: 9291 RVA: 0x000D6198 File Offset: 0x000D4398
	public event Action Completed;

	// Token: 0x1700044F RID: 1103
	// (get) Token: 0x0600244C RID: 9292 RVA: 0x000D61CD File Offset: 0x000D43CD
	// (set) Token: 0x0600244D RID: 9293 RVA: 0x000D61D5 File Offset: 0x000D43D5
	public bool IsStarted { get; protected set; }

	// Token: 0x17000450 RID: 1104
	// (get) Token: 0x0600244E RID: 9294 RVA: 0x000D61E0 File Offset: 0x000D43E0
	public int Order
	{
		get
		{
			int length = base.name.IndexOf("_");
			return int.Parse(base.name.Substring(0, length));
		}
	}

	// Token: 0x0600244F RID: 9295 RVA: 0x000D6210 File Offset: 0x000D4410
	public virtual IEnumerator Start()
	{
		yield return new WaitForEndOfFrame();
		this.IsStarted = true;
		yield break;
	}

	// Token: 0x06002450 RID: 9296 RVA: 0x000D621F File Offset: 0x000D441F
	public void Complete()
	{
		if (this.Completed != null)
		{
			this.Completed();
		}
	}
}
