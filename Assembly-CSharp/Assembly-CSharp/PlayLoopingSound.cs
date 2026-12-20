using System;
using System.Linq;
using UnityEngine;

// Token: 0x0200024C RID: 588
[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(SelectChannel))]
public class PlayLoopingSound : MonoBehaviour
{
	// Token: 0x06000FEB RID: 4075 RVA: 0x0005D745 File Offset: 0x0005B945
	private void Awake()
	{
		this.myAudioSource = base.GetComponent<AudioSource>();
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x0005D753 File Offset: 0x0005B953
	private void Start()
	{
		this.StartSound();
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x0005D75C File Offset: 0x0005B95C
	private void StartSound()
	{
		if (string.IsNullOrEmpty(this.SFXName) || AudioManager.gameSFXPlayer == null)
		{
			return;
		}
		MixerTrack mixerTrack = AudioManager.gameSFXPlayer.MixerTracks.FirstOrDefault((MixerTrack x) => string.Compare(x.Name, this.SFXName, StringComparison.OrdinalIgnoreCase) == 0);
		if (mixerTrack == null)
		{
			Debug.LogError("Can't play looping SFX " + this.SFXName + " since mixer track returned null");
			return;
		}
		if (this.myAudioSource == null)
		{
			this.myAudioSource = base.gameObject.AddComponent<AudioSource>();
		}
		this.myAudioSource.loop = true;
		this.myAudioSource.clip = mixerTrack.Clip;
		this.myAudioSource.spatialBlend = 0f;
		this.myAudioSource.volume = (mixerTrack.MinVolume + mixerTrack.MinVolume) * 0.1f;
	}

	// Token: 0x04000BBE RID: 3006
	public string SFXName;

	// Token: 0x04000BBF RID: 3007
	private AudioSource myAudioSource;
}
