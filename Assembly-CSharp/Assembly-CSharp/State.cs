using System;
using UnityEngine;

// Token: 0x02000596 RID: 1430
public abstract class State : MonoBehaviour
{
	// Token: 0x060023D3 RID: 9171 RVA: 0x000D4210 File Offset: 0x000D2410
	public virtual void Awake()
	{
	}

	// Token: 0x060023D4 RID: 9172 RVA: 0x000D4212 File Offset: 0x000D2412
	public virtual void Init()
	{
	}

	// Token: 0x060023D5 RID: 9173 RVA: 0x000D4214 File Offset: 0x000D2414
	public virtual void Close()
	{
		UIManager.Reset();
	}

	// Token: 0x060023D6 RID: 9174 RVA: 0x000D421B File Offset: 0x000D241B
	protected void BackToLogin()
	{
		StateManager.Instance.LoadState("scene.login");
	}
}
