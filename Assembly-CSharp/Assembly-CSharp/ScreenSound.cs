using System;
using UnityEngine;

// Token: 0x0200060C RID: 1548
public class ScreenSound : MonoBehaviour
{
	// Token: 0x06002719 RID: 10009 RVA: 0x000E68F9 File Offset: 0x000E4AF9
	private void Start()
	{
	}

	// Token: 0x0600271A RID: 10010 RVA: 0x000E68FB File Offset: 0x000E4AFB
	private void Update()
	{
	}

	// Token: 0x0600271B RID: 10011 RVA: 0x000E68FD File Offset: 0x000E4AFD
	public void PlayScreenSound()
	{
		NGUITools.PlaySound(this.AudioScreenChange, 2f);
	}

	// Token: 0x040024F5 RID: 9461
	public AudioClip AudioScreenChange;
}
