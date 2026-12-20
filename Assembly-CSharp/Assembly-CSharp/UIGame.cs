using System;
using UnityEngine;

// Token: 0x02000670 RID: 1648
public class UIGame : MonoBehaviour
{
	// Token: 0x170004AB RID: 1195
	// (get) Token: 0x06002C4B RID: 11339 RVA: 0x0011956B File Offset: 0x0011776B
	public static UIGame Instance
	{
		get
		{
			return UIGame.mInstance;
		}
	}

	// Token: 0x06002C4C RID: 11340 RVA: 0x00119574 File Offset: 0x00117774
	public void Awake()
	{
		UIGame.mInstance = this;
		SettingsManager.JoystickModeUpdated += this.JoystickModeUpdated;
		SettingsManager.VignetteUpdated += this.VignetteUpdated;
		if (this.joystick != null)
		{
			this.joystick.centerOnPress = (SettingsManager.JoystickMode != 0);
			this.joystick.allowDragReposition = (SettingsManager.JoystickMode == 2);
			this.joystick.DoubleClicked += this.OnJSDoubleClick;
		}
		if (this.vignette != null)
		{
			this.vignette.alpha = SettingsManager.VignetteOpacity;
		}
		this.pvpScore.GetComponent<UIPvPScore>().Hide();
	}

	// Token: 0x06002C4D RID: 11341 RVA: 0x00119631 File Offset: 0x00117831
	private void JoystickModeUpdated(UIJoystick.Mode mode)
	{
		if (this.joystick != null)
		{
			this.joystick.centerOnPress = (mode > UIJoystick.Mode.Fixed);
			this.joystick.allowDragReposition = (mode == UIJoystick.Mode.Follow);
		}
	}

	// Token: 0x06002C4E RID: 11342 RVA: 0x0011965F File Offset: 0x0011785F
	private void VignetteUpdated(float opacity)
	{
		if (this.vignette != null)
		{
			this.vignette.alpha = opacity;
		}
	}

	// Token: 0x06002C4F RID: 11343 RVA: 0x0011967C File Offset: 0x0011787C
	public void OnDestroy()
	{
		UIGame.mInstance = null;
		SettingsManager.JoystickModeUpdated -= this.JoystickModeUpdated;
		SettingsManager.VignetteUpdated -= this.VignetteUpdated;
		if (this.joystick != null)
		{
			this.joystick.DoubleClicked -= this.OnJSDoubleClick;
		}
	}

	// Token: 0x170004AC RID: 1196
	// (get) Token: 0x06002C50 RID: 11344 RVA: 0x001196D6 File Offset: 0x001178D6
	// (set) Token: 0x06002C51 RID: 11345 RVA: 0x001196DE File Offset: 0x001178DE
	public bool Visible
	{
		get
		{
			return this.visible;
		}
		set
		{
			if (this.visible != value)
			{
				this.visible = value;
				base.gameObject.SetActive(this.visible);
			}
		}
	}

	// Token: 0x170004AD RID: 1197
	// (get) Token: 0x06002C52 RID: 11346 RVA: 0x00119704 File Offset: 0x00117904
	public static Vector2 JSDelta
	{
		get
		{
			if (UIGame.Instance != null && UIGame.Instance.joystick != null && UIGame.Instance.joystick.gameObject.activeInHierarchy)
			{
				return UIGame.Instance.joystick.position;
			}
			return Vector2.zero;
		}
	}

	// Token: 0x06002C53 RID: 11347 RVA: 0x0011975B File Offset: 0x0011795B
	private void OnJSDoubleClick()
	{
		if (UIGame.JSDoubleClicked != null)
		{
			UIGame.JSDoubleClicked();
		}
	}

	// Token: 0x06002C54 RID: 11348 RVA: 0x00119770 File Offset: 0x00117970
	public static void Init(Transform parent)
	{
		if (UICamera.currentScheme == UICamera.ControlScheme.Touch)
		{
			UIGame.ControlScheme = ControlScheme.HANDHELD;
		}
		else
		{
			UIGame.ControlScheme = ControlScheme.PC;
		}
		int num = SettingsManager.InterfaceMode;
		GameObject gameObject;
		if (num == 0)
		{
			if (UIGame.ControlScheme == ControlScheme.HANDHELD)
			{
				gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/UI Root (2D) - Game (Mobile)"));
			}
			else
			{
				gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/UI Root (2D) - Game (PC)"));
			}
		}
		else if (num == 1)
		{
			gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/UI Root (2D) - Game (Mobile)"));
		}
		else if (num == 2)
		{
			gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/UI Root (2D) - Game (PC)"));
		}
		else
		{
			gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/UI Root (2D) - Game (PC)"));
		}
		gameObject.name = "UI Root (2D) - Game";
		gameObject.transform.SetParent(parent, false);
	}

	// Token: 0x170004AE RID: 1198
	// (get) Token: 0x06002C55 RID: 11349 RVA: 0x00119821 File Offset: 0x00117A21
	public Vector2 FixedToolTipPosition
	{
		get
		{
			return UICamera.currentCamera.WorldToScreenPoint(this.target.position);
		}
	}

	// Token: 0x170004AF RID: 1199
	// (get) Token: 0x06002C56 RID: 11350 RVA: 0x0011983D File Offset: 0x00117A3D
	public Vector2 MouseToolTipPosition
	{
		get
		{
			return Input.mousePosition + new Vector3(-10f, 30f, 0f);
		}
	}

	// Token: 0x06002C57 RID: 11351 RVA: 0x00119864 File Offset: 0x00117A64
	public static void Reset()
	{
		if (UIGame.mInstance != null)
		{
			UIGame.mInstance.Chat.gameObject.SetActive(true);
			UIGame.mInstance.QuestTrackerContainer.gameObject.SetActive(true);
			UIGame.mInstance.ActionBar.gameObject.SetActive(true);
			UIGame.mInstance.XPBar.gameObject.SetActive(true);
			UIGame.mInstance.pvpScore.GetComponent<UIPvPScore>().Hide();
		}
	}

	// Token: 0x06002C58 RID: 11352 RVA: 0x001198E6 File Offset: 0x00117AE6
	public void ShowNewStatsButton()
	{
		this.gameMenuBar.ShowDelayedStatsButton();
	}

	// Token: 0x04002A31 RID: 10801
	public static ControlScheme ControlScheme;

	// Token: 0x04002A32 RID: 10802
	public static Action JSDoubleClicked;

	// Token: 0x04002A33 RID: 10803
	public Transform Container;

	// Token: 0x04002A34 RID: 10804
	public UIActionBar ActionBar;

	// Token: 0x04002A35 RID: 10805
	public Chat Chat;

	// Token: 0x04002A36 RID: 10806
	public UIPortrait PortraitPlayer;

	// Token: 0x04002A37 RID: 10807
	public UIPortrait PortraitTarget;

	// Token: 0x04002A38 RID: 10808
	public UIPortrait PortraitMob;

	// Token: 0x04002A39 RID: 10809
	public UIPortrait PortraitBoss;

	// Token: 0x04002A3A RID: 10810
	public UIPortrait PortraitNPC;

	// Token: 0x04002A3B RID: 10811
	public UIPortraitResourceNode PortraitResourceNode;

	// Token: 0x04002A3C RID: 10812
	public UIXPBar XPBar;

	// Token: 0x04002A3D RID: 10813
	public UIQuestTrackerContainer QuestTrackerContainer;

	// Token: 0x04002A3E RID: 10814
	public UIQuestTracker QuestTracker;

	// Token: 0x04002A3F RID: 10815
	public QuestNotification QuestNotification;

	// Token: 0x04002A40 RID: 10816
	public UIWar WarMeter;

	// Token: 0x04002A41 RID: 10817
	public UIScoreboard scoreBoard;

	// Token: 0x04002A42 RID: 10818
	public Transform targetPositionForLevelUpDragon;

	// Token: 0x04002A43 RID: 10819
	public GameMenuBar gameMenuBar;

	// Token: 0x04002A44 RID: 10820
	public UIPartyHUD partyHUD;

	// Token: 0x04002A45 RID: 10821
	public UIVoteKick voteKick;

	// Token: 0x04002A46 RID: 10822
	public UIVoteKickButton voteKickButton;

	// Token: 0x04002A47 RID: 10823
	public UIQueueNotification queueNotification;

	// Token: 0x04002A48 RID: 10824
	public UITimePanel timePanel;

	// Token: 0x04002A49 RID: 10825
	public UIFishing fishing;

	// Token: 0x04002A4A RID: 10826
	public UICellTimer cellTimer;

	// Token: 0x04002A4B RID: 10827
	public UISpeedrunTimer speedrunTimer;

	// Token: 0x04002A4C RID: 10828
	public GameObject pvpScore;

	// Token: 0x04002A4D RID: 10829
	public UISprite vignette;

	// Token: 0x04002A4E RID: 10830
	public UIHouseControls HouseControls;

	// Token: 0x04002A4F RID: 10831
	public UIJoystick joystick;

	// Token: 0x04002A50 RID: 10832
	public Transform target;

	// Token: 0x04002A51 RID: 10833
	private static UIGame mInstance;

	// Token: 0x04002A52 RID: 10834
	private bool visible = true;
}
