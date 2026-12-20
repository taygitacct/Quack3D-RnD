using System;
using UnityEngine;

// Token: 0x02000187 RID: 391
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Play Sound")]
public class MachineStatePlaySound : MachineState
{
	// Token: 0x06000622 RID: 1570 RVA: 0x0001C2D4 File Offset: 0x0001A4D4
	private void Start()
	{
		this.InteractiveObject.StateUpdated += this.OnStateUpdated;
	}

	// Token: 0x06000623 RID: 1571 RVA: 0x0001C2ED File Offset: 0x0001A4ED
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnStateUpdated;
	}

	// Token: 0x06000624 RID: 1572 RVA: 0x0001C308 File Offset: 0x0001A508
	private void OnStateUpdated(byte state)
	{
		if (state == this.State)
		{
			SFXPlayer componentInChildren = base.TargetTransform.gameObject.transform.GetComponentInChildren<SFXPlayer>();
			if (componentInChildren != null)
			{
				componentInChildren.Play(this.ClipName, base.TargetTransform, SFXType.NotClassified, -1f, -1f, -1f, -1f, 0f);
				return;
			}
			string clipName = this.ClipName;
			SFXType sfxType = SFXType.NotClassified;
			float volume = 0f;
			Entity sourceEntity = null;
			float delay = this.Delay;
			AudioManager.PlaySfx(new AudioClipSettings(clipName, sfxType, volume, sourceEntity, base.TargetTransform, delay, 1f, 0f, true, false, false, false, -1f, false));
		}
	}

	// Token: 0x0400050F RID: 1295
	public string ClipName;

	// Token: 0x04000510 RID: 1296
	public float Delay;
}
