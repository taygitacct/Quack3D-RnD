using System;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000010 RID: 16
public class LoadAudioSettings : MonoBehaviour
{
	// Token: 0x06000079 RID: 121 RVA: 0x00006048 File Offset: 0x00004248
	private void Awake()
	{
		SettingsManager.MasterVolumeUpdated += this.SetMaster;
		SettingsManager.MasterEnabledUpdated += this.SetMaster;
		SettingsManager.SfxVolumeUpdated += this.SetSoundEffects;
		SettingsManager.SfxEnabledUpdated += this.SetSoundEffects;
		SettingsManager.MusicVolumeUpdated += this.SetBackgroundMusic;
		SettingsManager.MusicEnabledUpdated += this.SetBackgroundMusic;
		SettingsManager.CinematicVolumeUpdated += this.SetCinematic;
		SettingsManager.CinematicEnabledUpdated += this.SetCinematic;
		SettingsManager.AmbientVolumeUpdated += this.SetAmbient;
		SettingsManager.AmbientEnabledUpdated += this.SetAmbient;
	}

	// Token: 0x0600007A RID: 122 RVA: 0x000060FF File Offset: 0x000042FF
	private void Start()
	{
		this.SetMaster();
		this.SetBackgroundMusic();
		this.SetSoundEffects();
		this.SetCinematic();
		this.SetAmbient();
	}

	// Token: 0x0600007B RID: 123 RVA: 0x0000611F File Offset: 0x0000431F
	public void OnApplicationFocus(bool hasFocus)
	{
		if (SettingsManager.MasterEnabled && SettingsManager.SoundOnlyWhenFocused && Platform.IsDesktop)
		{
			this.SetMaster(hasFocus);
		}
	}

	// Token: 0x0600007C RID: 124 RVA: 0x00006148 File Offset: 0x00004348
	private void SetBackgroundMusic(bool enabled)
	{
		float num = SettingsManager.MusicVolume;
		if (enabled)
		{
			if (num <= 0.0001f)
			{
				num = 0.0001f;
			}
		}
		else
		{
			num = 1E-07f;
		}
		this.audioMixer.SetFloat("BGM Volume", Mathf.Log(num) * 20f);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00006198 File Offset: 0x00004398
	private void SetBackgroundMusic(float volume)
	{
		if (SettingsManager.MusicEnabled)
		{
			if (volume <= 0.0001f)
			{
				volume = 0.0001f;
			}
		}
		else
		{
			volume = 0.0001f;
		}
		this.audioMixer.SetFloat("BGM Volume", Mathf.Log(volume) * 20f);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x000061E8 File Offset: 0x000043E8
	private void SetBackgroundMusic()
	{
		float num = SettingsManager.MusicVolume;
		if (SettingsManager.MusicEnabled)
		{
			if (num <= 0.0001f)
			{
				num = 0.0001f;
			}
		}
		else
		{
			num = 0.0001f;
		}
		this.audioMixer.SetFloat("BGM Volume", Mathf.Log(num) * 20f);
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00006240 File Offset: 0x00004440
	private void SetSoundEffects(bool enabled)
	{
		float num = SettingsManager.SFXVolume;
		if (enabled)
		{
			if (num <= 0.0001f)
			{
				num = 0.0001f;
			}
		}
		else
		{
			num = 1E-06f;
		}
		this.audioMixer.SetFloat("SFX Volume", Mathf.Log(num) * 20f);
	}

	// Token: 0x06000080 RID: 128 RVA: 0x00006290 File Offset: 0x00004490
	private void SetSoundEffects(float volume)
	{
		if (SettingsManager.SFXEnabled)
		{
			if (volume <= 0.0001f)
			{
				volume = 0.0001f;
			}
		}
		else
		{
			volume = 1E-06f;
		}
		this.audioMixer.SetFloat("SFX Volume", Mathf.Log(volume) * 20f);
	}

	// Token: 0x06000081 RID: 129 RVA: 0x000062E0 File Offset: 0x000044E0
	private void SetSoundEffects()
	{
		float num = SettingsManager.SFXVolume;
		if (SettingsManager.SFXEnabled)
		{
			if (num <= 0.0001f)
			{
				num = 0.0001f;
			}
		}
		else
		{
			num = 1E-07f;
		}
		this.audioMixer.SetFloat("SFX Volume", Mathf.Log(num) * 20f);
	}

	// Token: 0x06000082 RID: 130 RVA: 0x00006338 File Offset: 0x00004538
	private void SetMaster(bool enabled)
	{
		float num = SettingsManager.MasterVolume;
		if (enabled)
		{
			if (num <= 0.0001f)
			{
				num = 0.0001f;
			}
		}
		else
		{
			num = 1E-07f;
		}
		this.audioMixer.SetFloat("Master Volume", Mathf.Log(num) * 20f);
	}

	// Token: 0x06000083 RID: 131 RVA: 0x00006388 File Offset: 0x00004588
	private void SetMaster(float volume)
	{
		if (SettingsManager.MasterEnabled)
		{
			if (volume <= 0.0001f)
			{
				volume = 0.0001f;
			}
		}
		else
		{
			volume = 1E-07f;
		}
		this.audioMixer.SetFloat("Master Volume", Mathf.Log(volume) * 20f);
	}

	// Token: 0x06000084 RID: 132 RVA: 0x000063D8 File Offset: 0x000045D8
	private void SetMaster()
	{
		float num = SettingsManager.MasterVolume;
		if (SettingsManager.MasterEnabled)
		{
			if (num <= 0.0001f)
			{
				num = 0.0001f;
			}
		}
		else
		{
			num = 1E-07f;
		}
		this.audioMixer.SetFloat("Master Volume", Mathf.Log(num) * 20f);
	}

	// Token: 0x06000085 RID: 133 RVA: 0x00006430 File Offset: 0x00004630
	private void SetCinematic(bool enabled)
	{
		float num = SettingsManager.CinematicVolume;
		if (enabled)
		{
			if (num <= 0.0001f)
			{
				num = 0.0001f;
			}
		}
		else
		{
			num = 1E-07f;
		}
		this.audioMixer.SetFloat("Cinematic Volume", Mathf.Log(num) * 20f);
	}

	// Token: 0x06000086 RID: 134 RVA: 0x00006480 File Offset: 0x00004680
	private void SetCinematic(float volume)
	{
		if (SettingsManager.CinematicEnabled)
		{
			if (volume <= 0.0001f)
			{
				volume = 0.0001f;
			}
		}
		else
		{
			volume = 1E-07f;
		}
		this.audioMixer.SetFloat("Cinematic Volume", Mathf.Log(volume) * 20f);
	}

	// Token: 0x06000087 RID: 135 RVA: 0x000064D0 File Offset: 0x000046D0
	private void SetCinematic()
	{
		float num = SettingsManager.CinematicVolume;
		if (SettingsManager.CinematicEnabled)
		{
			if (num <= 0.0001f)
			{
				num = 0.0001f;
			}
		}
		else
		{
			num = 1E-07f;
		}
		this.audioMixer.SetFloat("Cinematic Volume", Mathf.Log(num) * 20f);
	}

	// Token: 0x06000088 RID: 136 RVA: 0x00006528 File Offset: 0x00004728
	private void SetAmbient(bool enabled)
	{
		float num = SettingsManager.AmbientVolume;
		if (enabled)
		{
			if (num <= 0.0001f)
			{
				num = 0.0001f;
			}
		}
		else
		{
			num = 1E-07f;
		}
		this.audioMixer.SetFloat("Ambient Volume", Mathf.Log(num) * 20f);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x00006578 File Offset: 0x00004778
	private void SetAmbient(float volume)
	{
		if (SettingsManager.AmbientEnabled)
		{
			if (volume <= 0.0001f)
			{
				volume = 0.0001f;
			}
		}
		else
		{
			volume = 1E-07f;
		}
		this.audioMixer.SetFloat("Ambient Volume", Mathf.Log(volume) * 20f);
	}

	// Token: 0x0600008A RID: 138 RVA: 0x000065C8 File Offset: 0x000047C8
	private void SetAmbient()
	{
		float num = SettingsManager.AmbientVolume;
		if (SettingsManager.AmbientEnabled)
		{
			if (num <= 0.0001f)
			{
				num = 0.0001f;
			}
		}
		else
		{
			num = 1E-07f;
		}
		this.audioMixer.SetFloat("Ambient Volume", Mathf.Log(num) * 20f);
	}

	// Token: 0x0600008B RID: 139 RVA: 0x00006620 File Offset: 0x00004820
	private void OnDisable()
	{
		SettingsManager.MasterVolumeUpdated -= this.SetMaster;
		SettingsManager.MasterEnabledUpdated -= this.SetMaster;
		SettingsManager.SfxVolumeUpdated -= this.SetSoundEffects;
		SettingsManager.SfxEnabledUpdated -= this.SetSoundEffects;
		SettingsManager.MusicVolumeUpdated -= this.SetBackgroundMusic;
		SettingsManager.MusicEnabledUpdated -= this.SetBackgroundMusic;
		SettingsManager.CinematicVolumeUpdated -= this.SetCinematic;
		SettingsManager.CinematicEnabledUpdated -= this.SetCinematic;
	}

	// Token: 0x04000074 RID: 116
	public AudioMixer audioMixer;

	// Token: 0x04000075 RID: 117
	public AudioMixerGroup masterChannel;

	// Token: 0x04000076 RID: 118
	public AudioMixerGroup soundEffectsChannel;

	// Token: 0x04000077 RID: 119
	public AudioMixerGroup backgroundMusicChannel;

	// Token: 0x04000078 RID: 120
	public AudioMixerGroup cinematicChannel;

	// Token: 0x04000079 RID: 121
	public AudioMixerGroup ambientChannel;
}
