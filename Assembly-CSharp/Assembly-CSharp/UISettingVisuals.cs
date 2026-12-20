using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000614 RID: 1556
public class UISettingVisuals : MonoBehaviour
{
	// Token: 0x06002791 RID: 10129 RVA: 0x000E8EF3 File Offset: 0x000E70F3
	private void OnEnable()
	{
		this.Init();
		this.UISettings.SetAvailableOptions();
		this.Table.Reposition();
	}

	// Token: 0x06002792 RID: 10130 RVA: 0x000E8F14 File Offset: 0x000E7114
	private void Init()
	{
		if (Platform.IsDesktop || Platform.IsEditor)
		{
			this.InitResolution();
		}
		this.InitFpsLimit();
		this.InitMountPhysics();
		this.DisplayModeDropdown.SetToIndex(SettingsManager.DisplayMode, true);
		this.VsyncDropdown.SetToIndex(SettingsManager.VerticalSync, true);
		this.GraphicsPresetDropdown.SetToIndex(SettingsManager.GraphicsQuality, true);
		this.graphicsPreset = SettingsManager.GraphicsQuality;
		this.TextureQualityDropdown.SetToIndex(SettingsManager.TextureQuality, true);
		this.AnisotropicDropdown.SetToIndex(SettingsManager.AnisotropicFilter, true);
		this.AntiAliasingDropdown.SetToIndex(SettingsManager.AntiAliasing, true);
		this.ShadowQualityDropdown.SetToIndex(SettingsManager.ShadowQuality, true);
		this.ShadowDistanceDropdown.SetToIndex(SettingsManager.ShadowDistance, true);
		this.ParticleQualityDropdown.SetToIndex(SettingsManager.ParticleRaycasts, true);
		this.HDParticleDropdown.SetToIndex(SettingsManager.ParticleQuality, true);
		this.DrawDistanceDropdown.SetToIndex(SettingsManager.DrawDistance, true);
		this.ParticleLimitDropdown.SetToIndex(SettingsManager.ParticleLimit, true);
		this.InterfaceModeDropdown.SetToIndex(SettingsManager.InterfaceMode, true);
		this.GrassSlider.SetValue(SettingsManager.GrassDistance, this.GrassDistanceRange);
		this.VignetteOpacitySlider.SetValue(SettingsManager.VignetteOpacity, this.VignetteOpacityRange);
		this.DepthToggle.value = SettingsManager.UseDepthOfField;
		this.BloomToggle.value = SettingsManager.UseBloom;
		this.GrassToggle.value = SettingsManager.ShowMobileGrass;
		this.HideRidersToggle.value = SettingsManager.HideOtherRiders;
	}

	// Token: 0x06002793 RID: 10131 RVA: 0x000E90FC File Offset: 0x000E72FC
	private void InitResolution()
	{
		this.ResolutionDropdown.Clear();
		foreach (Resolution resolution in SettingsManager.AvailableResolutions)
		{
			this.ResolutionDropdown.AddItem(SettingsManager.ResolutionName(resolution));
		}
		string value = SettingsManager.ResolutionName(SettingsManager.CurrentResolution);
		this.ResolutionDropdown.Set(value, true);
	}

	// Token: 0x06002794 RID: 10132 RVA: 0x000E917C File Offset: 0x000E737C
	private void InitFpsLimit()
	{
		this.FpsLimitDropdown.Clear();
		foreach (int num in SettingsManager.AvailableFpsLimits)
		{
			string text = (num == -1) ? "Unlimited" : (num.ToString() + " fps");
			this.FpsLimitDropdown.AddItem(text);
		}
		this.FpsLimitDropdown.SetToIndex(SettingsManager.FpsLimit, true);
	}

	// Token: 0x06002795 RID: 10133 RVA: 0x000E9214 File Offset: 0x000E7414
	private void InitMountPhysics()
	{
		if (this.MountPhysicsDropdown == null)
		{
			return;
		}
		this.MountPhysicsDropdown.Clear();
		foreach (string text in UISettingVisuals.MountPhysicsOptions)
		{
			this.MountPhysicsDropdown.AddItem(text);
		}
		this.MountPhysicsDropdown.SetToIndex(SettingsManager.MountPhysics, true);
	}

	// Token: 0x06002796 RID: 10134 RVA: 0x000E9278 File Offset: 0x000E7478
	public void ResetToDefault()
	{
		this.ResolutionDropdown.SetToIndex(this.ResolutionDropdown.items.Count - 1, true);
		this.DisplayModeDropdown.SetToIndex(SettingsManager.DisplayMode.Default, true);
		this.VsyncDropdown.SetToIndex(SettingsManager.VerticalSync.Default, true);
		this.FpsLimitDropdown.SetToIndex(SettingsManager.FpsLimit.Default, true);
		this.GraphicsPresetDropdown.SetToIndex(SettingsManager.GraphicsQuality.Default, true);
		this.graphicsPreset = SettingsManager.GraphicsQuality.Default;
		this.TextureQualityDropdown.SetToIndex(SettingsManager.TextureQuality.Default, true);
		this.AnisotropicDropdown.SetToIndex(SettingsManager.AnisotropicFilter.Default, true);
		this.AntiAliasingDropdown.SetToIndex(SettingsManager.AntiAliasing.Default, true);
		this.ShadowQualityDropdown.SetToIndex(SettingsManager.ShadowQuality.Default, true);
		this.ShadowDistanceDropdown.SetToIndex(SettingsManager.ShadowDistance.Default, true);
		this.ParticleQualityDropdown.SetToIndex(SettingsManager.ParticleRaycasts.Default, true);
		this.HDParticleDropdown.SetToIndex(SettingsManager.ParticleQuality.Default, true);
		this.DrawDistanceDropdown.SetToIndex(SettingsManager.DrawDistance.Default, true);
		this.ParticleLimitDropdown.SetToIndex(SettingsManager.ParticleLimit.Default, true);
		this.InterfaceModeDropdown.SetToIndex(SettingsManager.InterfaceMode.Default, true);
		this.GrassSlider.SetValue(SettingsManager.GrassDistance.Default, this.GrassDistanceRange);
		this.VignetteOpacitySlider.SetValue(SettingsManager.VignetteOpacity.Default, this.VignetteOpacityRange);
		this.DepthToggle.value = SettingsManager.UseDepthOfField.Default;
		this.BloomToggle.value = SettingsManager.UseBloom.Default;
		this.GrassToggle.value = SettingsManager.ShowMobileGrass.Default;
		this.HideRidersToggle.value = SettingsManager.HideOtherRiders.Default;
		if (this.MountPhysicsDropdown != null)
		{
			this.MountPhysicsDropdown.SetToIndex(SettingsManager.MountPhysics.Default, true);
		}
	}

	// Token: 0x06002797 RID: 10135 RVA: 0x000E9498 File Offset: 0x000E7698
	public void SaveSettings()
	{
		SettingsManager.SaveAndApplyResolutionSettings(this.ResolutionDropdown.CurrentIndex(), this.DisplayModeDropdown.CurrentIndex());
		SettingsManager.SaveGraphicsSettings(this.graphicsPreset, this.TextureQualityDropdown.CurrentIndex(), this.AnisotropicDropdown.CurrentIndex(), this.AntiAliasingDropdown.CurrentIndex(), this.ShadowQualityDropdown.CurrentIndex(), this.ShadowDistanceDropdown.CurrentIndex(), this.ParticleQualityDropdown.CurrentIndex(), this.HDParticleDropdown.CurrentIndex(), this.DrawDistanceDropdown.CurrentIndex(), this.ParticleLimitDropdown.CurrentIndex(), this.GrassSlider.GetValue(this.GrassDistanceRange), this.VignetteOpacitySlider.GetValue(this.VignetteOpacityRange), this.BloomToggle.value, this.DepthToggle.value, this.VsyncDropdown.CurrentIndex(), this.FpsLimitDropdown.CurrentIndex(), this.InterfaceModeDropdown.CurrentIndex(), this.HideRidersToggle.value, (this.MountPhysicsDropdown != null) ? this.MountPhysicsDropdown.CurrentIndex() : SettingsManager.MountPhysics);
		Notification.ShowText("Settings saved successfully!", 3f);
	}

	// Token: 0x06002798 RID: 10136 RVA: 0x000E95C6 File Offset: 0x000E77C6
	public void OnVsyncChange()
	{
	}

	// Token: 0x06002799 RID: 10137 RVA: 0x000E95C8 File Offset: 0x000E77C8
	public void OnInterfaceModeChange()
	{
		Debug.Log("CHANGED " + this.InterfaceModeDropdown.CurrentIndex().ToString());
	}

	// Token: 0x0600279A RID: 10138 RVA: 0x000E95F8 File Offset: 0x000E77F8
	public void OnGraphicsPresetChange()
	{
		this.graphicsPreset = this.GraphicsPresetDropdown.CurrentIndex();
		switch (this.GraphicsPresetDropdown.CurrentIndex())
		{
		case 0:
			this.TextureQualityDropdown.SetToIndex(0, true);
			this.AnisotropicDropdown.SetToIndex(0, true);
			this.AntiAliasingDropdown.SetToIndex(0, true);
			this.ShadowQualityDropdown.SetToIndex(0, true);
			this.ShadowDistanceDropdown.SetToIndex(0, true);
			this.ParticleQualityDropdown.SetToIndex(0, true);
			this.HDParticleDropdown.SetToIndex(0, true);
			this.DrawDistanceDropdown.SetToIndex(0, true);
			this.ParticleLimitDropdown.SetToIndex(0, true);
			this.GrassSlider.SetValue(0f, this.GrassDistanceRange);
			return;
		case 1:
			this.TextureQualityDropdown.SetToIndex(1, true);
			this.AnisotropicDropdown.SetToIndex(0, true);
			this.AntiAliasingDropdown.SetToIndex(0, true);
			this.ShadowQualityDropdown.SetToIndex(0, true);
			this.ShadowDistanceDropdown.SetToIndex(0, true);
			this.ParticleQualityDropdown.SetToIndex(1, true);
			this.HDParticleDropdown.SetToIndex(0, true);
			this.DrawDistanceDropdown.SetToIndex(0, true);
			this.ParticleLimitDropdown.SetToIndex(1, true);
			this.GrassSlider.SetValue(0f, this.GrassDistanceRange);
			return;
		case 2:
			this.TextureQualityDropdown.SetToIndex(1, true);
			this.AnisotropicDropdown.SetToIndex(1, true);
			this.AntiAliasingDropdown.SetToIndex(0, true);
			this.ShadowQualityDropdown.SetToIndex(1, true);
			this.ShadowDistanceDropdown.SetToIndex(0, true);
			this.ParticleQualityDropdown.SetToIndex(2, true);
			this.HDParticleDropdown.SetToIndex(0, true);
			this.DrawDistanceDropdown.SetToIndex(1, true);
			this.ParticleLimitDropdown.SetToIndex(2, true);
			this.GrassSlider.SetValue(0f, this.GrassDistanceRange);
			return;
		case 3:
			this.TextureQualityDropdown.SetToIndex(1, true);
			this.AnisotropicDropdown.SetToIndex(1, true);
			this.AntiAliasingDropdown.SetToIndex(0, true);
			this.ShadowQualityDropdown.SetToIndex(2, true);
			this.ShadowDistanceDropdown.SetToIndex(1, true);
			this.ParticleQualityDropdown.SetToIndex(3, true);
			this.HDParticleDropdown.SetToIndex(0, true);
			this.DrawDistanceDropdown.SetToIndex(2, true);
			this.ParticleLimitDropdown.SetToIndex(3, true);
			this.GrassSlider.SetValue(60f, this.GrassDistanceRange);
			return;
		case 4:
			this.TextureQualityDropdown.SetToIndex(2, true);
			this.AnisotropicDropdown.SetToIndex(2, true);
			this.AntiAliasingDropdown.SetToIndex(0, true);
			this.ShadowQualityDropdown.SetToIndex(3, true);
			this.ShadowDistanceDropdown.SetToIndex(2, true);
			this.ParticleQualityDropdown.SetToIndex(4, true);
			this.HDParticleDropdown.SetToIndex(0, true);
			this.DrawDistanceDropdown.SetToIndex(3, true);
			this.ParticleLimitDropdown.SetToIndex(4, true);
			this.GrassSlider.SetValue(200f, this.GrassDistanceRange);
			return;
		case 5:
			this.TextureQualityDropdown.SetToIndex(2, true);
			this.AnisotropicDropdown.SetToIndex(2, true);
			this.AntiAliasingDropdown.SetToIndex(2, true);
			this.ShadowQualityDropdown.SetToIndex(4, true);
			this.ShadowDistanceDropdown.SetToIndex(3, true);
			this.ParticleQualityDropdown.SetToIndex(5, true);
			this.HDParticleDropdown.SetToIndex(1, true);
			this.DrawDistanceDropdown.SetToIndex(4, true);
			this.ParticleLimitDropdown.SetToIndex(5, true);
			this.GrassSlider.SetValue(400f, this.GrassDistanceRange);
			return;
		default:
			return;
		}
	}

	// Token: 0x04002561 RID: 9569
	public UIPopupList ResolutionDropdown;

	// Token: 0x04002562 RID: 9570
	public UIPopupList DisplayModeDropdown;

	// Token: 0x04002563 RID: 9571
	public UIPopupList VsyncDropdown;

	// Token: 0x04002564 RID: 9572
	public UIPopupList FpsLimitDropdown;

	// Token: 0x04002565 RID: 9573
	public UIPopupList GraphicsPresetDropdown;

	// Token: 0x04002566 RID: 9574
	public UIPopupList TextureQualityDropdown;

	// Token: 0x04002567 RID: 9575
	public UIPopupList AnisotropicDropdown;

	// Token: 0x04002568 RID: 9576
	public UIPopupList AntiAliasingDropdown;

	// Token: 0x04002569 RID: 9577
	public UIPopupList ShadowQualityDropdown;

	// Token: 0x0400256A RID: 9578
	public UIPopupList ShadowDistanceDropdown;

	// Token: 0x0400256B RID: 9579
	public UIPopupList ParticleQualityDropdown;

	// Token: 0x0400256C RID: 9580
	public UIPopupList HDParticleDropdown;

	// Token: 0x0400256D RID: 9581
	public UIPopupList DrawDistanceDropdown;

	// Token: 0x0400256E RID: 9582
	public UIPopupList ParticleLimitDropdown;

	// Token: 0x0400256F RID: 9583
	public UIPopupList InterfaceModeDropdown;

	// Token: 0x04002570 RID: 9584
	public UIPopupList MountPhysicsDropdown;

	// Token: 0x04002571 RID: 9585
	private static readonly string[] MountPhysicsOptions = new string[]
	{
		"All Mounts",
		"My Mount Only",
		"Off"
	};

	// Token: 0x04002572 RID: 9586
	public UISlider GrassSlider;

	// Token: 0x04002573 RID: 9587
	public UISlider VignetteOpacitySlider;

	// Token: 0x04002574 RID: 9588
	private readonly Vector2 GrassDistanceRange = new Vector2(0f, 400f);

	// Token: 0x04002575 RID: 9589
	private readonly Vector2 VignetteOpacityRange = new Vector2(0f, 1f);

	// Token: 0x04002576 RID: 9590
	public UIToggle BloomToggle;

	// Token: 0x04002577 RID: 9591
	public UIToggle HideRidersToggle;

	// Token: 0x04002578 RID: 9592
	public UIToggle DepthToggle;

	// Token: 0x04002579 RID: 9593
	public UIToggle GrassToggle;

	// Token: 0x0400257A RID: 9594
	[FormerlySerializedAs("GraphicsBox")]
	public UISettings UISettings;

	// Token: 0x0400257B RID: 9595
	public UITable Table;

	// Token: 0x0400257C RID: 9596
	public int graphicsPreset;
}
