using System;
using System.Collections.Generic;
using System.Linq;
using StatCurves;
using UnityEngine;

// Token: 0x02000595 RID: 1429
public static class SettingsManager
{
	// Token: 0x140000A6 RID: 166
	// (add) Token: 0x06002345 RID: 9029 RVA: 0x000D0EC0 File Offset: 0x000CF0C0
	// (remove) Token: 0x06002346 RID: 9030 RVA: 0x000D0EF4 File Offset: 0x000CF0F4
	public static event Action<bool> BloomUpdated;

	// Token: 0x140000A7 RID: 167
	// (add) Token: 0x06002347 RID: 9031 RVA: 0x000D0F28 File Offset: 0x000CF128
	// (remove) Token: 0x06002348 RID: 9032 RVA: 0x000D0F5C File Offset: 0x000CF15C
	public static event Action<bool> HideRidersUpdated;

	// Token: 0x140000A8 RID: 168
	// (add) Token: 0x06002349 RID: 9033 RVA: 0x000D0F90 File Offset: 0x000CF190
	// (remove) Token: 0x0600234A RID: 9034 RVA: 0x000D0FC4 File Offset: 0x000CF1C4
	public static event Action<bool> DepthOfFieldUpdated;

	// Token: 0x140000A9 RID: 169
	// (add) Token: 0x0600234B RID: 9035 RVA: 0x000D0FF8 File Offset: 0x000CF1F8
	// (remove) Token: 0x0600234C RID: 9036 RVA: 0x000D102C File Offset: 0x000CF22C
	public static event Action<UIJoystick.Mode> JoystickModeUpdated;

	// Token: 0x140000AA RID: 170
	// (add) Token: 0x0600234D RID: 9037 RVA: 0x000D1060 File Offset: 0x000CF260
	// (remove) Token: 0x0600234E RID: 9038 RVA: 0x000D1094 File Offset: 0x000CF294
	public static event Action<bool> GrassUpdated;

	// Token: 0x140000AB RID: 171
	// (add) Token: 0x0600234F RID: 9039 RVA: 0x000D10C8 File Offset: 0x000CF2C8
	// (remove) Token: 0x06002350 RID: 9040 RVA: 0x000D10FC File Offset: 0x000CF2FC
	public static event Action<float> VignetteUpdated;

	// Token: 0x140000AC RID: 172
	// (add) Token: 0x06002351 RID: 9041 RVA: 0x000D1130 File Offset: 0x000CF330
	// (remove) Token: 0x06002352 RID: 9042 RVA: 0x000D1164 File Offset: 0x000CF364
	public static event Action<bool> MasterEnabledUpdated;

	// Token: 0x140000AD RID: 173
	// (add) Token: 0x06002353 RID: 9043 RVA: 0x000D1198 File Offset: 0x000CF398
	// (remove) Token: 0x06002354 RID: 9044 RVA: 0x000D11CC File Offset: 0x000CF3CC
	public static event Action<bool> MusicEnabledUpdated;

	// Token: 0x140000AE RID: 174
	// (add) Token: 0x06002355 RID: 9045 RVA: 0x000D1200 File Offset: 0x000CF400
	// (remove) Token: 0x06002356 RID: 9046 RVA: 0x000D1234 File Offset: 0x000CF434
	public static event Action<bool> SfxEnabledUpdated;

	// Token: 0x140000AF RID: 175
	// (add) Token: 0x06002357 RID: 9047 RVA: 0x000D1268 File Offset: 0x000CF468
	// (remove) Token: 0x06002358 RID: 9048 RVA: 0x000D129C File Offset: 0x000CF49C
	public static event Action<bool> CinematicEnabledUpdated;

	// Token: 0x140000B0 RID: 176
	// (add) Token: 0x06002359 RID: 9049 RVA: 0x000D12D0 File Offset: 0x000CF4D0
	// (remove) Token: 0x0600235A RID: 9050 RVA: 0x000D1304 File Offset: 0x000CF504
	public static event Action<bool> AmbientEnabledUpdated;

	// Token: 0x140000B1 RID: 177
	// (add) Token: 0x0600235B RID: 9051 RVA: 0x000D1338 File Offset: 0x000CF538
	// (remove) Token: 0x0600235C RID: 9052 RVA: 0x000D136C File Offset: 0x000CF56C
	public static event Action<bool> OtherPetsVisibleUpdated;

	// Token: 0x140000B2 RID: 178
	// (add) Token: 0x0600235D RID: 9053 RVA: 0x000D13A0 File Offset: 0x000CF5A0
	// (remove) Token: 0x0600235E RID: 9054 RVA: 0x000D13D4 File Offset: 0x000CF5D4
	public static event Action<bool> TimestampEnabledUpdated;

	// Token: 0x140000B3 RID: 179
	// (add) Token: 0x0600235F RID: 9055 RVA: 0x000D1408 File Offset: 0x000CF608
	// (remove) Token: 0x06002360 RID: 9056 RVA: 0x000D143C File Offset: 0x000CF63C
	public static event Action<bool> ToggleFPSMonitorUpdated;

	// Token: 0x140000B4 RID: 180
	// (add) Token: 0x06002361 RID: 9057 RVA: 0x000D1470 File Offset: 0x000CF670
	// (remove) Token: 0x06002362 RID: 9058 RVA: 0x000D14A4 File Offset: 0x000CF6A4
	public static event Action<bool> ToggleLatencyMonitorUpdated;

	// Token: 0x140000B5 RID: 181
	// (add) Token: 0x06002363 RID: 9059 RVA: 0x000D14D8 File Offset: 0x000CF6D8
	// (remove) Token: 0x06002364 RID: 9060 RVA: 0x000D150C File Offset: 0x000CF70C
	public static event Action<bool> ToggleDebugOutputLogUpdated;

	// Token: 0x140000B6 RID: 182
	// (add) Token: 0x06002365 RID: 9061 RVA: 0x000D1540 File Offset: 0x000CF740
	// (remove) Token: 0x06002366 RID: 9062 RVA: 0x000D1574 File Offset: 0x000CF774
	public static event Action<float> MenuSizeUpdated;

	// Token: 0x140000B7 RID: 183
	// (add) Token: 0x06002367 RID: 9063 RVA: 0x000D15A8 File Offset: 0x000CF7A8
	// (remove) Token: 0x06002368 RID: 9064 RVA: 0x000D15DC File Offset: 0x000CF7DC
	public static event Action<int> ChatWindowUpdated;

	// Token: 0x140000B8 RID: 184
	// (add) Token: 0x06002369 RID: 9065 RVA: 0x000D1610 File Offset: 0x000CF810
	// (remove) Token: 0x0600236A RID: 9066 RVA: 0x000D1644 File Offset: 0x000CF844
	public static event Action<int> DrawDistanceUpdated;

	// Token: 0x140000B9 RID: 185
	// (add) Token: 0x0600236B RID: 9067 RVA: 0x000D1678 File Offset: 0x000CF878
	// (remove) Token: 0x0600236C RID: 9068 RVA: 0x000D16AC File Offset: 0x000CF8AC
	public static event Action<int> ChatTextSizeUpdated;

	// Token: 0x140000BA RID: 186
	// (add) Token: 0x0600236D RID: 9069 RVA: 0x000D16E0 File Offset: 0x000CF8E0
	// (remove) Token: 0x0600236E RID: 9070 RVA: 0x000D1714 File Offset: 0x000CF914
	public static event Action<float> ChatBackgroundOpacityUpdated;

	// Token: 0x140000BB RID: 187
	// (add) Token: 0x0600236F RID: 9071 RVA: 0x000D1748 File Offset: 0x000CF948
	// (remove) Token: 0x06002370 RID: 9072 RVA: 0x000D177C File Offset: 0x000CF97C
	public static event Action<float> MasterVolumeUpdated;

	// Token: 0x140000BC RID: 188
	// (add) Token: 0x06002371 RID: 9073 RVA: 0x000D17B0 File Offset: 0x000CF9B0
	// (remove) Token: 0x06002372 RID: 9074 RVA: 0x000D17E4 File Offset: 0x000CF9E4
	public static event Action<float> MusicVolumeUpdated;

	// Token: 0x140000BD RID: 189
	// (add) Token: 0x06002373 RID: 9075 RVA: 0x000D1818 File Offset: 0x000CFA18
	// (remove) Token: 0x06002374 RID: 9076 RVA: 0x000D184C File Offset: 0x000CFA4C
	public static event Action<float> CinematicVolumeUpdated;

	// Token: 0x140000BE RID: 190
	// (add) Token: 0x06002375 RID: 9077 RVA: 0x000D1880 File Offset: 0x000CFA80
	// (remove) Token: 0x06002376 RID: 9078 RVA: 0x000D18B4 File Offset: 0x000CFAB4
	public static event Action<float> AmbientVolumeUpdated;

	// Token: 0x140000BF RID: 191
	// (add) Token: 0x06002377 RID: 9079 RVA: 0x000D18E8 File Offset: 0x000CFAE8
	// (remove) Token: 0x06002378 RID: 9080 RVA: 0x000D191C File Offset: 0x000CFB1C
	public static event Action<float> SfxVolumeUpdated;

	// Token: 0x140000C0 RID: 192
	// (add) Token: 0x06002379 RID: 9081 RVA: 0x000D1950 File Offset: 0x000CFB50
	// (remove) Token: 0x0600237A RID: 9082 RVA: 0x000D1984 File Offset: 0x000CFB84
	public static event Action NamePlateSettingUpdate;

	// Token: 0x140000C1 RID: 193
	// (add) Token: 0x0600237B RID: 9083 RVA: 0x000D19B8 File Offset: 0x000CFBB8
	// (remove) Token: 0x0600237C RID: 9084 RVA: 0x000D19EC File Offset: 0x000CFBEC
	public static event Action KeyMappingUpdated;

	// Token: 0x140000C2 RID: 194
	// (add) Token: 0x0600237D RID: 9085 RVA: 0x000D1A20 File Offset: 0x000CFC20
	// (remove) Token: 0x0600237E RID: 9086 RVA: 0x000D1A54 File Offset: 0x000CFC54
	public static event Action CameraSettingUpdated;

	// Token: 0x140000C3 RID: 195
	// (add) Token: 0x0600237F RID: 9087 RVA: 0x000D1A88 File Offset: 0x000CFC88
	// (remove) Token: 0x06002380 RID: 9088 RVA: 0x000D1ABC File Offset: 0x000CFCBC
	public static event Action IgnoreSettingUpdated;

	// Token: 0x140000C4 RID: 196
	// (add) Token: 0x06002381 RID: 9089 RVA: 0x000D1AF0 File Offset: 0x000CFCF0
	// (remove) Token: 0x06002382 RID: 9090 RVA: 0x000D1B24 File Offset: 0x000CFD24
	public static event Action HpRpBarUpdated;

	// Token: 0x140000C5 RID: 197
	// (add) Token: 0x06002383 RID: 9091 RVA: 0x000D1B58 File Offset: 0x000CFD58
	// (remove) Token: 0x06002384 RID: 9092 RVA: 0x000D1B8C File Offset: 0x000CFD8C
	public static event Action<bool> DevBtnAlwaysShowUpdated;

	// Token: 0x140000C6 RID: 198
	// (add) Token: 0x06002385 RID: 9093 RVA: 0x000D1BC0 File Offset: 0x000CFDC0
	// (remove) Token: 0x06002386 RID: 9094 RVA: 0x000D1BF4 File Offset: 0x000CFDF4
	public static event Action<bool> AutoSheathingUpdated;

	// Token: 0x1700043B RID: 1083
	// (get) Token: 0x06002387 RID: 9095 RVA: 0x000D1C27 File Offset: 0x000CFE27
	public static Dictionary<InputAction, Keybind> Default_Key_Maps
	{
		get
		{
			return SettingsManager.dictionary;
		}
	}

	// Token: 0x1700043C RID: 1084
	// (get) Token: 0x06002388 RID: 9096 RVA: 0x000D1C2E File Offset: 0x000CFE2E
	public static int MacroCount
	{
		get
		{
			return SettingsManager.AllMacros.Count;
		}
	}

	// Token: 0x1700043D RID: 1085
	// (get) Token: 0x06002389 RID: 9097 RVA: 0x000D1C3A File Offset: 0x000CFE3A
	public static bool IsFullScreen
	{
		get
		{
			return SettingsManager.GetFullScreenModeBySetting(SettingsManager.DisplayMode) == FullScreenMode.ExclusiveFullScreen;
		}
	}

	// Token: 0x1700043E RID: 1086
	// (get) Token: 0x0600238A RID: 9098 RVA: 0x000D1C4E File Offset: 0x000CFE4E
	// (set) Token: 0x0600238B RID: 9099 RVA: 0x000D1C55 File Offset: 0x000CFE55
	public static Dictionary<InputAction, Keybind> Keybinds { get; private set; }

	// Token: 0x0600238C RID: 9100 RVA: 0x000D1C5D File Offset: 0x000CFE5D
	public static KeyCode GetKeyCodeByAction(InputAction action)
	{
		return SettingsManager.Keybinds[action].key;
	}

	// Token: 0x0600238D RID: 9101 RVA: 0x000D1C6F File Offset: 0x000CFE6F
	public static string GetHotkeyByAction(InputAction action)
	{
		return ArtixUnity.KeyCodeName(SettingsManager.GetKeyCodeByAction(action));
	}

	// Token: 0x0600238E RID: 9102 RVA: 0x000D1C7C File Offset: 0x000CFE7C
	static SettingsManager()
	{
		SettingsManager.Init();
	}

	// Token: 0x0600238F RID: 9103 RVA: 0x000D2FF8 File Offset: 0x000D11F8
	private static void CheckKeyBindings()
	{
		foreach (InputAction key in SettingsManager.Keybinds.Keys)
		{
			if (PlayerPrefs.HasKey("Key" + key.ToString()))
			{
				SettingsManager.Keybinds[key].key = (KeyCode)PlayerPrefs.GetInt("Key" + key.ToString());
			}
		}
		using (Dictionary<InputAction, Keybind>.ValueCollection.Enumerator enumerator2 = SettingsManager.Keybinds.Values.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				Keybind keybind = enumerator2.Current;
				if (keybind.key != KeyCode.None && SettingsManager.Keybinds.Values.Count((Keybind k) => k.key == keybind.key) > 1)
				{
					Keybind keybind2 = SettingsManager.Default_Key_Maps.Values.FirstOrDefault((Keybind k) => k.key == keybind.key);
					if (keybind == keybind2)
					{
						SettingsManager.Keybinds[keybind.action].key = KeyCode.None;
					}
				}
			}
		}
	}

	// Token: 0x06002390 RID: 9104 RVA: 0x000D3150 File Offset: 0x000D1350
	public static void Init()
	{
		for (int i = 0; i < 4; i++)
		{
			if (PlayerPrefs.HasKey("ActionBarSlot" + i.ToString()))
			{
				SettingsManager.actionSlotIDs[i] = PlayerPrefs.GetInt("ActionBarSlot" + i.ToString());
			}
			else
			{
				SettingsManager.actionSlotIDs[i] = 0;
			}
		}
		if (!SettingsManager.isInitialized)
		{
			Setting<float>.LoadAllValuesFromPlayerPrefs();
			Setting<int>.LoadAllValuesFromPlayerPrefs();
			Setting<string>.LoadAllValuesFromPlayerPrefs();
			Setting<bool>.LoadAllValuesFromPlayerPrefs();
			SettingsManager.Keybinds = SettingsManager.Default_Key_Maps.ToDictionary((KeyValuePair<InputAction, Keybind> entry) => entry.Key, (KeyValuePair<InputAction, Keybind> entry) => new Keybind(entry.Value));
			if (Platform.IsEditor)
			{
				SettingsManager.CheckKeyBindings();
			}
			else if (Platform.IsDesktop)
			{
				SettingsManager.CheckKeyBindings();
				SettingsManager.ApplyResolutionSettings();
			}
			else if (Platform.IsMobile)
			{
				SettingsManager.FpsLimitAction(SettingsManager.FpsLimit);
			}
			QualitySettings.realtimeReflectionProbes = false;
			QualitySettings.resolutionScalingFixedDPIFactor = 1f;
			QualitySettings.asyncUploadTimeSlice = 2;
			QualitySettings.asyncUploadBufferSize = 4;
			if (PlayerPrefs.HasKey("Ignore") && PlayerPrefs.GetString("Ignore") != "")
			{
				SettingsManager.ignoreList = PlayerPrefs.GetString("Ignore").Split(',', StringSplitOptions.None).ToList<string>();
				SettingsManager.ShrinkIgnoreList();
			}
			SettingsManager.isInitialized = true;
		}
	}

	// Token: 0x1700043F RID: 1087
	// (get) Token: 0x06002391 RID: 9105 RVA: 0x000D32B0 File Offset: 0x000D14B0
	public static List<Resolution> AvailableResolutions
	{
		get
		{
			List<Resolution> list = new List<Resolution>();
			Resolution resolution = default(Resolution);
			foreach (Resolution resolution2 in Screen.resolutions)
			{
				if (resolution2.width >= 600 && (resolution.width != resolution2.width || resolution.height != resolution2.height))
				{
					list.Add(resolution2);
				}
				resolution = resolution2;
			}
			return list;
		}
	}

	// Token: 0x17000440 RID: 1088
	// (get) Token: 0x06002392 RID: 9106 RVA: 0x000D3324 File Offset: 0x000D1524
	public static Resolution CurrentResolution
	{
		get
		{
			if (SettingsManager.ResolutionIndex >= SettingsManager.AvailableResolutions.Count)
			{
				SettingsManager.ResolutionIndex.Set(SettingsManager.AvailableResolutions.Count - 1, false, false, false);
			}
			if (SettingsManager.ResolutionIndex >= 0 && SettingsManager.ResolutionIndex < SettingsManager.AvailableResolutions.Count)
			{
				return SettingsManager.AvailableResolutions[SettingsManager.ResolutionIndex];
			}
			if (SettingsManager.AvailableResolutions.Count == 0)
			{
				Resolution resolution = Screen.resolutions.Last<Resolution>();
				Debug.LogWarning(string.Format("Resolution index out of range. index: {0} available resolutions: {1} total resolutions: {2} - choosing default resolution {3}", new object[]
				{
					SettingsManager.ResolutionIndex,
					SettingsManager.AvailableResolutions.Count,
					Screen.resolutions.Length,
					resolution
				}));
				SettingsManager.ResolutionIndex.Set(0, false, false, false);
				return resolution;
			}
			Debug.LogWarning(string.Format("Resolution index out of range. index: {0} available resolutions: {1} total available resolutions: {2} - choosing last available resoluution {3}", new object[]
			{
				SettingsManager.ResolutionIndex,
				SettingsManager.AvailableResolutions.Count,
				SettingsManager.AvailableResolutions.Count,
				SettingsManager.AvailableResolutions.Last<Resolution>()
			}));
			SettingsManager.ResolutionIndex.Set(SettingsManager.AvailableResolutions.IndexOf(SettingsManager.AvailableResolutions.Last<Resolution>()), false, false, false);
			return SettingsManager.AvailableResolutions.Last<Resolution>();
		}
	}

	// Token: 0x17000441 RID: 1089
	// (get) Token: 0x06002393 RID: 9107 RVA: 0x000D3488 File Offset: 0x000D1688
	public static List<int> AvailableFpsLimits
	{
		get
		{
			List<int> list = new List<int>
			{
				30,
				60
			};
			list = list.Union(from res in Screen.resolutions
			where res.width == SettingsManager.CurrentResolution.width && res.height == SettingsManager.CurrentResolution.height && res.refreshRateRatio.value > 30.0
			select (int)res.refreshRateRatio.value).Distinct<int>().ToList<int>();
			if (!Platform.IsMobile)
			{
				list.Add(-1);
			}
			return list;
		}
	}

	// Token: 0x06002394 RID: 9108 RVA: 0x000D3518 File Offset: 0x000D1718
	public static string ResolutionName(Resolution resolution)
	{
		return resolution.width.ToString() + " x " + resolution.height.ToString();
	}

	// Token: 0x06002395 RID: 9109 RVA: 0x000D354D File Offset: 0x000D174D
	private static FullScreenMode GetFullScreenModeBySetting(int fullscreenSetting)
	{
		switch (fullscreenSetting)
		{
		default:
			return FullScreenMode.ExclusiveFullScreen;
		case 1:
			return FullScreenMode.Windowed;
		case 2:
			return FullScreenMode.FullScreenWindow;
		}
	}

	// Token: 0x06002396 RID: 9110 RVA: 0x000D3566 File Offset: 0x000D1766
	private static void AutoSheathingAction(bool autoSheatheEnabled)
	{
		Action<bool> autoSheathingUpdated = SettingsManager.AutoSheathingUpdated;
		if (autoSheathingUpdated == null)
		{
			return;
		}
		autoSheathingUpdated(autoSheatheEnabled);
	}

	// Token: 0x06002397 RID: 9111 RVA: 0x000D3578 File Offset: 0x000D1778
	private static void DevBtnAlwaysShowAction(bool alwaysShow)
	{
		Action<bool> devBtnAlwaysShowUpdated = SettingsManager.DevBtnAlwaysShowUpdated;
		if (devBtnAlwaysShowUpdated == null)
		{
			return;
		}
		devBtnAlwaysShowUpdated(alwaysShow);
	}

	// Token: 0x06002398 RID: 9112 RVA: 0x000D358A File Offset: 0x000D178A
	private static void OtherPetsAction(bool areVisible)
	{
		Action<bool> otherPetsVisibleUpdated = SettingsManager.OtherPetsVisibleUpdated;
		if (otherPetsVisibleUpdated == null)
		{
			return;
		}
		otherPetsVisibleUpdated(areVisible);
	}

	// Token: 0x06002399 RID: 9113 RVA: 0x000D359C File Offset: 0x000D179C
	private static void JoystickModeAction(int mode)
	{
		Action<UIJoystick.Mode> joystickModeUpdated = SettingsManager.JoystickModeUpdated;
		if (joystickModeUpdated == null)
		{
			return;
		}
		joystickModeUpdated((UIJoystick.Mode)mode);
	}

	// Token: 0x0600239A RID: 9114 RVA: 0x000D35AE File Offset: 0x000D17AE
	private static void GrassDistanceAction(float distance)
	{
		Shader.SetGlobalFloat("_MaxCameraDistance", distance);
		Shader.SetGlobalFloat("_Transition", distance * 0.3f);
		Action<bool> grassUpdated = SettingsManager.GrassUpdated;
		if (grassUpdated == null)
		{
			return;
		}
		grassUpdated(distance > 0f);
	}

	// Token: 0x0600239B RID: 9115 RVA: 0x000D35E3 File Offset: 0x000D17E3
	private static void VignetteOpacityAction(float opacity)
	{
		Action<float> vignetteUpdated = SettingsManager.VignetteUpdated;
		if (vignetteUpdated == null)
		{
			return;
		}
		vignetteUpdated(opacity);
	}

	// Token: 0x0600239C RID: 9116 RVA: 0x000D35F5 File Offset: 0x000D17F5
	private static void MobileGrassEnabledAction(bool isEnabled)
	{
	}

	// Token: 0x0600239D RID: 9117 RVA: 0x000D35F7 File Offset: 0x000D17F7
	private static void VerticalSyncAction(int choice)
	{
		QualitySettings.vSyncCount = choice;
	}

	// Token: 0x0600239E RID: 9118 RVA: 0x000D35FF File Offset: 0x000D17FF
	private static void FpsLimitAction(int choice)
	{
		choice = choice.Clamp(0, SettingsManager.AvailableFpsLimits.Count - 1);
		Application.targetFrameRate = SettingsManager.AvailableFpsLimits[choice];
	}

	// Token: 0x0600239F RID: 9119 RVA: 0x000D3626 File Offset: 0x000D1826
	private static void TextureQualityAction(int quality)
	{
		switch (quality)
		{
		case 0:
			QualitySettings.globalTextureMipmapLimit = 2;
			QualitySettings.skinWeights = SkinWeights.TwoBones;
			return;
		case 1:
			QualitySettings.globalTextureMipmapLimit = 1;
			QualitySettings.skinWeights = SkinWeights.TwoBones;
			return;
		case 2:
			QualitySettings.globalTextureMipmapLimit = 0;
			QualitySettings.skinWeights = SkinWeights.FourBones;
			return;
		default:
			return;
		}
	}

	// Token: 0x060023A0 RID: 9120 RVA: 0x000D3661 File Offset: 0x000D1861
	private static void AnisotropicAction(int filterLevel)
	{
		switch (filterLevel)
		{
		case 0:
			QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
			return;
		case 1:
			QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
			return;
		case 2:
			QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
			return;
		default:
			return;
		}
	}

	// Token: 0x060023A1 RID: 9121 RVA: 0x000D368A File Offset: 0x000D188A
	private static void AntiAliasingAction(int aliasLevel)
	{
		switch (aliasLevel)
		{
		case 0:
			QualitySettings.antiAliasing = 0;
			return;
		case 1:
			QualitySettings.antiAliasing = 2;
			return;
		case 2:
			QualitySettings.antiAliasing = 4;
			return;
		case 3:
			QualitySettings.antiAliasing = 8;
			return;
		default:
			return;
		}
	}

	// Token: 0x060023A2 RID: 9122 RVA: 0x000D36C0 File Offset: 0x000D18C0
	private static void ShadowQualityAction(int quality)
	{
		QualitySettings.shadowProjection = ShadowProjection.StableFit;
		switch (quality)
		{
		case 0:
			QualitySettings.shadows = UnityEngine.ShadowQuality.Disable;
			QualitySettings.shadowmaskMode = ShadowmaskMode.Shadowmask;
			QualitySettings.shadowResolution = ShadowResolution.Low;
			QualitySettings.shadowCascades = 0;
			break;
		case 1:
			QualitySettings.shadows = UnityEngine.ShadowQuality.HardOnly;
			QualitySettings.shadowmaskMode = ShadowmaskMode.Shadowmask;
			QualitySettings.shadowResolution = ShadowResolution.Low;
			QualitySettings.shadowCascades = 2;
			break;
		case 2:
			QualitySettings.shadows = UnityEngine.ShadowQuality.All;
			QualitySettings.shadowmaskMode = ShadowmaskMode.DistanceShadowmask;
			QualitySettings.shadowResolution = ShadowResolution.Medium;
			QualitySettings.shadowCascades = 2;
			break;
		case 3:
			QualitySettings.shadows = UnityEngine.ShadowQuality.All;
			QualitySettings.shadowmaskMode = ShadowmaskMode.DistanceShadowmask;
			QualitySettings.shadowResolution = ShadowResolution.High;
			QualitySettings.shadowCascades = 2;
			break;
		case 4:
			QualitySettings.shadows = UnityEngine.ShadowQuality.All;
			QualitySettings.shadowmaskMode = ShadowmaskMode.DistanceShadowmask;
			QualitySettings.shadowResolution = ShadowResolution.VeryHigh;
			QualitySettings.shadowCascades = 4;
			break;
		}
		if (quality <= 0 || Platform.IsMobile)
		{
			Shader.DisableKeyword("HIGHQUALITYWATER");
			return;
		}
		Shader.EnableKeyword("HIGHQUALITYWATER");
	}

	// Token: 0x060023A3 RID: 9123 RVA: 0x000D3794 File Offset: 0x000D1994
	private static void ShadowDistanceAction(int distanceChoice)
	{
		QualitySettings.shadowNearPlaneOffset = 2f;
		switch (distanceChoice)
		{
		case 0:
			QualitySettings.shadowDistance = 20f;
			return;
		case 1:
			QualitySettings.shadowDistance = 40f;
			return;
		case 2:
			QualitySettings.shadowDistance = 80f;
			return;
		case 3:
			QualitySettings.shadowDistance = 160f;
			return;
		default:
			return;
		}
	}

	// Token: 0x060023A4 RID: 9124 RVA: 0x000D37F0 File Offset: 0x000D19F0
	private static void ParticleRaycastsAction(int quality)
	{
		switch (quality)
		{
		case 0:
			QualitySettings.particleRaycastBudget = 4;
			return;
		case 1:
			QualitySettings.particleRaycastBudget = 16;
			return;
		case 2:
			QualitySettings.particleRaycastBudget = 64;
			return;
		case 3:
			QualitySettings.particleRaycastBudget = 256;
			return;
		case 4:
			QualitySettings.particleRaycastBudget = 1024;
			return;
		case 5:
			QualitySettings.particleRaycastBudget = 4096;
			return;
		default:
			return;
		}
	}

	// Token: 0x060023A5 RID: 9125 RVA: 0x000D3853 File Offset: 0x000D1A53
	private static void DrawDistanceAction(int distanceChoice)
	{
		Action<int> drawDistanceUpdated = SettingsManager.DrawDistanceUpdated;
		if (drawDistanceUpdated == null)
		{
			return;
		}
		drawDistanceUpdated(distanceChoice);
	}

	// Token: 0x060023A6 RID: 9126 RVA: 0x000D3865 File Offset: 0x000D1A65
	private static void BloomAction(bool isEnabled)
	{
		Action<bool> bloomUpdated = SettingsManager.BloomUpdated;
		if (bloomUpdated == null)
		{
			return;
		}
		bloomUpdated(isEnabled);
	}

	// Token: 0x060023A7 RID: 9127 RVA: 0x000D3878 File Offset: 0x000D1A78
	private static void HideRidersAction(bool hideRiders)
	{
		if (hideRiders)
		{
			foreach (Player player in from x in Entities.Instance.PlayerList
			where x != Entities.Instance.me
			select x)
			{
				if (player != null)
				{
					EntityAsset currentAsset = player.currentAsset;
					ItemType? itemType;
					if (currentAsset == null)
					{
						itemType = null;
					}
					else
					{
						Item castItem = currentAsset.CastItem;
						itemType = ((castItem != null) ? new ItemType?(castItem.Type) : null);
					}
					ItemType? itemType2 = itemType;
					ItemType itemType3 = ItemType.Mount;
					if (itemType2.GetValueOrDefault() == itemType3 & itemType2 != null)
					{
						NPCAssetController npcAssetController = player.npcAssetController;
						if (npcAssetController != null)
						{
							npcAssetController.CleanUpRider();
						}
						UnityEngine.Object.Destroy(player.playerAssetController);
					}
				}
			}
		}
		Action<bool> hideRidersUpdated = SettingsManager.HideRidersUpdated;
		if (hideRidersUpdated == null)
		{
			return;
		}
		hideRidersUpdated(hideRiders);
	}

	// Token: 0x060023A8 RID: 9128 RVA: 0x000D3968 File Offset: 0x000D1B68
	private static void MountPhysicsAction(int mode)
	{
		if (Entities.Instance == null)
		{
			return;
		}
		foreach (Player player in Entities.Instance.PlayerList)
		{
			if (((player != null) ? player.npcAssetController : null) != null)
			{
				player.npcAssetController.ApplyMountPhysics();
			}
		}
	}

	// Token: 0x060023A9 RID: 9129 RVA: 0x000D39E0 File Offset: 0x000D1BE0
	private static void DepthOfFieldAction(bool isEnabled)
	{
		Action<bool> depthOfFieldUpdated = SettingsManager.DepthOfFieldUpdated;
		if (depthOfFieldUpdated == null)
		{
			return;
		}
		depthOfFieldUpdated(isEnabled);
	}

	// Token: 0x060023AA RID: 9130 RVA: 0x000D39F2 File Offset: 0x000D1BF2
	private static void NamePlateSettingUpdated(bool _)
	{
		Action namePlateSettingUpdate = SettingsManager.NamePlateSettingUpdate;
		if (namePlateSettingUpdate == null)
		{
			return;
		}
		namePlateSettingUpdate();
	}

	// Token: 0x060023AB RID: 9131 RVA: 0x000D3A03 File Offset: 0x000D1C03
	private static void ChatWindowAction(int size)
	{
		Action<int> chatWindowUpdated = SettingsManager.ChatWindowUpdated;
		if (chatWindowUpdated == null)
		{
			return;
		}
		chatWindowUpdated(size);
	}

	// Token: 0x060023AC RID: 9132 RVA: 0x000D3A15 File Offset: 0x000D1C15
	private static void MenuSizeAction(float size)
	{
		Action<float> menuSizeUpdated = SettingsManager.MenuSizeUpdated;
		if (menuSizeUpdated == null)
		{
			return;
		}
		menuSizeUpdated(size);
	}

	// Token: 0x060023AD RID: 9133 RVA: 0x000D3A27 File Offset: 0x000D1C27
	private static void ChatTextAction(int newSize)
	{
		Action<int> chatTextSizeUpdated = SettingsManager.ChatTextSizeUpdated;
		if (chatTextSizeUpdated == null)
		{
			return;
		}
		chatTextSizeUpdated(newSize);
	}

	// Token: 0x060023AE RID: 9134 RVA: 0x000D3A39 File Offset: 0x000D1C39
	private static void ChatBackgroundOpacityAction(float newOpacity)
	{
		Action<float> chatBackgroundOpacityUpdated = SettingsManager.ChatBackgroundOpacityUpdated;
		if (chatBackgroundOpacityUpdated == null)
		{
			return;
		}
		chatBackgroundOpacityUpdated(newOpacity);
	}

	// Token: 0x060023AF RID: 9135 RVA: 0x000D3A4B File Offset: 0x000D1C4B
	private static void TimestampEnabledAction(bool isEnabled)
	{
		Action<bool> timestampEnabledUpdated = SettingsManager.TimestampEnabledUpdated;
		if (timestampEnabledUpdated == null)
		{
			return;
		}
		timestampEnabledUpdated(isEnabled);
	}

	// Token: 0x060023B0 RID: 9136 RVA: 0x000D3A5D File Offset: 0x000D1C5D
	private static void HpRpBarAction(bool unusedValue)
	{
		Action hpRpBarUpdated = SettingsManager.HpRpBarUpdated;
		if (hpRpBarUpdated == null)
		{
			return;
		}
		hpRpBarUpdated();
	}

	// Token: 0x060023B1 RID: 9137 RVA: 0x000D3A6E File Offset: 0x000D1C6E
	private static void ToggleFPSMonitor(bool enabledValue)
	{
		Action<bool> toggleFPSMonitorUpdated = SettingsManager.ToggleFPSMonitorUpdated;
		if (toggleFPSMonitorUpdated == null)
		{
			return;
		}
		toggleFPSMonitorUpdated(enabledValue);
	}

	// Token: 0x060023B2 RID: 9138 RVA: 0x000D3A80 File Offset: 0x000D1C80
	private static void ToggleLatencyMonitor(bool enabledValue)
	{
		Action<bool> toggleLatencyMonitorUpdated = SettingsManager.ToggleLatencyMonitorUpdated;
		if (toggleLatencyMonitorUpdated == null)
		{
			return;
		}
		toggleLatencyMonitorUpdated(enabledValue);
	}

	// Token: 0x060023B3 RID: 9139 RVA: 0x000D3A92 File Offset: 0x000D1C92
	private static void ToggleDebugOutputLog(bool enabled)
	{
		Action<bool> toggleDebugOutputLogUpdated = SettingsManager.ToggleDebugOutputLogUpdated;
		if (toggleDebugOutputLogUpdated == null)
		{
			return;
		}
		toggleDebugOutputLogUpdated(enabled);
	}

	// Token: 0x060023B4 RID: 9140 RVA: 0x000D3AA4 File Offset: 0x000D1CA4
	private static void WhisperSettingAction(bool isEnabled)
	{
		Action ignoreSettingUpdated = SettingsManager.IgnoreSettingUpdated;
		if (ignoreSettingUpdated == null)
		{
			return;
		}
		ignoreSettingUpdated();
	}

	// Token: 0x060023B5 RID: 9141 RVA: 0x000D3AB5 File Offset: 0x000D1CB5
	private static void FriendRequestAction(bool isEnabled)
	{
		Action ignoreSettingUpdated = SettingsManager.IgnoreSettingUpdated;
		if (ignoreSettingUpdated == null)
		{
			return;
		}
		ignoreSettingUpdated();
	}

	// Token: 0x060023B6 RID: 9142 RVA: 0x000D3AC6 File Offset: 0x000D1CC6
	private static void PartyInvitesAction(bool isEnabled)
	{
		Action ignoreSettingUpdated = SettingsManager.IgnoreSettingUpdated;
		if (ignoreSettingUpdated == null)
		{
			return;
		}
		ignoreSettingUpdated();
	}

	// Token: 0x060023B7 RID: 9143 RVA: 0x000D3AD7 File Offset: 0x000D1CD7
	private static void GuildInvitesActions(bool isEnabled)
	{
		Action ignoreSettingUpdated = SettingsManager.IgnoreSettingUpdated;
		if (ignoreSettingUpdated == null)
		{
			return;
		}
		ignoreSettingUpdated();
	}

	// Token: 0x060023B8 RID: 9144 RVA: 0x000D3AE8 File Offset: 0x000D1CE8
	private static void AllowGotoUpdated(bool isEnabled)
	{
		Action ignoreSettingUpdated = SettingsManager.IgnoreSettingUpdated;
		if (ignoreSettingUpdated == null)
		{
			return;
		}
		ignoreSettingUpdated();
	}

	// Token: 0x060023B9 RID: 9145 RVA: 0x000D3AF9 File Offset: 0x000D1CF9
	private static void PvPDuelsAction(bool isEnabled)
	{
		Action ignoreSettingUpdated = SettingsManager.IgnoreSettingUpdated;
		if (ignoreSettingUpdated == null)
		{
			return;
		}
		ignoreSettingUpdated();
	}

	// Token: 0x060023BA RID: 9146 RVA: 0x000D3B0A File Offset: 0x000D1D0A
	private static void MasterVolumeAction(float volume)
	{
		Action<float> masterVolumeUpdated = SettingsManager.MasterVolumeUpdated;
		if (masterVolumeUpdated == null)
		{
			return;
		}
		masterVolumeUpdated(volume);
	}

	// Token: 0x060023BB RID: 9147 RVA: 0x000D3B1C File Offset: 0x000D1D1C
	private static void MusicVolumeAction(float volume)
	{
		Action<float> musicVolumeUpdated = SettingsManager.MusicVolumeUpdated;
		if (musicVolumeUpdated == null)
		{
			return;
		}
		musicVolumeUpdated(volume);
	}

	// Token: 0x060023BC RID: 9148 RVA: 0x000D3B2E File Offset: 0x000D1D2E
	private static void CinematicVolumeAction(float volume)
	{
		Action<float> cinematicVolumeUpdated = SettingsManager.CinematicVolumeUpdated;
		if (cinematicVolumeUpdated == null)
		{
			return;
		}
		cinematicVolumeUpdated(volume);
	}

	// Token: 0x060023BD RID: 9149 RVA: 0x000D3B40 File Offset: 0x000D1D40
	private static void AmbientVolumeAction(float volume)
	{
		Action<float> ambientVolumeUpdated = SettingsManager.AmbientVolumeUpdated;
		if (ambientVolumeUpdated == null)
		{
			return;
		}
		ambientVolumeUpdated(volume);
	}

	// Token: 0x060023BE RID: 9150 RVA: 0x000D3B52 File Offset: 0x000D1D52
	private static void SfxVolumeAction(float volume)
	{
		Action<float> sfxVolumeUpdated = SettingsManager.SfxVolumeUpdated;
		if (sfxVolumeUpdated == null)
		{
			return;
		}
		sfxVolumeUpdated(volume);
	}

	// Token: 0x060023BF RID: 9151 RVA: 0x000D3B64 File Offset: 0x000D1D64
	private static void MasterEnabledAction(bool isEnabled)
	{
		Action<bool> masterEnabledUpdated = SettingsManager.MasterEnabledUpdated;
		if (masterEnabledUpdated == null)
		{
			return;
		}
		masterEnabledUpdated(isEnabled);
	}

	// Token: 0x060023C0 RID: 9152 RVA: 0x000D3B76 File Offset: 0x000D1D76
	private static void MusicEnabledAction(bool isEnabled)
	{
		Action<bool> musicEnabledUpdated = SettingsManager.MusicEnabledUpdated;
		if (musicEnabledUpdated == null)
		{
			return;
		}
		musicEnabledUpdated(isEnabled);
	}

	// Token: 0x060023C1 RID: 9153 RVA: 0x000D3B88 File Offset: 0x000D1D88
	private static void CinematicEnabledAction(bool isEnabled)
	{
		Action<bool> cinematicEnabledUpdated = SettingsManager.CinematicEnabledUpdated;
		if (cinematicEnabledUpdated == null)
		{
			return;
		}
		cinematicEnabledUpdated(isEnabled);
	}

	// Token: 0x060023C2 RID: 9154 RVA: 0x000D3B9A File Offset: 0x000D1D9A
	private static void AmbientEnabledAction(bool isEnabled)
	{
		Action<bool> ambientEnabledUpdated = SettingsManager.AmbientEnabledUpdated;
		if (ambientEnabledUpdated == null)
		{
			return;
		}
		ambientEnabledUpdated(isEnabled);
	}

	// Token: 0x060023C3 RID: 9155 RVA: 0x000D3BAC File Offset: 0x000D1DAC
	private static void SfxEnabledAction(bool isEnabled)
	{
		Action<bool> sfxEnabledUpdated = SettingsManager.SfxEnabledUpdated;
		if (sfxEnabledUpdated == null)
		{
			return;
		}
		sfxEnabledUpdated(isEnabled);
	}

	// Token: 0x060023C4 RID: 9156 RVA: 0x000D3BC0 File Offset: 0x000D1DC0
	public static void SaveAndApplyResolutionSettings(int resolutionIndex, int fullscreenChoice)
	{
		if (!Platform.IsDesktop || (SettingsManager.ResolutionIndex == resolutionIndex && SettingsManager.DisplayMode == fullscreenChoice))
		{
			return;
		}
		SettingsManager.ResolutionIndex.Set(resolutionIndex, true, false, true);
		SettingsManager.DisplayMode.Set(fullscreenChoice, true, true, true);
		SettingsManager.ApplyResolutionSettings();
	}

	// Token: 0x060023C5 RID: 9157 RVA: 0x000D3C10 File Offset: 0x000D1E10
	private static void ApplyResolutionSettings()
	{
		FullScreenMode fullScreenModeBySetting = SettingsManager.GetFullScreenModeBySetting(SettingsManager.DisplayMode);
		Screen.SetResolution(SettingsManager.CurrentResolution.width, SettingsManager.CurrentResolution.height, fullScreenModeBySetting);
		Cursor.lockState = (SettingsManager.IsFullScreen ? CursorLockMode.Confined : CursorLockMode.None);
	}

	// Token: 0x060023C6 RID: 9158 RVA: 0x000D3C60 File Offset: 0x000D1E60
	public static void SaveKeySettings(List<Keybind> keys)
	{
		if (!Platform.IsDesktop)
		{
			return;
		}
		try
		{
			bool flag = false;
			foreach (Keybind keybind in keys)
			{
				if (SettingsManager.Keybinds.ContainsKey(keybind.action) && SettingsManager.Keybinds[keybind.action].key != keybind.key)
				{
					SettingsManager.Keybinds[keybind.action].key = keybind.key;
					PlayerPrefs.SetInt("Key" + keybind.action.ToString(), (int)keybind.key);
					flag = true;
				}
			}
			if (flag)
			{
				PlayerPrefs.Save();
				Action keyMappingUpdated = SettingsManager.KeyMappingUpdated;
				if (keyMappingUpdated != null)
				{
					keyMappingUpdated();
				}
			}
		}
		catch (Exception ex)
		{
			ErrorReporting.Instance.ReportError("Hotkey Saving Error", "System was unable to save hotkeys to disk.", ex.Message, null, "", null, true, null, MessageBoxWithDetails.Type.Status);
		}
	}

	// Token: 0x060023C7 RID: 9159 RVA: 0x000D3D80 File Offset: 0x000D1F80
	public static void SaveGraphicsSettings(int graphicsQualityIndex, int textureQualityIndex, int anisotropicIndex, int antiAliasingIndex, int shadowQualityIndex, int shadowDistanceIndex, int particleQualityIndex, int hdParticlesIndex, int drawDistanceIndex, int particleLimitIndex, float grassDistance, float vignetteopacity, bool useBloom, bool useDepthOfField, int vsyncIndex, int fpsLimitIndex, int interfaceModeIndex, bool hideRiders, int mountPhysicsIndex)
	{
		if (Platform.IsMobile)
		{
			useDepthOfField = false;
			grassDistance = 0f;
		}
		if (SpellFXContainer.mInstance != null && hdParticlesIndex != SettingsManager.ParticleQuality)
		{
			SpellFXContainer.mInstance.LoadStandardImpact();
		}
		SettingsManager.GraphicsQuality.Set(graphicsQualityIndex, true, false, true);
		SettingsManager.TextureQuality.Set(textureQualityIndex, true, false, true);
		SettingsManager.AnisotropicFilter.Set(anisotropicIndex, true, false, true);
		SettingsManager.AntiAliasing.Set(antiAliasingIndex, true, false, true);
		SettingsManager.ShadowQuality.Set(shadowQualityIndex, true, false, true);
		SettingsManager.ShadowDistance.Set(shadowDistanceIndex, true, false, true);
		SettingsManager.ParticleRaycasts.Set(particleQualityIndex, true, false, true);
		SettingsManager.ParticleQuality.Set(hdParticlesIndex, true, false, true);
		SettingsManager.DrawDistance.Set(drawDistanceIndex, true, false, true);
		SettingsManager.ParticleLimit.Set(particleLimitIndex, true, false, true);
		SettingsManager.GrassDistance.Set(grassDistance, true, false, true);
		SettingsManager.VignetteOpacity.Set(vignetteopacity, true, false, true);
		SettingsManager.VerticalSync.Set(vsyncIndex, true, false, true);
		SettingsManager.FpsLimit.Set(fpsLimitIndex, true, false, true);
		SettingsManager.InterfaceMode.Set(interfaceModeIndex, true, false, true);
		SettingsManager.HideOtherRiders.Set(hideRiders, true, false, true);
		SettingsManager.MountPhysics.Set(mountPhysicsIndex, true, false, true);
		SettingsManager.UseBloom.Set(useBloom, true, false, true);
		SettingsManager.UseDepthOfField.Set(useDepthOfField, true, false, true);
		PlayerPrefs.Save();
	}

	// Token: 0x060023C8 RID: 9160 RVA: 0x000D3EE4 File Offset: 0x000D20E4
	public static void SetCameraSettings(float speed, float zoom, float newFOV, float cameraShake, bool invertedX, bool invertedY, bool emoteCameras, bool freeCamera, bool targetLock)
	{
		SettingsManager.CameraSpeed.Set(speed, false, false, false);
		SettingsManager.ZoomSpeed.Set(zoom, false, false, false);
		SettingsManager.FieldOfView.Set(newFOV, false, false, false);
		SettingsManager.CameraShake.Set(cameraShake, false, false, false);
		SettingsManager.InvertX.Set(invertedX, false, false, false);
		SettingsManager.InvertY.Set(invertedY, false, false, false);
		SettingsManager.EmoteCameras.Set(emoteCameras, false, false, false);
		SettingsManager.FreeCamera.Set(freeCamera, false, false, false);
		SettingsManager.TargetCameraLock.Set(targetLock, false, false, false);
		Action cameraSettingUpdated = SettingsManager.CameraSettingUpdated;
		if (cameraSettingUpdated == null)
		{
			return;
		}
		cameraSettingUpdated();
	}

	// Token: 0x060023C9 RID: 9161 RVA: 0x000D3F84 File Offset: 0x000D2184
	public static void SetAndSaveCameraSettings(float speed, float zoom, float newFOV, float cameraShake, bool invertedX, bool invertedY, bool emoteCameras, bool freeCamera, bool targetLock)
	{
		SettingsManager.SetCameraSettings(speed, zoom, newFOV, cameraShake, invertedX, invertedY, emoteCameras, freeCamera, targetLock);
		SettingsManager.CameraSpeed.SaveToPrefs(false);
		SettingsManager.ZoomSpeed.SaveToPrefs(false);
		SettingsManager.FieldOfView.SaveToPrefs(false);
		SettingsManager.CameraShake.SaveToPrefs(false);
		SettingsManager.InvertX.SaveToPrefs(false);
		SettingsManager.InvertY.SaveToPrefs(false);
		SettingsManager.FreeCamera.SaveToPrefs(false);
		SettingsManager.EmoteCameras.SaveToPrefs(false);
		SettingsManager.TargetCameraLock.SaveToPrefs(false);
		PlayerPrefs.Save();
	}

	// Token: 0x060023CA RID: 9162 RVA: 0x000D400C File Offset: 0x000D220C
	public static void Ignore(string name)
	{
		name = name.ToLower();
		if (SettingsManager.ignoreList.IndexOf(name) == -1)
		{
			SettingsManager.ignoreList.Add(name);
			SettingsManager.ShrinkIgnoreList();
		}
	}

	// Token: 0x060023CB RID: 9163 RVA: 0x000D4034 File Offset: 0x000D2234
	private static void ShrinkIgnoreList()
	{
		if (SettingsManager.ignoreList.Count > 30)
		{
			while (SettingsManager.ignoreList.Count > 30)
			{
				SettingsManager.ignoreList.RemoveAt(0);
			}
		}
		SettingsManager.SaveIgnorePrefs();
	}

	// Token: 0x060023CC RID: 9164 RVA: 0x000D4064 File Offset: 0x000D2264
	public static void UnIgnore(string playerName)
	{
		string item = playerName.ToLower();
		if (SettingsManager.ignoreList.IndexOf(item) > -1)
		{
			Chat.AddMessage(string.Concat(new string[]
			{
				InterfaceColors.Chat.Light_Blue.ToBBCode(),
				"'",
				playerName,
				"'[-]",
				InterfaceColors.Chat.White.ToBBCode(),
				" has been removed from the ignore list.[-]"
			}));
			SettingsManager.ignoreList.Remove(item);
			SettingsManager.SaveIgnorePrefs();
		}
	}

	// Token: 0x060023CD RID: 9165 RVA: 0x000D40E0 File Offset: 0x000D22E0
	private static void SaveIgnorePrefs()
	{
		string value = string.Join(",", SettingsManager.ignoreList.ToArray<string>());
		PlayerPrefs.SetString("Ignore", value);
		PlayerPrefs.Save();
		Action ignoreSettingUpdated = SettingsManager.IgnoreSettingUpdated;
		if (ignoreSettingUpdated == null)
		{
			return;
		}
		ignoreSettingUpdated();
	}

	// Token: 0x060023CE RID: 9166 RVA: 0x000D4121 File Offset: 0x000D2321
	public static bool IsIgnoring(string name)
	{
		return !string.IsNullOrEmpty(name) && SettingsManager.ignoreList != null && SettingsManager.ignoreList.Contains(name.ToLower());
	}

	// Token: 0x060023CF RID: 9167 RVA: 0x000D4144 File Offset: 0x000D2344
	private static Setting<string> GetMacroSettingBySlot(int macroSlot)
	{
		if (!macroSlot.Between(0, SettingsManager.AllMacros.Count - 1))
		{
			Debug.LogWarning("Trying to access invalid macro: " + macroSlot.ToString());
			return null;
		}
		return SettingsManager.AllMacros[macroSlot];
	}

	// Token: 0x060023D0 RID: 9168 RVA: 0x000D417E File Offset: 0x000D237E
	public static void SaveMacro(int macroSlot, string macroText)
	{
		Setting<string> macroSettingBySlot = SettingsManager.GetMacroSettingBySlot(macroSlot);
		if (macroSettingBySlot == null)
		{
			return;
		}
		macroSettingBySlot.Set(macroText, true, true, true);
	}

	// Token: 0x060023D1 RID: 9169 RVA: 0x000D4194 File Offset: 0x000D2394
	public static string GetMacroText(int macroSlot)
	{
		Setting<string> macroSettingBySlot = SettingsManager.GetMacroSettingBySlot(macroSlot);
		if (macroSettingBySlot == null)
		{
			return "";
		}
		return macroSettingBySlot;
	}

	// Token: 0x060023D2 RID: 9170 RVA: 0x000D41B8 File Offset: 0x000D23B8
	public static void ResetAllMacros()
	{
		foreach (Setting<string> setting in SettingsManager.AllMacros)
		{
			setting.ResetToDefault(true, false, true);
		}
		PlayerPrefs.Save();
	}

	// Token: 0x040020AD RID: 8365
	public static Action WindowSizeChanged;

	// Token: 0x040020AE RID: 8366
	private static readonly Dictionary<InputAction, Keybind> dictionary = new Dictionary<InputAction, Keybind>
	{
		{
			InputAction.Forward,
			new Keybind
			{
				name = "Forward",
				key = KeyCode.W,
				action = InputAction.Forward
			}
		},
		{
			InputAction.Backward,
			new Keybind
			{
				name = "Backward",
				key = KeyCode.S,
				action = InputAction.Backward
			}
		},
		{
			InputAction.LeftRotate,
			new Keybind
			{
				name = "Left Rotate",
				key = KeyCode.A,
				action = InputAction.LeftRotate
			}
		},
		{
			InputAction.RightRotate,
			new Keybind
			{
				name = "Right Rotate",
				key = KeyCode.D,
				action = InputAction.RightRotate
			}
		},
		{
			InputAction.LeftStrafe,
			new Keybind
			{
				name = "Left Strafe",
				key = KeyCode.Q,
				action = InputAction.LeftStrafe
			}
		},
		{
			InputAction.RightStrafe,
			new Keybind
			{
				name = "Right Strafe",
				key = KeyCode.E,
				action = InputAction.RightStrafe
			}
		},
		{
			InputAction.Walk,
			new Keybind
			{
				name = "Walk",
				key = KeyCode.LeftShift,
				action = InputAction.Walk
			}
		},
		{
			InputAction.Jump,
			new Keybind
			{
				name = "Jump",
				key = KeyCode.Space,
				action = InputAction.Jump
			}
		},
		{
			InputAction.Autorun,
			new Keybind
			{
				name = "Autorun",
				key = KeyCode.Numlock,
				action = InputAction.Autorun
			}
		},
		{
			InputAction.ZoomIn,
			new Keybind
			{
				name = "Camera Zoom In",
				key = KeyCode.PageUp,
				action = InputAction.ZoomIn
			}
		},
		{
			InputAction.ZoomOut,
			new Keybind
			{
				name = "Camera Zoom Out",
				key = KeyCode.PageDown,
				action = InputAction.ZoomOut
			}
		},
		{
			InputAction.Target_Next,
			new Keybind
			{
				name = "Target Next Enemy",
				key = KeyCode.Tab,
				action = InputAction.Target_Next
			}
		},
		{
			InputAction.TargetClosest,
			new Keybind
			{
				name = "Target Closest Enemy",
				key = KeyCode.BackQuote,
				action = InputAction.TargetClosest
			}
		},
		{
			InputAction.Spell_1,
			new Keybind
			{
				name = "Skill 1",
				key = KeyCode.Alpha1,
				action = InputAction.Spell_1
			}
		},
		{
			InputAction.Spell_2,
			new Keybind
			{
				name = "Skill 2",
				key = KeyCode.Alpha2,
				action = InputAction.Spell_2
			}
		},
		{
			InputAction.Spell_3,
			new Keybind
			{
				name = "Skill 3",
				key = KeyCode.Alpha3,
				action = InputAction.Spell_3
			}
		},
		{
			InputAction.Spell_4,
			new Keybind
			{
				name = "Skill 4",
				key = KeyCode.Alpha4,
				action = InputAction.Spell_4
			}
		},
		{
			InputAction.Spell_5,
			new Keybind
			{
				name = "Skill 5",
				key = KeyCode.Alpha5,
				action = InputAction.Spell_5
			}
		},
		{
			InputAction.ActionSlot1,
			new Keybind
			{
				name = "Cross Skill",
				key = KeyCode.R,
				action = InputAction.ActionSlot1
			}
		},
		{
			InputAction.ActionSlot2,
			new Keybind
			{
				name = "Item Slot 1",
				key = KeyCode.Z,
				action = InputAction.ActionSlot2
			}
		},
		{
			InputAction.ActionSlot3,
			new Keybind
			{
				name = "Item Slot 2",
				key = KeyCode.X,
				action = InputAction.ActionSlot3
			}
		},
		{
			InputAction.ActionSlot4,
			new Keybind
			{
				name = "Item Slot 3",
				key = KeyCode.C,
				action = InputAction.ActionSlot4
			}
		},
		{
			InputAction.ActionSlot5,
			new Keybind
			{
				name = "Item Slot 4",
				key = KeyCode.V,
				action = InputAction.ActionSlot5
			}
		},
		{
			InputAction.SituationalAction,
			new Keybind
			{
				name = "Situational Skill",
				key = KeyCode.B,
				action = InputAction.SituationalAction
			}
		},
		{
			InputAction.TargetParty_1,
			new Keybind
			{
				name = "Target Party Member 1",
				key = KeyCode.F1,
				action = InputAction.TargetParty_1
			}
		},
		{
			InputAction.TargetParty_2,
			new Keybind
			{
				name = "Target Party Member 2",
				key = KeyCode.F2,
				action = InputAction.TargetParty_2
			}
		},
		{
			InputAction.TargetParty_3,
			new Keybind
			{
				name = "Target Party Member 3",
				key = KeyCode.F3,
				action = InputAction.TargetParty_3
			}
		},
		{
			InputAction.TargetParty_4,
			new Keybind
			{
				name = "Target Party Member 4",
				key = KeyCode.F4,
				action = InputAction.TargetParty_4
			}
		},
		{
			InputAction.OpenLoot,
			new Keybind
			{
				name = "Open/Close Loot",
				key = KeyCode.F,
				action = InputAction.OpenLoot
			}
		},
		{
			InputAction.LootAll,
			new Keybind
			{
				name = "Loot All",
				key = KeyCode.None,
				action = InputAction.LootAll
			}
		},
		{
			InputAction.UI_Toggle_Sheathe,
			new Keybind
			{
				name = "Sheathe/Unsheathe Weapons",
				key = KeyCode.None,
				action = InputAction.UI_Toggle_Sheathe
			}
		},
		{
			InputAction.UI_Toggle_Inventory,
			new Keybind
			{
				name = "Inventory",
				key = KeyCode.I,
				action = InputAction.UI_Toggle_Inventory
			}
		},
		{
			InputAction.UI_Toggle_Quests,
			new Keybind
			{
				name = "Quest Log",
				key = KeyCode.U,
				action = InputAction.UI_Toggle_Quests
			}
		},
		{
			InputAction.UI_Toggle_Travel,
			new Keybind
			{
				name = "Travel",
				key = KeyCode.M,
				action = InputAction.UI_Toggle_Travel
			}
		},
		{
			InputAction.UI_Toggle_Character,
			new Keybind
			{
				name = "Character",
				key = KeyCode.H,
				action = InputAction.UI_Toggle_Character
			}
		},
		{
			InputAction.UI_Toggle_Crafting,
			new Keybind
			{
				name = "Crafting",
				key = KeyCode.T,
				action = InputAction.UI_Toggle_Crafting
			}
		},
		{
			InputAction.UI_Toggle_Social,
			new Keybind
			{
				name = "Social",
				key = KeyCode.O,
				action = InputAction.UI_Toggle_Social
			}
		},
		{
			InputAction.UI_Toggle_Guild,
			new Keybind
			{
				name = "Guild",
				key = KeyCode.G,
				action = InputAction.UI_Toggle_Guild
			}
		},
		{
			InputAction.UI_Toggle_Potions,
			new Keybind
			{
				name = "Potions",
				key = KeyCode.P,
				action = InputAction.UI_Toggle_Potions
			}
		},
		{
			InputAction.UI_Toggle_Classes,
			new Keybind
			{
				name = "Classes",
				key = KeyCode.L,
				action = InputAction.UI_Toggle_Classes
			}
		},
		{
			InputAction.UI_Toggle_DailyTasks,
			new Keybind
			{
				name = "Daily Tasks",
				key = KeyCode.K,
				action = InputAction.UI_Toggle_DailyTasks
			}
		},
		{
			InputAction.UI_Toggle_Pvp,
			new Keybind
			{
				name = "PvP Menu",
				key = KeyCode.None,
				action = InputAction.UI_Toggle_Pvp
			}
		},
		{
			InputAction.UI_Toggle,
			new Keybind
			{
				name = "Toggle UI",
				key = KeyCode.None,
				action = InputAction.UI_Toggle
			}
		}
	};

	// Token: 0x040020AF RID: 8367
	private const string Pref_Camera_Speed = "CameraSpeed";

	// Token: 0x040020B0 RID: 8368
	private const string Pref_Zoom_Speed = "ZoomSpeed";

	// Token: 0x040020B1 RID: 8369
	private const string Pref_Invert_X = "InvertX";

	// Token: 0x040020B2 RID: 8370
	private const string Pref_Invert_Y = "InvertY";

	// Token: 0x040020B3 RID: 8371
	private const string Pref_Emote_Cameras = "EmoteCameras";

	// Token: 0x040020B4 RID: 8372
	private const string Pref_Free_Camera = "FreeCamera";

	// Token: 0x040020B5 RID: 8373
	private const string Pref_Field_Of_View = "FOV";

	// Token: 0x040020B6 RID: 8374
	private const string Pref_Camera_Shake = "CameraShake";

	// Token: 0x040020B7 RID: 8375
	private const string Pref_Joystick_Mode = "JoystickMode";

	// Token: 0x040020B8 RID: 8376
	private const string Pref_Menu_Size = "WindowSize";

	// Token: 0x040020B9 RID: 8377
	private const string Pref_ChatText_Size = "ChatTextSize";

	// Token: 0x040020BA RID: 8378
	private const string Pref_Chat_Background_Opacity = "ChatBackgroundOpacity";

	// Token: 0x040020BB RID: 8379
	private const string Pref_Timestamp_Enabled = "TimestampEnabled";

	// Token: 0x040020BC RID: 8380
	private const string Pref_Auto_Run = "jsAutorun";

	// Token: 0x040020BD RID: 8381
	private const string Pref_Attack_No_Target = "AtkNoTgt";

	// Token: 0x040020BE RID: 8382
	private const string Pref_Prioritize_Pvp_Targets = "PrioritizePvpTargets";

	// Token: 0x040020BF RID: 8383
	private const string Pref_Auto_Sheathe_Weapons = "AutoSheatheWeapons2";

	// Token: 0x040020C0 RID: 8384
	private const string Pref_Joystick_Walking_Disabled = "DisableJoystickWalking";

	// Token: 0x040020C1 RID: 8385
	private const string Pref_Toggle_Check_Equipment_Animations = "ToggleCheckEquipmentAnimations";

	// Token: 0x040020C2 RID: 8386
	private const string Pref_Fullscreen_Type = "FullscreenType";

	// Token: 0x040020C3 RID: 8387
	private const string Pref_Resolution_Index = "ResolutionIndex";

	// Token: 0x040020C4 RID: 8388
	private const string Pref_Graphics_Quality = "QualityLevel2";

	// Token: 0x040020C5 RID: 8389
	private const string Pref_Texture_Quality = "TextureQuality2";

	// Token: 0x040020C6 RID: 8390
	private const string Pref_Anisotropic = "Anisotropic2";

	// Token: 0x040020C7 RID: 8391
	private const string Pref_Anti_Aliasing = "AntiAliasing3";

	// Token: 0x040020C8 RID: 8392
	private const string Pref_Shadow_Quality = "ShadowQuality2";

	// Token: 0x040020C9 RID: 8393
	private const string Pref_Shadow_Distance = "ShadowDistance2";

	// Token: 0x040020CA RID: 8394
	private const string Pref_Vsync = "VsyncChoice2";

	// Token: 0x040020CB RID: 8395
	private const string Pref_Fps_Limit = "FpsLimit2";

	// Token: 0x040020CC RID: 8396
	private const string Pref_Particle_Limit = "ParticleLimit2";

	// Token: 0x040020CD RID: 8397
	private const string Pref_Particle_Raycasts = "ParticleQuality2";

	// Token: 0x040020CE RID: 8398
	private const string Pref_Particle_Quality = "HDParticles2";

	// Token: 0x040020CF RID: 8399
	private const string Pref_Draw_Distance = "DrawDistance2";

	// Token: 0x040020D0 RID: 8400
	private const string Pref_Use_Bloom = "UseBloom2";

	// Token: 0x040020D1 RID: 8401
	private const string Pref_Hide_Riders = "HideOtherRiders";

	// Token: 0x040020D2 RID: 8402
	private const string Pref_Mount_Physics = "MountPhysics";

	// Token: 0x040020D3 RID: 8403
	private const string Pref_Use_Depth_Of_Field = "UseDepth2";

	// Token: 0x040020D4 RID: 8404
	private const string Pref_Grass_Distance = "GrassDistance2";

	// Token: 0x040020D5 RID: 8405
	private const string Pref_Vignette_Opacity = "VignetteOpacity";

	// Token: 0x040020D6 RID: 8406
	private const string Pref_Mobile_Grass_Enabled = "isGrassEnabled2";

	// Token: 0x040020D7 RID: 8407
	private const string Pref_Whisper_Enabled = "isWhisperEnabled";

	// Token: 0x040020D8 RID: 8408
	private const string Pref_Friend_Requests = "isFriendRequestEnabled";

	// Token: 0x040020D9 RID: 8409
	private const string Pref_Party_Invites = "isPartyInviteEnabled";

	// Token: 0x040020DA RID: 8410
	private const string Pref_Guild_Invites = "isGuildInviteEnabled";

	// Token: 0x040020DB RID: 8411
	private const string Pref_PvP_Duels = "isPvPDuelsEnabled";

	// Token: 0x040020DC RID: 8412
	private const string Pref_Target_Highlight = "isTargetHighlightingEnabled";

	// Token: 0x040020DD RID: 8413
	private const string Pref_Target_Arrow = "isTargetArrowEnabled";

	// Token: 0x040020DE RID: 8414
	private const string Pref_My_Name = "isMyNameOn";

	// Token: 0x040020DF RID: 8415
	private const string Pref_My_Guild_Tag = "isMyGuildTagOn";

	// Token: 0x040020E0 RID: 8416
	private const string Pref_My_Health = "isMyHealthOn";

	// Token: 0x040020E1 RID: 8417
	private const string Pref_My_Title = "isMyTitleOn";

	// Token: 0x040020E2 RID: 8418
	private const string Pref_Player_Name = "isPlayerNameOn";

	// Token: 0x040020E3 RID: 8419
	private const string Pref_Player_Guild_Tag = "isPlayerGuildTagOn";

	// Token: 0x040020E4 RID: 8420
	private const string Pref_Player_Health = "isPlayerHealthOn";

	// Token: 0x040020E5 RID: 8421
	private const string Pref_Player_Title = "isPlayerTitleOn";

	// Token: 0x040020E6 RID: 8422
	private const string Pref_Npc_Name = "isNpcNameOn";

	// Token: 0x040020E7 RID: 8423
	private const string Pref_Npc_Title = "isNpcTitleOn";

	// Token: 0x040020E8 RID: 8424
	private const string Pref_Npc_Health = "isNpcHealthOn";

	// Token: 0x040020E9 RID: 8425
	private const string Pref_Camera_Zoom_Distance = "cameraZoomDistance";

	// Token: 0x040020EA RID: 8426
	private const string Pref_Camera_Zoom_Enabled = "CameraZoomOn";

	// Token: 0x040020EB RID: 8427
	private const string Pref_Chat_Window_Size = "chatWindowSize";

	// Token: 0x040020EC RID: 8428
	private const string Pref_Action_Bar_Slot = "ActionBarSlot";

	// Token: 0x040020ED RID: 8429
	private const string Pref_Key_Bind = "Key";

	// Token: 0x040020EE RID: 8430
	private const string Pref_Player_Ignore_List = "Ignore";

	// Token: 0x040020EF RID: 8431
	private const string Pref_Chat_Filter_Enabled = "ChatFilter";

	// Token: 0x040020F0 RID: 8432
	private const string Pref_Chat_Bubble_Enabled = "ChatBubble";

	// Token: 0x040020F1 RID: 8433
	private const string Pref_Goto_Enabled = "Goto";

	// Token: 0x040020F2 RID: 8434
	private const string Pref_Tracked_Quest = "TrackedQuestID";

	// Token: 0x040020F3 RID: 8435
	private const string Pref_Turn_Speed = "RotateSpeed";

	// Token: 0x040020F4 RID: 8436
	private const string Pref_Map_Camera_Reset = "MapCameraReset";

	// Token: 0x040020F5 RID: 8437
	private const string Pref_Target_Lock = "TargetCameraLock";

	// Token: 0x040020F6 RID: 8438
	private const string Pref_Condense_Effects = "ShowAllEffects";

	// Token: 0x040020F7 RID: 8439
	private const string Pref_FPS_Monitor = "FPSMonitor";

	// Token: 0x040020F8 RID: 8440
	private const string Pref_Latency_Monitor = "LatencyMonitor";

	// Token: 0x040020F9 RID: 8441
	private const string Pref_Debug_Output_Log = "DebugOutputLog";

	// Token: 0x040020FA RID: 8442
	private const string Pref_Show_Current_Hp = "ShowCurrentHp";

	// Token: 0x040020FB RID: 8443
	private const string Pref_Show_Max_Hp = "ShowMaxHp";

	// Token: 0x040020FC RID: 8444
	private const string Pref_Show_Percent_Hp = "ShowPercentHp";

	// Token: 0x040020FD RID: 8445
	private const string Pref_Show_Current_Rp = "ShowCurrentRp";

	// Token: 0x040020FE RID: 8446
	private const string Pref_Show_Max_Rp = "ShowMaxRp";

	// Token: 0x040020FF RID: 8447
	private const string Pref_Show_Percent_Rp = "ShowPercentRp";

	// Token: 0x04002100 RID: 8448
	private const string Pref_Single_Spell_Cast_Autorun = "SingleSpellCastAutorun";

	// Token: 0x04002101 RID: 8449
	private const string Pref_Area_Spell_Cast_Autorun = "SpellCastAutorun";

	// Token: 0x04002102 RID: 8450
	private const string Pref_Aoe_Face_Target = "AoeFaceTarget";

	// Token: 0x04002103 RID: 8451
	private const string Pref_Target_Button_Type = "TargetButtonType";

	// Token: 0x04002104 RID: 8452
	private const string Pref_Master_Volume = "MasterVolume";

	// Token: 0x04002105 RID: 8453
	private const string Pref_Sfx_Volume = "SfxVolume";

	// Token: 0x04002106 RID: 8454
	private const string Pref_Music_Volume = "MusicVolume";

	// Token: 0x04002107 RID: 8455
	private const string Pref_Cinematic_Volume = "CinematicVolume";

	// Token: 0x04002108 RID: 8456
	private const string Pref_Ambient_Volume = "AmbientVolume";

	// Token: 0x04002109 RID: 8457
	private const string Pref_Sound_Only_Focus = "SoundOnlyFocus";

	// Token: 0x0400210A RID: 8458
	private const string Pref_Master_Enabled = "MasterEnabled";

	// Token: 0x0400210B RID: 8459
	private const string Pref_Sfx_Enabled = "SfxEnabled";

	// Token: 0x0400210C RID: 8460
	private const string Pref_Music_Enabled = "MusicEnabled";

	// Token: 0x0400210D RID: 8461
	private const string Pref_Cinematic_Enabled = "CinematicEnabled";

	// Token: 0x0400210E RID: 8462
	private const string Pref_Ambient_Enabled = "AmbientEnabled";

	// Token: 0x0400210F RID: 8463
	private const string Pref_Other_Pets = "OtherPets";

	// Token: 0x04002110 RID: 8464
	private const string Pref_Interface_Mode = "InterfaceMode";

	// Token: 0x04002111 RID: 8465
	private const string Pref_Show_Spell_Errors = "ShowSpellErrors";

	// Token: 0x04002112 RID: 8466
	private const string Pref_Toggle_Emotes_Panel_PC_Mode = "ToggleNewEmotesPanel";

	// Token: 0x04002113 RID: 8467
	private const string Pref_Dev_Btn_ApopID = "DvBtnApop";

	// Token: 0x04002114 RID: 8468
	private const string Pref_Dev_Btn_Always_Show = "DvBtnAlwaysShow";

	// Token: 0x04002115 RID: 8469
	private const string Pref_Mail_Blocked = "MailNotBlocked";

	// Token: 0x04002116 RID: 8470
	private const string Pref_Mail_Friends = "MailIsFriendsOnly";

	// Token: 0x04002117 RID: 8471
	private const string Pref_Mail_All = "MailNotAll";

	// Token: 0x04002118 RID: 8472
	private const string Pref_Emote_Favorites = "EmoteFavorites";

	// Token: 0x04002119 RID: 8473
	private const int Action_Slot_Count = 4;

	// Token: 0x0400211A RID: 8474
	private const float Default_Zoom_Speed = 2f;

	// Token: 0x0400211B RID: 8475
	private const float Default_Camera_Zoom = 6f;

	// Token: 0x0400211C RID: 8476
	private const float Default_Field_Of_View = 42f;

	// Token: 0x0400211D RID: 8477
	private const float Default_Camera_Shake = 1f;

	// Token: 0x0400211E RID: 8478
	private const bool Default_Invert_X = false;

	// Token: 0x0400211F RID: 8479
	private const bool Default_Invert_Y = false;

	// Token: 0x04002120 RID: 8480
	private const bool Default_Emote_Cameras = true;

	// Token: 0x04002121 RID: 8481
	private const bool Default_Free_Camera = false;

	// Token: 0x04002122 RID: 8482
	private const int Default_Joystick_Mode = 2;

	// Token: 0x04002123 RID: 8483
	private const bool Default_Auto_Run_Enabled = true;

	// Token: 0x04002124 RID: 8484
	private const bool Default_Attack_No_Target = true;

	// Token: 0x04002125 RID: 8485
	private const bool Default_Prioritize_Pvp_Targets = true;

	// Token: 0x04002126 RID: 8486
	private const bool Default_Auto_Sheathe_Weapons = true;

	// Token: 0x04002127 RID: 8487
	private const bool Default_Joystick_Walking_Disabled = false;

	// Token: 0x04002128 RID: 8488
	private const bool Default_Toggle_Check_Equipment_Animations = true;

	// Token: 0x04002129 RID: 8489
	private const int Default_Fullscreen_Type = 0;

	// Token: 0x0400212A RID: 8490
	private const int Default_Resolution_Index = 2147483647;

	// Token: 0x0400212B RID: 8491
	private const int Default_Vsync = 1;

	// Token: 0x0400212C RID: 8492
	private const bool Default_Is_Whisper_Enabled = true;

	// Token: 0x0400212D RID: 8493
	private const bool Default_Friend_Request_Enabled = true;

	// Token: 0x0400212E RID: 8494
	private const bool Default_Party_Invites_Enabled = true;

	// Token: 0x0400212F RID: 8495
	private const bool Default_Guild_Invites_Enabled = true;

	// Token: 0x04002130 RID: 8496
	private const bool Default_PvP_Duels_Enabled = true;

	// Token: 0x04002131 RID: 8497
	private const bool Default_Chat_Filter_Enabled = true;

	// Token: 0x04002132 RID: 8498
	private const bool Default_Chat_Bubble_Enabled = true;

	// Token: 0x04002133 RID: 8499
	private const bool Default_Goto_Enabled = true;

	// Token: 0x04002134 RID: 8500
	private const bool Default_Target_Highlight_Enabled = true;

	// Token: 0x04002135 RID: 8501
	private const bool Default_Target_Arrow_Enabled = true;

	// Token: 0x04002136 RID: 8502
	private const bool Default_My_Name = true;

	// Token: 0x04002137 RID: 8503
	private const bool Default_My_Guild_Tag = true;

	// Token: 0x04002138 RID: 8504
	private const bool Default_My_Health = true;

	// Token: 0x04002139 RID: 8505
	private const bool Default_My_Title = true;

	// Token: 0x0400213A RID: 8506
	private const bool Default_Player_Name = true;

	// Token: 0x0400213B RID: 8507
	private const bool Default_Player_Guild_Tag = true;

	// Token: 0x0400213C RID: 8508
	private const bool Default_Player_Health = true;

	// Token: 0x0400213D RID: 8509
	private const bool Default_Player_Title = true;

	// Token: 0x0400213E RID: 8510
	private const bool Default_Npc_Name = true;

	// Token: 0x0400213F RID: 8511
	private const bool Default_Npc_Title = true;

	// Token: 0x04002140 RID: 8512
	private const bool Default_Npc_Health = true;

	// Token: 0x04002141 RID: 8513
	private const int Default_Chat_Window_Size = 1;

	// Token: 0x04002142 RID: 8514
	private const float Default_Turn_Speed = 1f;

	// Token: 0x04002143 RID: 8515
	private const bool Default_Map_Camera_Reset = true;

	// Token: 0x04002144 RID: 8516
	private const bool Default_Target_Lock = true;

	// Token: 0x04002145 RID: 8517
	private const bool Default_Condense_Effects = true;

	// Token: 0x04002146 RID: 8518
	private const bool Default_FPS_Monitor = false;

	// Token: 0x04002147 RID: 8519
	private const bool Default_Latency_Monitor = false;

	// Token: 0x04002148 RID: 8520
	private const bool Default_Debug_Output_Log = false;

	// Token: 0x04002149 RID: 8521
	private const bool Default_Show_Current_Hp = true;

	// Token: 0x0400214A RID: 8522
	private const bool Default_Show_Max_Hp = false;

	// Token: 0x0400214B RID: 8523
	private const bool Default_Show_Percent_Hp = false;

	// Token: 0x0400214C RID: 8524
	private const bool Default_Show_Current_Rp = true;

	// Token: 0x0400214D RID: 8525
	private const bool Default_Show_Max_Rp = false;

	// Token: 0x0400214E RID: 8526
	private const bool Default_Show_Percent_Rp = false;

	// Token: 0x0400214F RID: 8527
	private const bool Default_Single_Spell_Cast_Autorun = true;

	// Token: 0x04002150 RID: 8528
	private const bool Default_Area_Spell_Cast_Autorun = true;

	// Token: 0x04002151 RID: 8529
	private const bool Default_Aoe_Face_Target = true;

	// Token: 0x04002152 RID: 8530
	private const int Default_Target_Button_Type = 0;

	// Token: 0x04002153 RID: 8531
	private const float Default_Master_Volume = 1f;

	// Token: 0x04002154 RID: 8532
	private const float Default_Music_Volume = 0.55f;

	// Token: 0x04002155 RID: 8533
	private const float Default_Cinematic_Volume = 1f;

	// Token: 0x04002156 RID: 8534
	private const float Default_Ambient_Volume = 1f;

	// Token: 0x04002157 RID: 8535
	private const float Default_Sfx_Volume = 1f;

	// Token: 0x04002158 RID: 8536
	private const bool Default_Sound_Only_Focus = false;

	// Token: 0x04002159 RID: 8537
	private const bool Default_Master_Enabled = true;

	// Token: 0x0400215A RID: 8538
	private const bool Default_Music_Enabled = true;

	// Token: 0x0400215B RID: 8539
	private const bool Default_Cinematic_Enabled = true;

	// Token: 0x0400215C RID: 8540
	private const bool Default_Ambient_Enabled = true;

	// Token: 0x0400215D RID: 8541
	private const bool Default_Sfx_Enabled = true;

	// Token: 0x0400215E RID: 8542
	private const bool Default_Other_Pets = true;

	// Token: 0x0400215F RID: 8543
	private const int Default_Interface_Mode = 0;

	// Token: 0x04002160 RID: 8544
	private const bool Default_Show_Spell_Errors = true;

	// Token: 0x04002161 RID: 8545
	private const int Default_ChatText_Size = 15;

	// Token: 0x04002162 RID: 8546
	private const float Default_ChatBackground_Opacity = 0.5f;

	// Token: 0x04002163 RID: 8547
	private const bool Default_Timestamp = false;

	// Token: 0x04002164 RID: 8548
	private const string Default_Dev_Btn_ApopID = "7377";

	// Token: 0x04002165 RID: 8549
	private const bool Default_Dev_Btn_Always_Show = false;

	// Token: 0x04002166 RID: 8550
	private const string Default_Mail_Blocked = "";

	// Token: 0x04002167 RID: 8551
	private const string Default_Mail_Friends = "2/19/2024 2:27:31 PM";

	// Token: 0x04002168 RID: 8552
	private const string Default_Mail_All = "";

	// Token: 0x04002169 RID: 8553
	private const bool Default_Hide_Riders = false;

	// Token: 0x0400216A RID: 8554
	private const int Default_Mount_Physics = 0;

	// Token: 0x0400216B RID: 8555
	public const int MountPhysicsAll = 0;

	// Token: 0x0400216C RID: 8556
	public const int MountPhysicsMineOnly = 1;

	// Token: 0x0400216D RID: 8557
	public const int MountPhysicsOff = 2;

	// Token: 0x0400216E RID: 8558
	private const string Default_Emote_Favorites = "";

	// Token: 0x0400216F RID: 8559
	private const bool Default_Toggle_Emotes_Panel_PC_Mode = true;

	// Token: 0x04002170 RID: 8560
	private const float Default_Camera_Speed = 5f;

	// Token: 0x04002171 RID: 8561
	private const float Default_Menu_Size = 0.8f;

	// Token: 0x04002172 RID: 8562
	private const int Default_Graphics_Quality = 4;

	// Token: 0x04002173 RID: 8563
	private const int Default_Texture_Quality = 2;

	// Token: 0x04002174 RID: 8564
	private const int Default_Anisotropic = 2;

	// Token: 0x04002175 RID: 8565
	private const int Default_Anti_Aliasing = 0;

	// Token: 0x04002176 RID: 8566
	private const int Default_Shadow_Quality = 3;

	// Token: 0x04002177 RID: 8567
	private const int Default_Shadow_Distance = 2;

	// Token: 0x04002178 RID: 8568
	private const int Default_Particle_Raycasts = 4;

	// Token: 0x04002179 RID: 8569
	private const int Default_Particle_Quality = 1;

	// Token: 0x0400217A RID: 8570
	private const int Default_Draw_Distance = 3;

	// Token: 0x0400217B RID: 8571
	private const bool Default_Use_Bloom = false;

	// Token: 0x0400217C RID: 8572
	private const bool Default_Use_Depth_Of_Field = false;

	// Token: 0x0400217D RID: 8573
	private const bool Default_Mobile_Grass_Enabled = true;

	// Token: 0x0400217E RID: 8574
	private const float Default_Grass_Distance = 200f;

	// Token: 0x0400217F RID: 8575
	private const float Default_Vignette_Opacity = 0.5f;

	// Token: 0x04002180 RID: 8576
	private const bool Default_Camera_Zoom_Enabled = true;

	// Token: 0x04002181 RID: 8577
	private const int Default_Particle_Limit = 4;

	// Token: 0x04002182 RID: 8578
	private const int Default_Fps_Limit = 1;

	// Token: 0x04002183 RID: 8579
	private static bool isInitialized;

	// Token: 0x04002184 RID: 8580
	public static List<string> ignoreList = new List<string>();

	// Token: 0x04002185 RID: 8581
	private static int[] actionSlotIDs = new int[10];

	// Token: 0x04002186 RID: 8582
	public static readonly Setting<bool> IsCameraZoomEnabled = new Setting<bool>("CameraZoomOn", true, null);

	// Token: 0x04002187 RID: 8583
	public static readonly Setting<float> CameraSpeed = new Setting<float>("CameraSpeed", 5f, null);

	// Token: 0x04002188 RID: 8584
	public static readonly Setting<float> ZoomSpeed = new Setting<float>("ZoomSpeed", 2f, null);

	// Token: 0x04002189 RID: 8585
	public static readonly Setting<float> CameraZoomDistance = new Setting<float>("cameraZoomDistance", 6f, null);

	// Token: 0x0400218A RID: 8586
	public static readonly Setting<bool> InvertX = new Setting<bool>("InvertX", false, null);

	// Token: 0x0400218B RID: 8587
	public static readonly Setting<bool> InvertY = new Setting<bool>("InvertY", false, null);

	// Token: 0x0400218C RID: 8588
	public static readonly Setting<bool> EmoteCameras = new Setting<bool>("EmoteCameras", true, null);

	// Token: 0x0400218D RID: 8589
	public static readonly Setting<bool> FreeCamera = new Setting<bool>("FreeCamera", false, null);

	// Token: 0x0400218E RID: 8590
	public static readonly Setting<float> FieldOfView = new Setting<float>("FOV", 42f, null);

	// Token: 0x0400218F RID: 8591
	public static readonly Setting<float> CameraShake = new Setting<float>("CameraShake", 1f, null);

	// Token: 0x04002190 RID: 8592
	public static readonly Setting<bool> MapCameraReset = new Setting<bool>("MapCameraReset", true, null);

	// Token: 0x04002191 RID: 8593
	public static readonly Setting<bool> TargetCameraLock = new Setting<bool>("TargetCameraLock", true, null);

	// Token: 0x04002192 RID: 8594
	public static readonly Setting<int> ResolutionIndex = new Setting<int>("ResolutionIndex", int.MaxValue, null);

	// Token: 0x04002193 RID: 8595
	public static readonly Setting<int> DisplayMode = new Setting<int>("FullscreenType", 0, null);

	// Token: 0x04002194 RID: 8596
	public static readonly Setting<int> GraphicsQuality = new Setting<int>("QualityLevel2", 4, null);

	// Token: 0x04002195 RID: 8597
	public static readonly Setting<int> TextureQuality = new Setting<int>("TextureQuality2", 2, new Action<int>(SettingsManager.TextureQualityAction));

	// Token: 0x04002196 RID: 8598
	public static readonly Setting<int> AnisotropicFilter = new Setting<int>("Anisotropic2", 2, new Action<int>(SettingsManager.AnisotropicAction));

	// Token: 0x04002197 RID: 8599
	public static readonly Setting<int> AntiAliasing = new Setting<int>("AntiAliasing3", 0, new Action<int>(SettingsManager.AntiAliasingAction));

	// Token: 0x04002198 RID: 8600
	public static readonly Setting<int> ShadowQuality = new Setting<int>("ShadowQuality2", 3, new Action<int>(SettingsManager.ShadowQualityAction));

	// Token: 0x04002199 RID: 8601
	public static readonly Setting<int> ShadowDistance = new Setting<int>("ShadowDistance2", 2, new Action<int>(SettingsManager.ShadowDistanceAction));

	// Token: 0x0400219A RID: 8602
	public static readonly Setting<int> ParticleRaycasts = new Setting<int>("ParticleQuality2", 4, new Action<int>(SettingsManager.ParticleRaycastsAction));

	// Token: 0x0400219B RID: 8603
	public static readonly Setting<int> ParticleQuality = new Setting<int>("HDParticles2", 1, null);

	// Token: 0x0400219C RID: 8604
	public static readonly Setting<int> DrawDistance = new Setting<int>("DrawDistance2", 3, new Action<int>(SettingsManager.DrawDistanceAction));

	// Token: 0x0400219D RID: 8605
	public static readonly Setting<bool> UseBloom = new Setting<bool>("UseBloom2", false, new Action<bool>(SettingsManager.BloomAction));

	// Token: 0x0400219E RID: 8606
	public static readonly Setting<bool> UseDepthOfField = new Setting<bool>("UseDepth2", false, new Action<bool>(SettingsManager.DepthOfFieldAction));

	// Token: 0x0400219F RID: 8607
	public static readonly Setting<float> GrassDistance = new Setting<float>("GrassDistance2", 200f, new Action<float>(SettingsManager.GrassDistanceAction));

	// Token: 0x040021A0 RID: 8608
	public static readonly Setting<float> VignetteOpacity = new Setting<float>("VignetteOpacity", 0.5f, new Action<float>(SettingsManager.VignetteOpacityAction));

	// Token: 0x040021A1 RID: 8609
	public static readonly Setting<bool> ShowMobileGrass = new Setting<bool>("isGrassEnabled2", true, new Action<bool>(SettingsManager.MobileGrassEnabledAction));

	// Token: 0x040021A2 RID: 8610
	public static readonly Setting<int> VerticalSync = new Setting<int>("VsyncChoice2", 1, new Action<int>(SettingsManager.VerticalSyncAction));

	// Token: 0x040021A3 RID: 8611
	public static readonly Setting<int> FpsLimit = new Setting<int>("FpsLimit2", 1, new Action<int>(SettingsManager.FpsLimitAction));

	// Token: 0x040021A4 RID: 8612
	public static readonly Setting<int> ParticleLimit = new Setting<int>("ParticleLimit2", 4, null);

	// Token: 0x040021A5 RID: 8613
	public static readonly Setting<int> InterfaceMode = new Setting<int>("InterfaceMode", 0, null);

	// Token: 0x040021A6 RID: 8614
	public static readonly Setting<bool> HideOtherRiders = new Setting<bool>("HideOtherRiders", false, new Action<bool>(SettingsManager.HideRidersAction));

	// Token: 0x040021A7 RID: 8615
	public static readonly Setting<int> MountPhysics = new Setting<int>("MountPhysics", 0, new Action<int>(SettingsManager.MountPhysicsAction));

	// Token: 0x040021A8 RID: 8616
	public static readonly Setting<bool> CanGetWhispers = new Setting<bool>("isWhisperEnabled", true, new Action<bool>(SettingsManager.WhisperSettingAction));

	// Token: 0x040021A9 RID: 8617
	public static readonly Setting<bool> CanGetFriendRequests = new Setting<bool>("isFriendRequestEnabled", true, new Action<bool>(SettingsManager.FriendRequestAction));

	// Token: 0x040021AA RID: 8618
	public static readonly Setting<bool> CanGetPartyInvites = new Setting<bool>("isPartyInviteEnabled", true, new Action<bool>(SettingsManager.PartyInvitesAction));

	// Token: 0x040021AB RID: 8619
	public static readonly Setting<bool> CanGetGuildInvites = new Setting<bool>("isGuildInviteEnabled", true, new Action<bool>(SettingsManager.GuildInvitesActions));

	// Token: 0x040021AC RID: 8620
	public static readonly Setting<bool> CanGetPvPDuelRequests = new Setting<bool>("isPvPDuelsEnabled", true, new Action<bool>(SettingsManager.PvPDuelsAction));

	// Token: 0x040021AD RID: 8621
	public static readonly Setting<bool> IsChatFiltered = new Setting<bool>("ChatFilter", true, null);

	// Token: 0x040021AE RID: 8622
	public static readonly Setting<bool> IsChatBubbleOn = new Setting<bool>("ChatBubble", true, null);

	// Token: 0x040021AF RID: 8623
	public static readonly Setting<bool> IsGotoOn = new Setting<bool>("Goto", true, new Action<bool>(SettingsManager.AllowGotoUpdated));

	// Token: 0x040021B0 RID: 8624
	public static readonly Setting<bool> IsMyNameOn = new Setting<bool>("isMyNameOn", true, new Action<bool>(SettingsManager.NamePlateSettingUpdated));

	// Token: 0x040021B1 RID: 8625
	public static readonly Setting<bool> IsMyTitleOn = new Setting<bool>("isMyTitleOn", true, new Action<bool>(SettingsManager.NamePlateSettingUpdated));

	// Token: 0x040021B2 RID: 8626
	public static readonly Setting<bool> IsMyHealthBarOn = new Setting<bool>("isMyHealthOn", true, new Action<bool>(SettingsManager.NamePlateSettingUpdated));

	// Token: 0x040021B3 RID: 8627
	public static readonly Setting<bool> IsMyGuildTagOn = new Setting<bool>("isMyGuildTagOn", true, new Action<bool>(SettingsManager.NamePlateSettingUpdated));

	// Token: 0x040021B4 RID: 8628
	public static readonly Setting<bool> IsPlayerNameOn = new Setting<bool>("isPlayerNameOn", true, new Action<bool>(SettingsManager.NamePlateSettingUpdated));

	// Token: 0x040021B5 RID: 8629
	public static readonly Setting<bool> IsPlayerTitleOn = new Setting<bool>("isPlayerTitleOn", true, new Action<bool>(SettingsManager.NamePlateSettingUpdated));

	// Token: 0x040021B6 RID: 8630
	public static readonly Setting<bool> IsPlayerHealthBarOn = new Setting<bool>("isPlayerHealthOn", true, new Action<bool>(SettingsManager.NamePlateSettingUpdated));

	// Token: 0x040021B7 RID: 8631
	public static readonly Setting<bool> IsPlayerGuildTagOn = new Setting<bool>("isPlayerGuildTagOn", true, new Action<bool>(SettingsManager.NamePlateSettingUpdated));

	// Token: 0x040021B8 RID: 8632
	public static readonly Setting<bool> IsNPCNameOn = new Setting<bool>("isNpcNameOn", true, new Action<bool>(SettingsManager.NamePlateSettingUpdated));

	// Token: 0x040021B9 RID: 8633
	public static readonly Setting<bool> IsNPCTitleOn = new Setting<bool>("isNpcTitleOn", true, new Action<bool>(SettingsManager.NamePlateSettingUpdated));

	// Token: 0x040021BA RID: 8634
	public static readonly Setting<bool> IsNpcHealthBarOn = new Setting<bool>("isNpcHealthOn", true, new Action<bool>(SettingsManager.NamePlateSettingUpdated));

	// Token: 0x040021BB RID: 8635
	public static readonly Setting<int> ChatWindowSize = new Setting<int>("chatWindowSize", 1, new Action<int>(SettingsManager.ChatWindowAction));

	// Token: 0x040021BC RID: 8636
	public static readonly Setting<float> MenuSize = new Setting<float>("WindowSize", 0.8f, new Action<float>(SettingsManager.MenuSizeAction));

	// Token: 0x040021BD RID: 8637
	public static readonly Setting<int> ChatTextSize = new Setting<int>("ChatTextSize", 15, new Action<int>(SettingsManager.ChatTextAction));

	// Token: 0x040021BE RID: 8638
	public static readonly Setting<float> ChatBackgroundOpacity = new Setting<float>("ChatBackgroundOpacity", 0.5f, new Action<float>(SettingsManager.ChatBackgroundOpacityAction));

	// Token: 0x040021BF RID: 8639
	public static readonly Setting<bool> IsTimestampEnabled = new Setting<bool>("TimestampEnabled", false, new Action<bool>(SettingsManager.TimestampEnabledAction));

	// Token: 0x040021C0 RID: 8640
	public static readonly Setting<bool> IsTargetHighlightOn = new Setting<bool>("isTargetHighlightingEnabled", true, null);

	// Token: 0x040021C1 RID: 8641
	public static readonly Setting<bool> IsTargetArrowOn = new Setting<bool>("isTargetArrowEnabled", true, null);

	// Token: 0x040021C2 RID: 8642
	public static readonly Setting<int> TrackedQuestID = new Setting<int>("TrackedQuestID", 0, null);

	// Token: 0x040021C3 RID: 8643
	public static readonly Setting<bool> CondenseEffects = new Setting<bool>("ShowAllEffects", true, null);

	// Token: 0x040021C4 RID: 8644
	public static readonly Setting<bool> ShowCurrentHp = new Setting<bool>("ShowCurrentHp", true, new Action<bool>(SettingsManager.HpRpBarAction));

	// Token: 0x040021C5 RID: 8645
	public static readonly Setting<bool> ShowMaxHp = new Setting<bool>("ShowMaxHp", false, new Action<bool>(SettingsManager.HpRpBarAction));

	// Token: 0x040021C6 RID: 8646
	public static readonly Setting<bool> ShowCurrentRp = new Setting<bool>("ShowCurrentRp", true, new Action<bool>(SettingsManager.HpRpBarAction));

	// Token: 0x040021C7 RID: 8647
	public static readonly Setting<bool> ShowPercentHp = new Setting<bool>("ShowPercentHp", false, new Action<bool>(SettingsManager.HpRpBarAction));

	// Token: 0x040021C8 RID: 8648
	public static readonly Setting<bool> ShowMaxRp = new Setting<bool>("ShowMaxRp", false, new Action<bool>(SettingsManager.HpRpBarAction));

	// Token: 0x040021C9 RID: 8649
	public static readonly Setting<bool> ShowPercentRp = new Setting<bool>("ShowPercentRp", false, new Action<bool>(SettingsManager.HpRpBarAction));

	// Token: 0x040021CA RID: 8650
	public static readonly Setting<bool> ShowSpellErrors = new Setting<bool>("ShowSpellErrors", true, null);

	// Token: 0x040021CB RID: 8651
	public static readonly Setting<bool> ToggleEmotesPanelPCMode = new Setting<bool>("ToggleNewEmotesPanel", true, null);

	// Token: 0x040021CC RID: 8652
	public static readonly Setting<float> TurnSpeed = new Setting<float>("RotateSpeed", 1f, null);

	// Token: 0x040021CD RID: 8653
	public static readonly Setting<bool> SingleSpellCastAutorun = new Setting<bool>("SingleSpellCastAutorun", true, null);

	// Token: 0x040021CE RID: 8654
	public static readonly Setting<bool> AreaSpellCastAutorun = new Setting<bool>("SpellCastAutorun", true, null);

	// Token: 0x040021CF RID: 8655
	public static readonly Setting<bool> AoeFaceTarget = new Setting<bool>("AoeFaceTarget", true, null);

	// Token: 0x040021D0 RID: 8656
	public static readonly Setting<int> TargetButtonType = new Setting<int>("TargetButtonType", 0, null);

	// Token: 0x040021D1 RID: 8657
	public static readonly Setting<bool> IsAutoRunOn = new Setting<bool>("jsAutorun", true, null);

	// Token: 0x040021D2 RID: 8658
	public static readonly Setting<int> JoystickMode = new Setting<int>("JoystickMode", 2, new Action<int>(SettingsManager.JoystickModeAction));

	// Token: 0x040021D3 RID: 8659
	public static readonly Setting<bool> CanAttackWithoutTarget = new Setting<bool>("AtkNoTgt", true, null);

	// Token: 0x040021D4 RID: 8660
	public static readonly Setting<bool> PrioritizePvpTargets = new Setting<bool>("PrioritizePvpTargets", true, null);

	// Token: 0x040021D5 RID: 8661
	public static readonly Setting<bool> AutoSheatheWeapons = new Setting<bool>("AutoSheatheWeapons2", true, new Action<bool>(SettingsManager.AutoSheathingAction));

	// Token: 0x040021D6 RID: 8662
	public static readonly Setting<bool> JoystickWalkingDisabled = new Setting<bool>("DisableJoystickWalking", false, null);

	// Token: 0x040021D7 RID: 8663
	public static readonly Setting<float> MasterVolume = new Setting<float>("MasterVolume", 1f, new Action<float>(SettingsManager.MasterVolumeAction));

	// Token: 0x040021D8 RID: 8664
	public static readonly Setting<float> MusicVolume = new Setting<float>("MusicVolume", 0.55f, new Action<float>(SettingsManager.MusicVolumeAction));

	// Token: 0x040021D9 RID: 8665
	public static readonly Setting<float> CinematicVolume = new Setting<float>("CinematicVolume", 1f, new Action<float>(SettingsManager.CinematicVolumeAction));

	// Token: 0x040021DA RID: 8666
	public static readonly Setting<float> AmbientVolume = new Setting<float>("AmbientVolume", 1f, new Action<float>(SettingsManager.AmbientVolumeAction));

	// Token: 0x040021DB RID: 8667
	public static readonly Setting<float> SFXVolume = new Setting<float>("SfxVolume", 1f, new Action<float>(SettingsManager.SfxVolumeAction));

	// Token: 0x040021DC RID: 8668
	public static readonly Setting<bool> SoundOnlyWhenFocused = new Setting<bool>("SoundOnlyFocus", false, null);

	// Token: 0x040021DD RID: 8669
	public static readonly Setting<bool> MasterEnabled = new Setting<bool>("MasterEnabled", true, new Action<bool>(SettingsManager.MasterEnabledAction));

	// Token: 0x040021DE RID: 8670
	public static readonly Setting<bool> MusicEnabled = new Setting<bool>("MusicEnabled", true, new Action<bool>(SettingsManager.MusicEnabledAction));

	// Token: 0x040021DF RID: 8671
	public static readonly Setting<bool> CinematicEnabled = new Setting<bool>("CinematicEnabled", true, new Action<bool>(SettingsManager.CinematicEnabledAction));

	// Token: 0x040021E0 RID: 8672
	public static readonly Setting<bool> AmbientEnabled = new Setting<bool>("AmbientEnabled", true, new Action<bool>(SettingsManager.AmbientEnabledAction));

	// Token: 0x040021E1 RID: 8673
	public static readonly Setting<bool> SFXEnabled = new Setting<bool>("SfxEnabled", true, new Action<bool>(SettingsManager.SfxEnabledAction));

	// Token: 0x040021E2 RID: 8674
	public static readonly Setting<string> EmoteFavorites = new Setting<string>("EmoteFavorites", "", null);

	// Token: 0x040021E3 RID: 8675
	public static readonly Setting<bool> OtherPetsVisible = new Setting<bool>("OtherPets", true, new Action<bool>(SettingsManager.OtherPetsAction));

	// Token: 0x040021E4 RID: 8676
	public static readonly Setting<bool> FPSMonitor = new Setting<bool>("FPSMonitor", false, new Action<bool>(SettingsManager.ToggleFPSMonitor));

	// Token: 0x040021E5 RID: 8677
	public static readonly Setting<bool> LatencyMonitor = new Setting<bool>("LatencyMonitor", false, new Action<bool>(SettingsManager.ToggleLatencyMonitor));

	// Token: 0x040021E6 RID: 8678
	public static readonly Setting<bool> DebugOutputLog = new Setting<bool>("DebugOutputLog", false, new Action<bool>(SettingsManager.ToggleDebugOutputLog));

	// Token: 0x040021E7 RID: 8679
	public static readonly Setting<bool> ToggleCheckEquipmentAnimations = new Setting<bool>("ToggleCheckEquipmentAnimations", true, null);

	// Token: 0x040021E8 RID: 8680
	public static readonly Setting<string> DevBtnApopID = new Setting<string>("DvBtnApop", "7377", null);

	// Token: 0x040021E9 RID: 8681
	public static readonly Setting<bool> DevBtnAlwaysShow = new Setting<bool>("DvBtnAlwaysShow", false, new Action<bool>(SettingsManager.DevBtnAlwaysShowAction));

	// Token: 0x040021EA RID: 8682
	public static readonly Setting<bool> DialogueEditorPlayAsDialogue = new Setting<bool>("DialogueEditorPlayAsDialogue", false, null);

	// Token: 0x040021EB RID: 8683
	public static readonly Setting<bool> DialogueEditorShowPaths = new Setting<bool>("DialogueEditorShowPaths", true, null);

	// Token: 0x040021EC RID: 8684
	public static readonly Setting<bool> DialogueEditorShowGhosts = new Setting<bool>("DialogueEditorShowGhosts", true, null);

	// Token: 0x040021ED RID: 8685
	public static readonly Setting<float> DialogueEditorGhostAlpha = new Setting<float>("DialogueEditorGhostAlpha", 0.3f, null);

	// Token: 0x040021EE RID: 8686
	public static readonly Setting<bool> DialogueEditorShowHandles = new Setting<bool>("DialogueEditorShowHandles", true, null);

	// Token: 0x040021EF RID: 8687
	public static readonly Setting<int> DialogueEditorBubbleMode = new Setting<int>("DialogueEditorBubbleMode", 0, null);

	// Token: 0x040021F0 RID: 8688
	public static readonly Setting<float> DialogueEditorBubbleAlpha = new Setting<float>("DialogueEditorBubbleAlpha", 1f, null);

	// Token: 0x040021F1 RID: 8689
	public static readonly Setting<int> DialogueEditorGuideAspect = new Setting<int>("DialogueEditorGuideAspect", 0, null);

	// Token: 0x040021F2 RID: 8690
	public static readonly Setting<bool> DialogueEditorGuideThirds = new Setting<bool>("DialogueEditorGuideThirds", false, null);

	// Token: 0x040021F3 RID: 8691
	public static readonly Setting<bool> DialogueEditorGuideCenter = new Setting<bool>("DialogueEditorGuideCenter", false, null);

	// Token: 0x040021F4 RID: 8692
	public static readonly Setting<bool> DialogueEditorGuideSafe = new Setting<bool>("DialogueEditorGuideSafe", false, null);

	// Token: 0x040021F5 RID: 8693
	public static readonly Setting<float> DialogueEditorGuideAlpha = new Setting<float>("DialogueEditorGuideAlpha", 0.5f, null);

	// Token: 0x040021F6 RID: 8694
	public static readonly Setting<string> DialogueEditorTextColor = new Setting<string>("DialogueEditorTextColor", "FFD700", null);

	// Token: 0x040021F7 RID: 8695
	public static readonly Setting<bool> DialogueEditorClassic = new Setting<bool>("DialogueEditorClassic", true, null);

	// Token: 0x040021F8 RID: 8696
	public static readonly Setting<bool> DialogueEditorShotsByName = new Setting<bool>("DialogueEditorShotsByName", false, null);

	// Token: 0x040021F9 RID: 8697
	public static readonly Setting<bool> DialogueEditorSnapToGround = new Setting<bool>("DialogueEditorSnapToGround", false, null);

	// Token: 0x040021FA RID: 8698
	public static readonly Setting<bool> DialogueEditorLockView = new Setting<bool>("DialogueEditorLockView", false, null);

	// Token: 0x040021FB RID: 8699
	public static readonly Setting<bool> DialogueEditorShowFrustums = new Setting<bool>("DialogueEditorShowFrustums", false, null);

	// Token: 0x040021FC RID: 8700
	public static readonly Setting<float> DialogueEditorViewFov = new Setting<float>("DialogueEditorViewFov", 60f, null);

	// Token: 0x040021FD RID: 8701
	public static readonly Setting<bool> DialogueEditorShowInset = new Setting<bool>("DialogueEditorShowInset", true, null);

	// Token: 0x040021FE RID: 8702
	public static readonly Setting<bool> DialogueEditorLineCheck = new Setting<bool>("DialogueEditorLineCheck", false, null);

	// Token: 0x040021FF RID: 8703
	public static readonly Setting<float> DialogueEditorInsetSize = new Setting<float>("DialogueEditorInsetSize", 0.3f, null);

	// Token: 0x04002200 RID: 8704
	public static readonly Setting<float> DialogueEditorInsetX = new Setting<float>("DialogueEditorInsetX", 1f, null);

	// Token: 0x04002201 RID: 8705
	public static readonly Setting<float> DialogueEditorInsetY = new Setting<float>("DialogueEditorInsetY", 1f, null);

	// Token: 0x04002202 RID: 8706
	private static readonly Setting<string> Macro1 = new Setting<string>("Macro1", "", null);

	// Token: 0x04002203 RID: 8707
	private static readonly Setting<string> Macro2 = new Setting<string>("Macro2", "", null);

	// Token: 0x04002204 RID: 8708
	private static readonly Setting<string> Macro3 = new Setting<string>("Macro3", "", null);

	// Token: 0x04002205 RID: 8709
	private static readonly Setting<string> Macro4 = new Setting<string>("Macro4", "", null);

	// Token: 0x04002206 RID: 8710
	private static readonly Setting<string> Macro5 = new Setting<string>("Macro5", "", null);

	// Token: 0x04002207 RID: 8711
	private static readonly Setting<string> Macro6 = new Setting<string>("Macro6", "", null);

	// Token: 0x04002208 RID: 8712
	private static readonly Setting<string> Macro7 = new Setting<string>("Macro7", "", null);

	// Token: 0x04002209 RID: 8713
	private static readonly Setting<string> Macro8 = new Setting<string>("Macro8", "", null);

	// Token: 0x0400220A RID: 8714
	private static readonly Setting<string> Macro9 = new Setting<string>("Macro9", "", null);

	// Token: 0x0400220B RID: 8715
	private static readonly Setting<string> Macro0 = new Setting<string>("Macro0", "", null);

	// Token: 0x0400220C RID: 8716
	private static readonly List<Setting<string>> AllMacros = new List<Setting<string>>
	{
		SettingsManager.Macro0,
		SettingsManager.Macro1,
		SettingsManager.Macro2,
		SettingsManager.Macro3,
		SettingsManager.Macro4,
		SettingsManager.Macro5,
		SettingsManager.Macro6,
		SettingsManager.Macro7,
		SettingsManager.Macro8,
		SettingsManager.Macro9
	};
}
