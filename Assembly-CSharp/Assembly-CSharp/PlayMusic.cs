using System;
using UnityEngine;

// Token: 0x020001C2 RID: 450
[RequireComponent(typeof(AudioSource))]
public class PlayMusic : MonoBehaviour
{
	// Token: 0x060007A3 RID: 1955 RVA: 0x000260DD File Offset: 0x000242DD
	private void Start()
	{
		this.source = base.GetComponent<AudioSource>();
		if (SettingsManager.MusicEnabled)
		{
			this.source.Play();
		}
		SettingsManager.MusicEnabledUpdated += this.Session_MusicStateChanged;
	}

	// Token: 0x060007A4 RID: 1956 RVA: 0x00026113 File Offset: 0x00024313
	private void Session_MusicStateChanged(bool isEnabled)
	{
		if (isEnabled)
		{
			this.source.Play();
			return;
		}
		this.source.Stop();
	}

	// Token: 0x060007A5 RID: 1957 RVA: 0x0002612F File Offset: 0x0002432F
	public void OnDestroy()
	{
		this.source.Stop();
		SettingsManager.MusicEnabledUpdated -= this.Session_MusicStateChanged;
	}

	// Token: 0x04000679 RID: 1657
	private AudioSource source;
}
