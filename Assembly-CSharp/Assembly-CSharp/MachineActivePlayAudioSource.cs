using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200016C RID: 364
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Play Audio Source")]
public class MachineActivePlayAudioSource : MachineActive
{
	// Token: 0x06000572 RID: 1394 RVA: 0x0001873F File Offset: 0x0001693F
	private void Start()
	{
		this.audioSource = base.TargetTransform.GetComponent<AudioSource>();
		this.volumeStart = this.audioSource.volume;
		this.InteractiveObject.ActiveUpdated += this.OnActiveUpdated;
	}

	// Token: 0x06000573 RID: 1395 RVA: 0x0001877C File Offset: 0x0001697C
	private void OnActiveUpdated(bool active)
	{
		if (active)
		{
			if (this.audioSource && this.audioSource.enabled)
			{
				if (Mathf.Approximately(this.delayStart, 0f))
				{
					this.audioSource.Play();
				}
				else
				{
					this.audioSource.PlayDelayed(this.delayStart);
				}
				base.StartCoroutine(this.VolumeOverTimeEnabled(this.targetVolume, this.delayStart));
				return;
			}
		}
		else if (this.audioSource && this.audioSource.enabled)
		{
			if (this.forceStop)
			{
				base.StartCoroutine(this.StopAudio());
			}
			base.StartCoroutine(this.VolumeOverTimeDisabled(this.volumeStart));
		}
	}

	// Token: 0x06000574 RID: 1396 RVA: 0x00018838 File Offset: 0x00016A38
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnActiveUpdated;
	}

	// Token: 0x06000575 RID: 1397 RVA: 0x00018851 File Offset: 0x00016A51
	private IEnumerator VolumeOverTimeEnabled(float volume, float delay)
	{
		float elapsedTime = 0f;
		float currentVolume = this.audioSource.volume;
		while (!Mathf.Approximately(this.audioSource.volume, volume))
		{
			elapsedTime += Time.deltaTime / (this.volumeOverTime + delay);
			this.audioSource.volume = Mathf.Lerp(currentVolume, volume, elapsedTime);
			yield return null;
		}
		yield break;
	}

	// Token: 0x06000576 RID: 1398 RVA: 0x0001886E File Offset: 0x00016A6E
	private IEnumerator VolumeOverTimeDisabled(float volume)
	{
		float elapsedTime = 0f;
		float currentVolume = this.audioSource.volume;
		while (!Mathf.Approximately(this.audioSource.volume, volume))
		{
			elapsedTime += Time.deltaTime / this.volumeOverTime;
			this.audioSource.volume = Mathf.Lerp(currentVolume, volume, elapsedTime);
			yield return null;
		}
		this.audioSource.Stop();
		yield break;
	}

	// Token: 0x06000577 RID: 1399 RVA: 0x00018884 File Offset: 0x00016A84
	private IEnumerator StopAudio()
	{
		float elapsedTime = 0f;
		while (elapsedTime < this.volumeOverTime)
		{
			elapsedTime += Time.deltaTime / this.volumeOverTime;
			yield return null;
		}
		this.audioSource.Stop();
		yield break;
	}

	// Token: 0x04000495 RID: 1173
	public float delayStart;

	// Token: 0x04000496 RID: 1174
	public float volumeOverTime;

	// Token: 0x04000497 RID: 1175
	public float targetVolume;

	// Token: 0x04000498 RID: 1176
	public bool forceStop;

	// Token: 0x04000499 RID: 1177
	private AudioSource audioSource;

	// Token: 0x0400049A RID: 1178
	private float volumeStart;
}
