using System;
using UnityEngine;

// Token: 0x0200016F RID: 367
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Play Sound")]
public class MachineActivePlaySound : MachineActive
{
	// Token: 0x06000581 RID: 1409 RVA: 0x00018A9B File Offset: 0x00016C9B
	private void Start()
	{
		this.InteractiveObject.ActiveUpdated += this.OnActiveUpdated;
	}

	// Token: 0x06000582 RID: 1410 RVA: 0x00018AB4 File Offset: 0x00016CB4
	private void OnActiveUpdated(bool active)
	{
		if (active)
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

	// Token: 0x06000583 RID: 1411 RVA: 0x00018B4E File Offset: 0x00016D4E
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnActiveUpdated;
	}

	// Token: 0x040004A1 RID: 1185
	public string ClipName;

	// Token: 0x040004A2 RID: 1186
	public float Delay;
}
