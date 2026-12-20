using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200059D RID: 1437
public class SFXPlayer : MonoBehaviour
{
	// Token: 0x060023F5 RID: 9205 RVA: 0x000D48B1 File Offset: 0x000D2AB1
	private void Start()
	{
	}

	// Token: 0x060023F6 RID: 9206 RVA: 0x000D48B3 File Offset: 0x000D2AB3
	public void SetEntityControllerReference(EntityController eCont)
	{
		this.controller = eCont;
	}

	// Token: 0x060023F7 RID: 9207 RVA: 0x000D48BC File Offset: 0x000D2ABC
	public void PlayLoops(float resumeDistance)
	{
		if (this.controller == null || this.controller.Entity.visualState == Entity.State.Dead)
		{
			return;
		}
		foreach (MixerTrack mixerTrack in this.MixerTracks)
		{
			if (mixerTrack.AutoPlay)
			{
				this.Play(mixerTrack, base.transform, SFXType.SFX, -1f, -1f, -1f, -1f, 0f, resumeDistance, this.controller.Entity);
			}
		}
	}

	// Token: 0x060023F8 RID: 9208 RVA: 0x000D4968 File Offset: 0x000D2B68
	public void CullAllLoops()
	{
		try
		{
			if (!(base.transform == null))
			{
				if (this.controller == null)
				{
					AudioManager.CullLoop(base.transform, null);
				}
				else
				{
					AudioManager.CullLoop(base.transform, this.controller.Entity);
				}
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	// Token: 0x060023F9 RID: 9209 RVA: 0x000D49D0 File Offset: 0x000D2BD0
	public void StopAllLoops()
	{
		try
		{
			if (!(this == null))
			{
				if (!(base.transform == null))
				{
					if (this.controller == null)
					{
						AudioManager.StopLoop(base.transform, null);
					}
					else
					{
						AudioManager.StopLoop(base.transform, this.controller.Entity);
					}
				}
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	// Token: 0x060023FA RID: 9210 RVA: 0x000D4A44 File Offset: 0x000D2C44
	public void Animation2DSoundEvent(AnimationEvent ae)
	{
		MixerTrack mixerTrack = this.FindMixerTrack(ae.stringParameter);
		if (mixerTrack != null)
		{
			AudioManager.PlaySFXClip(mixerTrack.Clip, new AudioClipSettings(mixerTrack.Clip.name, SFXType.NotClassified, 0f, null, null, 0f, 1f, 0f, true, false, false, false, -1f, false));
			return;
		}
		AudioManager.PlaySfx(new AudioClipSettings(ae.stringParameter, SFXType.NotClassified, 0f, null, null, 0f, 1f, 0f, true, false, false, false, -1f, false));
	}

	// Token: 0x060023FB RID: 9211 RVA: 0x000D4AD4 File Offset: 0x000D2CD4
	public void Animation3DSoundEvent(AnimationEvent ae)
	{
		MixerTrack mixerTrack = this.FindMixerTrack(ae.stringParameter);
		if (mixerTrack != null)
		{
			AudioManager.PlaySFXByMixerTrack(mixerTrack, new AudioClipSettings(mixerTrack.Clip.name, SFXType.NotClassified, 0f, null, base.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
			return;
		}
		AudioManager.PlaySfx(new AudioClipSettings(ae.stringParameter, SFXType.Ambient, 0f, null, base.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
	}

	// Token: 0x060023FC RID: 9212 RVA: 0x000D4B68 File Offset: 0x000D2D68
	public void Play(MixerTrack.TagType tag, Transform t, SFXType sfxType = SFXType.NotClassified, float minVolOverride = -1f, float maxVolOverride = -1f, float minPitchOverride = -1f, float maxPitchOverride = -1f, float playDelay = 0f)
	{
		MixerTrack mixerTrack = this.FindTrackByTag(tag);
		if (mixerTrack != null)
		{
			this.Play(mixerTrack, t, sfxType, minVolOverride, maxVolOverride, minPitchOverride, maxPitchOverride, playDelay, -1f, null);
		}
	}

	// Token: 0x060023FD RID: 9213 RVA: 0x000D4B9C File Offset: 0x000D2D9C
	public void Play(string name, Transform t, SFXType sfxType = SFXType.NotClassified, float minVolOverride = -1f, float maxVolOverride = -1f, float minPitchOverride = -1f, float maxPitchOverride = -1f, float playDelay = 0f)
	{
		MixerTrack mixerTrack = this.FindMixerTrack(name);
		if (mixerTrack != null)
		{
			this.Play(mixerTrack, t, sfxType, minVolOverride, maxVolOverride, minPitchOverride, maxPitchOverride, playDelay, -1f, null);
			return;
		}
		AudioManager.PlaySfx(new AudioClipSettings(name, sfxType, 0f, null, t, playDelay, 1f, 0f, true, false, false, false, -1f, false));
	}

	// Token: 0x060023FE RID: 9214 RVA: 0x000D4BF8 File Offset: 0x000D2DF8
	public void Play(MixerTrack mt, Transform t, SFXType type = SFXType.NotClassified, float minVolOverride = -1f, float maxVolOverride = -1f, float minPitchOverride = -1f, float maxPitchOverride = -1f, float playDelay = 0f, float resumeDistance = -1f, Entity sourceEntity = null)
	{
		if (mt != null)
		{
			if ((minVolOverride > -1f && maxVolOverride > -1f) || (minPitchOverride > -1f && minPitchOverride > -1f))
			{
				MixerTrack mixerTrack = MixerTrack.Clone(mt);
				mixerTrack.MinVolume = ((minVolOverride > -1f) ? minVolOverride : mt.MinVolume);
				mixerTrack.MaxVolume = ((maxVolOverride > -1f) ? maxVolOverride : mt.MaxVolume);
				mixerTrack.MinPitch = ((minPitchOverride > -1f) ? minPitchOverride : mt.MinPitch);
				mixerTrack.MaxPitch = ((maxPitchOverride > -1f) ? maxPitchOverride : mt.MaxPitch);
				AudioManager.PlaySFXByMixerTrack(mixerTrack, new AudioClipSettings(mt.Clip.name, type, 0f, sourceEntity, t, playDelay, 1f, 0f, true, false, false, false, resumeDistance, false));
				return;
			}
			AudioManager.PlaySFXByMixerTrack(mt, new AudioClipSettings(mt.Clip.name, type, 0f, sourceEntity, t, playDelay, 1f, 0f, true, false, false, false, resumeDistance, false));
		}
	}

	// Token: 0x060023FF RID: 9215 RVA: 0x000D4D10 File Offset: 0x000D2F10
	private MixerTrack FindMixerTrack(string name)
	{
		if (this.MixerTracks.Count > 0)
		{
			MixerTrack mixerTrack = this.MixerTracks.FirstOrDefault((MixerTrack x) => string.Equals(string.IsNullOrEmpty(x.Name) ? x.Clip.name : x.Name, name, StringComparison.OrdinalIgnoreCase));
			if (mixerTrack != null)
			{
				return mixerTrack;
			}
		}
		return null;
	}

	// Token: 0x06002400 RID: 9216 RVA: 0x000D4D58 File Offset: 0x000D2F58
	public bool HasTrackWithTag(MixerTrack.TagType tag)
	{
		return this.MixerTracks.Any((MixerTrack x) => x.Tag == tag);
	}

	// Token: 0x06002401 RID: 9217 RVA: 0x000D4D8C File Offset: 0x000D2F8C
	private MixerTrack FindTrackByTag(MixerTrack.TagType tag)
	{
		if (tag == MixerTrack.TagType.NONE)
		{
			return null;
		}
		return this.MixerTracks.FirstOrDefault((MixerTrack x) => x.Tag == tag);
	}

	// Token: 0x06002402 RID: 9218 RVA: 0x000D4DC8 File Offset: 0x000D2FC8
	public void AddMixerTrack(MixerTrack track)
	{
		this.MixerTracks.Remove(this.MixerTracks.Find((MixerTrack p) => p.Clip.name == track.Clip.name));
		this.MixerTracks.Add(track);
	}

	// Token: 0x0400223E RID: 8766
	public List<MixerTrack> MixerTracks;

	// Token: 0x0400223F RID: 8767
	private EntityController controller;
}
