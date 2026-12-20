using System;
using UnityEngine;

// Token: 0x0200076F RID: 1903
public class UIPvpMatchScoreboardDescription : MonoBehaviour
{
	// Token: 0x0600373C RID: 14140 RVA: 0x00182401 File Offset: 0x00180601
	public void Init(string map, string mode)
	{
		this.map.text = map;
		this.mode.text = mode;
	}

	// Token: 0x0400352C RID: 13612
	[SerializeField]
	private UILabel map;

	// Token: 0x0400352D RID: 13613
	[SerializeField]
	private UILabel mode;
}
