using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200000F RID: 15
public class AudioSourceUtilities : MonoBehaviour
{
	// Token: 0x06000072 RID: 114 RVA: 0x00005F94 File Offset: 0x00004194
	private void Awake()
	{
		this.myAudioSource = base.GetComponent<AudioSource>();
	}

	// Token: 0x06000073 RID: 115 RVA: 0x00005FA2 File Offset: 0x000041A2
	public void PlayClip(AudioClip audioClip)
	{
		if (this.blend != null)
		{
			base.StopCoroutine(this.blend);
		}
		this.blend = base.StartCoroutine(this.Blend(audioClip));
	}

	// Token: 0x06000074 RID: 116 RVA: 0x00005FCB File Offset: 0x000041CB
	public string CurrentClipName()
	{
		if (this.myAudioSource != null && this.myAudioSource.clip != null)
		{
			return this.myAudioSource.clip.name;
		}
		return "";
	}

	// Token: 0x06000075 RID: 117 RVA: 0x00006004 File Offset: 0x00004204
	private IEnumerator Blend(AudioClip audioClip)
	{
		if (this.myAudioSource.isPlaying)
		{
			if (this.myAudioSource.clip != audioClip)
			{
				while (this.myAudioSource.volume > 0.0001f && SettingsManager.MusicEnabled)
				{
					this.myAudioSource.volume -= Time.deltaTime / 3f;
					yield return null;
				}
				this.myAudioSource.clip = audioClip;
				this.myAudioSource.volume = 0f;
				this.myAudioSource.enabled = true;
				this.myAudioSource.Play();
			}
			float targetVolume;
			do
			{
				targetVolume = 1f;
				this.myAudioSource.volume += Time.deltaTime / 3f;
				if (this.myAudioSource.volume > targetVolume)
				{
					this.myAudioSource.volume = targetVolume;
				}
				yield return null;
			}
			while (this.myAudioSource.volume < targetVolume);
		}
		else
		{
			this.myAudioSource.clip = audioClip;
			this.myAudioSource.volume = 0f;
			this.myAudioSource.enabled = true;
			this.myAudioSource.Play();
			float targetVolume;
			do
			{
				targetVolume = 1f;
				this.myAudioSource.volume += Time.deltaTime / 3f;
				if (this.myAudioSource.volume > targetVolume)
				{
					this.myAudioSource.volume = targetVolume;
				}
				yield return null;
			}
			while (this.myAudioSource.volume < targetVolume);
		}
		this.blend = null;
		yield break;
	}

	// Token: 0x06000076 RID: 118 RVA: 0x0000601A File Offset: 0x0000421A
	public void FadeAndStop(float fadeSpeed)
	{
		base.StartCoroutine(this.FadeOut(fadeSpeed));
	}

	// Token: 0x06000077 RID: 119 RVA: 0x0000602A File Offset: 0x0000422A
	private IEnumerator FadeOut(float fadeSpeed)
	{
		while (this.myAudioSource.volume > 0f)
		{
			yield return new WaitForEndOfFrame();
			this.myAudioSource.volume -= Time.deltaTime * fadeSpeed;
		}
		yield break;
	}

	// Token: 0x04000071 RID: 113
	private const float BlendTime = 3f;

	// Token: 0x04000072 RID: 114
	private AudioSource myAudioSource;

	// Token: 0x04000073 RID: 115
	private Coroutine blend;
}
