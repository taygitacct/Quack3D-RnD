using System;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

// Token: 0x0200034A RID: 842
public class SpectateController : MonoBehaviour
{
	// Token: 0x170003CF RID: 975
	// (get) Token: 0x06001C97 RID: 7319 RVA: 0x000B2151 File Offset: 0x000B0351
	// (set) Token: 0x06001C98 RID: 7320 RVA: 0x000B2158 File Offset: 0x000B0358
	public static SpectateController Instance { get; private set; }

	// Token: 0x170003D0 RID: 976
	// (get) Token: 0x06001C99 RID: 7321 RVA: 0x000B2160 File Offset: 0x000B0360
	// (set) Token: 0x06001C9A RID: 7322 RVA: 0x000B2168 File Offset: 0x000B0368
	public bool IsSpectating { get; private set; }

	// Token: 0x170003D1 RID: 977
	// (get) Token: 0x06001C9B RID: 7323 RVA: 0x000B2171 File Offset: 0x000B0371
	// (set) Token: 0x06001C9C RID: 7324 RVA: 0x000B2179 File Offset: 0x000B0379
	public Player Target { get; private set; }

	// Token: 0x06001C9D RID: 7325 RVA: 0x000B2184 File Offset: 0x000B0384
	public void ShowDeathScreen()
	{
		Player me = Entities.Instance.me;
		if (this.wipeReviveAt > 0f)
		{
			UIRespawnTimer.ShowWipe(Mathf.Max(0f, this.wipeReviveAt - GameTime.realtimeSinceServerStartup));
			return;
		}
		if (me != null && me.spectateLocked)
		{
			UIRespawnTimer.Show(UIRespawnTimer.Mode.Challenge);
			return;
		}
		UIRespawnTimer.Show(UIRespawnTimer.Mode.Normal);
	}

	// Token: 0x06001C9E RID: 7326 RVA: 0x000B21E0 File Offset: 0x000B03E0
	public static SpectateController Bind(Game game)
	{
		if (SpectateController.Instance == null)
		{
			SpectateController.Instance = game.gameObject.AddComponent<SpectateController>();
		}
		SpectateController.Instance.game = game;
		SpectateController.Instance.BindMe(Entities.Instance.me);
		return SpectateController.Instance;
	}

	// Token: 0x06001C9F RID: 7327 RVA: 0x000B2230 File Offset: 0x000B0430
	private void BindMe(Player me)
	{
		if (this.boundMe == me)
		{
			return;
		}
		if (this.boundMe != null)
		{
			this.boundMe.RespawnEvent -= this.OnSelfRespawn;
		}
		this.boundMe = me;
		if (this.boundMe != null)
		{
			this.boundMe.RespawnEvent += this.OnSelfRespawn;
		}
	}

	// Token: 0x06001CA0 RID: 7328 RVA: 0x000B228C File Offset: 0x000B048C
	private void OnDestroy()
	{
		this.Exit(false);
		this.BindMe(null);
		if (SpectateController.Instance == this)
		{
			SpectateController.Instance = null;
		}
	}

	// Token: 0x06001CA1 RID: 7329 RVA: 0x000B22B0 File Offset: 0x000B04B0
	public void HandleServerMessage(ResponseSpectate response)
	{
		Player me = Entities.Instance.me;
		if (response == null || me == null)
		{
			return;
		}
		SpectateState state = response.State;
		if (state != SpectateState.Released)
		{
			if (state == SpectateState.Wiped)
			{
				me.spectateLocked = true;
				this.wipeReviveAt = GameTime.realtimeSinceServerStartup + response.Delay;
				SpectateController.Announce("Party wipe!");
				this.Exit(true);
				if (me.serverState == Entity.State.Dead && me.visualState == Entity.State.Dead)
				{
					UIRespawnTimer.ShowWipe(response.Delay);
					return;
				}
			}
		}
		else
		{
			me.spectateLocked = false;
			this.wipeReviveAt = 0f;
			SpectateController.Announce(SpectateController.ReleaseText(response.Reason));
			this.Exit(false);
			UIRespawnTimer.Hide();
		}
	}

	// Token: 0x06001CA2 RID: 7330 RVA: 0x000B2354 File Offset: 0x000B0554
	private static string ReleaseText(SpectateReleaseReason reason)
	{
		switch (reason)
		{
		case SpectateReleaseReason.Completed:
			return "Room cleared!";
		case SpectateReleaseReason.Machine:
			return "You have been released back into the fight!";
		case SpectateReleaseReason.FightOver:
			return "The fight is over.";
		default:
			return null;
		}
	}

	// Token: 0x06001CA3 RID: 7331 RVA: 0x000B237F File Offset: 0x000B057F
	private static void Announce(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		Notification.ShowText(text, 3f);
		Chat.AddMessage(InterfaceColors.Chat.Yellow.ToBBCode() + text);
	}

	// Token: 0x06001CA4 RID: 7332 RVA: 0x000B23AC File Offset: 0x000B05AC
	public void Enter()
	{
		Player me = Entities.Instance.me;
		if (this.IsSpectating || this.game == null || me == null || me.serverState != Entity.State.Dead)
		{
			return;
		}
		this.IsSpectating = true;
		UIRespawnTimer.Hide();
		me.Target = null;
		me.TargetNode = null;
		this.SetGrayscale(false);
		this.TrimHud(true);
		if (this.banner == null)
		{
			this.banner = UISpectateBanner.Create(this);
		}
		UISpectateBanner uispectateBanner = this.banner;
		if (uispectateBanner != null)
		{
			uispectateBanner.Show(Platform.IsMobile ? "Tap an ally to watch them, tap empty space to cycle" : "Click an ally to watch them; Space, Tab or the arrow keys cycle", 5f);
		}
		Entities.Instance.EntityListUpdated += this.OnEntityListUpdated;
		CameraController camController = this.game.camController;
		if (camController != null)
		{
			camController.BeginSpectate();
		}
		this.RefreshCandidates();
		this.SetTarget(this.PickNearest(SpectateController.WrapperPosition(me)));
	}

	// Token: 0x06001CA5 RID: 7333 RVA: 0x000B2498 File Offset: 0x000B0698
	public void Exit(bool restoreGrayscale)
	{
		if (!this.IsSpectating)
		{
			return;
		}
		this.IsSpectating = false;
		Player player = (Entities.Instance != null) ? Entities.Instance.me : null;
		if (Entities.Instance != null)
		{
			Entities.Instance.EntityListUpdated -= this.OnEntityListUpdated;
		}
		this.WatchTarget(null);
		this.candidates.Clear();
		if (player != null && player.Target != null)
		{
			player.Target = null;
		}
		UISpectateBanner uispectateBanner = this.banner;
		if (uispectateBanner != null)
		{
			uispectateBanner.Hide();
		}
		this.TrimHud(false);
		Game game = this.game;
		if (game != null)
		{
			CameraController camController = game.camController;
			if (camController != null)
			{
				camController.EndSpectate();
			}
		}
		if (restoreGrayscale && player != null && player.serverState == Entity.State.Dead)
		{
			this.SetGrayscale(true);
		}
	}

	// Token: 0x06001CA6 RID: 7334 RVA: 0x000B2555 File Offset: 0x000B0755
	private void OnSelfRespawn()
	{
		this.wipeReviveAt = 0f;
		this.Exit(false);
	}

	// Token: 0x06001CA7 RID: 7335 RVA: 0x000B2569 File Offset: 0x000B0769
	public void OnCellClearing()
	{
		this.wipeReviveAt = 0f;
		this.Exit(false);
	}

	// Token: 0x06001CA8 RID: 7336 RVA: 0x000B2580 File Offset: 0x000B0780
	public void OnCellLoaded()
	{
		this.BindMe(Entities.Instance.me);
		Player me = Entities.Instance.me;
		if (me != null && me.serverState == Entity.State.Dead && me.spectateLocked && !this.IsSpectating)
		{
			UIRespawnTimer.Show(UIRespawnTimer.Mode.Challenge);
		}
	}

	// Token: 0x06001CA9 RID: 7337 RVA: 0x000B25CC File Offset: 0x000B07CC
	public void OnPlayerRemoving(Player player)
	{
		if (!this.IsSpectating || player == null)
		{
			return;
		}
		if (player == this.Target)
		{
			Game game = this.game;
			if (game != null)
			{
				CameraController camController = game.camController;
				if (camController != null)
				{
					camController.SetSpectateTarget(null);
				}
			}
			this.TargetLost(player, " has left");
			return;
		}
		if (this.candidates.Remove(player))
		{
			this.UpdateBannerCount();
		}
	}

	// Token: 0x06001CAA RID: 7338 RVA: 0x000B262C File Offset: 0x000B082C
	private void RefreshCandidates()
	{
		this.candidates.Clear();
		Player me = Entities.Instance.me;
		foreach (Player player in Entities.Instance.PlayerList)
		{
			if (player != null && player != me && !(player.wrapper == null) && player.serverState != Entity.State.Dead)
			{
				this.candidates.Add(player);
			}
		}
		this.candidates.Sort((Player a, Player b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
	}

	// Token: 0x06001CAB RID: 7339 RVA: 0x000B26E8 File Offset: 0x000B08E8
	private Player PickNearest(Vector3 from)
	{
		Player result = null;
		float num = float.MaxValue;
		foreach (Player player in this.candidates)
		{
			float sqrMagnitude = (player.wrapper.transform.position - from).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
				result = player;
			}
		}
		return result;
	}

	// Token: 0x06001CAC RID: 7340 RVA: 0x000B2768 File Offset: 0x000B0968
	private static Vector3 WrapperPosition(Entity e)
	{
		if (e == null || !(e.wrapper != null))
		{
			return Vector3.zero;
		}
		return e.wrapper.transform.position;
	}

	// Token: 0x06001CAD RID: 7341 RVA: 0x000B2791 File Offset: 0x000B0991
	public void Next()
	{
		this.Step(1);
	}

	// Token: 0x06001CAE RID: 7342 RVA: 0x000B279A File Offset: 0x000B099A
	public void Previous()
	{
		this.Step(-1);
	}

	// Token: 0x06001CAF RID: 7343 RVA: 0x000B27A4 File Offset: 0x000B09A4
	private void Step(int direction)
	{
		if (!this.IsSpectating)
		{
			return;
		}
		this.RefreshCandidates();
		if (this.candidates.Count == 0)
		{
			this.SetTarget(null);
			return;
		}
		int num = (this.Target != null) ? this.candidates.IndexOf(this.Target) : -1;
		if (num < 0)
		{
			num = ((direction > 0) ? -1 : 0);
		}
		num = (num + direction + this.candidates.Count) % this.candidates.Count;
		this.SetTarget(this.candidates[num]);
	}

	// Token: 0x06001CB0 RID: 7344 RVA: 0x000B2830 File Offset: 0x000B0A30
	public void Watch(Player player)
	{
		if (!this.IsSpectating || player == null || player.isMe)
		{
			return;
		}
		if (player.serverState == Entity.State.Dead)
		{
			Notification.ShowText(player.name + " has fallen", 3f);
			return;
		}
		if (player.wrapper == null)
		{
			return;
		}
		this.RefreshCandidates();
		this.SetTarget(player);
	}

	// Token: 0x06001CB1 RID: 7345 RVA: 0x000B2894 File Offset: 0x000B0A94
	private void SetTarget(Player player)
	{
		this.WatchTarget(player);
		Player me = Entities.Instance.me;
		if (player != null && player.wrapper != null)
		{
			Game game = this.game;
			if (game != null)
			{
				CameraController camController = game.camController;
				if (camController != null)
				{
					camController.SetSpectateTarget(player.wrapper.transform);
				}
			}
			UISpectateBanner uispectateBanner = this.banner;
			if (uispectateBanner != null)
			{
				uispectateBanner.SetTarget(player.name, this.candidates.IndexOf(player) + 1, this.candidates.Count);
			}
			if (me != null)
			{
				me.Target = player;
				if (!SettingsManager.IsTargetHighlightOn)
				{
					player.Highlight(player.GetReactionColor(me));
					return;
				}
			}
		}
		else
		{
			Game game2 = this.game;
			if (game2 != null)
			{
				CameraController camController2 = game2.camController;
				if (camController2 != null)
				{
					camController2.SetSpectateTarget(null);
				}
			}
			UISpectateBanner uispectateBanner2 = this.banner;
			if (uispectateBanner2 != null)
			{
				uispectateBanner2.SetWaiting("Waiting for the fight to end...");
			}
			if (me != null && me.Target != null)
			{
				me.Target = null;
			}
		}
	}

	// Token: 0x06001CB2 RID: 7346 RVA: 0x000B2990 File Offset: 0x000B0B90
	private void WatchTarget(Player player)
	{
		if (this.Target == player)
		{
			return;
		}
		if (this.Target != null)
		{
			this.Target.ServerStateChanged -= this.OnTargetStateChanged;
			this.Target.Destroyed -= this.OnTargetDestroyed;
		}
		this.Target = player;
		if (this.Target != null)
		{
			this.Target.ServerStateChanged += this.OnTargetStateChanged;
			this.Target.Destroyed += this.OnTargetDestroyed;
		}
	}

	// Token: 0x06001CB3 RID: 7347 RVA: 0x000B2A1A File Offset: 0x000B0C1A
	private void OnTargetStateChanged(Entity.State previousState, Entity.State newState)
	{
		if (newState == Entity.State.Dead)
		{
			this.TargetLost(this.Target, " has fallen");
		}
	}

	// Token: 0x06001CB4 RID: 7348 RVA: 0x000B2A31 File Offset: 0x000B0C31
	private void OnTargetDestroyed()
	{
		this.TargetLost(this.Target, " has left");
	}

	// Token: 0x06001CB5 RID: 7349 RVA: 0x000B2A44 File Offset: 0x000B0C44
	private void TargetLost(Player lost, string suffix)
	{
		if (!this.IsSpectating)
		{
			return;
		}
		Vector3 from = SpectateController.WrapperPosition(lost);
		if (lost != null)
		{
			SpectateController.Announce(lost.name + suffix);
		}
		this.WatchTarget(null);
		this.RefreshCandidates();
		this.candidates.Remove(lost);
		this.SetTarget(this.PickNearest(from));
	}

	// Token: 0x06001CB6 RID: 7350 RVA: 0x000B2A9C File Offset: 0x000B0C9C
	private void OnEntityListUpdated()
	{
		if (!this.IsSpectating)
		{
			return;
		}
		this.RefreshCandidates();
		if (this.Target != null && !this.candidates.Contains(this.Target))
		{
			this.TargetLost(this.Target, " has left");
			return;
		}
		if (this.Target == null && this.candidates.Count > 0)
		{
			this.SetTarget(this.PickNearest(SpectateController.WrapperPosition(Entities.Instance.me)));
			return;
		}
		this.UpdateBannerCount();
	}

	// Token: 0x06001CB7 RID: 7351 RVA: 0x000B2B20 File Offset: 0x000B0D20
	private void RepickIfWaiting()
	{
		if (this.Target != null || Time.unscaledTime < this.nextRepickAt)
		{
			return;
		}
		this.nextRepickAt = Time.unscaledTime + 0.5f;
		this.RefreshCandidates();
		if (this.candidates.Count > 0)
		{
			this.SetTarget(this.PickNearest(SpectateController.WrapperPosition(Entities.Instance.me)));
		}
	}

	// Token: 0x06001CB8 RID: 7352 RVA: 0x000B2B84 File Offset: 0x000B0D84
	private void UpdateBannerCount()
	{
		if (this.Target != null)
		{
			UISpectateBanner uispectateBanner = this.banner;
			if (uispectateBanner == null)
			{
				return;
			}
			uispectateBanner.SetTarget(this.Target.name, this.candidates.IndexOf(this.Target) + 1, this.candidates.Count);
		}
	}

	// Token: 0x06001CB9 RID: 7353 RVA: 0x000B2BD4 File Offset: 0x000B0DD4
	private void Update()
	{
		if (!this.IsSpectating)
		{
			return;
		}
		this.RepickIfWaiting();
		if (!InputManager.InputEnabled)
		{
			return;
		}
		if (InputManager.GetActionKeyDown(InputAction.LeftRotate) || InputManager.GetActionKeyDown(InputAction.LeftStrafe))
		{
			this.Previous();
			return;
		}
		if (InputManager.GetActionKeyDown(InputAction.RightRotate) || InputManager.GetActionKeyDown(InputAction.RightStrafe) || InputManager.GetActionKeyDown(InputAction.Jump))
		{
			this.Next();
		}
	}

	// Token: 0x06001CBA RID: 7354 RVA: 0x000B2C30 File Offset: 0x000B0E30
	public bool HandleAction(InputAction action)
	{
		if (!this.IsSpectating)
		{
			return false;
		}
		if (action == InputAction.Target_Next)
		{
			if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
			{
				this.Previous();
			}
			else
			{
				this.Next();
			}
			return true;
		}
		if (action != InputAction.TargetClosest)
		{
			return false;
		}
		this.Next();
		return true;
	}

	// Token: 0x06001CBB RID: 7355 RVA: 0x000B2C84 File Offset: 0x000B0E84
	public void HandleWorldClick()
	{
		if (this.game == null)
		{
			return;
		}
		Game.InteractableRaycastResult interactableFromRaycast = this.game.GetInteractableFromRaycast(UICamera.lastEventPosition);
		if (interactableFromRaycast.HitInteractables != null)
		{
			foreach (IInteractable interactable in interactableFromRaycast.HitInteractables)
			{
				EntityTrigger entityTrigger = interactable as EntityTrigger;
				Entity entity;
				if ((entity = ((entityTrigger != null) ? entityTrigger.Entity : null)) == null)
				{
					NamePlate namePlate = interactable as NamePlate;
					entity = ((namePlate != null) ? namePlate.Entity : null);
				}
				Player player = entity as Player;
				if (player != null)
				{
					this.Watch(player);
					return;
				}
			}
		}
		this.Next();
	}

	// Token: 0x06001CBC RID: 7356 RVA: 0x000B2D14 File Offset: 0x000B0F14
	private void SetGrayscale(bool on)
	{
		Grayscale grayscale = (this.game != null && this.game.cam != null) ? this.game.cam.GetComponent<Grayscale>() : null;
		if (grayscale != null)
		{
			grayscale.enabled = on;
		}
	}

	// Token: 0x06001CBD RID: 7357 RVA: 0x000B2D68 File Offset: 0x000B0F68
	private void TrimHud(bool trim)
	{
		UIGame instance = UIGame.Instance;
		if (instance == null || this.hudTrimmed == trim)
		{
			return;
		}
		this.hudTrimmed = trim;
		if (trim)
		{
			this.hadActionBar = (instance.ActionBar != null && instance.ActionBar.gameObject.activeSelf);
			this.hadJoystick = (instance.joystick != null && instance.joystick.gameObject.activeSelf);
			this.hadXpBar = (instance.XPBar != null && instance.XPBar.gameObject.activeSelf);
			if (instance.ActionBar != null)
			{
				NGUITools.SetActive(instance.ActionBar.gameObject, false);
			}
			if (instance.joystick != null)
			{
				NGUITools.SetActive(instance.joystick.gameObject, false);
			}
			if (instance.XPBar != null)
			{
				NGUITools.SetActive(instance.XPBar.gameObject, false);
				return;
			}
		}
		else
		{
			if (instance.ActionBar != null && this.hadActionBar)
			{
				NGUITools.SetActive(instance.ActionBar.gameObject, true);
			}
			if (instance.joystick != null && this.hadJoystick)
			{
				NGUITools.SetActive(instance.joystick.gameObject, true);
			}
			if (instance.XPBar != null && this.hadXpBar)
			{
				NGUITools.SetActive(instance.XPBar.gameObject, true);
			}
		}
	}

	// Token: 0x040015CB RID: 5579
	private const float Hint_Seconds = 5f;

	// Token: 0x040015CC RID: 5580
	private const float Repick_Interval = 0.5f;

	// Token: 0x040015D0 RID: 5584
	private Game game;

	// Token: 0x040015D1 RID: 5585
	private Player boundMe;

	// Token: 0x040015D2 RID: 5586
	private readonly List<Player> candidates = new List<Player>();

	// Token: 0x040015D3 RID: 5587
	private UISpectateBanner banner;

	// Token: 0x040015D4 RID: 5588
	private float nextRepickAt;

	// Token: 0x040015D5 RID: 5589
	private float wipeReviveAt;

	// Token: 0x040015D6 RID: 5590
	private bool hudTrimmed;

	// Token: 0x040015D7 RID: 5591
	private bool hadActionBar;

	// Token: 0x040015D8 RID: 5592
	private bool hadJoystick;

	// Token: 0x040015D9 RID: 5593
	private bool hadXpBar;
}
