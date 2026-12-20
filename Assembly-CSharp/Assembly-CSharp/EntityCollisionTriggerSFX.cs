using System;
using UnityEngine;

// Token: 0x02000069 RID: 105
public class EntityCollisionTriggerSFX : EntityCollisionTrigger
{
	// Token: 0x06000277 RID: 631 RVA: 0x00010220 File Offset: 0x0000E420
	public void ScaleDistance(float scale)
	{
		this.audioDistanceScale = Mathf.Abs(scale);
		if (!this.audioSource.loop)
		{
			return;
		}
		float volumeScale = Mathf.Lerp(0f, 1f, this.audioDistanceScale);
		AudioManager.SetLoopMaxDistance(this.targetTransform, this.audioSource.maxDistance * this.audioDistanceScale, volumeScale);
	}

	// Token: 0x06000278 RID: 632 RVA: 0x0001027B File Offset: 0x0000E47B
	private void Start()
	{
		this.audioSource = this.targetTransform.GetComponent<AudioSource>();
		this.sfxPlayer = this.targetTransform.GetComponent<SFXPlayer>();
	}

	// Token: 0x06000279 RID: 633 RVA: 0x000102A0 File Offset: 0x0000E4A0
	private void OnTriggerEnter(Collider other)
	{
		if (this.entityCollision == EntityCollision.Camera)
		{
			if (other.gameObject.GetComponent<MainCameraCollider>() != null)
			{
				this.onTrigger(true, null);
			}
			return;
		}
		EntityController component = other.gameObject.GetComponent<EntityController>();
		if (component != null && base.CheckEntityCollision(component.Entity))
		{
			this.onTrigger(true, component.Entity);
		}
	}

	// Token: 0x0600027A RID: 634 RVA: 0x00010304 File Offset: 0x0000E504
	private void OnTriggerExit(Collider other)
	{
		if (this.entityCollision == EntityCollision.Camera)
		{
			if (other.gameObject.GetComponent<MainCameraCollider>() != null)
			{
				this.onTrigger(false, null);
			}
			return;
		}
		EntityController component = other.gameObject.GetComponent<EntityController>();
		if (component != null && base.CheckEntityCollision(component.Entity))
		{
			this.onTrigger(false, component.Entity);
		}
	}

	// Token: 0x0600027B RID: 635 RVA: 0x00010368 File Offset: 0x0000E568
	private void onTrigger(bool isEnter, Entity entity = null)
	{
		bool flag = isEnter;
		if (this.triggerOnExit)
		{
			flag = !flag;
		}
		if (this.EmitFrom == EntityCollisionTriggerSFX.EmitFromLocation.AudioSource)
		{
			entity = null;
		}
		if (flag)
		{
			this.playSound(entity, SFXType.NotClassified);
			return;
		}
		this.stopSound(entity);
	}

	// Token: 0x0600027C RID: 636 RVA: 0x000103A3 File Offset: 0x0000E5A3
	public void PlayPreviewSound()
	{
		this.audioSource = this.targetTransform.GetComponent<AudioSource>();
		if (this.audioSource == null)
		{
			return;
		}
		this.playSound(null, SFXType.Preview);
	}

	// Token: 0x0600027D RID: 637 RVA: 0x000103D0 File Offset: 0x0000E5D0
	private SFXType GetSFXTypeFromChannel()
	{
		SelectChannel component = this.targetTransform.GetComponent<SelectChannel>();
		if (component == null)
		{
			return SFXType.NotClassified;
		}
		switch (component.myAudioChannel)
		{
		case SelectChannel.AudioChannel.Master:
			return SFXType.Master;
		case SelectChannel.AudioChannel.SFX:
			return SFXType.SFX;
		case SelectChannel.AudioChannel.BGM:
			return SFXType.BGM;
		case SelectChannel.AudioChannel.Cinematic:
			return SFXType.Cinematic;
		case SelectChannel.AudioChannel.Ambient:
			return SFXType.Ambient;
		default:
			return SFXType.NotClassified;
		}
	}

	// Token: 0x0600027E RID: 638 RVA: 0x00010428 File Offset: 0x0000E628
	private void playSound(Entity entity, SFXType sfxType = SFXType.NotClassified)
	{
		SphereCollider component = base.GetComponent<SphereCollider>();
		float resumeDistance;
		if (component != null)
		{
			float num = Mathf.Min(base.transform.lossyScale.x, Mathf.Min(base.transform.lossyScale.y, base.transform.lossyScale.z));
			float num2 = component.radius * num;
			resumeDistance = num2 * num2;
		}
		else
		{
			resumeDistance = -1f;
		}
		if (this.audioSource != null && this.audioSource.enabled && !this.audioSource.playOnAwake)
		{
			if (this.PitchVariation < 0f)
			{
				this.PitchVariation = 0f;
			}
			float num3 = this.PitchVariation / 2f;
			float pitch = ArtixRandom.Range(-num3, num3) + this.PitchOffset + 1f;
			if (sfxType == SFXType.NotClassified)
			{
				sfxType = this.GetSFXTypeFromChannel();
			}
			float startingOffset = this.GetOffset();
			AudioClip clip = this.audioSource.clip;
			AudioClip clip2 = this.audioSource.clip;
			AudioSource audioSource = this.audioSource;
			float num4 = this.volumeOverTime;
			bool bypassWaterEffects = this.BypassWaterEffects;
			float delay = 0f;
			bool isFollowing = !this.DontFollowTarget;
			AudioManager.PlaySFXClip(clip, new AudioClipSettings(clip2, audioSource, num4, bypassWaterEffects, delay, pitch, entity, isFollowing, this.audioDistanceScale, sfxType, resumeDistance, startingOffset, false));
			return;
		}
		if (this.sfxPlayer != null)
		{
			this.sfxPlayer.PlayLoops(resumeDistance);
		}
	}

	// Token: 0x0600027F RID: 639 RVA: 0x0001058C File Offset: 0x0000E78C
	private void stopSound(Entity entity)
	{
		if (this != null)
		{
			if (this.ForceStop || this.entityCollision == EntityCollision.Camera)
			{
				AudioManager.StopLoop(this.targetTransform, entity);
				SFXPlayer sfxplayer = this.sfxPlayer;
				if (sfxplayer == null)
				{
					return;
				}
				sfxplayer.StopAllLoops();
				return;
			}
			else
			{
				AudioManager.CullLoop(this.targetTransform, entity);
				SFXPlayer sfxplayer2 = this.sfxPlayer;
				if (sfxplayer2 == null)
				{
					return;
				}
				sfxplayer2.CullAllLoops();
			}
		}
	}

	// Token: 0x06000280 RID: 640 RVA: 0x000105ED File Offset: 0x0000E7ED
	public void RestartSound()
	{
		Collider component = base.GetComponent<Collider>();
		component.enabled = false;
		AudioManager.StopLoop(this.targetTransform, null);
		component.enabled = true;
	}

	// Token: 0x06000281 RID: 641 RVA: 0x0001060E File Offset: 0x0000E80E
	private void OnDisable()
	{
		AudioManager.StopLoop(this.targetTransform);
	}

	// Token: 0x06000282 RID: 642 RVA: 0x0001061B File Offset: 0x0000E81B
	private void OnDestroy()
	{
	}

	// Token: 0x040001EF RID: 495
	public Transform targetTransform;

	// Token: 0x040001F0 RID: 496
	public float delayStart;

	// Token: 0x040001F1 RID: 497
	public float volumeOverTime;

	// Token: 0x040001F2 RID: 498
	public float targetVolume;

	// Token: 0x040001F3 RID: 499
	public bool forceStop;

	// Token: 0x040001F4 RID: 500
	public bool triggerOnExit;

	// Token: 0x040001F5 RID: 501
	public bool BypassWaterEffects;

	// Token: 0x040001F6 RID: 502
	public EntityCollisionTriggerSFX.EmitFromLocation EmitFrom;

	// Token: 0x040001F7 RID: 503
	public bool DontFollowTarget;

	// Token: 0x040001F8 RID: 504
	public float PitchOffset;

	// Token: 0x040001F9 RID: 505
	public float PitchVariation;

	// Token: 0x040001FA RID: 506
	public bool ForceStop;

	// Token: 0x040001FB RID: 507
	public Func<float> GetOffset = () => 0f;

	// Token: 0x040001FC RID: 508
	private AudioSource audioSource;

	// Token: 0x040001FD RID: 509
	private SFXPlayer sfxPlayer;

	// Token: 0x040001FE RID: 510
	private float audioDistanceScale = 1f;

	// Token: 0x02000905 RID: 2309
	public enum EmitFromLocation
	{
		// Token: 0x04003BB3 RID: 15283
		AudioSource,
		// Token: 0x04003BB4 RID: 15284
		Entity
	}
}
