using System;
using System.Collections;
using UnityEngine;

// Token: 0x02000184 RID: 388
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Play Audio Source")]
public class MachineStatePlayAudioSource : MachineState
{
	// Token: 0x06000613 RID: 1555 RVA: 0x0001BF67 File Offset: 0x0001A167
	private void Start()
	{
		this.audioSource = base.TargetTransform.GetComponent<AudioSource>();
		this.volumeStart = this.audioSource.volume;
		this.InteractiveObject.StateUpdated += this.OnStateUpdated;
	}

	// Token: 0x06000614 RID: 1556 RVA: 0x0001BFA4 File Offset: 0x0001A1A4
	private void OnStateUpdated(byte state)
	{
		if (state == this.State)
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

	// Token: 0x06000615 RID: 1557 RVA: 0x0001C066 File Offset: 0x0001A266
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnStateUpdated;
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x0001C07F File Offset: 0x0001A27F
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

	// Token: 0x06000617 RID: 1559 RVA: 0x0001C09C File Offset: 0x0001A29C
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

	// Token: 0x06000618 RID: 1560 RVA: 0x0001C0B2 File Offset: 0x0001A2B2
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

	// Token: 0x04000503 RID: 1283
	public float delayStart;

	// Token: 0x04000504 RID: 1284
	public float volumeOverTime;

	// Token: 0x04000505 RID: 1285
	public float targetVolume;

	// Token: 0x04000506 RID: 1286
	public bool forceStop;

	// Token: 0x04000507 RID: 1287
	private AudioSource audioSource;

	// Token: 0x04000508 RID: 1288
	private float volumeStart;
}
