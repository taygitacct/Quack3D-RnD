using System;
using UnityEngine;

// Token: 0x02000700 RID: 1792
public class GrassController : MonoBehaviour
{
	// Token: 0x0600341D RID: 13341 RVA: 0x0016DC05 File Offset: 0x0016BE05
	private void Awake()
	{
		SettingsManager.GrassUpdated += this.OnGrassUpdated;
		this.OnGrassUpdated(SettingsManager.GrassDistance > 0f);
	}

	// Token: 0x0600341E RID: 13342 RVA: 0x0016DC2F File Offset: 0x0016BE2F
	private void OnGrassUpdated(bool isEnabled)
	{
		base.gameObject.SetActive(isEnabled);
	}

	// Token: 0x0600341F RID: 13343 RVA: 0x0016DC3D File Offset: 0x0016BE3D
	private void OnDestroy()
	{
		SettingsManager.GrassUpdated -= this.OnGrassUpdated;
	}
}
