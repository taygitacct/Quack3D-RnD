using System;
using System.Threading;
using UnityEngine;

// Token: 0x02000729 RID: 1833
public class WaitForThreadedTask : CustomYieldInstruction
{
	// Token: 0x060034EF RID: 13551 RVA: 0x00172B1C File Offset: 0x00170D1C
	public WaitForThreadedTask(Action task)
	{
		this.thread = new Thread(delegate()
		{
			task();
		});
		try
		{
			this.thread.Start();
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	// Token: 0x17000513 RID: 1299
	// (get) Token: 0x060034F0 RID: 13552 RVA: 0x00172B78 File Offset: 0x00170D78
	public override bool keepWaiting
	{
		get
		{
			return this.thread.IsAlive;
		}
	}

	// Token: 0x04003294 RID: 12948
	private Thread thread;
}
