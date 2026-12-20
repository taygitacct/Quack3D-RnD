using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000611 RID: 1553
public class UISettingGeneral : MonoBehaviour
{
	// Token: 0x06002741 RID: 10049 RVA: 0x000E7164 File Offset: 0x000E5364
	public void OnEnable()
	{
		if (Platform.IsMobile)
		{
			this.CameraSpeedRange = new Vector2(5f, 20f);
		}
		UISlider cameraSpeed = this.CameraSpeed;
		cameraSpeed.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Combine(cameraSpeed.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveCameraSettings));
		UISlider zoomSpeed = this.ZoomSpeed;
		zoomSpeed.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Combine(zoomSpeed.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveCameraSettings));
		UISlider fov = this.FOV;
		fov.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Combine(fov.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveCameraSettings));
		UISlider cameraShake = this.CameraShake;
		cameraShake.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Combine(cameraShake.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveCameraSettings));
		UISlider windowSize = this.WindowSize;
		windowSize.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Combine(windowSize.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveMenuSize));
		UISlider turnSpeed = this.TurnSpeed;
		turnSpeed.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Combine(turnSpeed.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveTurnSpeed));
		UISlider chatTextSize = this.ChatTextSize;
		chatTextSize.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Combine(chatTextSize.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveChatTextSize));
		UISlider chatBackgroundOpacity = this.ChatBackgroundOpacity;
		chatBackgroundOpacity.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Combine(chatBackgroundOpacity.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveChatBackgroundOpacity));
		this.toggleWhisper.value = SettingsManager.CanGetWhispers;
		this.toggleFriends.value = SettingsManager.CanGetFriendRequests;
		this.togglePartyInvites.value = SettingsManager.CanGetPartyInvites;
		this.toggleGuildInvites.value = SettingsManager.CanGetGuildInvites;
		this.toggleGoto.value = SettingsManager.IsGotoOn;
		this.togglePvPDuelRequests.value = SettingsManager.CanGetPvPDuelRequests;
		this.toggleTargetHighlighting.value = SettingsManager.IsTargetHighlightOn;
		this.toggleTargetArrow.value = SettingsManager.IsTargetArrowOn;
		this.toggleMyName.value = SettingsManager.IsMyNameOn;
		this.toggleMyTitle.value = SettingsManager.IsMyTitleOn;
		this.toggleMyHealth.value = SettingsManager.IsMyHealthBarOn;
		this.toggleMyGuildTag.value = SettingsManager.IsMyGuildTagOn;
		this.togglePlayerNames.value = SettingsManager.IsPlayerNameOn;
		this.togglePlayerTitles.value = SettingsManager.IsPlayerTitleOn;
		this.togglePlayerHealth.value = SettingsManager.IsPlayerHealthBarOn;
		this.togglePlayerGuildTags.value = SettingsManager.IsPlayerGuildTagOn;
		this.toggleNpcNames.value = SettingsManager.IsNPCNameOn;
		this.toggleNpcTitles.value = SettingsManager.IsNPCTitleOn;
		this.toggleNpcHealth.value = SettingsManager.IsNpcHealthBarOn;
		this.toggleChatBubble.value = SettingsManager.IsChatBubbleOn;
		this.SetChatWindowSizeToggle(SettingsManager.ChatWindowSize);
		this.TargetButtonType.SetToIndex(SettingsManager.TargetButtonType, true);
		this.JoystickAutorun.value = SettingsManager.IsAutoRunOn;
		this.JoystickDisableWalking.value = SettingsManager.JoystickWalkingDisabled;
		this.SetJoystickMode(SettingsManager.JoystickMode);
		this.SingleSpellAutorun.value = SettingsManager.SingleSpellCastAutorun;
		this.AreaSpellAutorun.value = SettingsManager.AreaSpellCastAutorun;
		this.AoeFaceTarget.value = SettingsManager.AoeFaceTarget;
		this.AttackNoTarget.value = SettingsManager.CanAttackWithoutTarget;
		this.PrioritizePvpTargets.value = SettingsManager.PrioritizePvpTargets;
		this.AutoSheatheWeapons.value = SettingsManager.AutoSheatheWeapons;
		this.CondenseEffects.value = SettingsManager.CondenseEffects;
		this.FPSMonitor.value = SettingsManager.FPSMonitor;
		this.LatencyMonitor.value = SettingsManager.LatencyMonitor;
		this.DebugOutputLog.value = SettingsManager.DebugOutputLog;
		this.toggleCameraZoom.value = SettingsManager.IsCameraZoomEnabled;
		this.toggleCameraX.value = SettingsManager.InvertX;
		this.toggleCameraY.value = SettingsManager.InvertY;
		this.toggleEmoteCameras.value = SettingsManager.EmoteCameras;
		this.toggleFreeCamera.value = SettingsManager.FreeCamera;
		this.toggleTargetLock.value = SettingsManager.TargetCameraLock;
		this.ChatMessageTimestamp.value = SettingsManager.IsTimestampEnabled;
		this.toggleCurrentHp.value = SettingsManager.ShowCurrentHp;
		this.toggleMaxHp.value = SettingsManager.ShowMaxHp;
		this.togglePercentHp.value = SettingsManager.ShowPercentHp;
		this.toggleCurrentRp.value = SettingsManager.ShowCurrentRp;
		this.toggleMaxRp.value = SettingsManager.ShowMaxRp;
		this.togglePercentRp.value = SettingsManager.ShowPercentRp;
		this.toggleChatFilter.value = SettingsManager.IsChatFiltered;
		this.toggleOtherPets.value = SettingsManager.OtherPetsVisible;
		this.toggleSpellErrors.value = SettingsManager.ShowSpellErrors;
		this.toggleEmotesPanelPCMode.value = SettingsManager.ToggleEmotesPanelPCMode;
		this.toggleCheckEquipmentAnimations.value = SettingsManager.ToggleCheckEquipmentAnimations;
		this.CameraSpeed.SetValue(SettingsManager.CameraSpeed, this.CameraSpeedRange);
		this.ZoomSpeed.SetValue(SettingsManager.ZoomSpeed, this.ZoomRange);
		this.FOV.SetValue(SettingsManager.FieldOfView, this.FOVRange);
		this.CameraShake.SetValue(SettingsManager.CameraShake, this.CamShakeRange);
		this.WindowSize.SetValue(SettingsManager.MenuSize, this.WindowSizeRange);
		this.ChatTextSize.SetValue((float)SettingsManager.ChatTextSize, this.ChatTextSizeRange);
		this.ChatBackgroundOpacity.SetValue(SettingsManager.ChatBackgroundOpacity, this.ChatBackgroundOpacityRange);
		this.TurnSpeed.SetValue(SettingsManager.TurnSpeed, this.TurnSpeedRange);
		this.UIWindowParent.ChangeSize();
		this.UISettings.SetAvailableOptions();
		this.Table.Reposition();
	}

	// Token: 0x06002742 RID: 10050 RVA: 0x000E7810 File Offset: 0x000E5A10
	private void OnDisable()
	{
		UISlider cameraSpeed = this.CameraSpeed;
		cameraSpeed.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Remove(cameraSpeed.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveCameraSettings));
		UISlider zoomSpeed = this.ZoomSpeed;
		zoomSpeed.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Remove(zoomSpeed.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveCameraSettings));
		UISlider fov = this.FOV;
		fov.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Remove(fov.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveCameraSettings));
		UISlider cameraShake = this.CameraShake;
		cameraShake.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Remove(cameraShake.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveCameraSettings));
		UISlider windowSize = this.WindowSize;
		windowSize.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Remove(windowSize.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveMenuSize));
		UISlider turnSpeed = this.TurnSpeed;
		turnSpeed.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Remove(turnSpeed.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveTurnSpeed));
		UISlider chatTextSize = this.ChatTextSize;
		chatTextSize.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Remove(chatTextSize.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveChatTextSize));
		UISlider chatBackgroundOpacity = this.ChatBackgroundOpacity;
		chatBackgroundOpacity.onDragFinished = (UIProgressBar.OnDragFinished)Delegate.Remove(chatBackgroundOpacity.onDragFinished, new UIProgressBar.OnDragFinished(this.SaveChatBackgroundOpacity));
	}

	// Token: 0x06002743 RID: 10051 RVA: 0x000E7955 File Offset: 0x000E5B55
	public void WindowSizeChanged()
	{
		SettingsManager.MenuSize.Set(this.WindowSize.GetValue(this.WindowSizeRange), false, false, true);
		Action windowSizeChanged = SettingsManager.WindowSizeChanged;
		if (windowSizeChanged != null)
		{
			windowSizeChanged();
		}
		this.UIWindowParent.ChangeSize();
	}

	// Token: 0x06002744 RID: 10052 RVA: 0x000E7990 File Offset: 0x000E5B90
	private void SaveMenuSize()
	{
		SettingsManager.MenuSize.Set(this.WindowSize.GetValue(this.WindowSizeRange), true, true, false);
	}

	// Token: 0x06002745 RID: 10053 RVA: 0x000E79B0 File Offset: 0x000E5BB0
	public void ChatTextSizeChanged()
	{
		SettingsManager.ChatTextSize.Set((int)this.ChatTextSize.GetValue(this.ChatTextSizeRange), false, false, true);
	}

	// Token: 0x06002746 RID: 10054 RVA: 0x000E79D1 File Offset: 0x000E5BD1
	public void SaveChatTextSize()
	{
		SettingsManager.ChatTextSize.Set((int)this.ChatTextSize.GetValue(this.ChatTextSizeRange), true, true, false);
	}

	// Token: 0x06002747 RID: 10055 RVA: 0x000E79F2 File Offset: 0x000E5BF2
	public void ChatBackgroundOpacityChanged()
	{
		SettingsManager.ChatBackgroundOpacity.Set(this.ChatBackgroundOpacity.GetValue(this.ChatBackgroundOpacityRange), false, false, true);
	}

	// Token: 0x06002748 RID: 10056 RVA: 0x000E7A12 File Offset: 0x000E5C12
	public void SaveChatBackgroundOpacity()
	{
		SettingsManager.ChatBackgroundOpacity.Set(this.ChatBackgroundOpacity.GetValue(this.ChatBackgroundOpacityRange), true, true, false);
	}

	// Token: 0x06002749 RID: 10057 RVA: 0x000E7A32 File Offset: 0x000E5C32
	public void OnToggleTimeStamp()
	{
		SettingsManager.IsTimestampEnabled.Set(this.ChatMessageTimestamp.value, true, true, true);
	}

	// Token: 0x0600274A RID: 10058 RVA: 0x000E7A4C File Offset: 0x000E5C4C
	private void SaveTurnSpeed()
	{
		SettingsManager.TurnSpeed.Set(this.TurnSpeed.GetValue(this.TurnSpeedRange), true, true, false);
	}

	// Token: 0x0600274B RID: 10059 RVA: 0x000E7A6C File Offset: 0x000E5C6C
	public void ResetToDefault()
	{
		this.toggleWhisper.value = SettingsManager.CanGetWhispers.Default;
		this.toggleFriends.value = SettingsManager.CanGetFriendRequests.Default;
		this.togglePartyInvites.value = SettingsManager.CanGetPartyInvites.Default;
		this.toggleGuildInvites.value = SettingsManager.CanGetGuildInvites.Default;
		this.toggleGoto.value = SettingsManager.IsGotoOn.Default;
		this.togglePvPDuelRequests.value = SettingsManager.CanGetPvPDuelRequests.Default;
		this.toggleTargetHighlighting.value = SettingsManager.IsTargetHighlightOn.Default;
		this.toggleTargetArrow.value = SettingsManager.IsTargetArrowOn.Default;
		this.toggleMyName.value = SettingsManager.IsMyNameOn.Default;
		this.toggleMyTitle.value = SettingsManager.IsMyTitleOn.Default;
		this.toggleMyHealth.value = SettingsManager.IsMyHealthBarOn;
		this.toggleMyGuildTag.value = SettingsManager.IsMyGuildTagOn.Default;
		this.togglePlayerNames.value = SettingsManager.IsPlayerNameOn.Default;
		this.togglePlayerTitles.value = SettingsManager.IsPlayerTitleOn.Default;
		this.togglePlayerHealth.value = SettingsManager.IsPlayerHealthBarOn;
		this.togglePlayerGuildTags.value = SettingsManager.IsPlayerGuildTagOn.Default;
		this.toggleNpcNames.value = SettingsManager.IsNPCNameOn.Default;
		this.toggleNpcTitles.value = SettingsManager.IsNPCTitleOn.Default;
		this.toggleNpcHealth.value = SettingsManager.IsNpcHealthBarOn;
		this.toggleChatBubble.value = SettingsManager.IsChatBubbleOn.Default;
		this.SetChatWindowSizeToggle(SettingsManager.ChatWindowSize.Default);
		this.toggleCameraX.value = SettingsManager.InvertX.Default;
		this.toggleCameraY.value = SettingsManager.InvertY.Default;
		this.toggleEmoteCameras.value = SettingsManager.EmoteCameras.Default;
		this.toggleFreeCamera.value = SettingsManager.FreeCamera.Default;
		this.toggleCameraZoom.value = SettingsManager.IsCameraZoomEnabled.Default;
		this.toggleTargetLock.value = SettingsManager.TargetCameraLock.Default;
		this.TargetButtonType.SetToIndex(SettingsManager.TargetButtonType.Default, true);
		this.SetJoystickMode(SettingsManager.JoystickMode.Default);
		this.JoystickAutorun.value = SettingsManager.IsAutoRunOn.Default;
		this.JoystickDisableWalking.value = SettingsManager.JoystickWalkingDisabled.Default;
		this.SingleSpellAutorun.value = SettingsManager.SingleSpellCastAutorun.Default;
		this.AreaSpellAutorun.value = SettingsManager.AreaSpellCastAutorun.Default;
		this.AoeFaceTarget.value = SettingsManager.AoeFaceTarget.Default;
		this.AttackNoTarget.value = SettingsManager.CanAttackWithoutTarget.Default;
		this.PrioritizePvpTargets.value = SettingsManager.PrioritizePvpTargets.Default;
		this.AutoSheatheWeapons.value = SettingsManager.AutoSheatheWeapons.Default;
		this.CondenseEffects.value = SettingsManager.CondenseEffects.Default;
		this.FPSMonitor.value = SettingsManager.FPSMonitor.Default;
		this.LatencyMonitor.value = SettingsManager.LatencyMonitor.Default;
		this.DebugOutputLog.value = SettingsManager.DebugOutputLog.Default;
		this.toggleCurrentHp.value = SettingsManager.ShowCurrentHp.Default;
		this.toggleMaxHp.value = SettingsManager.ShowMaxHp.Default;
		this.togglePercentHp.value = SettingsManager.ShowPercentHp.Default;
		this.toggleCurrentRp.value = SettingsManager.ShowCurrentRp.Default;
		this.toggleMaxRp.value = SettingsManager.ShowMaxRp.Default;
		this.togglePercentRp.value = SettingsManager.ShowPercentRp.Default;
		this.toggleChatFilter.value = SettingsManager.IsChatFiltered.Default;
		this.toggleOtherPets.value = SettingsManager.OtherPetsVisible.Default;
		this.toggleSpellErrors.value = SettingsManager.ShowSpellErrors.Default;
		this.toggleEmotesPanelPCMode.value = SettingsManager.ToggleEmotesPanelPCMode.Default;
		this.toggleCheckEquipmentAnimations.value = SettingsManager.ToggleCheckEquipmentAnimations.Default;
		this.CameraSpeed.SetValue(SettingsManager.CameraSpeed.Default, this.CameraSpeedRange);
		this.ZoomSpeed.SetValue(SettingsManager.ZoomSpeed.Default, this.ZoomRange);
		this.FOV.SetValue(SettingsManager.FieldOfView.Default, this.FOVRange);
		this.CameraShake.SetValue(SettingsManager.CameraShake.Default, this.CamShakeRange);
		this.WindowSize.value = SettingsManager.MenuSize.Default;
		this.TurnSpeed.value = SettingsManager.TurnSpeed.Default;
		SettingsManager.SetCameraSettings(SettingsManager.CameraSpeed.Default, SettingsManager.ZoomSpeed.Default, SettingsManager.FieldOfView.Default, SettingsManager.CameraShake.Default, SettingsManager.InvertX.Default, SettingsManager.InvertY.Default, SettingsManager.EmoteCameras.Default, SettingsManager.FreeCamera.Default, SettingsManager.TargetCameraLock.Default);
	}

	// Token: 0x0600274C RID: 10060 RVA: 0x000E7FAC File Offset: 0x000E61AC
	public void SaveCameraSettings()
	{
		SettingsManager.SetAndSaveCameraSettings(this.CameraSpeed.GetValue(this.CameraSpeedRange), this.ZoomSpeed.GetValue(this.ZoomRange), this.FOV.GetValue(this.FOVRange), this.CameraShake.GetValue(this.CamShakeRange), this.toggleCameraX.value, this.toggleCameraY.value, this.toggleEmoteCameras.value, this.toggleFreeCamera.value, this.toggleTargetLock.value);
		this.UIWindowParent.ChangeSize();
	}

	// Token: 0x0600274D RID: 10061 RVA: 0x000E8044 File Offset: 0x000E6244
	private void SetChatWindowSizeToggle(int chatSize)
	{
		switch (chatSize)
		{
		case 0:
			this.SChat.value = true;
			return;
		case 1:
			this.MChat.value = true;
			return;
		case 2:
			this.LChat.value = true;
			return;
		default:
			this.MChat.value = true;
			return;
		}
	}

	// Token: 0x0600274E RID: 10062 RVA: 0x000E8098 File Offset: 0x000E6298
	private void SetJoystickMode(int mode)
	{
		switch (mode)
		{
		case 0:
			this.JoystickFixed.value = true;
			return;
		case 1:
			this.JoystickDrag.value = true;
			return;
		case 2:
			this.JoystickFollow.value = true;
			return;
		default:
			this.JoystickFollow.value = true;
			return;
		}
	}

	// Token: 0x0600274F RID: 10063 RVA: 0x000E80F0 File Offset: 0x000E62F0
	public void UpdateCameraSettings()
	{
		SettingsManager.SetCameraSettings(this.CameraSpeed.GetValue(this.CameraSpeedRange), this.ZoomSpeed.GetValue(this.ZoomRange), this.FOV.GetValue(this.FOVRange), this.CameraShake.GetValue(this.CamShakeRange), this.toggleCameraX.value, this.toggleCameraY.value, this.toggleEmoteCameras.value, this.toggleFreeCamera.value, this.toggleTargetLock.value);
	}

	// Token: 0x06002750 RID: 10064 RVA: 0x000E817D File Offset: 0x000E637D
	public void OnCameraZoomChanged()
	{
		SettingsManager.IsCameraZoomEnabled.Set(this.toggleCameraZoom.value, true, true, true);
	}

	// Token: 0x06002751 RID: 10065 RVA: 0x000E8197 File Offset: 0x000E6397
	public void OnTargetButtonTypeChanged()
	{
		SettingsManager.TargetButtonType.Set(this.TargetButtonType.CurrentIndex(), true, true, true);
	}

	// Token: 0x06002752 RID: 10066 RVA: 0x000E81B1 File Offset: 0x000E63B1
	public void OnTargetLockChanged()
	{
		SettingsManager.TargetCameraLock.Set(this.toggleTargetLock.value, true, true, true);
	}

	// Token: 0x06002753 RID: 10067 RVA: 0x000E81CB File Offset: 0x000E63CB
	public void OnJoystickAutorunChanged()
	{
		SettingsManager.IsAutoRunOn.Set(this.JoystickAutorun.value, true, true, true);
	}

	// Token: 0x06002754 RID: 10068 RVA: 0x000E81E5 File Offset: 0x000E63E5
	public void OnJoystickWalkingDisabledChanged()
	{
		SettingsManager.JoystickWalkingDisabled.Set(this.JoystickDisableWalking.value, true, true, true);
	}

	// Token: 0x06002755 RID: 10069 RVA: 0x000E81FF File Offset: 0x000E63FF
	public void OnSingleSpellAutorunChanged()
	{
		SettingsManager.SingleSpellCastAutorun.Set(this.SingleSpellAutorun.value, true, true, true);
	}

	// Token: 0x06002756 RID: 10070 RVA: 0x000E8219 File Offset: 0x000E6419
	public void OnAreaSpellAutorunChanged()
	{
		SettingsManager.AreaSpellCastAutorun.Set(this.AreaSpellAutorun.value, true, true, true);
	}

	// Token: 0x06002757 RID: 10071 RVA: 0x000E8233 File Offset: 0x000E6433
	public void OnAoeFaceTargetChanged()
	{
		SettingsManager.AoeFaceTarget.Set(this.AoeFaceTarget.value, true, true, true);
	}

	// Token: 0x06002758 RID: 10072 RVA: 0x000E824D File Offset: 0x000E644D
	public void OnAttackNoTargetChanged()
	{
		SettingsManager.CanAttackWithoutTarget.Set(this.AttackNoTarget.value, true, true, true);
	}

	// Token: 0x06002759 RID: 10073 RVA: 0x000E8267 File Offset: 0x000E6467
	public void OnPrioritizePvpTargetsChanged()
	{
		SettingsManager.PrioritizePvpTargets.Set(this.PrioritizePvpTargets.value, true, true, true);
	}

	// Token: 0x0600275A RID: 10074 RVA: 0x000E8281 File Offset: 0x000E6481
	public void OnAutoSheatheWeaponsChanged()
	{
		if (SettingsManager.AutoSheatheWeapons != this.AutoSheatheWeapons.value)
		{
			SettingsManager.AutoSheatheWeapons.Set(this.AutoSheatheWeapons.value, true, true, true);
		}
	}

	// Token: 0x0600275B RID: 10075 RVA: 0x000E82B2 File Offset: 0x000E64B2
	public void OnCondenseEffectsChanged()
	{
		SettingsManager.CondenseEffects.Set(this.CondenseEffects.value, true, true, true);
	}

	// Token: 0x0600275C RID: 10076 RVA: 0x000E82CC File Offset: 0x000E64CC
	public void OnFPSMonitorChanged()
	{
		SettingsManager.FPSMonitor.Set(this.FPSMonitor.value, true, true, true);
	}

	// Token: 0x0600275D RID: 10077 RVA: 0x000E82E6 File Offset: 0x000E64E6
	public void OnLatencyMonitorChanged()
	{
		SettingsManager.LatencyMonitor.Set(this.LatencyMonitor.value, true, true, true);
	}

	// Token: 0x0600275E RID: 10078 RVA: 0x000E8300 File Offset: 0x000E6500
	public void OnDebugOutputLogChanged()
	{
		SettingsManager.DebugOutputLog.Set(this.DebugOutputLog.value, true, true, true);
	}

	// Token: 0x0600275F RID: 10079 RVA: 0x000E831A File Offset: 0x000E651A
	public void OnWhisperChange()
	{
		SettingsManager.CanGetWhispers.Set(this.toggleWhisper.value, true, true, true);
	}

	// Token: 0x06002760 RID: 10080 RVA: 0x000E8334 File Offset: 0x000E6534
	public void OnFriendRequestChanged()
	{
		SettingsManager.CanGetFriendRequests.Set(this.toggleFriends.value, true, true, true);
	}

	// Token: 0x06002761 RID: 10081 RVA: 0x000E834E File Offset: 0x000E654E
	public void OnPartyInviteChanged()
	{
		SettingsManager.CanGetPartyInvites.Set(this.togglePartyInvites.value, true, true, true);
	}

	// Token: 0x06002762 RID: 10082 RVA: 0x000E8368 File Offset: 0x000E6568
	public void OnGuildInviteChanged()
	{
		SettingsManager.CanGetGuildInvites.Set(this.toggleGuildInvites.value, true, true, true);
	}

	// Token: 0x06002763 RID: 10083 RVA: 0x000E8382 File Offset: 0x000E6582
	public void OnGotoChanged()
	{
		SettingsManager.IsGotoOn.Set(this.toggleGoto.value, true, true, true);
	}

	// Token: 0x06002764 RID: 10084 RVA: 0x000E839C File Offset: 0x000E659C
	public void OnPvPDuelRequestsChanged()
	{
		SettingsManager.CanGetPvPDuelRequests.Set(this.togglePvPDuelRequests.value, true, true, true);
	}

	// Token: 0x06002765 RID: 10085 RVA: 0x000E83B6 File Offset: 0x000E65B6
	public void OnTargetHighlightingChanged()
	{
		SettingsManager.IsTargetHighlightOn.Set(this.toggleTargetHighlighting.value, true, true, true);
	}

	// Token: 0x06002766 RID: 10086 RVA: 0x000E83D0 File Offset: 0x000E65D0
	public void OnTargetArrowChanged()
	{
		SettingsManager.IsTargetArrowOn.Set(this.toggleTargetArrow.value, true, true, true);
	}

	// Token: 0x06002767 RID: 10087 RVA: 0x000E83EA File Offset: 0x000E65EA
	public void OnMyNameChanged()
	{
		SettingsManager.IsMyNameOn.Set(this.toggleMyName.value, true, true, true);
	}

	// Token: 0x06002768 RID: 10088 RVA: 0x000E8404 File Offset: 0x000E6604
	public void OnMyTitleChanged()
	{
		SettingsManager.IsMyTitleOn.Set(this.toggleMyTitle.value, true, true, true);
	}

	// Token: 0x06002769 RID: 10089 RVA: 0x000E841E File Offset: 0x000E661E
	public void OnMyHealthBarChanged()
	{
		SettingsManager.IsMyHealthBarOn.Set(this.toggleMyHealth.value, true, true, true);
	}

	// Token: 0x0600276A RID: 10090 RVA: 0x000E8438 File Offset: 0x000E6638
	public void OnMyGuildTagChanged()
	{
		SettingsManager.IsMyGuildTagOn.Set(this.toggleMyGuildTag.value, true, true, true);
	}

	// Token: 0x0600276B RID: 10091 RVA: 0x000E8452 File Offset: 0x000E6652
	public void OnPlayerNameChanged()
	{
		SettingsManager.IsPlayerNameOn.Set(this.togglePlayerNames.value, true, true, true);
	}

	// Token: 0x0600276C RID: 10092 RVA: 0x000E846C File Offset: 0x000E666C
	public void OnPlayerTitleChanged()
	{
		SettingsManager.IsPlayerTitleOn.Set(this.togglePlayerTitles.value, true, true, true);
	}

	// Token: 0x0600276D RID: 10093 RVA: 0x000E8486 File Offset: 0x000E6686
	public void OnPlayerHealthBarChanged()
	{
		SettingsManager.IsPlayerHealthBarOn.Set(this.togglePlayerHealth.value, true, true, true);
	}

	// Token: 0x0600276E RID: 10094 RVA: 0x000E84A0 File Offset: 0x000E66A0
	public void OnPlayerGuildTagChanged()
	{
		SettingsManager.IsPlayerGuildTagOn.Set(this.togglePlayerGuildTags.value, true, true, true);
	}

	// Token: 0x0600276F RID: 10095 RVA: 0x000E84BA File Offset: 0x000E66BA
	public void OnNpcNameChanged()
	{
		SettingsManager.IsNPCNameOn.Set(this.toggleNpcNames.value, true, true, true);
	}

	// Token: 0x06002770 RID: 10096 RVA: 0x000E84D4 File Offset: 0x000E66D4
	public void OnNpcTitleChanged()
	{
		SettingsManager.IsNPCTitleOn.Set(this.toggleNpcTitles.value, true, true, true);
	}

	// Token: 0x06002771 RID: 10097 RVA: 0x000E84EE File Offset: 0x000E66EE
	public void OnNpcHealthBarChanged()
	{
		SettingsManager.IsNpcHealthBarOn.Set(this.toggleNpcHealth.value, true, true, true);
	}

	// Token: 0x06002772 RID: 10098 RVA: 0x000E8508 File Offset: 0x000E6708
	public void OnChatBubbleChanged()
	{
		SettingsManager.IsChatBubbleOn.Set(this.toggleChatBubble.value, true, true, true);
	}

	// Token: 0x06002773 RID: 10099 RVA: 0x000E8524 File Offset: 0x000E6724
	public void OnChatWindowChanged()
	{
		int newValue;
		if (this.SChat.value)
		{
			newValue = 0;
		}
		else if (this.MChat.value)
		{
			newValue = 1;
		}
		else
		{
			if (!this.LChat.value)
			{
				return;
			}
			newValue = 2;
		}
		SettingsManager.ChatWindowSize.Set(newValue, true, true, true);
	}

	// Token: 0x06002774 RID: 10100 RVA: 0x000E8574 File Offset: 0x000E6774
	public void OnJoystickModeChanged()
	{
		int newValue;
		if (this.JoystickFixed.value)
		{
			newValue = 0;
		}
		else if (this.JoystickDrag.value)
		{
			newValue = 1;
		}
		else
		{
			if (!this.JoystickFollow.value)
			{
				return;
			}
			newValue = 2;
		}
		SettingsManager.JoystickMode.Set(newValue, true, true, true);
	}

	// Token: 0x06002775 RID: 10101 RVA: 0x000E85C3 File Offset: 0x000E67C3
	public void OnCurrentHpChanged()
	{
		SettingsManager.ShowCurrentHp.Set(this.toggleCurrentHp.value, true, true, true);
	}

	// Token: 0x06002776 RID: 10102 RVA: 0x000E85DD File Offset: 0x000E67DD
	public void OnMaxHpChanged()
	{
		SettingsManager.ShowMaxHp.Set(this.toggleMaxHp.value, true, true, true);
	}

	// Token: 0x06002777 RID: 10103 RVA: 0x000E85F7 File Offset: 0x000E67F7
	public void OnPercentHpChanged()
	{
		SettingsManager.ShowPercentHp.Set(this.togglePercentHp.value, true, true, true);
	}

	// Token: 0x06002778 RID: 10104 RVA: 0x000E8611 File Offset: 0x000E6811
	public void OnCurrentRpChanged()
	{
		SettingsManager.ShowCurrentRp.Set(this.toggleCurrentRp.value, true, true, true);
	}

	// Token: 0x06002779 RID: 10105 RVA: 0x000E862B File Offset: 0x000E682B
	public void OnMaxRpChanged()
	{
		SettingsManager.ShowMaxRp.Set(this.toggleMaxRp.value, true, true, true);
	}

	// Token: 0x0600277A RID: 10106 RVA: 0x000E8645 File Offset: 0x000E6845
	public void OnPercentRpChanged()
	{
		SettingsManager.ShowPercentRp.Set(this.togglePercentRp.value, true, true, true);
	}

	// Token: 0x0600277B RID: 10107 RVA: 0x000E865F File Offset: 0x000E685F
	public void OnChatFilterChanged()
	{
		SettingsManager.IsChatFiltered.Set(this.toggleChatFilter.value, true, true, true);
	}

	// Token: 0x0600277C RID: 10108 RVA: 0x000E8679 File Offset: 0x000E6879
	public void OnOtherPetsChanged()
	{
		SettingsManager.OtherPetsVisible.Set(this.toggleOtherPets.value, true, true, true);
	}

	// Token: 0x0600277D RID: 10109 RVA: 0x000E8693 File Offset: 0x000E6893
	public void OnSpellErrorsChanged()
	{
		SettingsManager.ShowSpellErrors.Set(this.toggleSpellErrors.value, true, true, true);
	}

	// Token: 0x0600277E RID: 10110 RVA: 0x000E86AD File Offset: 0x000E68AD
	public void OnEmotesPanelPCModeChanged()
	{
		SettingsManager.ToggleEmotesPanelPCMode.Set(this.toggleEmotesPanelPCMode.value, true, true, true);
	}

	// Token: 0x0600277F RID: 10111 RVA: 0x000E86C7 File Offset: 0x000E68C7
	public void OnCheckEquipmentAnimationsChanged()
	{
		SettingsManager.ToggleCheckEquipmentAnimations.Set(this.toggleCheckEquipmentAnimations.value, true, true, true);
	}

	// Token: 0x0400250C RID: 9484
	[FormerlySerializedAs("GraphicsBox")]
	public UISettings UISettings;

	// Token: 0x0400250D RID: 9485
	public UITable Table;

	// Token: 0x0400250E RID: 9486
	public UIWindow UIWindowParent;

	// Token: 0x0400250F RID: 9487
	public UIToggle toggleWhisper;

	// Token: 0x04002510 RID: 9488
	public UIToggle toggleFriends;

	// Token: 0x04002511 RID: 9489
	public UIToggle togglePartyInvites;

	// Token: 0x04002512 RID: 9490
	public UIToggle toggleGuildInvites;

	// Token: 0x04002513 RID: 9491
	public UIToggle toggleGoto;

	// Token: 0x04002514 RID: 9492
	public UIToggle togglePvPDuelRequests;

	// Token: 0x04002515 RID: 9493
	public UIToggle toggleTargetHighlighting;

	// Token: 0x04002516 RID: 9494
	public UIToggle toggleTargetArrow;

	// Token: 0x04002517 RID: 9495
	public UIToggle toggleMyName;

	// Token: 0x04002518 RID: 9496
	public UIToggle toggleMyTitle;

	// Token: 0x04002519 RID: 9497
	public UIToggle toggleMyHealth;

	// Token: 0x0400251A RID: 9498
	public UIToggle toggleMyGuildTag;

	// Token: 0x0400251B RID: 9499
	public UIToggle togglePlayerNames;

	// Token: 0x0400251C RID: 9500
	public UIToggle togglePlayerTitles;

	// Token: 0x0400251D RID: 9501
	public UIToggle togglePlayerHealth;

	// Token: 0x0400251E RID: 9502
	public UIToggle togglePlayerGuildTags;

	// Token: 0x0400251F RID: 9503
	public UIToggle toggleNpcNames;

	// Token: 0x04002520 RID: 9504
	public UIToggle toggleNpcTitles;

	// Token: 0x04002521 RID: 9505
	public UIToggle toggleNpcHealth;

	// Token: 0x04002522 RID: 9506
	public UIToggle toggleChatBubble;

	// Token: 0x04002523 RID: 9507
	public UIToggle SChat;

	// Token: 0x04002524 RID: 9508
	public UIToggle MChat;

	// Token: 0x04002525 RID: 9509
	public UIToggle LChat;

	// Token: 0x04002526 RID: 9510
	public UIToggle toggleCameraX;

	// Token: 0x04002527 RID: 9511
	public UIToggle toggleCameraY;

	// Token: 0x04002528 RID: 9512
	public UIToggle toggleEmoteCameras;

	// Token: 0x04002529 RID: 9513
	public UIToggle toggleFreeCamera;

	// Token: 0x0400252A RID: 9514
	public UIToggle toggleCameraZoom;

	// Token: 0x0400252B RID: 9515
	public UIToggle toggleTargetLock;

	// Token: 0x0400252C RID: 9516
	public UIToggle toggleCurrentHp;

	// Token: 0x0400252D RID: 9517
	public UIToggle toggleMaxHp;

	// Token: 0x0400252E RID: 9518
	public UIToggle togglePercentHp;

	// Token: 0x0400252F RID: 9519
	public UIToggle toggleCurrentRp;

	// Token: 0x04002530 RID: 9520
	public UIToggle toggleMaxRp;

	// Token: 0x04002531 RID: 9521
	public UIToggle togglePercentRp;

	// Token: 0x04002532 RID: 9522
	public UIToggle toggleChatFilter;

	// Token: 0x04002533 RID: 9523
	public UIToggle toggleOtherPets;

	// Token: 0x04002534 RID: 9524
	public UIToggle toggleSpellErrors;

	// Token: 0x04002535 RID: 9525
	public UIToggle toggleEmotesPanelPCMode;

	// Token: 0x04002536 RID: 9526
	public UIToggle toggleCheckEquipmentAnimations;

	// Token: 0x04002537 RID: 9527
	public UIPopupList TargetButtonType;

	// Token: 0x04002538 RID: 9528
	public UIToggle JoystickFixed;

	// Token: 0x04002539 RID: 9529
	public UIToggle JoystickDrag;

	// Token: 0x0400253A RID: 9530
	public UIToggle JoystickFollow;

	// Token: 0x0400253B RID: 9531
	public UIToggle JoystickAutorun;

	// Token: 0x0400253C RID: 9532
	public UIToggle JoystickDisableWalking;

	// Token: 0x0400253D RID: 9533
	public UIToggle SingleSpellAutorun;

	// Token: 0x0400253E RID: 9534
	public UIToggle AreaSpellAutorun;

	// Token: 0x0400253F RID: 9535
	public UIToggle AoeFaceTarget;

	// Token: 0x04002540 RID: 9536
	public UIToggle AttackNoTarget;

	// Token: 0x04002541 RID: 9537
	public UIToggle PrioritizePvpTargets;

	// Token: 0x04002542 RID: 9538
	public UIToggle CondenseEffects;

	// Token: 0x04002543 RID: 9539
	public UIToggle FPSMonitor;

	// Token: 0x04002544 RID: 9540
	public UIToggle LatencyMonitor;

	// Token: 0x04002545 RID: 9541
	public UIToggle DebugOutputLog;

	// Token: 0x04002546 RID: 9542
	public UISlider WindowSize;

	// Token: 0x04002547 RID: 9543
	public UISlider ChatTextSize;

	// Token: 0x04002548 RID: 9544
	public UISlider ChatBackgroundOpacity;

	// Token: 0x04002549 RID: 9545
	public UIToggle ChatMessageTimestamp;

	// Token: 0x0400254A RID: 9546
	public UIToggle AutoSheatheWeapons;

	// Token: 0x0400254B RID: 9547
	public UISlider TurnSpeed;

	// Token: 0x0400254C RID: 9548
	public UISlider CameraSpeed;

	// Token: 0x0400254D RID: 9549
	public UISlider ZoomSpeed;

	// Token: 0x0400254E RID: 9550
	public UISlider FOV;

	// Token: 0x0400254F RID: 9551
	public UISlider CameraShake;

	// Token: 0x04002550 RID: 9552
	private Vector2 CameraSpeedRange = new Vector2(1f, 15f);

	// Token: 0x04002551 RID: 9553
	private readonly Vector2 ZoomRange = new Vector2(1f, 3f);

	// Token: 0x04002552 RID: 9554
	private readonly Vector2 FOVRange = new Vector2(24f, 60f);

	// Token: 0x04002553 RID: 9555
	private readonly Vector2 CamShakeRange = new Vector2(0f, 1f);

	// Token: 0x04002554 RID: 9556
	private readonly Vector2 WindowSizeRange = new Vector2(0.5f, 1f);

	// Token: 0x04002555 RID: 9557
	private readonly Vector2 ChatTextSizeRange = new Vector2(10f, 30f);

	// Token: 0x04002556 RID: 9558
	private readonly Vector2 ChatBackgroundOpacityRange = new Vector2(0.49f, 0.7f);

	// Token: 0x04002557 RID: 9559
	private readonly Vector2 TurnSpeedRange = new Vector2(0.1f, 2f);
}
