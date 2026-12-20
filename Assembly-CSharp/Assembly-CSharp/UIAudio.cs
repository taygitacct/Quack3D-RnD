using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x0200060F RID: 1551
public class UIAudio : MonoBehaviour
{
	// Token: 0x06002728 RID: 10024 RVA: 0x000E6AB0 File Offset: 0x000E4CB0
	public void OnEnable()
	{
		this.MasterSlider.value = SettingsManager.MasterVolume;
		this.MusicSlider.value = SettingsManager.MusicVolume;
		this.SFXSlider.value = SettingsManager.SFXVolume;
		this.CinematicSlider.value = SettingsManager.CinematicVolume;
		this.AmbientSlider.value = SettingsManager.AmbientVolume;
		this.btnMaster.value = SettingsManager.MasterEnabled;
		this.btnMusic.value = SettingsManager.MusicEnabled;
		this.btnSound.value = SettingsManager.SFXEnabled;
		this.btnCinematic.value = SettingsManager.CinematicEnabled;
		this.btnAmbient.value = SettingsManager.AmbientEnabled;
		this.btnFocus.value = SettingsManager.SoundOnlyWhenFocused;
		this.UISettings.SetAvailableOptions();
		this.Table.Reposition();
		UISlider musicSlider = this.MusicSlider;
		musicSlider.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Combine(musicSlider.onDragFinished, new UIProgressBar.OnDragFinished(this.OnMusicSliderDragFinished));
		UISlider masterSlider = this.MasterSlider;
		masterSlider.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Combine(masterSlider.onDragFinished, new UIProgressBar.OnDragFinished(this.OnMasterSliderDragFinished));
		UISlider sfxslider = this.SFXSlider;
		sfxslider.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Combine(sfxslider.onDragFinished, new UIProgressBar.OnDragFinished(this.OnSoundSliderDragFinished));
		UISlider cinematicSlider = this.CinematicSlider;
		cinematicSlider.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Combine(cinematicSlider.onDragFinished, new UIProgressBar.OnDragFinished(this.OnCinematicSliderDragFinished));
		UISlider ambientSlider = this.AmbientSlider;
		ambientSlider.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Combine(ambientSlider.onDragFinished, new UIProgressBar.OnDragFinished(this.OnAmbientSliderDragFinished));
	}

	// Token: 0x06002729 RID: 10025 RVA: 0x000E6C80 File Offset: 0x000E4E80
	public void OnDisable()
	{
		UISlider musicSlider = this.MusicSlider;
		musicSlider.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Remove(musicSlider.onDragFinished, new UIProgressBar.OnDragFinished(this.OnMusicSliderDragFinished));
		UISlider masterSlider = this.MasterSlider;
		masterSlider.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Remove(masterSlider.onDragFinished, new UIProgressBar.OnDragFinished(this.OnMasterSliderDragFinished));
		UISlider sfxslider = this.SFXSlider;
		sfxslider.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Remove(sfxslider.onDragFinished, new UIProgressBar.OnDragFinished(this.OnSoundSliderDragFinished));
		UISlider cinematicSlider = this.CinematicSlider;
		cinematicSlider.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Remove(cinematicSlider.onDragFinished, new UIProgressBar.OnDragFinished(this.OnCinematicSliderDragFinished));
		UISlider ambientSlider = this.AmbientSlider;
		ambientSlider.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Remove(ambientSlider.onDragFinished, new UIProgressBar.OnDragFinished(this.OnAmbientSliderDragFinished));
	}

	// Token: 0x0600272A RID: 10026 RVA: 0x000E6D50 File Offset: 0x000E4F50
	public void ResetToDefault()
	{
		this.MasterSlider.value = SettingsManager.MasterVolume.Default;
		SettingsManager.MasterVolume.SaveToPrefs(true);
		this.MusicSlider.value = SettingsManager.MusicVolume.Default;
		SettingsManager.MusicVolume.SaveToPrefs(true);
		this.SFXSlider.value = SettingsManager.SFXVolume.Default;
		SettingsManager.SFXVolume.SaveToPrefs(true);
		this.CinematicSlider.value = SettingsManager.CinematicVolume.Default;
		SettingsManager.CinematicVolume.SaveToPrefs(true);
		this.AmbientSlider.value = SettingsManager.AmbientVolume.Default;
		SettingsManager.AmbientVolume.SaveToPrefs(true);
		this.btnMaster.value = SettingsManager.MasterEnabled.Default;
		SettingsManager.MasterEnabled.SaveToPrefs(true);
		this.btnMusic.value = SettingsManager.MusicEnabled.Default;
		SettingsManager.MusicEnabled.SaveToPrefs(true);
		this.btnSound.value = SettingsManager.SFXEnabled.Default;
		SettingsManager.SFXEnabled.SaveToPrefs(true);
		this.btnCinematic.value = SettingsManager.CinematicEnabled.Default;
		SettingsManager.CinematicEnabled.SaveToPrefs(true);
		this.btnAmbient.value = SettingsManager.AmbientEnabled.Default;
		SettingsManager.AmbientEnabled.SaveToPrefs(true);
		this.btnFocus.value = SettingsManager.SoundOnlyWhenFocused;
		SettingsManager.SoundOnlyWhenFocused.SaveToPrefs(true);
	}

	// Token: 0x0600272B RID: 10027 RVA: 0x000E6EBD File Offset: 0x000E50BD
	public void OnMasterChange()
	{
		if (this.btnMaster.value != SettingsManager.MasterEnabled)
		{
			SettingsManager.MasterEnabled.Set(this.btnMaster.value, true, true, true);
		}
	}

	// Token: 0x0600272C RID: 10028 RVA: 0x000E6EEE File Offset: 0x000E50EE
	public void OnMusicChange()
	{
		if (this.btnMusic.value != SettingsManager.MusicEnabled)
		{
			SettingsManager.MusicEnabled.Set(this.btnMusic.value, true, true, true);
		}
	}

	// Token: 0x0600272D RID: 10029 RVA: 0x000E6F1F File Offset: 0x000E511F
	public void OnSoundChange()
	{
		if (this.btnSound.value != SettingsManager.SFXEnabled)
		{
			SettingsManager.SFXEnabled.Set(this.btnSound.value, true, true, true);
		}
	}

	// Token: 0x0600272E RID: 10030 RVA: 0x000E6F50 File Offset: 0x000E5150
	public void OnCinematicChange()
	{
		if (this.btnCinematic.value != SettingsManager.CinematicEnabled)
		{
			SettingsManager.CinematicEnabled.Set(this.btnCinematic.value, true, true, true);
		}
	}

	// Token: 0x0600272F RID: 10031 RVA: 0x000E6F81 File Offset: 0x000E5181
	public void OnAmbientChange()
	{
		if (this.btnAmbient.value != SettingsManager.AmbientEnabled)
		{
			SettingsManager.AmbientEnabled.Set(this.btnAmbient.value, true, true, true);
		}
	}

	// Token: 0x06002730 RID: 10032 RVA: 0x000E6FB2 File Offset: 0x000E51B2
	public void OnFocusChange()
	{
		if (this.btnFocus.value != SettingsManager.SoundOnlyWhenFocused)
		{
			SettingsManager.SoundOnlyWhenFocused.Set(this.btnFocus.value, true, true, true);
		}
	}

	// Token: 0x06002731 RID: 10033 RVA: 0x000E6FE3 File Offset: 0x000E51E3
	private void OnMasterSliderDragFinished()
	{
		SettingsManager.MasterVolume.SaveToPrefs(true);
	}

	// Token: 0x06002732 RID: 10034 RVA: 0x000E6FF0 File Offset: 0x000E51F0
	private void OnMusicSliderDragFinished()
	{
		SettingsManager.MusicVolume.SaveToPrefs(true);
	}

	// Token: 0x06002733 RID: 10035 RVA: 0x000E6FFD File Offset: 0x000E51FD
	private void OnSoundSliderDragFinished()
	{
		SettingsManager.SFXVolume.SaveToPrefs(true);
	}

	// Token: 0x06002734 RID: 10036 RVA: 0x000E700A File Offset: 0x000E520A
	private void OnCinematicSliderDragFinished()
	{
		SettingsManager.CinematicVolume.SaveToPrefs(true);
	}

	// Token: 0x06002735 RID: 10037 RVA: 0x000E7017 File Offset: 0x000E5217
	private void OnAmbientSliderDragFinished()
	{
		SettingsManager.AmbientVolume.SaveToPrefs(true);
	}

	// Token: 0x06002736 RID: 10038 RVA: 0x000E7024 File Offset: 0x000E5224
	public void OnMasterSliderChange()
	{
		SettingsManager.MasterVolume.Set(this.MasterSlider.value, false, false, true);
	}

	// Token: 0x06002737 RID: 10039 RVA: 0x000E703E File Offset: 0x000E523E
	public void OnMusicSliderChange()
	{
		SettingsManager.MusicVolume.Set(this.MusicSlider.value, false, false, true);
	}

	// Token: 0x06002738 RID: 10040 RVA: 0x000E7058 File Offset: 0x000E5258
	public void OnSoundSliderChange()
	{
		SettingsManager.SFXVolume.Set(this.SFXSlider.value, false, false, true);
	}

	// Token: 0x06002739 RID: 10041 RVA: 0x000E7072 File Offset: 0x000E5272
	public void OnCinematicSliderChange()
	{
		SettingsManager.CinematicVolume.Set(this.CinematicSlider.value, false, false, true);
	}

	// Token: 0x0600273A RID: 10042 RVA: 0x000E708C File Offset: 0x000E528C
	public void OnAmbientSliderChange()
	{
		SettingsManager.AmbientVolume.Set(this.AmbientSlider.value, false, false, true);
	}

	// Token: 0x040024FD RID: 9469
	public UIToggle btnMaster;

	// Token: 0x040024FE RID: 9470
	public UIToggle btnMusic;

	// Token: 0x040024FF RID: 9471
	public UIToggle btnSound;

	// Token: 0x04002500 RID: 9472
	public UIToggle btnCinematic;

	// Token: 0x04002501 RID: 9473
	public UIToggle btnAmbient;

	// Token: 0x04002502 RID: 9474
	public UISlider MasterSlider;

	// Token: 0x04002503 RID: 9475
	public UISlider MusicSlider;

	// Token: 0x04002504 RID: 9476
	public UISlider SFXSlider;

	// Token: 0x04002505 RID: 9477
	public UISlider CinematicSlider;

	// Token: 0x04002506 RID: 9478
	public UISlider AmbientSlider;

	// Token: 0x04002507 RID: 9479
	[FormerlySerializedAs("GraphicsBox")]
	public UISettings UISettings;

	// Token: 0x04002508 RID: 9480
	public UITable Table;

	// Token: 0x04002509 RID: 9481
	public UIToggle btnFocus;
}
