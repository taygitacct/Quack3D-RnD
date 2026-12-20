using System;
using UnityEngine;

// Token: 0x0200000B RID: 11
public struct AudioClipSettings
{
	// Token: 0x06000033 RID: 51 RVA: 0x0000454B File Offset: 0x0000274B
	public static SFXType CombatSfxType(bool isMe)
	{
		if (!isMe)
		{
			return SFXType.NotMe;
		}
		return SFXType.Me;
	}

	// Token: 0x06000034 RID: 52 RVA: 0x00004558 File Offset: 0x00002758
	public AudioClipSettings(string sfxName, SFXType sfxType = SFXType.NotClassified, float volume = 0f, Entity sourceEntity = null, Transform position = null, float delay = 0f, float pitch = 1f, float pan = 0f, bool isFollowing = true, bool isLooping = false, bool bypassWaterEffects = false, bool bypassSurfaceWaterEffects = false, float resumeDistance = -1f, bool playAtAnyDistance = false)
	{
		this.SfxName = sfxName;
		this.SfxType = sfxType;
		this.Volume = volume;
		this.SourceEntity = sourceEntity;
		this.IsEntity = (this.SourceEntity != null);
		this.Position = position;
		this.Delay = delay;
		this.Pitch = pitch;
		this.IsFollowing = isFollowing;
		this.IsLooping = isLooping;
		this.Pan = pan;
		this.Rolloff = null;
		this.ReverbZone = null;
		this.Spread = null;
		this.SpatialBlendCurve = null;
		this.AudioSourceMaxDistance = -1f;
		this.VolumeOverTime = 0f;
		if (this.Position != null)
		{
			this.SpatialBlend = 1f;
		}
		else
		{
			this.SpatialBlend = 0f;
		}
		this.BypassWaterEffects = bypassWaterEffects;
		this.BypassSurfaceWaterEffects = bypassSurfaceWaterEffects;
		this.Offset = 0f;
		this.VolumeScale = 1f;
		this.ResumeDistance = resumeDistance;
		this.PlayAtAnyDistance = playAtAnyDistance;
		if (Entities.Instance.me != null && Entities.Instance.me.wrapper != null)
		{
			this.InGame = true;
			return;
		}
		this.InGame = false;
	}

	// Token: 0x06000035 RID: 53 RVA: 0x00004684 File Offset: 0x00002884
	public AudioClipSettings(AudioClip audioClip, AudioSource audioSource, float volumeOverTime, bool bypassWaterEffects, float delay = 0f, float pitch = 1f, Entity entity = null, bool isFollowing = true, float distanceScale = 1f, SFXType sfxType = SFXType.Ambient, float resumeDistance = -1f, float startingOffset = 0f, bool playAtAnyDistance = false)
	{
		this.SourceEntity = entity;
		this.IsEntity = (this.SourceEntity != null);
		this.SfxName = audioClip.name;
		this.SfxType = sfxType;
		this.Volume = audioSource.volume;
		this.Delay = delay;
		this.Pitch = pitch;
		this.IsLooping = audioSource.loop;
		this.IsFollowing = isFollowing;
		if (entity != null)
		{
			this.Position = entity.wrapperTransform;
		}
		else
		{
			this.Position = audioSource.transform;
		}
		this.SpatialBlend = audioSource.spatialBlend;
		this.Pan = audioSource.panStereo;
		this.Rolloff = audioSource.GetCustomCurve(AudioSourceCurveType.CustomRolloff);
		this.ReverbZone = audioSource.GetCustomCurve(AudioSourceCurveType.ReverbZoneMix);
		this.Spread = audioSource.GetCustomCurve(AudioSourceCurveType.Spread);
		this.SpatialBlendCurve = audioSource.GetCustomCurve(AudioSourceCurveType.SpatialBlend);
		this.AudioSourceMaxDistance = audioSource.maxDistance * distanceScale;
		this.VolumeOverTime = volumeOverTime;
		this.BypassWaterEffects = bypassWaterEffects;
		this.BypassSurfaceWaterEffects = false;
		this.Offset = startingOffset;
		this.VolumeScale = 1f;
		this.ResumeDistance = resumeDistance;
		this.PlayAtAnyDistance = playAtAnyDistance;
		if (Entities.Instance.me != null && Entities.Instance.me.wrapper != null)
		{
			this.InGame = true;
			return;
		}
		this.InGame = false;
	}

	// Token: 0x04000024 RID: 36
	public string SfxName;

	// Token: 0x04000025 RID: 37
	public SFXType SfxType;

	// Token: 0x04000026 RID: 38
	public Entity SourceEntity;

	// Token: 0x04000027 RID: 39
	public Transform Position;

	// Token: 0x04000028 RID: 40
	public float Volume;

	// Token: 0x04000029 RID: 41
	public float Pan;

	// Token: 0x0400002A RID: 42
	public float Pitch;

	// Token: 0x0400002B RID: 43
	public float Delay;

	// Token: 0x0400002C RID: 44
	public bool IsFollowing;

	// Token: 0x0400002D RID: 45
	public bool IsLooping;

	// Token: 0x0400002E RID: 46
	public AnimationCurve Rolloff;

	// Token: 0x0400002F RID: 47
	public AnimationCurve ReverbZone;

	// Token: 0x04000030 RID: 48
	public AnimationCurve Spread;

	// Token: 0x04000031 RID: 49
	public AnimationCurve SpatialBlendCurve;

	// Token: 0x04000032 RID: 50
	public float SpatialBlend;

	// Token: 0x04000033 RID: 51
	public float AudioSourceMaxDistance;

	// Token: 0x04000034 RID: 52
	public float VolumeOverTime;

	// Token: 0x04000035 RID: 53
	public bool BypassWaterEffects;

	// Token: 0x04000036 RID: 54
	public bool BypassSurfaceWaterEffects;

	// Token: 0x04000037 RID: 55
	public float Offset;

	// Token: 0x04000038 RID: 56
	public float VolumeScale;

	// Token: 0x04000039 RID: 57
	public float ResumeDistance;

	// Token: 0x0400003A RID: 58
	public bool InGame;

	// Token: 0x0400003B RID: 59
	public bool IsEntity;

	// Token: 0x0400003C RID: 60
	public bool PlayAtAnyDistance;
}
