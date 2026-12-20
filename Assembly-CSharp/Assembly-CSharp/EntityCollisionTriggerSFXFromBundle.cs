using System;
using System.Collections;
using System.Linq;
using UnityEngine;

// Token: 0x0200006A RID: 106
public class EntityCollisionTriggerSFXFromBundle : EntityCollisionTrigger
{
	// Token: 0x06000284 RID: 644 RVA: 0x00010658 File Offset: 0x0000E858
	private void Start()
	{
		MixerTrack mixerTrack = AudioManager.gameSFXPlayer.MixerTracks.FirstOrDefault((MixerTrack x) => x.Clip.name == this.clipName);
		if (mixerTrack == null)
		{
			Chat.SendAdminMessage("GameAudio prefab in Maps is missing the audio clip " + this.clipName + ". Please add the audio track to the GameAudio prefab and rebuild.", "[FF0000]", Chat.FilterType.Notification);
			return;
		}
		this.audioSource = this.targetTransform.GetComponent<AudioSource>();
		if (this.audioSource == null)
		{
			Chat.SendAdminMessage("Entity Collision Trigger SFX From Bundle is missing a target transform with an audio source component. Please add one to the target transform and rebuild.", "[FF0000]", Chat.FilterType.Notification);
			return;
		}
		this.audioSource.clip = mixerTrack.Clip;
		this.volumeStart = this.audioSource.volume;
	}

	// Token: 0x06000285 RID: 645 RVA: 0x000106FC File Offset: 0x0000E8FC
	private void OnTriggerEnter(Collider other)
	{
		EntityController component = other.gameObject.GetComponent<EntityController>();
		if (component != null && base.CheckEntityCollision(component.Entity) && this.audioSource && this.audioSource.enabled)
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
		}
	}

	// Token: 0x06000286 RID: 646 RVA: 0x00010790 File Offset: 0x0000E990
	private void OnTriggerExit(Collider other)
	{
		EntityController component = other.gameObject.GetComponent<EntityController>();
		if (component != null && base.CheckEntityCollision(component.Entity) && this.audioSource && this.audioSource.enabled)
		{
			if (this.forceStop)
			{
				base.StartCoroutine(this.StopAudio());
			}
			base.StartCoroutine(this.VolumeOverTimeDisabled(this.volumeStart));
		}
	}

	// Token: 0x06000287 RID: 647 RVA: 0x00010802 File Offset: 0x0000EA02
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

	// Token: 0x06000288 RID: 648 RVA: 0x0001081F File Offset: 0x0000EA1F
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

	// Token: 0x06000289 RID: 649 RVA: 0x00010835 File Offset: 0x0000EA35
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

	// Token: 0x040001FF RID: 511
	public string clipName;

	// Token: 0x04000200 RID: 512
	public Transform targetTransform;

	// Token: 0x04000201 RID: 513
	public float delayStart;

	// Token: 0x04000202 RID: 514
	public float volumeOverTime;

	// Token: 0x04000203 RID: 515
	public float targetVolume;

	// Token: 0x04000204 RID: 516
	public bool forceStop;

	// Token: 0x04000205 RID: 517
	private AudioSource audioSource;

	// Token: 0x04000206 RID: 518
	private float volumeStart;
}
