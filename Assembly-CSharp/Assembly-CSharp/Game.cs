using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using AQ3D.DialogueSystem;
using AQ3DServer.GameServer.CommClasses;
using Assets.Scripts.Game;
using Assets.Scripts.NetworkClient.CommClasses;
using GameAnalyticsSDK;
using Microsoft.CSharp.RuntimeBinder;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using StatCurves;
using StatCurves.LiveEvents;
using UnityEngine;
using UnityEngine.Networking;
using UnityStandardAssets.ImageEffects;

// Token: 0x02000302 RID: 770
public class Game : State
{
	// Token: 0x17000320 RID: 800
	// (get) Token: 0x0600187E RID: 6270 RVA: 0x00096BC7 File Offset: 0x00094DC7
	public AreaData AreaData
	{
		get
		{
			return this.areaData;
		}
	}

	// Token: 0x1400004C RID: 76
	// (add) Token: 0x0600187F RID: 6271 RVA: 0x00096BD0 File Offset: 0x00094DD0
	// (remove) Token: 0x06001880 RID: 6272 RVA: 0x00096C08 File Offset: 0x00094E08
	public event Action<string, string> AreaFlagUpdated;

	// Token: 0x17000321 RID: 801
	// (get) Token: 0x06001881 RID: 6273 RVA: 0x00096C3D File Offset: 0x00094E3D
	public static int CurrentCellID
	{
		get
		{
			return Game.instance.areaData.currentCellID;
		}
	}

	// Token: 0x17000322 RID: 802
	// (get) Token: 0x06001882 RID: 6274 RVA: 0x00096C4E File Offset: 0x00094E4E
	public static int CurrentAreaID
	{
		get
		{
			return Game.instance.areaData.id;
		}
	}

	// Token: 0x17000323 RID: 803
	// (get) Token: 0x06001883 RID: 6275 RVA: 0x00096C5F File Offset: 0x00094E5F
	public static string CurrentAreaName
	{
		get
		{
			return Game.instance.areaData.displayName;
		}
	}

	// Token: 0x17000324 RID: 804
	// (get) Token: 0x06001884 RID: 6276 RVA: 0x00096C70 File Offset: 0x00094E70
	public static Game Instance
	{
		get
		{
			return Game.instance;
		}
	}

	// Token: 0x06001885 RID: 6277 RVA: 0x00096C78 File Offset: 0x00094E78
	private void AddLiveEventTag(string tag, LiveEventTag liveEventTag)
	{
		List<LiveEventTag> list;
		if (this.LiveEventTags.TryGetValue(tag, out list))
		{
			list.Add(liveEventTag);
		}
		else
		{
			this.LiveEventTags[tag] = new List<LiveEventTag>
			{
				liveEventTag
			};
		}
		AudioSource item;
		if (liveEventTag.TryGetComponent<AudioSource>(out item))
		{
			List<AudioSource> list2;
			if (this.LiveEventAudioSources.TryGetValue(tag, out list2))
			{
				list2.Add(item);
			}
			else
			{
				this.LiveEventAudioSources[tag] = new List<AudioSource>
				{
					item
				};
			}
		}
		ParticleSystem item2;
		if (liveEventTag.TryGetComponent<ParticleSystem>(out item2))
		{
			List<ParticleSystem> list3;
			if (this.LiveEventParticleSystems.TryGetValue(tag, out list3))
			{
				list3.Add(item2);
			}
			else
			{
				this.LiveEventParticleSystems[tag] = new List<ParticleSystem>
				{
					item2
				};
			}
		}
		LiveEventLight liveEventLight;
		if (liveEventTag.TryGetComponent<LiveEventLight>(out liveEventLight))
		{
			List<LiveEventColor> list4;
			if (this.LiveEventColors.TryGetValue(tag, out list4))
			{
				list4.Add(liveEventLight.Bulb);
				list4.Add(liveEventLight.Cone);
			}
			else
			{
				this.LiveEventColors[tag] = new List<LiveEventColor>
				{
					liveEventLight.Bulb,
					liveEventLight.Cone
				};
			}
		}
		LiveEventColor item3;
		if (liveEventTag.TryGetComponent<LiveEventColor>(out item3))
		{
			List<LiveEventColor> list5;
			if (this.LiveEventColors.TryGetValue(tag, out list5))
			{
				list5.Add(item3);
				return;
			}
			this.LiveEventColors[tag] = new List<LiveEventColor>
			{
				item3
			};
		}
	}

	// Token: 0x06001886 RID: 6278 RVA: 0x00096DCC File Offset: 0x00094FCC
	public override void Awake()
	{
		base.Awake();
		Game.instance = this;
		Session.MyPlayerData = new MyPlayerData();
		Session.HousingManager = HousingManager.SetInstance(new HousingManager());
		NPCCamController.ActiveUpdated += this.OnNPCCamActiveUpdated;
		DialogueSlotManager.Initialized += this.DisableControls;
		DialogueSlotManager.Closed += this.EnableControls;
		UIFullscreenWindow.OnFullscreen += this.OnFullscreenUI;
		Session.MyPlayerData.CurrentlyTrackedQuestUpdated += this.CurrentlyTrackedQuestUpdated;
		Session.MyPlayerData.MergeAdded += NotificationManager.Instance.ScheduleCraftReadyNotification;
		Session.MyPlayerData.MergeRemoved += NotificationManager.Instance.HideCraftReadyNotification;
		Session.MyPlayerData.DailyRewardUpdated += this.HideAndScheduleNextDailyRewardReadyNotification;
		NotificationManager.Instance.HideDailyRewardReadyNotification();
		NotificationManager.Instance.ScheduleDailyRewardReadyNotification();
		Application.logMessageReceived += this.OnApplicationLogMessageReceived;
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Game_AwakeOk);
	}

	// Token: 0x06001887 RID: 6279 RVA: 0x00096ED3 File Offset: 0x000950D3
	private void HideAndScheduleNextDailyRewardReadyNotification(int day, DateTime date, int itemID)
	{
		NotificationManager.Instance.HideDailyRewardReadyNotification();
		NotificationManager.Instance.ScheduleDailyRewardReadyNotification();
	}

	// Token: 0x06001888 RID: 6280 RVA: 0x00096EEC File Offset: 0x000950EC
	private void OnApplicationLogMessageReceived(string condition, string stackTrace, LogType type)
	{
		if (Session.MyPlayerData.AccessLevel >= 50 && (type == LogType.Error || type == LogType.Exception) && (!PlayerPrefs.HasKey("CHATERROR") || PlayerPrefs.GetInt("CHATERROR") == 1))
		{
			Chat.Notify(condition + "\n" + stackTrace, "[FF0000]", Chat.FilterType.ServerMessage);
		}
	}

	// Token: 0x06001889 RID: 6281 RVA: 0x00096F40 File Offset: 0x00095140
	public void OnDestroy()
	{
		this.entities.Clear();
		Session.MyPlayerData.CurrentlyTrackedQuestUpdated -= this.CurrentlyTrackedQuestUpdated;
		Session.MyPlayerData.MergeAdded -= NotificationManager.Instance.ScheduleCraftReadyNotification;
		Session.MyPlayerData.MergeRemoved -= NotificationManager.Instance.HideCraftReadyNotification;
		Session.MyPlayerData.DailyRewardUpdated -= this.HideAndScheduleNextDailyRewardReadyNotification;
		Session.MyPlayerData = null;
		Game.instance = null;
		Session.Clear();
		Application.logMessageReceived -= this.OnApplicationLogMessageReceived;
	}

	// Token: 0x0600188A RID: 6282 RVA: 0x00096FDC File Offset: 0x000951DC
	private void Start()
	{
		UnityEngine.Debug.Log("> Game.Start()");
		Loader.show("Connecting to server...", 0f);
		ResourceCache.InitAssets();
		this.baseTF = base.transform;
		this.entities = Entities.Instance;
		this.cam.eventMask = 0;
		this.cam.farClipPlane = 2500f;
		this.cam.layerCullDistances = Layers.GetAdjustedCullDistances(Layers.MinCullDistances, Layers.MaxCullDistances);
		this.cam.depthTextureMode = (this.cam.depthTextureMode | DepthTextureMode.Depth);
		this.camController = this.cam.GetComponentInParent<CameraController>();
		this.uiCamera = UIManager.Instance.uiCamera;
		float depth = this.selectionCamera.depth;
		this.selectionCamera.CopyFrom(this.cam);
		this.selectionCamera.depth = depth;
		this.selectionCamera.transform.SetParent(this.cam.transform, false);
		this.selectionCamera.enabled = false;
		this.selectionCamera.cullingMask = 1 << Layers.SELECTIONCAMERA;
		this.selectionCamera.clearFlags = CameraClearFlags.Depth;
		this.selectionCamera.transform.localPosition = Vector3.zero;
		float depth2 = this.UICamera3D.depth;
		this.UICamera3D.CopyFrom(this.cam);
		this.UICamera3D.depth = depth2;
		this.UICamera3D.transform.SetParent(this.cam.transform, false);
		this.UICamera3D.cullingMask = 1 << Layers.UI3D;
		this.UICamera3D.clearFlags = CameraClearFlags.Depth;
		this.UICamera3D.transform.localPosition = Vector3.zero;
		this.combat = base.gameObject.AddComponent<CombatSolver>();
		this.combat.Init();
		this.TargetReticle.InitMaterial();
		ApopDownloader.Init(base.transform);
		UIFade.Init();
		SettingsManager.DrawDistanceUpdated += this.OnDrawDistanceUpdated;
		SettingsManager.IgnoreSettingUpdated += this.SyncIgnore;
		InputManager.ActionEvent += this.OnActionInputEvent;
		UICamera.onClick = (UICamera.VoidDelegate)Delegate.Combine(UICamera.onClick, new UICamera.VoidDelegate(this.OnClick));
		UICamera.onPress = (UICamera.BoolDelegate)Delegate.Combine(UICamera.onPress, new UICamera.BoolDelegate(this.OnPress));
		UICamera.onHover = (UICamera.BoolDelegate)Delegate.Combine(UICamera.onHover, new UICamera.BoolDelegate(this.OnHover));
		UICamera.onDoubleClick = (UICamera.VoidDelegate)Delegate.Combine(UICamera.onDoubleClick, new UICamera.VoidDelegate(this.OnDoubleClick));
		UICamera.onDrag = (UICamera.VectorDelegate)Delegate.Combine(UICamera.onDrag, new UICamera.VectorDelegate(this.OnDrag));
		this.aec = AEC.getInstance();
		this.aec.OnDisconnect += this.onDisconnect;
		this.aec.ResponseReceived += this.OnReceiveResponse;
		this.Login();
		UnityEngine.Debug.Log("Game: ADDED Audio Listener");
		base.gameObject.AddComponent<AudioListener>();
		this.firstCell = true;
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Game_StartOk);
		this.ping = base.gameObject.AddComponent<global::Ping>();
		this.LiveEventMonobehaviour = base.gameObject.AddComponent<Game.LiveEventMonoBehaviour>();
	}

	// Token: 0x0600188B RID: 6283 RVA: 0x00097324 File Offset: 0x00095524
	private void OnDrawDistanceUpdated(int quality)
	{
		bool flag = this.CurrentCell != null && this.CurrentCell.UseCustomCulling;
		float[] cullDistanceMin = flag ? this.CurrentCell.CustomLayers.CullDistanceMin() : Layers.MinCullDistances;
		float[] cullDistanceMax = flag ? this.CurrentCell.CustomLayers.CullDistanceMax() : Layers.MaxCullDistances;
		this.cam.layerCullDistances = Layers.GetAdjustedCullDistances(cullDistanceMin, cullDistanceMax);
	}

	// Token: 0x0600188C RID: 6284 RVA: 0x00097394 File Offset: 0x00095594
	public void Logout()
	{
		base.BackToLogin();
	}

	// Token: 0x0600188D RID: 6285 RVA: 0x0009739C File Offset: 0x0009559C
	public void Logout(string title, string message)
	{
		base.BackToLogin();
		MessageBox.Show(title, message, null);
	}

	// Token: 0x0600188E RID: 6286 RVA: 0x000973AC File Offset: 0x000955AC
	public override void Close()
	{
		base.Close();
		this.ClearCurrentTrack();
		this.ClearCurrentCell();
		AudioManager.CleanUp();
		NPCCamController.ActiveUpdated -= this.OnNPCCamActiveUpdated;
		DialogueSlotManager.Initialized -= this.DisableControls;
		DialogueSlotManager.Closed -= this.EnableControls;
		DialogueSlotManager.Close(false);
		DialoguePlayerCopy.Discard();
		UIFullscreenWindow.OnFullscreen -= this.OnFullscreenUI;
		SettingsManager.DrawDistanceUpdated -= this.OnDrawDistanceUpdated;
		SettingsManager.IgnoreSettingUpdated -= this.SyncIgnore;
		InputManager.ActionEvent -= this.OnActionInputEvent;
		UICamera.onClick = (UICamera.VoidDelegate)Delegate.Remove(UICamera.onClick, new UICamera.VoidDelegate(this.OnClick));
		UICamera.onPress = (UICamera.BoolDelegate)Delegate.Remove(UICamera.onPress, new UICamera.BoolDelegate(this.OnPress));
		UICamera.onDoubleClick = (UICamera.VoidDelegate)Delegate.Remove(UICamera.onDoubleClick, new UICamera.VoidDelegate(this.OnDoubleClick));
		UICamera.onDrag = (UICamera.VectorDelegate)Delegate.Remove(UICamera.onDrag, new UICamera.VectorDelegate(this.OnDrag));
		UICamera.onHover = (UICamera.BoolDelegate)Delegate.Remove(UICamera.onHover, new UICamera.BoolDelegate(this.OnHover));
		this.aec.OnDisconnect -= this.onDisconnect;
		this.aec.ResponseReceived -= this.OnReceiveResponse;
		this.aec.close();
		PartyManager.Clear();
		ChannelManager.Instance.Clear();
		ProjectionController.Close();
		AggroDebug.ForceOff();
		ServerPositionDebug.ForceOff();
		this.ClearLocalCache();
		Loader.close();
	}

	// Token: 0x0600188F RID: 6287 RVA: 0x00097554 File Offset: 0x00095754
	public NPCSpawn GetNpcSpawn(int id)
	{
		if (this.Spawns.ContainsKey(id))
		{
			return this.Spawns[id];
		}
		return null;
	}

	// Token: 0x06001890 RID: 6288 RVA: 0x00097572 File Offset: 0x00095772
	public void DestroyHousingInstance()
	{
		UnityEngine.Object.Destroy(base.gameObject.GetComponent<House>());
	}

	// Token: 0x06001891 RID: 6289 RVA: 0x00097584 File Offset: 0x00095784
	public House GetNewHouseInstance()
	{
		this.DestroyHousingInstance();
		return base.gameObject.AddComponent<House>();
	}

	// Token: 0x06001892 RID: 6290 RVA: 0x00097598 File Offset: 0x00095798
	public void GetWaypointByTargetMapIDs(List<int> mapIDs, out ITrackable closestWaypoint, out int mapIndex)
	{
		int num = int.MaxValue;
		closestWaypoint = null;
		mapIndex = 0;
		foreach (int item in mapIDs)
		{
			for (int i = 0; i < this.transferPads.Count; i++)
			{
				TransferPadControl transferPadControl = this.transferPads[i];
				if (transferPadControl == null)
				{
					this.transferPads.RemoveAt(i);
					i--;
				}
				else if (transferPadControl.isActiveAndEnabled && transferPadControl.Areas.Contains(item))
				{
					int num2 = transferPadControl.Areas.IndexOf(item);
					if (num2 < num)
					{
						num = num2;
						closestWaypoint = transferPadControl;
						mapIndex = mapIDs.IndexOf(item);
					}
				}
			}
			foreach (BaseMachine baseMachine in BaseMachine.Map.Values)
			{
				if (baseMachine != null && baseMachine.IsActive && baseMachine.isActiveAndEnabled && baseMachine.Areas.Contains(item))
				{
					int num3 = baseMachine.Areas.IndexOf(item);
					if (num3 < num)
					{
						num = num3;
						closestWaypoint = baseMachine;
						mapIndex = mapIDs.IndexOf(item);
					}
				}
			}
			foreach (ClientTrigger clientTrigger in ClientTrigger.Map.Values)
			{
				if (clientTrigger.IsActive && clientTrigger.isActiveAndEnabled && clientTrigger.Areas.Contains(item))
				{
					int num4 = clientTrigger.Areas.IndexOf(item);
					if (num4 < num)
					{
						num = num4;
						closestWaypoint = clientTrigger;
						mapIndex = mapIDs.IndexOf(item);
					}
				}
			}
		}
	}

	// Token: 0x06001893 RID: 6291 RVA: 0x000977A8 File Offset: 0x000959A8
	private void OnDrag(GameObject go, Vector2 delta)
	{
		IDraggable draggable = this.CurrentInteractable as IDraggable;
		if (draggable == null || !draggable.IsDraggable(null))
		{
			this.camController.OnDrag(delta);
		}
	}

	// Token: 0x06001894 RID: 6292 RVA: 0x000977DC File Offset: 0x000959DC
	private void UpdateDraggable()
	{
		if (this.CurrentInteractable == null)
		{
			return;
		}
		UICamera.MouseOrTouch mouseOrTouch;
		if (UIGame.ControlScheme == ControlScheme.HANDHELD || Platform.IsMobile)
		{
			mouseOrTouch = UICamera.GetTouch(0, false);
		}
		else
		{
			mouseOrTouch = UICamera.GetTouch(-1, false);
		}
		if (mouseOrTouch == null)
		{
			return;
		}
		Game.InteractableRaycastResult interactableRaycastResult = this.currentInteractablePress1;
		this.currentInteractablePress1 = this.GetInteractableFromRaycast(mouseOrTouch.pos);
		IDraggable draggable = this.CurrentInteractable as IDraggable;
		if (interactableRaycastResult == null || draggable == null || !draggable.IsDraggable(this.currentInteractablePress1))
		{
			return;
		}
		draggable.OnDrag(this.currentInteractablePress1, interactableRaycastResult);
		UICamera.MouseOrTouch mouseOrTouch2 = UICamera.GetTouch(1, false);
		if (mouseOrTouch2 == null)
		{
			return;
		}
		Game.InteractableRaycastResult interactableRaycastResult2 = this.currentInteractablePress2;
		this.currentInteractablePress2 = this.GetInteractableFromRaycast(mouseOrTouch2.pos);
		if (interactableRaycastResult2 == null || !draggable.IsSecondTouchDraggable(this.currentInteractablePress2))
		{
			return;
		}
		draggable.OnSecondTouchDrag(this.currentInteractablePress2, interactableRaycastResult2);
	}

	// Token: 0x06001895 RID: 6293 RVA: 0x000978B4 File Offset: 0x00095AB4
	public void OnPress(GameObject go, bool isPressed)
	{
		this.OnPress(go, isPressed, null);
	}

	// Token: 0x06001896 RID: 6294 RVA: 0x000978C0 File Offset: 0x00095AC0
	public void OnPress(GameObject go, bool isPressed, IInteractable interactableOverride = null)
	{
		if (interactableOverride == null && UICamera.isOverUI && go.name != "Joystick" && isPressed)
		{
			this.camController.OnPress(true);
			return;
		}
		Game.InteractableRaycastResult interactableRaycastResult;
		if (UIGame.ControlScheme == ControlScheme.HANDHELD || Platform.IsMobile)
		{
			if (UICamera.currentTouch != null)
			{
				interactableRaycastResult = this.GetInteractableFromRaycast(UICamera.currentTouch.pos);
			}
			else
			{
				interactableRaycastResult = null;
			}
		}
		else
		{
			interactableRaycastResult = this.HoverInteractableCast;
		}
		if (interactableOverride != null)
		{
			this.CurrentInteractable = interactableOverride;
			this.currentInteractablePress1 = null;
			this.CurrentInteractable.OnPress(null, isPressed);
		}
		else if (this.CurrentInteractable == null && isPressed && (UICamera.currentTouchID == 0 || UICamera.currentTouchID == -1 || UICamera.currentTouchID == -100) && interactableRaycastResult != null && interactableRaycastResult.HitInteractable != null)
		{
			this.CurrentInteractable = interactableRaycastResult.HitInteractable;
			this.currentInteractablePress1 = interactableRaycastResult;
			this.CurrentInteractable.OnPress(interactableRaycastResult, true);
		}
		else if (this.CurrentInteractable != null && !isPressed && (UICamera.currentTouchID == 0 || UICamera.currentTouchID == -1))
		{
			this.CurrentInteractable.OnPress(interactableRaycastResult, false);
			this.CurrentInteractable = null;
			this.currentInteractablePress1 = null;
		}
		else if (this.CurrentInteractable != null && UICamera.currentTouchID == 1)
		{
			if (isPressed)
			{
				this.currentInteractablePress2 = interactableRaycastResult;
				this.CurrentInteractable.OnSecondTouchPress(interactableRaycastResult, true);
			}
			else
			{
				this.currentInteractablePress2 = null;
				this.CurrentInteractable.OnSecondTouchPress(interactableRaycastResult, false);
			}
		}
		IDraggable draggable = this.CurrentInteractable as IDraggable;
		if (draggable == null || Input.GetMouseButtonDown(1) || !draggable.IsDraggable(interactableRaycastResult))
		{
			this.camController.OnPress(isPressed);
		}
	}

	// Token: 0x06001897 RID: 6295 RVA: 0x00097A42 File Offset: 0x00095C42
	public void OnClick(GameObject go)
	{
		if (!this.isInputEnabled)
		{
			return;
		}
		if (this.entities.me == null)
		{
			return;
		}
		this.ProcessClick();
		this.lastTouchId = UICamera.currentTouchID;
	}

	// Token: 0x06001898 RID: 6296 RVA: 0x00097A6C File Offset: 0x00095C6C
	private void ProcessClick()
	{
		if (UICamera.isOverUI && UICamera.selectedObject.name != "Joystick")
		{
			return;
		}
		if (this.spectate != null && this.spectate.IsSpectating)
		{
			this.spectate.HandleWorldClick();
			return;
		}
		if (this.entities.me.visualState != Entity.State.Normal && this.entities.me.visualState != Entity.State.InCombat && this.entities.me.visualState != Entity.State.Interacting)
		{
			return;
		}
		Game.InteractableRaycastResult interactableFromRaycast = this.GetInteractableFromRaycast(UICamera.lastEventPosition);
		if (interactableFromRaycast.HitInteractables != null)
		{
			bool flag = this.lastClickedObject == interactableFromRaycast.Hit.collider.gameObject && RealTime.time - this.lastClickedTime <= 0.35f && this.lastTouchId == UICamera.currentTouchID;
			foreach (IClickable clickable in (from x in interactableFromRaycast.HitInteractables
			select x as IClickable into x
			where x != null
			select x).ToList<IClickable>())
			{
				if (flag)
				{
					clickable.OnDoubleClick();
				}
				else
				{
					clickable.OnClick(interactableFromRaycast.Hit.point);
				}
			}
			this.lastClickedTime = RealTime.time;
			this.lastClickedObject = interactableFromRaycast.Hit.collider.gameObject;
			return;
		}
		Action action = this.onBackgroundClick;
		if (action != null)
		{
			action();
		}
		if ((UICamera.currentTouchID == -1 && !Input.GetMouseButton(1)) || Platform.IsMobile)
		{
			this.entities.me.Target = null;
			this.entities.me.TargetNode = null;
		}
	}

	// Token: 0x06001899 RID: 6297 RVA: 0x00097C70 File Offset: 0x00095E70
	public void OnDoubleClick(GameObject go)
	{
		if (!this.isInputEnabled)
		{
			return;
		}
		if (!UICamera.isOverUI)
		{
			bool flag = true;
			RaycastHit raycastHit;
			if (Physics.Raycast(this.cam.ScreenPointToRay(Input.mousePosition), out raycastHit, Game.Max_Click_Distance + this.camController.cameraDistanceCurrent, Layers.LAYER_MASK_MOUSECLICK) && raycastHit.collider.GetComponent<IClickable>() != null)
			{
				flag = false;
			}
			if (flag && UICamera.currentScheme == UICamera.ControlScheme.Touch)
			{
				this.entities.me.moveController.Jump();
			}
		}
	}

	// Token: 0x0600189A RID: 6298 RVA: 0x00097CEE File Offset: 0x00095EEE
	public void OnActionInputEvent(InputAction action)
	{
		if (this.isInputEnabled)
		{
			this.ApplyAction(action, true);
		}
	}

	// Token: 0x17000325 RID: 805
	// (get) Token: 0x0600189B RID: 6299 RVA: 0x00097D00 File Offset: 0x00095F00
	// (set) Token: 0x0600189C RID: 6300 RVA: 0x00097D08 File Offset: 0x00095F08
	public bool IsUIVisible
	{
		get
		{
			return this.isUIVisible;
		}
		set
		{
			if (this.isUIVisible != value)
			{
				this.isUIVisible = value;
				this.uiCamera.enabled = this.isUIVisible;
				if (this.isUIVisible)
				{
					this.cam.cullingMask |= 1 << Layers.CLICKIES;
					this.uiCamera.GetComponent<UICamera>().eventReceiverMask = LayerMask.GetMask(new string[]
					{
						"NGUI",
						"NGUIFLY"
					});
					return;
				}
				this.cam.cullingMask &= ~(1 << Layers.CLICKIES);
				this.uiCamera.GetComponent<UICamera>().eventReceiverMask = 0;
				UIWindow.ClearWindows();
			}
		}
	}

	// Token: 0x0600189D RID: 6301 RVA: 0x00097DC8 File Offset: 0x00095FC8
	public void ApplyAction(InputAction action, bool allowAltCast = true)
	{
		if (this.spectate != null && this.spectate.HandleAction(action))
		{
			return;
		}
		switch (action)
		{
		case InputAction.Spell_1:
		case InputAction.Spell_2:
		case InputAction.Spell_3:
		case InputAction.Spell_4:
		case InputAction.Spell_5:
			if (this.entities.me.AccessLevel < 100 || !this.IsShiftPressed || !this.IsCtrlPressed)
			{
				this.combat.TryCastSpell(action, allowAltCast);
				return;
			}
			break;
		case InputAction.ActionSlot1:
		case InputAction.ActionSlot2:
		case InputAction.ActionSlot3:
		case InputAction.ActionSlot4:
		case InputAction.ActionSlot5:
			this.CustomItemAction(action);
			return;
		case InputAction.Target_Next:
			if (this.IsCtrlPressed)
			{
				this.combat.TargetPreviousEnemy();
			}
			else
			{
				this.combat.TargetNextEnemy();
			}
			if (!this.camController.panToTarget)
			{
				this.camController.ResetTargetLock();
				return;
			}
			break;
		case InputAction.ZoomIn:
			Game.instance.camController.ZoomInStep();
			return;
		case InputAction.ZoomOut:
			Game.instance.camController.ZoomOutStep();
			return;
		case InputAction.Cancel:
			ModalWindow.Clear();
			if (UIWindow.Count > 0)
			{
				UIWindow.ClearWindows();
				return;
			}
			UIMainMenu.Load();
			return;
		case InputAction.UI_Toggle_Inventory:
			UIInventory.Toggle();
			return;
		case InputAction.UI_Toggle_UseInventory:
		case InputAction.UI_Toggle_Pick_Up:
		case InputAction.MouseLeft:
		case InputAction.MouseRight:
		case InputAction.MouseMiddle:
		case InputAction.Autorun:
			break;
		case InputAction.UI_Toggle_Character:
			global::UICharInfo.Toggle(Entities.Instance.me);
			return;
		case InputAction.UI_Toggle_Quests:
			UIQuest.Toggle();
			return;
		case InputAction.UI_Toggle_Travel:
			WorldMap.InitTravelMap();
			return;
		case InputAction.UI_Toggle_Crafting:
			UIMerge.Toggle();
			return;
		case InputAction.UI_Toggle_Social:
			UIFriendsList.Toggle();
			return;
		case InputAction.UI_Toggle_Guild:
			UIGuild.Toggle();
			return;
		case InputAction.UI_Toggle_Potions:
			UIMiniShop.TogglePotionShop();
			return;
		case InputAction.UI_Toggle_Classes:
			UICharClasses.Toggle();
			return;
		case InputAction.UI_Toggle_DailyTasks:
			UIDailyTasks.Toggle();
			return;
		case InputAction.UI_Toggle:
			if (!this.IsIntroMap)
			{
				this.IsUIVisible = !this.IsUIVisible;
				return;
			}
			break;
		case InputAction.OpenLoot:
			UILoot.Toggle();
			return;
		case InputAction.LootAll:
			if (UILoot.Instance == null)
			{
				UILoot.LoadAllNear();
				return;
			}
			UILoot.Instance.OnLootAllClick(null);
			return;
		case InputAction.TargetParty_1:
			if (PartyManager.IsInParty && this.uigame.partyHUD.portraits.Count > 0 && this.uigame.partyHUD.portraits[0].Entity != null)
			{
				Entities.Instance.me.Target = this.uigame.partyHUD.portraits[0].Entity;
				return;
			}
			break;
		case InputAction.TargetParty_2:
			if (PartyManager.IsInParty && this.uigame.partyHUD.portraits.Count > 1 && this.uigame.partyHUD.portraits[1].Entity != null)
			{
				Entities.Instance.me.Target = this.uigame.partyHUD.portraits[1].Entity;
				return;
			}
			break;
		case InputAction.TargetParty_3:
			if (PartyManager.IsInParty && this.uigame.partyHUD.portraits.Count > 2 && this.uigame.partyHUD.portraits[2].Entity != null)
			{
				Entities.Instance.me.Target = this.uigame.partyHUD.portraits[2].Entity;
				return;
			}
			break;
		case InputAction.TargetParty_4:
			if (PartyManager.IsInParty && this.uigame.partyHUD.portraits.Count > 3 && this.uigame.partyHUD.portraits[3].Entity != null)
			{
				Entities.Instance.me.Target = this.uigame.partyHUD.portraits[3].Entity;
			}
			break;
		case InputAction.TargetClosest:
			this.combat.TargetClosestEnemy();
			if (!this.camController.panToTarget)
			{
				this.camController.ResetTargetLock();
				return;
			}
			break;
		case InputAction.UI_Toggle_Pvp:
			UIPvPMainMenu.Toggle();
			return;
		case InputAction.UI_Toggle_Sheathe:
			Sheathing.Instance.Toggle();
			return;
		default:
			return;
		}
	}

	// Token: 0x0600189E RID: 6302 RVA: 0x000981C4 File Offset: 0x000963C4
	private void CustomItemAction(InputAction action)
	{
		InventoryItem customActionItem = UIGame.Instance.ActionBar.GetCustomActionItem(action);
		if (customActionItem != null)
		{
			this.SendItemUseRequest(customActionItem);
			return;
		}
		this.combat.TryCastSpell(action, true);
	}

	// Token: 0x0600189F RID: 6303 RVA: 0x000981FC File Offset: 0x000963FC
	private void InitializeUI()
	{
		UIGame.Init(base.transform);
		this.uigame = UIGame.Instance;
		this.uigame.ActionBar.Init(this.combat, this.entities.me);
		UIGrantedAction.Init(this.uigame);
		UICountingMachine.Init(this.uigame);
		this.uigame.PortraitPlayer.Target = this.entities.me;
		this.CloseAllPortraits();
		CombatPopup.Init();
		ProjectionController.Init();
		AggroDebug.ForceOff();
		ServerPositionDebug.ForceOff();
		this.ping.SendPingRequest();
		this.entities.me.TargetUpdateEvent += this.OnPlayerTargetUpdate;
		this.entities.me.TargetSelected += this.OnPlayerTargetSelected;
		this.entities.me.TargetDeselected += this.OnPlayerTargetDeselected;
		this.spectate = SpectateController.Bind(this);
		this.entities.me.DeathEvent += this.OnDeathEvent;
		this.entities.me.LevelUpdated += this.OnLevelUp;
		this.entities.me.ServerStateChanged += this.OnPlayerServerStateUpdate;
		this.entities.me.TargetNodeUpdated += this.OnTargetNodeUpdate;
		if (this.entities.me.HealthPercent == 0f)
		{
			this.OnDeathEvent(null);
		}
		foreach (Response response in this.DelayedUIResponses)
		{
			this.OnReceiveResponse(response);
		}
		this.DelayedUIResponses.Clear();
	}

	// Token: 0x060018A0 RID: 6304 RVA: 0x000983D8 File Offset: 0x000965D8
	public void AddDelayedResponse(Response response)
	{
		this.DelayedUIResponses.Add(response);
	}

	// Token: 0x060018A1 RID: 6305 RVA: 0x000983E8 File Offset: 0x000965E8
	private void Update()
	{
		if (!this.isReady)
		{
			return;
		}
		InputManager.Update();
		foreach (NPC npc in this.entities.NpcList)
		{
			npc.Update();
		}
		foreach (Player player in this.entities.PlayerList)
		{
			player.Update();
		}
		if (!UICamera.inputHasFocus && this.entities.me != null)
		{
			this.ProcessShortcuts();
		}
		this.UpdateCursor();
		this.UpdateDraggable();
	}

	// Token: 0x17000326 RID: 806
	// (get) Token: 0x060018A2 RID: 6306 RVA: 0x000984B8 File Offset: 0x000966B8
	// (set) Token: 0x060018A3 RID: 6307 RVA: 0x000984C0 File Offset: 0x000966C0
	public Vector3 HoverPoint { get; private set; }

	// Token: 0x060018A4 RID: 6308 RVA: 0x000984C9 File Offset: 0x000966C9
	private void OnHover(GameObject go, bool isHovering)
	{
	}

	// Token: 0x060018A5 RID: 6309 RVA: 0x000984CB File Offset: 0x000966CB
	public float GetMaxClickDistance()
	{
		return Game.Max_Click_Distance + this.camController.cameraDistanceCurrent;
	}

	// Token: 0x060018A6 RID: 6310 RVA: 0x000984E0 File Offset: 0x000966E0
	public Game.InteractableRaycastResult GetInteractableFromRaycast(Vector2 screenPosition)
	{
		Ray ray = this.cam.ScreenPointToRay(screenPosition);
		RaycastHit raycastHit;
		bool flag = Physics.Raycast(ray, out raycastHit, 100f, Layers.LAYER_MASK_OCCLUDERS);
		IEnumerable<RaycastHit> enumerable = from x in Physics.RaycastAll(ray, 100f, Layers.LAYER_MASK_MOUSECLICK)
		where x.collider.GetComponent<IInteractable>() != null
		orderby (int)x.collider.GetComponent<IInteractable>().GetPriority() descending, x.distance
		select x;
		bool isOccluded = false;
		foreach (RaycastHit hit in enumerable)
		{
			IInteractable[] components = hit.collider.GetComponents<IInteractable>();
			IInteractable[] array = components;
			for (int i = 0; i < array.Length; i++)
			{
				IInteractable ia = array[i];
				if (flag && hit.distance > raycastHit.distance + 0.001f)
				{
					isOccluded = true;
				}
				Game.InteractableRaycastResult newResult = new Game.InteractableRaycastResult(ia, ray, hit, screenPosition, isOccluded);
				IEnumerable<IInteractable> source = from x in components
				where x.IsInteractable(newResult)
				select x;
				if (source.Any<IInteractable>())
				{
					newResult.HitInteractables = source.ToArray<IInteractable>();
					return newResult;
				}
			}
		}
		return new Game.InteractableRaycastResult(null, ray, default(RaycastHit), screenPosition, false);
	}

	// Token: 0x060018A7 RID: 6311 RVA: 0x00098688 File Offset: 0x00096888
	private void UpdateCursor()
	{
		this.HoverInteractableCast = null;
		if (!Platform.IsDesktop || !this.cam.enabled)
		{
			return;
		}
		if (UIGame.ControlScheme != ControlScheme.PC)
		{
			return;
		}
		if (UICamera.hoveredObject != null && UICamera.hoveredObject.name != "UICamera" && UICamera.hoveredObject.layer == Layers.NGUI)
		{
			CursorManager.Instance.SetCursor(CursorManager.Icon.Default);
			return;
		}
		Game.InteractableRaycastResult interactableFromRaycast = this.GetInteractableFromRaycast(Input.mousePosition);
		if (interactableFromRaycast != null && interactableFromRaycast.HitInteractables != null)
		{
			this.HoverInteractableCast = interactableFromRaycast;
			IInteractable[] hitInteractables = interactableFromRaycast.HitInteractables;
			for (int i = 0; i < hitInteractables.Length; i++)
			{
				hitInteractables[i].OnHover();
			}
			return;
		}
		CursorManager.Instance.SetCursor(CursorManager.Icon.Default);
	}

	// Token: 0x060018A8 RID: 6312 RVA: 0x00098748 File Offset: 0x00096948
	private void ProcessShortcuts()
	{
		int accessLevel = this.entities.me.AccessLevel;
		if (accessLevel <= 55)
		{
			if (accessLevel == 50)
			{
				this.ProcessTesterShortcuts();
				return;
			}
			if (accessLevel != 55)
			{
				return;
			}
			this.ProcessTesterShortcuts();
		}
		else
		{
			if (accessLevel == 60)
			{
				this.ProcessModeratorShortcuts();
				return;
			}
			if (accessLevel == 100)
			{
				this.ProcessAdminShortcuts();
				return;
			}
			if (accessLevel == 101)
			{
				this.ProcessAdminShortcuts();
				return;
			}
		}
	}

	// Token: 0x060018A9 RID: 6313 RVA: 0x000987A8 File Offset: 0x000969A8
	private void ProcessAdminShortcuts()
	{
		if (Input.GetKey(KeyCode.F11))
		{
			foreach (object obj in this.entities.me.wrapper.transform)
			{
				Transform transform = (Transform)obj;
				if (transform.name != "Main Camera")
				{
					transform.gameObject.SetActive(false);
				}
			}
		}
		if (Input.GetKey(KeyCode.F12))
		{
			foreach (object obj2 in this.entities.me.wrapper.transform)
			{
				Transform transform2 = (Transform)obj2;
				if (transform2.name != "Main Camera")
				{
					transform2.gameObject.SetActive(true);
				}
			}
		}
		if (this.IsShiftPressed)
		{
			if (Input.GetKeyUp(KeyCode.P))
			{
				Chat.Notify(this.areaData.cellMap[this.areaData.currentCellID].EnvPrefab, InterfaceColors.Chat.Red.ToBBCode(), Chat.FilterType.Notification);
				Chat.Notify(this.areaData.cellMap[this.areaData.currentCellID].CellPrefab, InterfaceColors.Chat.Red.ToBBCode(), Chat.FilterType.Notification);
			}
			if (Input.GetKeyUp(KeyCode.T))
			{
				this.DeveloperModeToggle();
			}
		}
		if (this.IsShiftPressed && this.IsCtrlPressed)
		{
			if (Input.GetKeyDown(KeyCode.L) && Application.isEditor)
			{
				this.Logout();
			}
			int num = -1;
			if (Input.GetKeyDown(KeyCode.Alpha1))
			{
				num = 1;
			}
			if (Input.GetKeyDown(KeyCode.Alpha2))
			{
				num = 2;
			}
			if (Input.GetKeyDown(KeyCode.Alpha3))
			{
				num = 3;
			}
			if (Input.GetKeyDown(KeyCode.Alpha4))
			{
				num = 4;
			}
			if (Input.GetKeyDown(KeyCode.Alpha5))
			{
				num = 5;
			}
			if (Input.GetKeyDown(KeyCode.Alpha6))
			{
				num = 6;
			}
			if (Input.GetKeyDown(KeyCode.Alpha7))
			{
				num = 7;
			}
			if (Input.GetKeyDown(KeyCode.Alpha8))
			{
				num = 8;
			}
			if (Input.GetKeyDown(KeyCode.Alpha9))
			{
				num = 9;
			}
			if (Input.GetKeyDown(KeyCode.Alpha0))
			{
				num = 0;
			}
			if (num != -1)
			{
				Chat.Instance.OnChatSubmit(SettingsManager.GetMacroText(num));
			}
		}
	}

	// Token: 0x060018AA RID: 6314 RVA: 0x000989EC File Offset: 0x00096BEC
	public void DeveloperModeToggle()
	{
		this.TesterMode = !this.TesterMode;
		if (this.TesterMode)
		{
			Camera.main.cullingMask |= 1 << LayerMask.NameToLayer("Triggers");
			Camera.main.cullingMask |= 1 << LayerMask.NameToLayer("SpawnEditor");
			return;
		}
		Camera.main.cullingMask &= ~(1 << LayerMask.NameToLayer("Triggers"));
		Camera.main.cullingMask &= ~(1 << LayerMask.NameToLayer("SpawnEditor"));
	}

	// Token: 0x060018AB RID: 6315 RVA: 0x00098A93 File Offset: 0x00096C93
	private void ProcessModeratorShortcuts()
	{
	}

	// Token: 0x060018AC RID: 6316 RVA: 0x00098A98 File Offset: 0x00096C98
	private void ProcessTesterShortcuts()
	{
		if (this.IsShiftPressed)
		{
			if (Input.GetKeyUp(KeyCode.P))
			{
				Chat.Notify(this.areaData.cellMap[this.areaData.currentCellID].EnvPrefab, InterfaceColors.Chat.Red.ToBBCode(), Chat.FilterType.Notification);
				Chat.Notify(this.areaData.cellMap[this.areaData.currentCellID].CellPrefab, InterfaceColors.Chat.Red.ToBBCode(), Chat.FilterType.Notification);
			}
			if (Input.GetKeyUp(KeyCode.T))
			{
				this.TesterMode = !this.TesterMode;
				if (this.TesterMode)
				{
					Camera.main.cullingMask |= 1 << LayerMask.NameToLayer("Triggers");
					return;
				}
				Camera.main.cullingMask &= ~(1 << LayerMask.NameToLayer("Triggers"));
			}
		}
	}

	// Token: 0x17000327 RID: 807
	// (get) Token: 0x060018AD RID: 6317 RVA: 0x00098B7B File Offset: 0x00096D7B
	private bool IsShiftPressed
	{
		get
		{
			return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
		}
	}

	// Token: 0x17000328 RID: 808
	// (get) Token: 0x060018AE RID: 6318 RVA: 0x00098B95 File Offset: 0x00096D95
	private bool IsCtrlPressed
	{
		get
		{
			return Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
		}
	}

	// Token: 0x060018AF RID: 6319 RVA: 0x00098BAF File Offset: 0x00096DAF
	public void OnPlayerTargetUpdate(Entity e)
	{
		this.UpdateTargetPortrait(e);
		this.TargetReticle.Target = e;
		this.combat.IsAA = false;
		if (e != null && e.react != Entity.Reaction.Friendly)
		{
			this.camController.ResetTargetLock();
		}
	}

	// Token: 0x060018B0 RID: 6320 RVA: 0x00098BEC File Offset: 0x00096DEC
	public void OnTargetNodeUpdate(ResourceNode node)
	{
		this.UpdateTargetNodePortrait(node);
		this.TargetReticle.Target = null;
		this.camController.ResetTargetLock();
	}

	// Token: 0x060018B1 RID: 6321 RVA: 0x00098C0C File Offset: 0x00096E0C
	public void UpdateTargetPortrait(Entity entity)
	{
		this.CloseAllPortraits();
		if (entity == null)
		{
			return;
		}
		if (entity is Player)
		{
			UIGame.Instance.PortraitTarget.Target = entity;
			return;
		}
		if (!this.entities.me.CanAttack(entity))
		{
			UIGame.Instance.PortraitNPC.Target = entity;
			return;
		}
		if (entity.isBoss)
		{
			UIGame.Instance.PortraitBoss.Target = entity;
			return;
		}
		UIGame.Instance.PortraitMob.Target = entity;
	}

	// Token: 0x060018B2 RID: 6322 RVA: 0x00098C89 File Offset: 0x00096E89
	public void UpdateTargetNodePortrait(ResourceNode node)
	{
		this.CloseAllPortraits();
		if (node == null)
		{
			return;
		}
		UIGame.Instance.PortraitResourceNode.Init(node);
	}

	// Token: 0x060018B3 RID: 6323 RVA: 0x00098CAC File Offset: 0x00096EAC
	private void CloseAllPortraits()
	{
		if (UIGame.Instance != null)
		{
			UIPortrait portraitTarget = UIGame.Instance.PortraitTarget;
			if (portraitTarget != null)
			{
				portraitTarget.Close();
			}
			UIPortrait portraitMob = UIGame.Instance.PortraitMob;
			if (portraitMob != null)
			{
				portraitMob.Close();
			}
			UIPortrait portraitBoss = UIGame.Instance.PortraitBoss;
			if (portraitBoss != null)
			{
				portraitBoss.Close();
			}
			UIPortrait portraitNPC = UIGame.Instance.PortraitNPC;
			if (portraitNPC != null)
			{
				portraitNPC.Close();
			}
			UIPortraitResourceNode portraitResourceNode = UIGame.Instance.PortraitResourceNode;
			if (portraitResourceNode == null)
			{
				return;
			}
			portraitResourceNode.Close();
		}
	}

	// Token: 0x060018B4 RID: 6324 RVA: 0x00098D2E File Offset: 0x00096F2E
	private void OnPlayerTargetSelected(Entity e)
	{
		e.SelectedByPlayer();
	}

	// Token: 0x060018B5 RID: 6325 RVA: 0x00098D36 File Offset: 0x00096F36
	private void OnPlayerTargetDeselected(Entity e)
	{
		e.DeselectedByPlayer();
	}

	// Token: 0x060018B6 RID: 6326 RVA: 0x00098D3E File Offset: 0x00096F3E
	private void OnDeathEvent(Entity e)
	{
		if (this.spectate != null)
		{
			this.spectate.ShowDeathScreen();
		}
		else
		{
			UIRespawnTimer.Show(UIRespawnTimer.Mode.Normal);
		}
		this.cam.GetComponent<Grayscale>().enabled = true;
		this.combat.ClearQueuedSpell();
	}

	// Token: 0x060018B7 RID: 6327 RVA: 0x00098D7D File Offset: 0x00096F7D
	private void OnLevelUp()
	{
		this.UpdateAreaQuest(true);
	}

	// Token: 0x060018B8 RID: 6328 RVA: 0x00098D88 File Offset: 0x00096F88
	private void OnPlayerServerStateUpdate(Entity.State previousState, Entity.State newState)
	{
		if (newState != Entity.State.Dead)
		{
			this.cam.GetComponent<Grayscale>().enabled = false;
		}
		if (previousState == Entity.State.InCombat && newState == Entity.State.Normal)
		{
			CombatPopup.PlayMessagePopup(this.entities.me.wrapper.transform.position, "Exit Combat", true, false);
		}
	}

	// Token: 0x060018B9 RID: 6329 RVA: 0x00098DD7 File Offset: 0x00096FD7
	private IEnumerator WaitForLoaderToShow(Action callback)
	{
		Loader.show("Clearing Map...", 0f);
		yield return new WaitForEndOfFrame();
		yield return null;
		if (callback != null)
		{
			callback();
		}
		yield break;
	}

	// Token: 0x060018BA RID: 6330 RVA: 0x00098DE8 File Offset: 0x00096FE8
	private void CellJoin()
	{
		UnityEngine.Debug.Log(" Game.CellJoin() ");
		this.isReady = (this.isInputEnabled = false);
		this.IsLiveEventsReady = false;
		Loader.show("Clearing Map...", 0f);
		this.ClearCurrentCell();
		base.StartCoroutine(this.moveToNextCell());
	}

	// Token: 0x060018BB RID: 6331 RVA: 0x00098E38 File Offset: 0x00097038
	private void ClearCurrentTrack()
	{
		if (this.CurrentSoundTrackID > 0)
		{
			this.CurrentSoundTrackID = 0;
			UnityEngine.Object.Destroy(this.CurrentSoundTackGO);
			this.sountrackloader.Dispose();
		}
	}

	// Token: 0x060018BC RID: 6332 RVA: 0x00098E60 File Offset: 0x00097060
	private void ClearCurrentCell()
	{
		UIGame.Reset();
		UIManager.Reset();
		this.IsUIVisible = true;
		NPCCamController.Close();
		this.disableMainCamera();
		HousingManager.Instance.Clear();
		AudioManager.CleanUp();
		this.camController.Clear();
		if (this.entities.me != null)
		{
			this.entities.me.Target = null;
			this.entities.me.TargetNode = null;
			this.entities.me.DisableControl();
		}
		if (this.areaData != null)
		{
			this.entities.FilterByCell(this.areaData.currentCellID);
		}
		this.LiveEventTags.Clear();
		this.LiveEventColors.Clear();
		this.LiveEventAudioSources.Clear();
		this.LiveEventMonobehaviour.StopAllLiveEvents();
		this.transferPads.Clear();
		this.UsedMachines.Clear();
		BaseMachine.Map.Clear();
		UICountingMachine.Refresh();
		MachineListener.Map.Clear();
		ClientTrigger.Map.Clear();
		LootBags.Clear();
		SpectateController spectateController = this.spectate;
		if (spectateController != null)
		{
			spectateController.OnCellClearing();
		}
		UnityEngine.Object.Destroy(this.cellGO);
		UnityEngine.Object.Destroy(this.entitiesGO);
		this.cellGO = (this.entitiesGO = null);
		this.field.Reset();
		LightmapSettings.lightProbes = null;
		LightmapSettings.lightmaps = null;
		base.StopAllCoroutines();
		AssetBundleLoader assetBundleLoader = this.maploader;
		if (assetBundleLoader != null)
		{
			assetBundleLoader.Dispose();
		}
		UIMapEditor.Clear();
		Resources.UnloadUnusedAssets();
		Loader.show("Loading Map...", 0f);
	}

	// Token: 0x060018BD RID: 6333 RVA: 0x00098FE9 File Offset: 0x000971E9
	private IEnumerator moveToNextCell()
	{
		Game.Max_Click_Distance = 40f;
		ClientMovementController clientMovementController = Entities.Instance.me.moveController as ClientMovementController;
		if (clientMovementController != null)
		{
			clientMovementController.IsAutoRunEnabled = false;
		}
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Game_AttemptMoveToNextCell);
		UnityEngine.Debug.Log("moveToNextCell()" + this.areaData.currentCellID.ToString());
		if (!this.areaData.cellMap.ContainsKey(this.areaData.currentCellID))
		{
			UnityEngine.Debug.LogError("No cell with ID '" + this.areaData.currentCellID.ToString() + "' found.");
		}
		Notification.Clear();
		FancyNotification.Clear();
		yield return base.StartCoroutine(SoundTracks.Instance.Play(this.areaData.SoundTrackID, true));
		Loader.show("Loading Map...", 0f);
		yield return new WaitForEndOfFrame();
		float start = GameTime.realtimeSinceServerStartup;
		CellData cellData = this.areaData.cellMap[this.areaData.currentCellID];
		this.maploader = AssetBundleManager.LoadAssetBundle(cellData.BundleInfo, null);
		while (!this.maploader.isDone)
		{
			Loader.show("Loading Map...", this.maploader.GetProgress());
			yield return null;
		}
		if (!string.IsNullOrEmpty(this.maploader.Error))
		{
			UnityEngine.Debug.LogError(this.maploader.Error);
			MessageBox.Show("Error", "Map asset bundle could not be loaded. Please clear your cache and try again. Teleport to Battleon?", "OK", delegate()
			{
				this.SendEndTranferRequest();
				this.SendAreaJoinCommand("battleon");
			});
			yield break;
		}
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Game_LoadMapBundleOk);
		this.cellGO = new GameObject("cellGO");
		this.cellGO.transform.SetParent(this.baseTF, false);
		this.cellGO.SetActive(false);
		this.entitiesGO = new GameObject("entitiesGO");
		this.entitiesGO.transform.SetParent(this.baseTF, false);
		UnityEngine.Debug.Log("Game.buildCurrentCell() 1 >> " + (GameTime.realtimeSinceServerStartup - start).ToString());
		string[] cellAssets = new string[]
		{
			cellData.EnvPrefab,
			cellData.CellPrefab
		};
		int i;
		for (int index = 0; index < cellAssets.Length; index = i + 1)
		{
			string cellAssetName = cellAssets[index];
			AssetBundleRequest abr = this.maploader.Asset.LoadAssetAsync<GameObject>(cellAssetName);
			while (!abr.isDone)
			{
				Loader.show("Loading Level...", (float)index / (float)cellAssets.Length + abr.progress / (float)cellAssets.Length);
				yield return null;
			}
			if (abr.asset == null)
			{
				UnityEngine.Debug.LogError("Error: '" + cellAssetName + "' not found in assetbundle.");
				UnityEngine.Debug.LogException(new Exception("Game.cs - buildCurrentCell, Cell Asset not found: " + cellAssetName));
				MessageBox.Show("Error", "Map prefab could not be loaded from the bundle. Please clear your cache and try again. Teleport to Battleon?", "OK", delegate()
				{
					this.SendEndTranferRequest();
					this.SendAreaJoinCommand("battleon");
				});
				yield break;
			}
			UnityEngine.Debug.Log(cellAssetName + " AssetBundle.Load >> " + (GameTime.realtimeSinceServerStartup - start).ToString());
			((GameObject)UnityEngine.Object.Instantiate(abr.asset, this.cellGO.transform)).name = cellAssetName;
			UnityEngine.Debug.Log(cellAssetName + " instantiated >> " + (GameTime.realtimeSinceServerStartup - start).ToString());
			cellAssetName = null;
			abr = null;
			i = index;
		}
		UnityEngine.Debug.Log("Game.buildCurrentCell() 2 >> " + (GameTime.realtimeSinceServerStartup - start).ToString());
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Game_InstantiateMapOk);
		this.cellGO.transform.Find(cellData.EnvPrefab).gameObject.AddComponent<GrassToggle>();
		this.CurrentCell = this.cellGO.GetComponentInChildren<DataPrefab>();
		if (this.CurrentCell == null)
		{
			UnityEngine.Debug.LogException(new Exception("Game.cs - buildCurrentCell, CurrentCell not found!"));
			yield break;
		}
		UnityEngine.Debug.Log("Game.buildCurrentCell() 7 >> " + (GameTime.realtimeSinceServerStartup - start).ToString());
		foreach (PlayerSpawn playerSpawn in UnityEngine.Object.FindObjectsOfType<PlayerSpawn>(true))
		{
			MeshRenderer component = playerSpawn.GetComponent<MeshRenderer>();
			if (component != null)
			{
				component.enabled = false;
				UIMapEditor.AddPlayerSpawnerPlatformMesh(playerSpawn.gameObject);
			}
		}
		foreach (NPCSpawn npcspawn in UnityEngine.Object.FindObjectsOfType<NPCSpawn>(true))
		{
			MeshRenderer component2 = npcspawn.GetComponent<MeshRenderer>();
			if (component2 != null)
			{
				component2.enabled = false;
				UINPCEditor.AddNpcSpawnerPlatformMesh(npcspawn.gameObject);
			}
		}
		UIMapEditor.go_dict = new Dictionary<int, GameObject>();
		if (this.AreaData.dbSpawns != null)
		{
			UnityEngine.Object.Destroy(this.AreaData.dbSpawns);
		}
		this.AreaData.dbSpawns = new GameObject("DB");
		this.AreaData.dbSpawns.transform.parent = this.cellGO.transform.Find(cellData.CellPrefab);
		this.Spawns.Clear();
		NPCSpawn[] componentsInChildren = this.cellGO.GetComponentsInChildren<NPCSpawn>();
		foreach (NPCSpawn npcspawn2 in componentsInChildren)
		{
			this.Spawns[npcspawn2.ID] = npcspawn2;
		}
		NPCSpawn.Init(componentsInChildren);
		BaseMachine[] componentsInChildren2 = this.CurrentCell.GetComponentsInChildren<BaseMachine>();
		for (i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].AddMachineToMap();
		}
		if (this.AreaData.spawnMetas.Count > 0)
		{
			foreach (ComSpawnMeta comSpawnMeta in this.AreaData.spawnMetas)
			{
				if (comSpawnMeta.IsDB)
				{
					UINPCEditor.CreateSpawner(comSpawnMeta.SpawnID, new Vector3(comSpawnMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.x, comSpawnMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.y, comSpawnMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.z), comSpawnMeta.RotationY.FirstOrDefault<KeyValuePair<int, int>>().Value, comSpawnMeta.AutoSpawn);
					this.Spawns[comSpawnMeta.SpawnID] = NPCSpawn.Map[comSpawnMeta.SpawnID];
					UINPCEditor.CreateRequirements(comSpawnMeta.SpawnID, comSpawnMeta.Requirements);
					foreach (KeyValuePair<int, ComVector3> keyValuePair in comSpawnMeta.Path)
					{
						if (keyValuePair.Key != comSpawnMeta.Path.First<KeyValuePair<int, ComVector3>>().Key)
						{
							UINPCEditor.CreatePathNode(comSpawnMeta.SpawnID, keyValuePair.Key, new Vector3(keyValuePair.Value.x, keyValuePair.Value.y, keyValuePair.Value.z));
						}
					}
					UINPCEditor.LinkPaths(comSpawnMeta.SpawnID);
				}
			}
		}
		foreach (ComMapEntity cmEntity in this.AreaData.mapEntityPlayerSpawners)
		{
			UIMapEditor.CreatePlayerSpawnerPlatformGO(this.AreaData.dbSpawns, cmEntity);
		}
		yield return UIMapEditor.LoadEntityAssets(this.AreaData.dbSpawns, this.AreaData.mapEntityTransferPads);
		yield return UIMapEditor.LoadEntityAssets(this.AreaData.dbSpawns, this.AreaData.mapEntityMachines);
		this.cellGO.SetActive(true);
		if (this.areaData.SagaQuest != null && this.areaData.SagaQuest.SagaDialogID > 0 && Session.MyPlayerData.GetQSValue(this.areaData.SagaQuest.QSIndex) == this.areaData.SagaQuest.QSValue)
		{
			yield return DialogueSlotManager.Instance.PreLoad(this.areaData.SagaQuest.SagaDialogID, null);
		}
		try
		{
			foreach (TransferPadControl transferPadControl in this.cellGO.GetComponentsInChildren<TransferPadControl>())
			{
				this.transferPads.Add(transferPadControl);
				foreach (LocatorTransfer locatorTransfer in this.LocatorTransfers)
				{
					if (transferPadControl.UniqueID == locatorTransfer.UniqueID)
					{
						using (List<int>.Enumerator enumerator5 = locatorTransfer.Areas.GetEnumerator())
						{
							while (enumerator5.MoveNext())
							{
								int item = enumerator5.Current;
								if (!transferPadControl.Areas.Contains(item))
								{
									transferPadControl.Areas.Add(item);
								}
							}
							break;
						}
					}
				}
			}
			UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Game_TransferPadsOk);
			foreach (ComMachine comMachine in this.ComMachines)
			{
				if (BaseMachine.Map.ContainsKey(comMachine.ID))
				{
					BaseMachine.Map[comMachine.ID].Init(comMachine);
				}
				else
				{
					UnityEngine.Debug.LogWarning("# " + comMachine.ID.ToString() + " : Machine not found!");
				}
			}
			Dictionary<Transform, List<MachineListener>> dictionary = new Dictionary<Transform, List<MachineListener>>();
			foreach (ComMachineListener comMachineListener in this.ComMachineListeners)
			{
				if (MachineListener.Map.ContainsKey(comMachineListener.ID))
				{
					MachineListener machineListener = MachineListener.Map[comMachineListener.ID];
					machineListener.UpdateServerTimeStamp(comMachineListener.timeStampBegin);
					if (machineListener is ITimedListener)
					{
						Transform targetTransform = machineListener.TargetTransform;
						if (!dictionary.ContainsKey(targetTransform))
						{
							dictionary.Add(targetTransform, new List<MachineListener>());
						}
						dictionary[targetTransform].Add(machineListener);
					}
				}
			}
			foreach (List<MachineListener> list in dictionary.Values)
			{
				List<MachineListener> list2 = new List<MachineListener>();
				List<MachineListener> list3 = new List<MachineListener>();
				List<MachineListener> list4 = new List<MachineListener>();
				foreach (MachineListener machineListener2 in list)
				{
					(machineListener2 as ITimedListener).Init();
					if (machineListener2 is MachineActiveMoveOverTime || machineListener2 is MachineStateMoveOverTime || machineListener2 is MachineActiveMove || machineListener2 is MachineStateMove)
					{
						list2.Add(machineListener2);
					}
					else if (machineListener2 is MachineActiveRotateOverTime || machineListener2 is MachineStateRotateOverTime || machineListener2 is MachineActiveRotate || machineListener2 is MachineStateRotate)
					{
						list3.Add(machineListener2);
					}
					else
					{
						list4.Add(machineListener2);
					}
				}
				List<MachineListener> list5 = (from x in list2
				orderby (x as ITimedListener).LastServerTimestamp
				select x).ToList<MachineListener>();
				List<MachineListener> list6 = (from x in list3
				orderby (x as ITimedListener).LastServerTimestamp
				select x).ToList<MachineListener>();
				List<MachineListener> list7 = (from x in list4
				orderby (x as ITimedListener).LastServerTimestamp
				select x).ToList<MachineListener>();
				foreach (MachineListener machineListener3 in list5)
				{
					(machineListener3 as ITimedListener).SyncToServer(machineListener3 == list5.Last<MachineListener>());
				}
				foreach (MachineListener machineListener4 in list6)
				{
					(machineListener4 as ITimedListener).SyncToServer(machineListener4 == list6.Last<MachineListener>());
				}
				foreach (MachineListener machineListener5 in list7)
				{
					(machineListener5 as ITimedListener).SyncToServer(machineListener5 == list7.Last<MachineListener>());
				}
			}
			(from p in this.cellGO.GetComponentsInChildren<TimeSynchronizationClientTrigger>()
			where p.IsWithinEventDuration
			orderby p.EventTime
			select p).ToList<TimeSynchronizationClientTrigger>().ForEach(delegate(TimeSynchronizationClientTrigger p)
			{
				p.Trigger(true);
			});
			UnityEngine.Debug.Log("Game.buildCurrentCell() 9 >> " + (GameTime.realtimeSinceServerStartup - start).ToString());
			UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Game_MachinesOk);
			List<Transform> allChildren = this.cellGO.transform.GetAllChildren();
			INonStatic[] componentsInChildren4 = this.cellGO.GetComponentsInChildren<INonStatic>();
			foreach (INonStatic nonStatic in componentsInChildren4)
			{
				nonStatic.parent = nonStatic.transformParent;
			}
			INonStatic[] array3 = componentsInChildren4;
			for (i = 0; i < array3.Length; i++)
			{
				array3[i].transformParent = this.cellGO.transform;
			}
			Dictionary<Material, List<GameObject>> dictionary2 = new Dictionary<Material, List<GameObject>>();
			foreach (Transform transform in allChildren)
			{
				foreach (Renderer renderer in transform.GetComponentsInChildren<Renderer>())
				{
					if (!(renderer.sharedMaterial == null))
					{
						if (dictionary2.ContainsKey(renderer.sharedMaterial))
						{
							dictionary2[renderer.sharedMaterial].Add(renderer.gameObject);
						}
						else
						{
							dictionary2.Add(renderer.sharedMaterial, new List<GameObject>
							{
								renderer.gameObject
							});
						}
					}
				}
			}
			foreach (KeyValuePair<Material, List<GameObject>> keyValuePair2 in dictionary2)
			{
				StaticBatchingUtility.Combine(keyValuePair2.Value.ToArray(), this.cellGO);
			}
			foreach (INonStatic nonStatic2 in componentsInChildren4)
			{
				nonStatic2.transformParent = nonStatic2.parent;
			}
			this.waterBodies = (from x in this.cellGO.GetComponentsInChildren<Collider>()
			where x.tag == "WaterSurface" || x.tag == "WaterBody"
			select x).ToList<Collider>();
			new List<int>();
			List<int> list8 = this.entities.NpcList.FindAll((NPC npc) => npc.ApopIDs != null).SelectMany((NPC npc) => npc.ApopIDs).Distinct<int>().ToList<int>();
			List<int> collection = this.cellGO.GetComponentsInChildren<CTANPCIA>(true).ToList<CTANPCIA>().SelectMany((CTANPCIA ctan) => ctan.ApopIds).ToList<int>();
			list8.AddRange(collection);
			ApopDownloader.GetApops(list8, null);
			foreach (NPC npc2 in this.entities.NpcList)
			{
				npc2.Init(this.entitiesGO.transform, this.Spawns.ContainsKey(npc2.SpawnID) ? this.Spawns[npc2.SpawnID] : null, this.cam);
				npc2.Load();
			}
			foreach (ComLoot bag in this.ComLootBags)
			{
				this.AddLoot(bag);
			}
			string str = "Game.buildCurrentCell() *>*> Found ";
			i = this.entities.NpcList.Count<NPC>();
			UnityEngine.Debug.Log(str + i.ToString() + " NPCs");
			UnityEngine.Debug.Log("Game.buildCurrentCell() 6 >> " + (GameTime.realtimeSinceServerStartup - start).ToString());
			Light[] array4 = UnityEngine.Object.FindObjectsOfType<Light>();
			for (i = 0; i < array4.Length; i++)
			{
				array4[i].cullingMask &= ~(1 << Layers.UI3D);
			}
			foreach (LiveEventTag liveEventTag in this.cellGO.GetComponentsInChildren<LiveEventTag>())
			{
				string tag = liveEventTag.Tag;
				if (!liveEventTag.IncludeChildTags)
				{
					this.AddLiveEventTag(tag, liveEventTag);
				}
				else
				{
					foreach (LiveEventTag liveEventTag2 in liveEventTag.GetComponentsInChildren<LiveEventTag>())
					{
						this.AddLiveEventTag(tag, liveEventTag2);
					}
				}
			}
			if (this.AreaData.LiveEventData != null)
			{
				Session.MyPlayerData.LiveEventData(this.AreaData.LiveEventData);
			}
			foreach (ResponseLiveEventPlay response in this.AreaData.LiveEventPlayers)
			{
				Session.MyPlayerData.LiveEventAddPlayer(response);
			}
			this.IsLiveEventsReady = true;
			Session.MyPlayerData.LiveEventsPlay();
			UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Game_NpcsOk);
			Entities entities = Entities.Instance;
			Player player = (entities != null) ? entities.me : null;
			if (player != null)
			{
				this.initMe(player);
			}
			else
			{
				UnityEngine.Debug.LogWarning("Player entity is null");
			}
			Session.MyPlayerData.RefreshActions();
			this.initPlayers();
			this.enableAllPlayers();
			UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Game_PlayersOk);
			this.enableMainCamera();
			UnityEngine.Debug.Log("Game ready!");
			this.isReady = (this.isInputEnabled = true);
		}
		catch (Exception exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
		if (this.areaData.HouseJoinData != null)
		{
			yield return HousingManager.Instance.HandleHouseJoin(this.areaData.HouseJoinData);
		}
		else
		{
			UIGame.Instance.HouseControls.HideControls();
		}
		this.SendEndTranferRequest();
		if (this.CurrentCell != null)
		{
			if (this.CurrentCell.maxClickDistance > 0f)
			{
				Game.Max_Click_Distance = this.CurrentCell.maxClickDistance;
			}
			this.camController.SetupCellCamera(this.CurrentCell.MinCameraDistance, this.CurrentCell.MaxCameraDistance, this.CurrentCell.intensity, this.CurrentCell.focalLength, this.CurrentCell.focalSize, this.CurrentCell.aperture);
			this.camController.SetupCellParticles(this.CurrentCell.ParticleGroup, this.CurrentCell.PlayOnStart);
			if (this.CurrentCell.UseCustomCulling)
			{
				this.cam.layerCullDistances = Layers.GetAdjustedCullDistances(this.CurrentCell.CustomLayers.CullDistanceMin(), this.CurrentCell.CustomLayers.CullDistanceMax());
			}
			else
			{
				this.cam.layerCullDistances = Layers.GetAdjustedCullDistances(Layers.MinCullDistances, Layers.MaxCullDistances);
			}
			this.cam.farClipPlane = this.CurrentCell.CameraFarPlane;
			if (string.IsNullOrEmpty(this.areaData.UnlockBitFlagName) || this.areaData.UnlockBitFlagIndex == 0 || !Session.MyPlayerData.CheckBitFlag(this.areaData.UnlockBitFlagName, (byte)this.areaData.UnlockBitFlagIndex))
			{
				if (this.areaData.id == 1)
				{
					this.uigame.gameMenuBar.ShowStarterPackOffer();
				}
				this.SendBitFlagUpdateRequest(this.areaData.UnlockBitFlagName, (byte)this.areaData.UnlockBitFlagIndex, true);
				if (!string.IsNullOrEmpty(this.CurrentCell.FlythroughName))
				{
					Action callback = new Action(this.OnCellLoaded);
					if (DialogueSlotManager.HasPreloadedDialog() && this.areaData.SagaQuest != null && this.areaData.SagaQuest.SagaDialogID > 0)
					{
						int sagaDialogID = this.areaData.SagaQuest.SagaDialogID;
						DialogueSlotManager.Close(false);
						callback = delegate()
						{
							DialogueSlotManager.Show(sagaDialogID, new Action(this.OnCellLoaded), false, 0);
						};
					}
					int id;
					if (int.TryParse(this.CurrentCell.FlythroughName, out id))
					{
						DialogueSlotManager.Show(id, callback, false, 0);
					}
					else
					{
						DialogueSlotManager.Show(this.CurrentCell.FlythroughName, callback);
					}
					yield break;
				}
			}
			if (DialogueSlotManager.ReloadID >= 0)
			{
				int reloadID = DialogueSlotManager.ReloadID;
				i = DialogueSlotManager.ReloadFrame;
				DialogueSlotManager.Show(reloadID, new Action(this.OnCellLoaded), false, i);
				DialogueSlotManager.ReloadID = -1;
				yield break;
			}
			if (DialogueSlotManager.HasLoadError())
			{
				DialogueSlotManager.ShowLoadErrorMsg();
				DialogueSlotManager.Close(false);
			}
			else if (DialogueSlotManager.HasPreloadedDialog())
			{
				yield return UIFade.Instance.FadeOut(2.5f, 0f);
				DialogueSlotManager.LateShow(new Action(this.OnCellLoaded));
				UIFade.Instance.FadeIn(1.5f, 0f);
				yield break;
			}
		}
		Loader.close();
		this.OnCellLoaded();
		yield break;
	}

	// Token: 0x060018BE RID: 6334 RVA: 0x00098FF8 File Offset: 0x000971F8
	private void OnCellLoaded()
	{
		this.EnablePlayerController();
		DialogueSlotManager.PrewarmForMap();
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Game_AttemptOnCellLoaded);
		UIPvpMatchScreen.Instance.Hide();
		this.uigame.WarMeter.Visible = Wars.IsActive;
		this.uigame.scoreBoard.Visible = Scoreboard.IsActive;
		this.uigame.speedrunTimer.root.SetActive(false);
		if (Entities.Instance.me.serverState != Entity.State.Dead)
		{
			UIRespawnTimer.Hide();
		}
		SpectateController spectateController = this.spectate;
		if (spectateController != null)
		{
			spectateController.OnCellLoaded();
		}
		if (this.areaData.HasPvp)
		{
			Entities.Instance.me.CheckPvpState();
			this.uigame.pvpScore.GetComponent<UIPvPScore>().Show();
		}
		if (this.areaData.cellTimerDuration > 0f)
		{
			this.uigame.cellTimer.Init(this.AreaData.cellTimerDescription, this.AreaData.cellTimerDuration, this.AreaData.isCellTimerPaused);
		}
		else
		{
			this.uigame.cellTimer.Stop();
		}
		if (this.areaData.isDungeon)
		{
			string objective = this.areaData.cellMap[this.areaData.currentCellID].Objective;
			if (!string.IsNullOrEmpty(objective))
			{
				this.Notify("Objective: " + objective, GameNotificationType.Both);
			}
		}
		if (Session.pendingGoto != null)
		{
			this.SendGotoRequest(Session.pendingGoto.CharID, Session.pendingGoto.Code);
			Session.pendingGoto = null;
		}
		this.OnShowSagaQuest = (Action<Quest>)Delegate.Combine(this.OnShowSagaQuest, new Action<Quest>(this.ShowQuestAfterSagaDialog));
		List<int> list = (from p in this.areaData.quests
		where !Quests.HasKey(p)
		select p).ToList<int>();
		if (list.Count > 0)
		{
			this.SendQuestLoadRequest(list);
		}
		else
		{
			this.UpdateAreaQuest(true);
		}
		if (this.firstCell)
		{
			this.firstCell = false;
			this.SendFriendListRequest();
			if (Session.IsGuest && !LoginManager.firstGuestSession)
			{
				Game.ShowAskGuestToConvert();
			}
			else
			{
				UINews.LoadNewsApop();
				ApopMap.Cleared -= UINews.OnApopMapCleared;
				ApopMap.Cleared += UINews.OnApopMapCleared;
			}
			IAPStore.Init();
		}
		if (this.IsIntroMap && this.entities.me.AccessLevel == 0)
		{
			this.uigame.Chat.gameObject.SetActive(false);
		}
		else if (this.IsIntroMap)
		{
			Session.MyPlayerData.GetQSValue(51);
		}
		if (Session.MyPlayerData.GetGameParam("FeedbackTrigger") == "BattleonLand")
		{
			if (this.areaData != null && this.areaData.id == 1 && !Session.MyPlayerData.CheckBitFlag("ic2", 28))
			{
				base.Invoke("ShowFeedbackConfirmation", 2f);
			}
		}
		else if (Session.MyPlayerData.GetGameParam("FeedbackTrigger") == "BattleonComplete" && this.areaData != null && this.areaData.id == 353 && !Session.MyPlayerData.CheckBitFlag("ic2", 28))
		{
			base.Invoke("ShowFeedbackConfirmation", 2f);
		}
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.Game_OnCellLoadedOk);
	}

	// Token: 0x060018BF RID: 6335 RVA: 0x0009934D File Offset: 0x0009754D
	private void ShowFeedbackConfirmation()
	{
		Confirmation.Show("AQ3D Feedback", "Hello! Thank you for playing AQ3D! Please help us out by taking a very short survey to tell us about your experience so far.", delegate(bool b)
		{
			if (b)
			{
				this.ShowFeedBackForm();
			}
		}, false, true, false);
		Game.Instance.SendBitFlagUpdateRequest("ic2", 28, true);
	}

	// Token: 0x060018C0 RID: 6336 RVA: 0x0009937F File Offset: 0x0009757F
	private void ShowFeedBackForm()
	{
		Application.OpenURL(string.IsNullOrEmpty(Session.MyPlayerData.GetGameParam("FeedbackURL")) ? "https://forms.gle/xG1s7tWLU29qTeB89" : ("https://" + Session.MyPlayerData.GetGameParam("FeedbackURL")));
	}

	// Token: 0x17000329 RID: 809
	// (get) Token: 0x060018C1 RID: 6337 RVA: 0x000993BC File Offset: 0x000975BC
	public bool IsIntroMap
	{
		get
		{
			return this.areaData != null && this.areaData.id == 249;
		}
	}

	// Token: 0x060018C2 RID: 6338 RVA: 0x000993DC File Offset: 0x000975DC
	private void initMe(Player me)
	{
		if (me != null)
		{
			if (me.wrapper == null)
			{
				GameObject gameObject = new GameObject("playerWrapper_" + me.ID.ToString());
				gameObject.transform.position = me.spawnPostion;
				gameObject.transform.rotation = me.spawnRotation;
				gameObject.transform.parent = this.baseTF;
				gameObject.layer = Layers.PLAYER_ME;
				me.SetWrapper(gameObject);
				me.SetCamera(this.cam);
				me.BuildController();
				me.BuildNamePlate();
				me.PlayEmote(me.stateEmote);
				this.camController.Init(gameObject.transform);
				this.camController.enabled = true;
				UnityEngine.Object.Destroy(base.gameObject.GetComponent<AudioListener>());
				GameObject gameObject2 = new GameObject("Audio Listener");
				gameObject2.transform.parent = this.baseTF;
				Camera main = Camera.main;
				if (((main != null) ? main.transform : null) != null)
				{
					gameObject2.AddComponent<CameraPlayerBlend>().mainCamera = Camera.main.transform;
				}
				gameObject2.transform.localPosition = Vector3.zero;
				((OmniMovementController)me.moveController).SetCamController(this.camController);
				this.combat.SetMoveController(me.moveController as OmniMovementController);
				this.InitializeUI();
				return;
			}
			me.wrapper.transform.position = me.spawnPostion;
			me.wrapper.transform.rotation = me.spawnRotation;
		}
	}

	// Token: 0x060018C3 RID: 6339 RVA: 0x0009956C File Offset: 0x0009776C
	private void initPlayers()
	{
		UnityEngine.Debug.Log("Game.initPlayers() > Player count : " + this.entities.PlayerList.Count<Player>().ToString());
		foreach (Player player in from x in this.entities.PlayerList
		where !x.isMe
		select x)
		{
			if (player.wrapper == null)
			{
				player.SetWrapper(new GameObject("playerWrapper_" + player.ID.ToString())
				{
					transform = 
					{
						position = player.spawnPostion,
						rotation = player.spawnRotation,
						parent = this.baseTF.Find("entitiesGO").transform
					},
					layer = Layers.OTHER_PLAYERS
				});
				player.SetCamera(this.cam);
				player.BuildController();
				player.BuildNamePlate();
				player.PlayEmote(player.stateEmote);
			}
			else
			{
				player.wrapper.transform.position = player.spawnPostion;
				player.wrapper.transform.rotation = player.spawnRotation;
			}
		}
	}

	// Token: 0x060018C4 RID: 6340 RVA: 0x000996DC File Offset: 0x000978DC
	private void enableAllPlayers()
	{
		foreach (Player player in this.entities.PlayerList)
		{
			player.EnableControl();
		}
	}

	// Token: 0x060018C5 RID: 6341 RVA: 0x00099734 File Offset: 0x00097934
	public void enableMainCamera()
	{
		this.cam.enabled = true;
		this.camController.enabled = true;
		this.camController.Reset();
		this.cameraWaterRaycast.SetFogProperties();
		this.cameraWaterRaycast.SetFogToNormal();
	}

	// Token: 0x060018C6 RID: 6342 RVA: 0x0009976F File Offset: 0x0009796F
	public void disableMainCamera()
	{
		if (this.camController != null)
		{
			this.camController.enabled = false;
		}
		CursorManager.Instance.SetCursor(CursorManager.Icon.Default);
	}

	// Token: 0x060018C7 RID: 6343 RVA: 0x00099796 File Offset: 0x00097996
	public void SetObjectParentToBaseTF(GameObject GO)
	{
		GO.transform.SetParent(this.baseTF.transform, true);
	}

	// Token: 0x060018C8 RID: 6344 RVA: 0x000997B0 File Offset: 0x000979B0
	private void AddLoot(ComLoot bag)
	{
		if (bag.Items == null || bag.Items.Count == 0)
		{
			return;
		}
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("ChestWithParticles"));
		gameObject.name = "DropBag";
		gameObject.transform.parent = this.cellGO.transform;
		gameObject.transform.position = bag.Position;
		gameObject.GetComponent<LootChest>().Init(bag);
	}

	// Token: 0x060018C9 RID: 6345 RVA: 0x00099829 File Offset: 0x00097A29
	public void Notify(string message, GameNotificationType type = GameNotificationType.Both)
	{
		if ((type & GameNotificationType.Chat) == GameNotificationType.Chat)
		{
			Chat.Notify(message, "[FFB71C]", Chat.FilterType.Notification);
		}
		if ((type & GameNotificationType.Standard) == GameNotificationType.Standard)
		{
			Notification.ShowText(message, 3f);
		}
	}

	// Token: 0x060018CA RID: 6346 RVA: 0x0009984E File Offset: 0x00097A4E
	private void CurrentlyTrackedQuestUpdated(Quest quest)
	{
		this.UpdateAreaQuest(true);
	}

	// Token: 0x060018CB RID: 6347 RVA: 0x00099858 File Offset: 0x00097A58
	public void ShowQuestAfterSagaDialog(Quest quest)
	{
		if (quest != null && this.areaData != null && this.areaData.id == quest.MapID && this.areaData.SagaID == quest.QSIndex && quest.SagaDialogID > 0)
		{
			UIQuest.ShowLog(quest);
			this.OnShowSagaQuest = null;
		}
	}

	// Token: 0x060018CC RID: 6348 RVA: 0x000998AC File Offset: 0x00097AAC
	private void UpdateAreaQuest(bool autoAccept = true)
	{
		if (this.areaData == null)
		{
			return;
		}
		Quest quest = null;
		List<Quest> sagaQuests = Quests.GetSagaQuests(this.areaData.SagaID);
		foreach (Quest quest2 in from p in sagaQuests
		where p.Auto
		select p)
		{
			if (Session.MyPlayerData.IsQuestAvailable(quest2) && !Session.MyPlayerData.HasQuest(quest2.ID))
			{
				if (Session.MyPlayerData.HasCurrentlyTrackedQuest || !Session.MyPlayerData.IsQuestAcceptable(quest2))
				{
					quest = quest2;
					break;
				}
				if (autoAccept)
				{
					this.SendQuestAcceptRequest(quest2.ID);
					Session.MyPlayerData.ClearTrackedQuest();
					break;
				}
				break;
			}
			else if (Session.MyPlayerData.IsQuestAvailable(quest2) && Session.MyPlayerData.HasQuest(quest2.ID))
			{
				if (Session.MyPlayerData.CurrentlyTrackedQuest == null)
				{
					Session.MyPlayerData.TrackQuest(quest2.ID);
					Action<Quest> onShowSagaQuest = this.OnShowSagaQuest;
					if (onShowSagaQuest == null)
					{
						break;
					}
					onShowSagaQuest(quest);
					break;
				}
				else
				{
					if (Session.MyPlayerData.CurrentlyTrackedQuest.ID != quest2.ID)
					{
						quest = quest2;
						break;
					}
					Action<Quest> onShowSagaQuest2 = this.OnShowSagaQuest;
					if (onShowSagaQuest2 != null)
					{
						onShowSagaQuest2(quest2);
					}
				}
			}
		}
		Session.MyPlayerData.AvailableQuest = quest;
		Action<Quest> onShowSagaQuest3 = this.OnShowSagaQuest;
		if (onShowSagaQuest3 != null)
		{
			onShowSagaQuest3(quest);
		}
		if (!Session.MyPlayerData.HasCurrentlyTrackedQuest)
		{
			Quest quest3 = (from p in sagaQuests
			where Session.MyPlayerData.HasQuest(p.ID)
			select p).FirstOrDefault<Quest>();
			if (quest3 != null)
			{
				Session.MyPlayerData.TrackQuest(quest3.ID);
			}
		}
		if (!Session.MyPlayerData.HasCurrentlyTrackedQuest)
		{
			Quest quest4 = null;
			Game.QuestTrackPrority questTrackPrority = Game.QuestTrackPrority.SideQuests;
			foreach (int num in Session.MyPlayerData.CurQuests)
			{
				Quest quest5 = Quests.Get(num);
				if (quest5 != null)
				{
					if (Session.MyPlayerData.IsQuestComplete(num) && quest5.MapEndID == this.areaData.id)
					{
						this.TryUpdateCurrentQuest(quest4, ref questTrackPrority, quest5, Game.QuestTrackPrority.TurnInNpcInCurrentMap);
					}
					else
					{
						bool flag = false;
						foreach (QuestObjective questObjective in quest5.Objectives)
						{
							if (!Session.MyPlayerData.IsQuestObjectiveCompleted(num, questObjective.ID) && questObjective.MapID == this.areaData.id)
							{
								flag = true;
								this.TryUpdateCurrentQuest(quest4, ref questTrackPrority, quest5, Game.QuestTrackPrority.ObjectiveInCurrentMap);
								break;
							}
						}
						if (!flag)
						{
							if (quest5.MapID == this.areaData.id)
							{
								this.TryUpdateCurrentQuest(quest4, ref questTrackPrority, quest5, Game.QuestTrackPrority.CurrentMapSideQuests);
							}
							else if (quest5.IsSagaQuest)
							{
								this.TryUpdateCurrentQuest(quest4, ref questTrackPrority, quest5, Game.QuestTrackPrority.SagaQuests);
							}
							else
							{
								this.TryUpdateCurrentQuest(quest4, ref questTrackPrority, quest5, Game.QuestTrackPrority.SideQuests);
							}
						}
					}
				}
			}
			if (quest4 != null)
			{
				Session.MyPlayerData.TrackQuest(quest4.ID);
			}
		}
	}

	// Token: 0x060018CD RID: 6349 RVA: 0x00099C1C File Offset: 0x00097E1C
	private void TryUpdateCurrentQuest(Quest current, ref Game.QuestTrackPrority currentPriority, Quest candidate, Game.QuestTrackPrority candidatePriority)
	{
		if (current == null || currentPriority < candidatePriority)
		{
			current = candidate;
			currentPriority = candidatePriority;
		}
	}

	// Token: 0x060018CE RID: 6350 RVA: 0x00099C30 File Offset: 0x00097E30
	public void HandleMachineAnimatorLayerWeight(ResponseMachineAnimatorLayerWeight response)
	{
		NPC npcBySpawnId = this.entities.GetNpcBySpawnId(response.npcID);
		if (npcBySpawnId != null && npcBySpawnId.assetController != null)
		{
			Animator componentInChildren = npcBySpawnId.assetController.GetComponentInChildren<Animator>();
			if (componentInChildren != null && componentInChildren.GetLayerWeight(response.layerID) != response.weight)
			{
				if (response.crossfade != 0f)
				{
					base.StartCoroutine(this.CrossfadeAnimatorLayerWeight(componentInChildren, response));
					return;
				}
				componentInChildren.SetLayerWeight(response.layerID, response.weight);
			}
		}
	}

	// Token: 0x060018CF RID: 6351 RVA: 0x00099CB8 File Offset: 0x00097EB8
	public void HandleMachineAnimatorParameter(ResponseMachineAnimatorParameter response)
	{
		NPC npcBySpawnId = this.entities.GetNpcBySpawnId(response.npcID);
		if (npcBySpawnId != null)
		{
			Animator componentInChildren = npcBySpawnId.assetController.GetComponentInChildren<Animator>();
			if (componentInChildren != null)
			{
				switch (response.animatorParameterType)
				{
				case AnimatorParameterType.Integer:
					componentInChildren.SetInteger(response.parameterName, response.valueInt);
					return;
				case AnimatorParameterType.Float:
					componentInChildren.SetFloat(response.parameterName, response.valueFloat);
					return;
				case AnimatorParameterType.Bool:
					componentInChildren.SetBool(response.parameterName, response.valueBool);
					return;
				case AnimatorParameterType.Trigger:
					componentInChildren.SetTrigger(response.parameterName);
					break;
				default:
					return;
				}
			}
		}
	}

	// Token: 0x060018D0 RID: 6352 RVA: 0x00099D54 File Offset: 0x00097F54
	public void HandleMachineCast(ResponseMachineCast response)
	{
		Player playerById = Entities.Instance.GetPlayerById(response.CasterId);
		if (playerById == null)
		{
			return;
		}
		if (playerById.isMe)
		{
			return;
		}
		if (response.MachineId == -1)
		{
			if (playerById.entitycontroller != null)
			{
				playerById.entitycontroller.CancelAction();
				return;
			}
		}
		else if (BaseMachine.Map.ContainsKey(response.MachineId))
		{
			ClickMachine clickMachine = (ClickMachine)BaseMachine.Map[response.MachineId];
			if (clickMachine == null)
			{
				return;
			}
			playerById.PlayAnimation(EntityAnimations.Get(clickMachine.GetCastAnimation()), 0f, true, 1f, -1f);
		}
	}

	// Token: 0x060018D1 RID: 6353 RVA: 0x00099DF8 File Offset: 0x00097FF8
	public void HandleMachineAreaFlag(ResponseMachineAreaFlag response)
	{
		List<KeyValuePair<string, string>> areaFlags = this.areaData.areaFlags;
		for (int i = 0; i < areaFlags.Count; i++)
		{
			if (areaFlags[i].Key == response.key)
			{
				areaFlags[i] = new KeyValuePair<string, string>(response.key, response.value);
				if (this.AreaFlagUpdated != null)
				{
					this.AreaFlagUpdated(response.key, response.value);
				}
				return;
			}
		}
		areaFlags.Add(new KeyValuePair<string, string>(response.key, response.value));
		if (this.AreaFlagUpdated != null)
		{
			this.AreaFlagUpdated(response.key, response.value);
		}
	}

	// Token: 0x060018D2 RID: 6354 RVA: 0x00099EAC File Offset: 0x000980AC
	public void HandleMachineHarpoonFire(ResponseMachineHarpoonFire response)
	{
		if (BaseMachine.Map.ContainsKey(response.machineID))
		{
			HarpoonMachine harpoonMachine = BaseMachine.Map[response.machineID] as HarpoonMachine;
			if (harpoonMachine != null)
			{
				harpoonMachine.Fire();
			}
		}
	}

	// Token: 0x060018D3 RID: 6355 RVA: 0x00099EF0 File Offset: 0x000980F0
	public void HandleMachineHarpoonSync(ResponseMachineHarpoonSync response)
	{
		if (BaseMachine.Map.ContainsKey(response.machineID))
		{
			HarpoonMachine harpoonMachine = BaseMachine.Map[response.machineID] as HarpoonMachine;
			if (harpoonMachine != null)
			{
				harpoonMachine.Sync(response.verticalRotation, response.horizontalRotation, false);
			}
		}
	}

	// Token: 0x060018D4 RID: 6356 RVA: 0x00099F44 File Offset: 0x00098144
	public void HandleMachineCollision(ResponseMachineCollision response)
	{
		if (!BaseMachine.Map.ContainsKey(response.machineID))
		{
			return;
		}
		CollideMachine collideMachine = BaseMachine.Map[response.machineID] as CollideMachine;
		if (collideMachine == null)
		{
			return;
		}
		switch (response.collisionMode)
		{
		case CollisionMode.Enter:
			collideMachine.TriggerCTActionEnter();
			return;
		case CollisionMode.Exit:
			collideMachine.TriggerCTActionExit();
			return;
		case CollisionMode.Stay:
			collideMachine.TriggerCTActionStay();
			return;
		default:
			return;
		}
	}

	// Token: 0x060018D5 RID: 6357 RVA: 0x00099FB4 File Offset: 0x000981B4
	public void HandleMachineListenerUpdate(ResponseMachineListenerUpdate response)
	{
		foreach (ComMachineListener comMachineListener in response.listeners)
		{
			if (MachineListener.Map.ContainsKey(comMachineListener.ID))
			{
				MachineListener.Map[comMachineListener.ID].UpdateServerTimeStamp(comMachineListener.timeStampBegin);
			}
		}
	}

	// Token: 0x060018D6 RID: 6358 RVA: 0x0009A030 File Offset: 0x00098230
	public void HandleMachinePlayAnimation(ResponseMachinePlayAnimation response)
	{
		switch (response.target)
		{
		case 0:
		{
			Entity entity = this.entities.GetEntity((Entity.Type)response.entityType, response.id);
			if (entity != null && entity.assetController != null && entity.assetController.IsAssetLoadComplete)
			{
				entity.PlayAnimation(response.animationName, response.crossfadeDuration, response.layer, response.normalizedTime, -1f);
				return;
			}
			break;
		}
		case 1:
		{
			Entity entity2 = this.entities.GetEntity((Entity.Type)response.entityType, response.id);
			if (entity2 != null && entity2.assetController != null && entity2.assetController.IsAssetLoadComplete && entity2.react == Entity.Reaction.Friendly)
			{
				entity2.PlayAnimation(response.animationName, response.crossfadeDuration, response.layer, response.normalizedTime, -1f);
				return;
			}
			break;
		}
		case 2:
		{
			Entity entity3 = this.entities.GetEntity((Entity.Type)response.entityType, response.id);
			if (entity3 != null && (entity3.react == Entity.Reaction.AgroAll || entity3.react == Entity.Reaction.AgroOtherKind || entity3.react == Entity.Reaction.Hostile) && entity3.assetController != null && entity3.assetController.IsAssetLoadComplete)
			{
				entity3.PlayAnimation(response.animationName, response.crossfadeDuration, response.layer, response.normalizedTime, -1f);
				return;
			}
			break;
		}
		case 3:
		{
			Entity playerById = this.entities.GetPlayerById(response.id);
			if (playerById != null && playerById.assetController != null && playerById.assetController.IsAssetLoadComplete)
			{
				playerById.PlayAnimation(response.animationName, response.crossfadeDuration, response.layer, response.normalizedTime, -1f);
				return;
			}
			break;
		}
		case 4:
		{
			NPC npcBySpawnId = this.entities.GetNpcBySpawnId(response.id);
			if (npcBySpawnId != null && npcBySpawnId.assetController != null)
			{
				if (npcBySpawnId.assetController.IsAssetLoadComplete)
				{
					npcBySpawnId.delayedAnimation = null;
					npcBySpawnId.PlayAnimation(response.animationName, response.crossfadeDuration, response.layer, response.normalizedTime, -1f);
					return;
				}
				EntityAnimation entityAnimation = EntityAnimations.Get(response.animationName);
				entityAnimation.crossfadeSpeed = response.crossfadeDuration;
				entityAnimation.layer = response.layer;
				entityAnimation.normalizedTime = response.normalizedTime;
				npcBySpawnId.delayedAnimation = entityAnimation;
				return;
			}
			break;
		}
		case 5:
		{
			Entity entity4 = this.entities.GetEntity((Entity.Type)response.entityType, response.id);
			if (entity4 != null && entity4.assetController != null && entity4.assetController.IsAssetLoadComplete)
			{
				entity4.PlayAnimation(response.animationName, response.crossfadeDuration, response.layer, response.normalizedTime, -1f);
			}
			break;
		}
		default:
			return;
		}
	}

	// Token: 0x060018D7 RID: 6359 RVA: 0x0009A320 File Offset: 0x00098520
	public void HandleMachineUpdate(ResponseMachineUpdate response)
	{
		if (BaseMachine.Map.ContainsKey(response.MachineID))
		{
			BaseMachine baseMachine = BaseMachine.Map[response.MachineID];
			byte state = response.State;
			if (state == 1 && baseMachine.IsSingleUse && this.UsedMachines.Contains(baseMachine.ID))
			{
				return;
			}
			Entity entity = this.entities.GetEntity(Entity.Type.Player, response.EntityId);
			if (entity != null)
			{
				if (!string.IsNullOrEmpty(baseMachine.Animation))
				{
					entity.PlayAnimation(EntityAnimations.Get(baseMachine.Animation), 0f, true, 1f, -1f);
				}
				if (baseMachine.TriggerAudioSource != null)
				{
					baseMachine.TriggerAudioSource.Play();
				}
				if (entity.isMe)
				{
					this.UsedMachines.Add(baseMachine.ID);
				}
			}
			baseMachine.SetState(state, response.EntityId);
		}
		if (this.ComMachines != null)
		{
			ComMachine comMachine = (from x in this.ComMachines
			where x.ID == response.MachineID
			select x).FirstOrDefault<ComMachine>();
			if (comMachine != null)
			{
				comMachine.State = response.State;
			}
		}
	}

	// Token: 0x060018D8 RID: 6360 RVA: 0x0009A460 File Offset: 0x00098660
	public void HandleMachineResourceChannel(ResponseMachineResourceChannel response)
	{
		if (BaseMachine.Map.ContainsKey(response.machineID))
		{
			ResourceMachine resourceMachine = BaseMachine.Map[response.machineID] as ResourceMachine;
			if (resourceMachine != null)
			{
				resourceMachine.Channel(response.time);
			}
		}
	}

	// Token: 0x060018D9 RID: 6361 RVA: 0x0009A4AC File Offset: 0x000986AC
	public void HandleMachineResourceDespawn(ResponseMachineResourceDespawn response)
	{
		if (BaseMachine.Map.ContainsKey(response.MachineID))
		{
			ResourceMachine resourceMachine = BaseMachine.Map[response.MachineID] as ResourceMachine;
			if (resourceMachine != null)
			{
				resourceMachine.DespawnNode();
			}
		}
	}

	// Token: 0x060018DA RID: 6362 RVA: 0x0009A4F0 File Offset: 0x000986F0
	public void HandleMachineResourceInteract(ResponseMachineResourceInteract response)
	{
		if (BaseMachine.Map.ContainsKey(response.MachineID))
		{
			ResourceMachine resourceMachine = BaseMachine.Map[response.MachineID] as ResourceMachine;
			if (resourceMachine != null)
			{
				resourceMachine.Interact(response.PrimaryItemID, response.RareItemID, response.Rarity);
			}
		}
	}

	// Token: 0x060018DB RID: 6363 RVA: 0x0009A548 File Offset: 0x00098748
	public void HandleMachineResourceInterrupt(ResponseMachineResourceInterrupt response)
	{
		if (BaseMachine.Map.ContainsKey(response.MachineID))
		{
			ResourceMachine resourceMachine = BaseMachine.Map[response.MachineID] as ResourceMachine;
			if (resourceMachine != null)
			{
				resourceMachine.Interrupt();
			}
		}
	}

	// Token: 0x060018DC RID: 6364 RVA: 0x0009A58C File Offset: 0x0009878C
	public void HandleMachineResourceSpawn(ResponseMachineResourceSpawn response)
	{
		if (BaseMachine.Map.ContainsKey(response.machineID))
		{
			ResourceMachine resourceMachine = BaseMachine.Map[response.machineID] as ResourceMachine;
			if (resourceMachine != null)
			{
				resourceMachine.SpawnNode(response.totalUsages, response.usages, response.nodeID, response.rarity, response.tradeSkillLevel, response.requirements, response.dropIDs);
			}
		}
	}

	// Token: 0x060018DD RID: 6365 RVA: 0x0009A5FC File Offset: 0x000987FC
	public void HandleMachineResourceUsed(ResponseMachineResourceUsageUpdate response)
	{
		if (BaseMachine.Map.ContainsKey(response.MachineID))
		{
			ResourceMachine resourceMachine = BaseMachine.Map[response.MachineID] as ResourceMachine;
			if (resourceMachine != null)
			{
				resourceMachine.UpdateUsage(response.Usages);
			}
		}
	}

	// Token: 0x060018DE RID: 6366 RVA: 0x0009A648 File Offset: 0x00098848
	public void HandleMachineCountUpdate(ResponseMachineCountUpdate response)
	{
		if (BaseMachine.Map.ContainsKey(response.MachineID))
		{
			CountingMachine countingMachine = BaseMachine.Map[response.MachineID] as CountingMachine;
			if (countingMachine != null)
			{
				countingMachine.SetCount(response.Count);
			}
		}
		if (this.ComMachines != null)
		{
			ComMachine comMachine = (from x in this.ComMachines
			where x.ID == response.MachineID
			select x).FirstOrDefault<ComMachine>();
			if (comMachine != null)
			{
				comMachine.Count = response.Count;
			}
		}
	}

	// Token: 0x060018DF RID: 6367 RVA: 0x0009A6E7 File Offset: 0x000988E7
	public void HandleMachineCinematic(ResponseMachineCinematic response)
	{
		if (!string.IsNullOrEmpty(response.Name))
		{
			DialogueSlotManager.Show(response.Name, null);
		}
	}

	// Token: 0x060018E0 RID: 6368 RVA: 0x0009A702 File Offset: 0x00098902
	public void HandleMachineDialogue(ResponseMachineDialogue response)
	{
		if (response.DialogueID > 0)
		{
			DialogueSlotManager.Show(response.DialogueID, null, response.SkipCompleteAction, 0);
		}
	}

	// Token: 0x060018E1 RID: 6369 RVA: 0x0009A720 File Offset: 0x00098920
	public void HandleSpectate(ResponseSpectate response)
	{
		SpectateController spectateController = this.spectate;
		if (spectateController == null)
		{
			return;
		}
		spectateController.HandleServerMessage(response);
	}

	// Token: 0x060018E2 RID: 6370 RVA: 0x0009A734 File Offset: 0x00098934
	public void HandleMachineSetCTState(ResponseMachineSetCTState response)
	{
		Dictionary<int, ClientTrigger> map = ClientTrigger.Map;
		if (map.ContainsKey(response.triggerID))
		{
			foreach (ClientTrigger clientTrigger in map.Values)
			{
				if (clientTrigger.ID == response.triggerID)
				{
					clientTrigger.SetState(response.state, 0);
					break;
				}
			}
		}
	}

	// Token: 0x060018E3 RID: 6371 RVA: 0x0009A7B4 File Offset: 0x000989B4
	public static void ShowGuestFeature()
	{
		Confirmation.Show("Login Required!", "This feature cannot be accessed by a guest account. Would you like to create a login for your account now?", delegate(bool b)
		{
			if (b)
			{
				UIAccountCreate.Instance.ShowConvertGuest("", "", false);
			}
		}, false, true, false);
	}

	// Token: 0x060018E4 RID: 6372 RVA: 0x0009A7E7 File Offset: 0x000989E7
	public static void ShowAskGuestToConvert()
	{
		if (!Game.alreadyAskedGuestToConvert)
		{
			Game.alreadyAskedGuestToConvert = true;
			UIAccountCreate.Instance.ShowConvertGuest("Welcome Back!", "You are currently playing as a Guest.\nCreate a login now to protect your progress!", false);
		}
	}

	// Token: 0x060018E5 RID: 6373 RVA: 0x0009A80C File Offset: 0x00098A0C
	private void setupDebug()
	{
		GameObject gameObject = GameObject.Find("ctcnt");
		if (gameObject == null)
		{
			gameObject = new GameObject("ctcnt");
			gameObject.transform.position = new Vector3(-3f, 3f, 10f);
			for (int i = 0; i < 10; i++)
			{
				for (int j = 0; j < 10; j++)
				{
					for (int k = 0; k < 10; k++)
					{
						GameObject gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
						gameObject2.transform.localScale = Vector3.one * 0.5f;
						gameObject2.name = string.Concat(new string[]
						{
							k.ToString(),
							":",
							j.ToString(),
							":",
							i.ToString()
						});
						gameObject2.transform.parent = gameObject.transform;
						gameObject2.transform.localPosition = new Vector3((float)k, (float)j, (float)i);
					}
				}
			}
		}
	}

	// Token: 0x060018E6 RID: 6374 RVA: 0x0009A927 File Offset: 0x00098B27
	private void SendEndTranferRequest()
	{
		this.aec.sendRequest(new RequestEndTranfer());
	}

	// Token: 0x060018E7 RID: 6375 RVA: 0x0009A93C File Offset: 0x00098B3C
	private void sendDebugRequest()
	{
		RequestDebug requestDebug = new RequestDebug();
		requestDebug.floats.Add(UnityEngine.Random.value);
		requestDebug.floats.Add(UnityEngine.Random.value);
		requestDebug.floats.Add(UnityEngine.Random.value);
		this.aec.sendRequest(requestDebug);
	}

	// Token: 0x060018E8 RID: 6376 RVA: 0x0009A98C File Offset: 0x00098B8C
	private void handleDebugResponse(ResponseDebug r)
	{
		if (ResponseDebug.Count++ == 1 || ResponseDebug.Count == 999)
		{
			UnityEngine.Debug.Log(GameTime.realtimeSinceServerStartup);
		}
		GameObject gameObject = GameObject.Find("ctcnt");
		if (gameObject != null)
		{
			Transform transform = gameObject.transform.Find(r.strings[0]);
			if (transform != null)
			{
				Color color = new Color(r.floats[0], r.floats[1], r.floats[2], 1f);
				transform.gameObject.GetComponent<Renderer>().material.color = color;
			}
		}
	}

	// Token: 0x060018E9 RID: 6377 RVA: 0x0009AA3F File Offset: 0x00098C3F
	private void DisableCameraController()
	{
		if (this.camController != null)
		{
			this.camController.enabled = false;
		}
	}

	// Token: 0x060018EA RID: 6378 RVA: 0x0009AA5B File Offset: 0x00098C5B
	private void EnableCameraController()
	{
		if (this.camController != null)
		{
			this.camController.enabled = true;
		}
	}

	// Token: 0x060018EB RID: 6379 RVA: 0x0009AA77 File Offset: 0x00098C77
	public void DisableMovementController()
	{
		this.entities.me.IsMovementDisabled = true;
	}

	// Token: 0x060018EC RID: 6380 RVA: 0x0009AA8A File Offset: 0x00098C8A
	public void EnablePlayerController()
	{
		if (this.entities != null && this.entities.me != null)
		{
			this.entities.me.IsMovementDisabled = false;
		}
	}

	// Token: 0x060018ED RID: 6381 RVA: 0x0009AAB2 File Offset: 0x00098CB2
	private void StartInputDisable()
	{
	}

	// Token: 0x060018EE RID: 6382 RVA: 0x0009AAB4 File Offset: 0x00098CB4
	private void EndInputDisable()
	{
	}

	// Token: 0x060018EF RID: 6383 RVA: 0x0009AAB6 File Offset: 0x00098CB6
	public void OnFullscreenUI(bool fullscreen)
	{
		if (fullscreen)
		{
			this.DisableControls();
			return;
		}
		this.EnableControls();
	}

	// Token: 0x060018F0 RID: 6384 RVA: 0x0009AAC8 File Offset: 0x00098CC8
	private void OnNPCCamActiveUpdated(bool active)
	{
		if (active)
		{
			this.IsUIVisible = true;
			this.DisableControls();
			this.DisableCameraController();
			if (this.entities.me != null && this.entities.me.Target != null)
			{
				this.entities.me.Target.Unhighlight();
				return;
			}
		}
		else
		{
			this.EnableControls();
			this.EnableCameraController();
			if (this.entities.me != null && this.entities.me.Target != null)
			{
				this.entities.me.Target.Highlight(this.entities.me.Target.GetReactionColor(Entities.Instance.me));
			}
		}
	}

	// Token: 0x060018F1 RID: 6385 RVA: 0x0009AB88 File Offset: 0x00098D88
	public void DisableControls()
	{
		this.IsUIVisible = true;
		this.isInputEnabled = false;
		InputManager.DisableInput();
		this.DisableCameraController();
		if (this.entities.me != null && this.entities.me.moveController != null)
		{
			this.entities.me.moveController.Stop();
		}
	}

	// Token: 0x060018F2 RID: 6386 RVA: 0x0009ABE8 File Offset: 0x00098DE8
	public void EnableControls()
	{
		this.isInputEnabled = true;
		InputManager.EnableInput();
		this.EnableCameraController();
	}

	// Token: 0x060018F3 RID: 6387 RVA: 0x0009ABFC File Offset: 0x00098DFC
	public void Ignore(string targetName)
	{
		if (targetName != Entities.Instance.me.name.ToLower())
		{
			SettingsManager.Ignore(targetName);
			Chat.AddMessage(string.Concat(new string[]
			{
				InterfaceColors.Chat.Light_Blue.ToBBCode(),
				"'",
				targetName,
				"'[-]",
				InterfaceColors.Chat.White.ToBBCode(),
				" has been added to the ignore list.[-]"
			}));
		}
	}

	// Token: 0x060018F4 RID: 6388 RVA: 0x0009AC71 File Offset: 0x00098E71
	public void UnIgnore(string targetName)
	{
		SettingsManager.UnIgnore(targetName);
	}

	// Token: 0x060018F5 RID: 6389 RVA: 0x0009AC79 File Offset: 0x00098E79
	private void ClearLocalCache()
	{
		Quests.Clear();
		Items.Clear();
		MergeShops.Clear();
		Shops.Clear();
		ApopMap.ClearApops(true);
		Dungeons.Clear();
		DailyRewards.Clear();
	}

	// Token: 0x060018F6 RID: 6390 RVA: 0x0009ACA0 File Offset: 0x00098EA0
	private void ReloadQuestData()
	{
		List<int> list = (from p in Session.MyPlayerData.CurQuests
		where Quests.Get(p) != null
		select p).ToList<int>();
		list.AddRange(from p in this.areaData.quests
		where Quests.Get(p) != null
		select p);
		this.SendQuestLoadRequest(list.Distinct<int>().ToList<int>());
		Quests.Clear();
		this.UsedMachines.Clear();
		this.UpdateAreaQuest(true);
		Session.MyPlayerData.UpdateTrackedQuest();
	}

	// Token: 0x060018F7 RID: 6391 RVA: 0x0009AD48 File Offset: 0x00098F48
	public void OnApplicationQuit()
	{
	}

	// Token: 0x060018F8 RID: 6392 RVA: 0x0009AD4A File Offset: 0x00098F4A
	private IEnumerator CrossfadeAnimatorLayerWeight(Animator animator, ResponseMachineAnimatorLayerWeight response)
	{
		float elapsedTime = 0f;
		while (elapsedTime <= response.crossfade)
		{
			elapsedTime += Time.deltaTime;
			float num = animator.GetLayerWeight(response.layerID);
			if (num < response.weight)
			{
				num += Time.deltaTime / response.crossfade;
				num = ((num > response.weight) ? response.weight : num);
			}
			else if (num > response.weight)
			{
				num -= Time.deltaTime / response.crossfade;
				num = ((num < response.weight) ? response.weight : num);
			}
			animator.SetLayerWeight(response.layerID, num);
			yield return null;
		}
		yield break;
	}

	// Token: 0x1700032A RID: 810
	// (get) Token: 0x060018F9 RID: 6393 RVA: 0x0009AD60 File Offset: 0x00098F60
	public CellData CellData
	{
		get
		{
			return this.areaData.cellMap[this.areaData.currentCellID];
		}
	}

	// Token: 0x060018FA RID: 6394 RVA: 0x0009AD7D File Offset: 0x00098F7D
	public void NamePlateButtonToggle()
	{
		if (!Session.MyPlayerData.devMode)
		{
			Session.MyPlayerData.devMode = true;
			return;
		}
		Session.MyPlayerData.devMode = false;
	}

	// Token: 0x060018FB RID: 6395 RVA: 0x0009ADA2 File Offset: 0x00098FA2
	public void ToggleCheat()
	{
		if (AdamTools.HasAccess())
		{
			if (this.adamTools == null)
			{
				this.adamTools = base.gameObject.AddComponent<AdamTools>();
			}
			this.adamTools.CheatsOn();
		}
	}

	// Token: 0x060018FC RID: 6396 RVA: 0x0009ADD8 File Offset: 0x00098FD8
	public bool IsDragging()
	{
		IDraggable draggable = this.CurrentInteractable as IDraggable;
		if (draggable != null && draggable.IsDraggable(this.currentInteractablePress1))
		{
			return true;
		}
		Game.InteractableRaycastResult interactableFromRaycast = this.GetInteractableFromRaycast(Input.mousePosition);
		draggable = (interactableFromRaycast.HitInteractable as IDraggable);
		return draggable != null && draggable.IsDraggable(interactableFromRaycast);
	}

	// Token: 0x060018FD RID: 6397 RVA: 0x0009AE30 File Offset: 0x00099030
	public bool IsInteracting()
	{
		Game.InteractableRaycastResult interactableFromRaycast = this.GetInteractableFromRaycast(Input.mousePosition);
		return interactableFromRaycast.HitInteractable != null && interactableFromRaycast.HitInteractable.IsInteractable(interactableFromRaycast);
	}

	// Token: 0x060018FE RID: 6398 RVA: 0x0009AE68 File Offset: 0x00099068
	public bool IsUnderwater(Transform tfrm, out Collider col)
	{
		foreach (Collider collider in this.waterBodies)
		{
			if (!(collider == null) && collider.bounds.Contains(tfrm.position))
			{
				col = collider;
				return true;
			}
		}
		col = null;
		return false;
	}

	// Token: 0x060018FF RID: 6399 RVA: 0x0009AEE0 File Offset: 0x000990E0
	public NPC SpawnLocalPreviewNPC(ComEntity comEntity)
	{
		if (!this.isReady || this.entitiesGO == null)
		{
			return null;
		}
		comEntity.ID = Game.nextLocalPreviewNpcID--;
		NPC npc = new NPC(comEntity);
		this.entities.AddNpc(npc);
		npc.Init(this.entitiesGO.transform, null, this.cam);
		npc.Load();
		return npc;
	}

	// Token: 0x06001900 RID: 6400 RVA: 0x0009AF4A File Offset: 0x0009914A
	public void RemoveLocalPreviewNPC(NPC npc)
	{
		if (npc != null && npc.ID < 0)
		{
			this.entities.RemoveNpcById(npc.ID);
		}
	}

	// Token: 0x1400004D RID: 77
	// (add) Token: 0x06001901 RID: 6401 RVA: 0x0009AF6C File Offset: 0x0009916C
	// (remove) Token: 0x06001902 RID: 6402 RVA: 0x0009AFA4 File Offset: 0x000991A4
	public event Action QuestLoaded;

	// Token: 0x1400004E RID: 78
	// (add) Token: 0x06001903 RID: 6403 RVA: 0x0009AFDC File Offset: 0x000991DC
	// (remove) Token: 0x06001904 RID: 6404 RVA: 0x0009B014 File Offset: 0x00099214
	public event Action<Shop, string> ShopLoaded;

	// Token: 0x1400004F RID: 79
	// (add) Token: 0x06001905 RID: 6405 RVA: 0x0009B04C File Offset: 0x0009924C
	// (remove) Token: 0x06001906 RID: 6406 RVA: 0x0009B084 File Offset: 0x00099284
	public event Action<MergeShop, string> MergeShopLoaded;

	// Token: 0x14000050 RID: 80
	// (add) Token: 0x06001907 RID: 6407 RVA: 0x0009B0BC File Offset: 0x000992BC
	// (remove) Token: 0x06001908 RID: 6408 RVA: 0x0009B0F4 File Offset: 0x000992F4
	public event Action<List<LootBoxRewardItem>, int> ReceivedLoot;

	// Token: 0x14000051 RID: 81
	// (add) Token: 0x06001909 RID: 6409 RVA: 0x0009B12C File Offset: 0x0009932C
	// (remove) Token: 0x0600190A RID: 6410 RVA: 0x0009B164 File Offset: 0x00099364
	public event Action<ResponseChat> ChatReceived;

	// Token: 0x14000052 RID: 82
	// (add) Token: 0x0600190B RID: 6411 RVA: 0x0009B19C File Offset: 0x0009939C
	// (remove) Token: 0x0600190C RID: 6412 RVA: 0x0009B1D4 File Offset: 0x000993D4
	public event Action<bool> AdWatchRewardReceived;

	// Token: 0x14000053 RID: 83
	// (add) Token: 0x0600190D RID: 6413 RVA: 0x0009B20C File Offset: 0x0009940C
	// (remove) Token: 0x0600190E RID: 6414 RVA: 0x0009B244 File Offset: 0x00099444
	public event Action MatchStateUpdated;

	// Token: 0x0600190F RID: 6415 RVA: 0x0009B27C File Offset: 0x0009947C
	public void Login()
	{
		UnityEngine.Debug.Log("Game.Login()");
		RequestLogin requestLogin = new RequestLogin();
		requestLogin.id = Session.Account.SelectedCharacter.ID;
		requestLogin.token = Session.Account.strToken;
		Session.LoginStopwatch = Stopwatch.StartNew();
		this.aec.sendRequest(requestLogin);
	}

	// Token: 0x06001910 RID: 6416 RVA: 0x0009B2D4 File Offset: 0x000994D4
	private void onDisconnect(string message)
	{
		UnityEngine.Debug.Log("Game.onDisconnect()");
		base.BackToLogin();
		if (Session.pendingGoto == null)
		{
			MessageBox.Show("Error", message, null);
		}
	}

	// Token: 0x06001911 RID: 6417 RVA: 0x0009B2FC File Offset: 0x000994FC
	public void OnReceiveResponse(Response response)
	{
		if (Game.IngoreResponses)
		{
			return;
		}
		UnityEngine.Debug.Log("GameAEC - OnResponseReceived: " + response.ToString());
		string str = "Response  ";
		Com.Type type = (Com.Type)response.type;
		UnityEngine.Debug.Log(str + type.ToString() + ":" + response.cmd.ToString());
		switch (response.type)
		{
		case 1:
		{
			ResponseMovement responseMovement = (ResponseMovement)response;
			Player playerById = this.entities.GetPlayerById(responseMovement.PlayerID);
			if (playerById != null && playerById != this.entities.me && playerById.moveController != null)
			{
				(playerById.moveController as RemoteMovementController).UpdateRemote(responseMovement, playerById);
				playerById.position = new Vector3(responseMovement.posX, responseMovement.posY, responseMovement.posZ);
				playerById.rotation = Quaternion.Euler(0f, responseMovement.rotY, 0f);
				return;
			}
			return;
		}
		case 2:
			if (response.cmd == 1)
			{
				ResponseMovePath responseMovePath = (ResponseMovePath)response;
				NPC npcById = this.entities.GetNpcById(responseMovePath.ID);
				if (npcById != null)
				{
					npcById.Move(responseMovePath.Path, responseMovePath.PathingType, responseMovePath.Speed, responseMovePath.StartTS, responseMovePath.Animations, responseMovePath.UseRotation, (float)responseMovePath.RotationY, responseMovePath.SequentialAnimations);
					return;
				}
				return;
			}
			else if (response.cmd == 2)
			{
				ResponsePathSpeed responsePathSpeed = (ResponsePathSpeed)response;
				NPC npcById2 = this.entities.GetNpcById(responsePathSpeed.ID);
				if (npcById2 != null && npcById2.moveController != null)
				{
					(npcById2.moveController as NPCMovementController).SetMoveSpeed(responsePathSpeed.Speed);
					return;
				}
				return;
			}
			else if (response.cmd == 3)
			{
				ResponsePathStop responsePathStop = (ResponsePathStop)response;
				NPC npcById3 = this.entities.GetNpcById(responsePathStop.ID);
				if (npcById3 != null && npcById3.moveController != null)
				{
					(npcById3.moveController as NPCMovementController).Stop();
					return;
				}
				return;
			}
			else
			{
				if (response.cmd != 4)
				{
					return;
				}
				ResponseStopSync responseStopSync = (ResponseStopSync)response;
				NPC npcById4 = this.entities.GetNpcById(responseStopSync.entityId);
				if (npcById4 != null && npcById4.moveController != null)
				{
					NPCMovementController npcmovementController = (NPCMovementController)npcById4.moveController;
					npcmovementController.Stop();
					Vector3 position = new Vector3(responseStopSync.posX, responseStopSync.posY, responseStopSync.posZ);
					npcmovementController.SyncPosition(position, responseStopSync.rotY);
					return;
				}
				return;
			}
			break;
		case 3:
		{
			ResponseLogin responseLogin = (ResponseLogin)response;
			if (responseLogin.status == 0)
			{
				UnityEngine.Debug.Log("Socketserver token authentication failure");
				MessageBox.Show("Error", responseLogin.message, null);
				base.BackToLogin();
				return;
			}
			UnityEngine.Debug.Log("Logged in with ID " + Session.MyPlayerData.ID.ToString());
			Session.LoginStopwatch.Stop();
			GameTime.Init(responseLogin.Server, responseLogin.Login);
			Session.MyPlayerData.UserID = responseLogin.UserID;
			Session.MyPlayerData.ID = responseLogin.ID;
			Session.MyPlayerData.LoadedBanks.Clear();
			Session.MyPlayerData.LoadedBanks.Add(0);
			Session.MyPlayerData.SetAllItems(responseLogin.items);
			Session.MyPlayerData.merges = ((responseLogin.merges != null) ? responseLogin.merges : new List<Merge>());
			Session.MyPlayerData.charClasses = ((responseLogin.charClasses != null) ? responseLogin.charClasses : new List<CharClass>());
			Session.MyPlayerData.CurQuests = ((responseLogin.Quests != null) ? responseLogin.Quests : new List<int>());
			Session.MyPlayerData.CurQuestObjectives = ((responseLogin.QuestObjectives != null) ? responseLogin.QuestObjectives : new Dictionary<int, int>());
			Session.MyPlayerData.QuestStrings = ((responseLogin.QuestStrings != null) ? responseLogin.QuestStrings : new Dictionary<int, QuestString>());
			Session.MyPlayerData.QuestChains = ((responseLogin.QuestChains != null) ? responseLogin.QuestChains : new Dictionary<int, int>());
			Session.MyPlayerData.AccessLevel = responseLogin.AccessLevel;
			Session.MyPlayerData.BitFields = responseLogin.BitFields;
			Session.MyPlayerData.Gold = responseLogin.Gold;
			Session.MyPlayerData.MC = responseLogin.MC;
			Session.MyPlayerData.SetXP(responseLogin.XP, responseLogin.XPToLevel);
			Session.MyPlayerData.LevelCap = responseLogin.LevelCap;
			Session.MyPlayerData.EndGame = responseLogin.EndGame;
			Session.MyPlayerData.BankVaultCount = responseLogin.BankVault;
			Session.MyPlayerData.BankVaultCost = responseLogin.BankVaultCost;
			Session.MyPlayerData.RewardIndex = responseLogin.RewardIndex;
			Session.MyPlayerData.RewardDate = responseLogin.RewardDate;
			Session.MyPlayerData.ProductOffers = ((responseLogin.productOffers != null) ? responseLogin.productOffers : new Dictionary<ProductID, ProductOffer>());
			UINews.NewsID = responseLogin.NewsApopID;
			UINews.NewsState = (NewsState)responseLogin.NewsApopState;
			UINews.NewsVersion = responseLogin.NewsApopVersion;
			UINews.NewsCooldown = responseLogin.NewsApopCooldown;
			Session.MyPlayerData.MOTD = responseLogin.MOTD;
			Session.MyPlayerData.LatencyNotifyThreshold = responseLogin.LatencyNotifyThreshold;
			Session.MyPlayerData.LatencyDisconnectThreshold = responseLogin.LatencyDisconnectThreshold;
			Session.MyPlayerData.SetGameParams(responseLogin.GameParams);
			Products.ProductPackages = responseLogin.ProductPackages;
			Session.MyPlayerData.tradeSkillXP = responseLogin.tradeSkillXP;
			Session.MyPlayerData.tradeSkillXPToLevel = responseLogin.tradeSkillXPToLevel;
			HousingManager.Instance.Init(responseLogin.HousingInit);
			Session.MyPlayerData.InertRuneItemID = responseLogin.InertRuneItemID;
			Session.MyPlayerData.InfusedRuneItemID = responseLogin.InfusedRuneItemID;
			Session.MyPlayerData.CapstoneItemID = responseLogin.CapstoneItemID;
			Session.MyPlayerData.InfusedCapstoneItemID = responseLogin.InfusedCapstoneItemID;
			Session.MyPlayerData.InertRunesPerDaily = responseLogin.InertRunesPerDaily;
			Session.MyPlayerData.TimesInfusableDefault = responseLogin.TimesInfusableDefault;
			Session.MyPlayerData.CapstonesPerLevelUp = responseLogin.CapstonesPerLevelUp;
			Session.MyPlayerData.InfusedCapstonesPerLevelUp = responseLogin.InfusedCapstonesPerLevelUp;
			Session.MyPlayerData.BagSpacePurchaseInfo = responseLogin.BagSpacePurchaseSettings;
			Session.MyPlayerData.PurchasedBagSlots = responseLogin.PurchasedBagSlots;
			Session.MyPlayerData.PromoItem35kDC = responseLogin.PromoItem35kDC;
			Session.MyPlayerData.ActionBars = responseLogin.ActionBars;
			Session.MyPlayerData.mailSetting = responseLogin.mailSetting;
			Session.MyPlayerData.FartMode = responseLogin.FartMode;
			Session.MyPlayerData.FriendsListCap = ((responseLogin.FriendsListCap > 0) ? responseLogin.FriendsListCap : 80);
			Badges.Init(responseLogin.Badges, responseLogin.BadgeTitleCategories);
			Session.MyPlayerData.combatClassList = (from p in responseLogin.classes
			orderby p.SortOrder
			select p).ToList<CombatClass>();
			foreach (CombatClass combatClass in responseLogin.classes)
			{
				Items.Add(combatClass.RewardItems);
				Badges.Add(combatClass.RewardBadges);
			}
			Items.Add(responseLogin.tokens);
			Items.Add(responseLogin.resources);
			SoundTracks.Instance.Set(responseLogin.soundTracks);
			this.SyncIgnore();
			Sheathing.Instance.SendSheathingRequest(SettingsManager.AutoSheatheWeapons);
			UnityEngine.Debug.Log("Logged in with ID " + Session.MyPlayerData.ID.ToString());
			return;
		}
		case 4:
		{
			ResponseChat obj = (ResponseChat)response;
			if (this.ChatReceived != null)
			{
				this.ChatReceived(obj);
				return;
			}
			return;
		}
		case 5:
		case 13:
		case 14:
		case 23:
		case 24:
		case 30:
		case 33:
		case 38:
		case 44:
		case 49:
			return;
		case 6:
			if (response.cmd == 2)
			{
				ResponseChannelAdd responseChannelAdd = (ResponseChannelAdd)response;
				ChannelManager.Instance.CreateChannel(responseChannelAdd.channelID, responseChannelAdd.channelType);
				return;
			}
			if (response.cmd == 3)
			{
				ResponseChannelRemove responseChannelRemove = (ResponseChannelRemove)response;
				ChannelManager.Instance.DestroyChannel(responseChannelRemove.channelID);
				return;
			}
			return;
		case 7:
			UnityEngine.Debug.Log(response.cmd.ToString() + " " + 1.ToString());
			if (response.cmd == 1)
			{
				ResponseAreaJoin responseAreaJoin = response as ResponseAreaJoin;
				UnityEngine.Debug.Log("Handling AreaJoin > " + responseAreaJoin.areadata.name);
				this.entities.ClearEntitiesExceptMe();
				this.field.Reset();
				ComAreaData areadata = responseAreaJoin.areadata;
				this.areaData = new AreaData(areadata);
				Player me = this.entities.me;
				if (me != null)
				{
					me.CheckPvpState();
				}
				Wars.Clear();
				Wars.Set(responseAreaJoin.wars);
				if (this.uigame != null)
				{
					this.uigame.voteKick.TurnOff();
				}
				this.OnShowSagaQuest = null;
				if (DialogueSlotManager.Instance != null && DialogueSlotManager.Instance.Inprogress)
				{
					DialogueSlotManager.Close(true);
					return;
				}
				return;
			}
			else
			{
				if (response.cmd == 2)
				{
					ResponseAreaRemove responseAreaRemove = (ResponseAreaRemove)response;
					this.entities.RemovePlayerById(responseAreaRemove.entityID);
					return;
				}
				if (response.cmd == 3)
				{
					Session.MyPlayerData.SetAreaList(((ResponseAreaList)response).areas, ((ResponseAreaList)response).regions);
					return;
				}
				if (response.cmd == 5)
				{
					this.areaData.MatchState = ((ResponseAreaMatchState)response).MatchState;
					Action matchStateUpdated = Game.Instance.MatchStateUpdated;
					if (matchStateUpdated == null)
					{
						return;
					}
					matchStateUpdated();
					return;
				}
				else
				{
					if (response.cmd == 4)
					{
						Wars.Set(((ResponseWarSync)response).wars);
						return;
					}
					if (response.cmd == 7)
					{
						ResponseDynamicScale responseDynamicScale = (ResponseDynamicScale)response;
						if (responseDynamicScale.AreaID != Game.CurrentAreaID || Entities.Instance.NpcList.Count == 0)
						{
							return;
						}
						if (responseDynamicScale.OnAggro)
						{
							int entityID = responseDynamicScale.EntityID;
							int dynamicPlayerCount = responseDynamicScale.DynamicPlayerCount;
							NPC npcById5 = Entities.Instance.GetNpcById(entityID);
							if (npcById5 != null)
							{
								npcById5.HotBuildStats(GameCurves.GetDynamicScaleMultiplier(dynamicPlayerCount, this.areaData.maxusers, this.areaData.isLegacyDynamicScaling, this.areaData.dynamicScalingAmount, this.areaData.bossDynScalingAmount, npcById5.isBoss));
								npcById5.DynamicPlayerCount = dynamicPlayerCount;
								return;
							}
							return;
						}
						else
						{
							int dynamicPlayerCount2 = responseDynamicScale.DynamicPlayerCount;
							using (IEnumerator<NPC> enumerator2 = (from npc in Entities.Instance.NpcList
							where npc.IsDynamicScaling
							select npc).GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									NPC npc4 = enumerator2.Current;
									if (npc4.serverState != Entity.State.InCombat || (npc4.serverState == Entity.State.InCombat && dynamicPlayerCount2 < npc4.DynamicPlayerCount))
									{
										npc4.HotBuildStats(GameCurves.GetDynamicScaleMultiplier(dynamicPlayerCount2, this.areaData.maxusers, this.areaData.isLegacyDynamicScaling, this.areaData.dynamicScalingAmount, this.areaData.bossDynScalingAmount, npc4.isBoss));
										npc4.DynamicPlayerCount = dynamicPlayerCount2;
									}
								}
								return;
							}
						}
					}
					if (response.cmd == 8)
					{
						this.uigame.speedrunTimer.root.SetActive(true);
						this.uigame.speedrunTimer.Init("Race to the Finish", 0f, false);
						return;
					}
					if (response.cmd == 9)
					{
						this.uigame.speedrunTimer.Pause();
						return;
					}
					return;
				}
			}
			break;
		case 8:
			switch (response.cmd)
			{
			case 1:
			{
				ResponseCellJoin responseCellJoin = (ResponseCellJoin)response;
				this.AreaData.currentCellID = responseCellJoin.cellID;
				this.AreaData.NpcSpawnInfos = responseCellJoin.NpcSpawnInfos;
				this.AreaData.areaFlags = responseCellJoin.areaFlags;
				this.AreaData.cellTimerDescription = responseCellJoin.timerDescription;
				this.AreaData.cellTimerDuration = responseCellJoin.timerDuration - (GameTime.realtimeSinceServerStartup - responseCellJoin.timerTimeStamp);
				this.AreaData.isCellTimerPaused = responseCellJoin.isTimerPaused;
				this.AreaData.SoundTrackID = responseCellJoin.soundTrackID;
				this.AreaData.spawnMetas = ((responseCellJoin.spawnMetas == null) ? new List<ComSpawnMeta>() : responseCellJoin.spawnMetas);
				this.AreaData.npcPathNodes = new Dictionary<GameObject, int>();
				this.AreaData.mapEntityPlayerSpawners = (from x in responseCellJoin.mapEntities
				where x.Type == MapEntityTypes.PlayerSpawner
				select x).ToList<ComMapEntity>();
				this.AreaData.mapEntityTransferPads = (from x in responseCellJoin.mapEntities
				where x.Type == MapEntityTypes.TransferPad
				select x).ToList<ComMapEntity>();
				this.AreaData.mapEntityMachines = (from x in responseCellJoin.mapEntities
				where x.Type == MapEntityTypes.Machine
				select x).ToList<ComMapEntity>();
				this.AreaData.NpcSfxGreetings = responseCellJoin.NpcSfxGreetings;
				this.AreaData.NpcSfxFarewells = responseCellJoin.NpcSfxFarewells;
				this.AreaData.LiveEventPlayers = responseCellJoin.LiveEventPlayers;
				this.AreaData.LiveEventData = responseCellJoin.LiveEventData;
				this.ComMachines = responseCellJoin.machines;
				this.ComMachineListeners = responseCellJoin.listeners;
				this.ComLootBags = responseCellJoin.lootBags;
				this.LocatorTransfers = responseCellJoin.LocatorTransfers;
				UnityEngine.Debug.Log("Handling ResponseCellJoin with cell ID " + responseCellJoin.cellID.ToString());
				NPCAssetPreloader.Preload(responseCellJoin.areaID, responseCellJoin.preloadAssets);
				foreach (ComEntity comEntity in responseCellJoin.entities)
				{
					if (comEntity.type == Entity.Type.NPC)
					{
						NPC npc2 = new NPC(comEntity);
						this.entities.AddNpc(npc2);
					}
					else
					{
						UnityEngine.Debug.Log("User in area with ID : " + comEntity.ID.ToString());
						Player player = this.entities.GetPlayerById(comEntity.ID);
						if (player == null)
						{
							player = new Player(comEntity);
							bool isMe = comEntity.ID == Session.MyPlayerData.ID;
							this.entities.AddPlayer(player, isMe);
						}
						else
						{
							player.InterruptKeyframeSpell();
							player.CastCancel();
							player.ComSync(comEntity);
						}
						player.setSpawnPosRot(new Vector3(comEntity.posX, comEntity.posY, comEntity.posZ), comEntity.rotY);
					}
				}
				Scoreboard.Start(responseCellJoin.scoreTarget, responseCellJoin.teamScores);
				this.CellJoin();
				return;
			}
			case 2:
			{
				ResponseCellAdd responseCellAdd = (ResponseCellAdd)response;
				if (responseCellAdd.cellID != this.areaData.currentCellID)
				{
					return;
				}
				UnityEngine.Debug.Log("Cell Add >> Incoming ID: " + responseCellAdd.entity.ID.ToString());
				ComEntity entity = responseCellAdd.entity;
				Player player2 = this.entities.GetPlayerById(entity.ID);
				if (player2 != null)
				{
					return;
				}
				player2 = new Player(responseCellAdd.entity);
				this.entities.AddPlayer(player2, false);
				player2.setSpawnPosRot(new Vector3(entity.posX, entity.posY, entity.posZ), entity.rotY);
				if (this.isReady)
				{
					GameObject gameObject = new GameObject("playerWrapper" + entity.ID.ToString());
					gameObject.transform.parent = this.baseTF.Find("entitiesGO").transform;
					gameObject.layer = Layers.OTHER_PLAYERS;
					gameObject.transform.SetPositionAndRotation(player2.spawnPostion, player2.spawnRotation);
					player2.SetWrapper(gameObject);
					player2.SetCamera(this.cam);
					player2.BuildController();
					player2.BuildNamePlate();
					return;
				}
				return;
			}
			case 3:
			{
				ResponseCellRemove responseCellRemove = (ResponseCellRemove)response;
				this.entities.RemovePlayerById(responseCellRemove.entityID);
				return;
			}
			case 4:
			{
				ResponseCellTeleport responseCellTeleport = (ResponseCellTeleport)response;
				Entity entity2 = this.entities.GetEntity(responseCellTeleport.entityType, responseCellTeleport.entityId);
				if (entity2 == null)
				{
					return;
				}
				entity2.Teleport(responseCellTeleport.posX, responseCellTeleport.posY, responseCellTeleport.posZ, responseCellTeleport.rotY);
				if (entity2.isMe)
				{
					this.SendEndTranferRequest();
					return;
				}
				return;
			}
			case 5:
				Scoreboard.UpdateTeamScore((response as ResponseScoreSync).teamScores);
				return;
			case 6:
			{
				ResponseSoundTrackUpdate responseSoundTrackUpdate = response as ResponseSoundTrackUpdate;
				base.StartCoroutine(SoundTracks.Instance.Play(responseSoundTrackUpdate.soundTrackID, false));
				this.AreaData.SoundTrackID = responseSoundTrackUpdate.soundTrackID;
				return;
			}
			case 7:
				this.uigame.cellTimer.Pause();
				return;
			case 8:
			{
				ResponseCellTimerStart responseCellTimerStart = response as ResponseCellTimerStart;
				this.uigame.cellTimer.Init(responseCellTimerStart.description, responseCellTimerStart.time, false);
				return;
			}
			case 9:
				this.uigame.cellTimer.Stop();
				return;
			case 10:
				this.uigame.cellTimer.Unpause();
				return;
			default:
				return;
			}
			break;
		case 9:
			break;
		case 10:
			if (response.cmd == 1)
			{
				ResponseItemEquip responseItemEquip = (ResponseItemEquip)response;
				Session.MyPlayerData.EquipItem(responseItemEquip.CharItemID, responseItemEquip.EquipID);
				return;
			}
			if (response.cmd == 2)
			{
				ResponseItemUnequip responseItemUnequip = (ResponseItemUnequip)response;
				Session.MyPlayerData.UnequipItem(responseItemUnequip.CharItemID);
				return;
			}
			if (response.cmd == 4)
			{
				ResponseItemRemove responseItemRemove = (ResponseItemRemove)response;
				Session.MyPlayerData.RemoveItem(responseItemRemove.CharItemID, responseItemRemove.BankID);
				return;
			}
			if (response.cmd == 5)
			{
				ResponseItemAdd responseItemAdd = (ResponseItemAdd)response;
				Session.MyPlayerData.AddItem(responseItemAdd.Item);
				responseItemAdd.Item.IsNew = true;
				return;
			}
			if (response.cmd == 3)
			{
				ResponseItemUpdate responseItemUpdate = (ResponseItemUpdate)response;
				Session.MyPlayerData.UpdateItem(responseItemUpdate.CharItemID, responseItemUpdate.Quantity, responseItemUpdate.BankID);
				return;
			}
			if (response.cmd == 9)
			{
				ResponseOpenLootBox responseOpenLootBox = (ResponseOpenLootBox)response;
				Session.MyPlayerData.UpdateMC(responseOpenLootBox.MCTotal);
				if (this.ReceivedLoot != null)
				{
					this.ReceivedLoot(responseOpenLootBox.Items, responseOpenLootBox.MC);
					return;
				}
				return;
			}
			else
			{
				if (response.cmd == 10)
				{
					ResponseItemDailyReward responseItemDailyReward = (ResponseItemDailyReward)response;
					Session.MyPlayerData.UpdateDailyReward(responseItemDailyReward.Day, responseItemDailyReward.Date, responseItemDailyReward.ItemID);
					return;
				}
				if (response.cmd == 7)
				{
					using (List<Item>.Enumerator enumerator4 = ((ResponseItemLoad)response).Items.GetEnumerator())
					{
						while (enumerator4.MoveNext())
						{
							Item item = enumerator4.Current;
							Items.Add(item);
						}
						return;
					}
				}
				if (response.cmd == 18)
				{
					ResponseItemInvReload responseItemInvReload = (ResponseItemInvReload)response;
					Session.MyPlayerData.SetAllItems(responseItemInvReload.InvItems);
					Session.MyPlayerData.ReloadInventory();
					return;
				}
				if (response.cmd == 15)
				{
					ResponseItemLog responseItemLog = response as ResponseItemLog;
					if (responseItemLog != null)
					{
						Chat.AddMessage(string.Concat(new string[]
						{
							InterfaceColors.Chat.Dark_White.ToBBCode(),
							responseItemLog.start,
							responseItemLog.count.ToString(),
							"x[-] ",
							InterfaceColors.Chat.White.ToBBCode(),
							"[[-][",
							Item.GetChatRarityColor(responseItemLog.rarity),
							"]",
							responseItemLog.name,
							"[-]",
							InterfaceColors.Chat.White.ToBBCode(),
							"][-]",
							InterfaceColors.Chat.Dark_White.ToBBCode(),
							responseItemLog.end,
							"[-]"
						}));
						return;
					}
					return;
				}
				else
				{
					if (response.cmd == 16)
					{
						ResponseInfusion responseInfusion = (ResponseInfusion)response;
						Session.MyPlayerData.InfuseConfirmation(responseInfusion.cItem);
						Notification.ShowText("Infusion Successful!", 3f);
						return;
					}
					if (response.cmd == 17)
					{
						ResponseExtract responseExtract = (ResponseExtract)response;
						Session.MyPlayerData.ExtractConfirmation(responseExtract.cItem);
						Notification.ShowText("Extraction Successful!", 3f);
						return;
					}
					if (response.cmd == 20)
					{
						ResponseItemModifierReroll responseItemModifierReroll = (ResponseItemModifierReroll)response;
						Session.MyPlayerData.ItemRerollResponse(responseItemModifierReroll.modifier);
						Notification.ShowText("Reroll Successful", 3f);
						return;
					}
					if (response.cmd == 22)
					{
						ResponseItemModifierRerollConfirm responseItemModifierRerollConfirm = (ResponseItemModifierRerollConfirm)response;
						Session.MyPlayerData.ItemModifierRerollConfirmation(responseItemModifierRerollConfirm.CItem);
						return;
					}
					return;
				}
			}
			break;
		case 11:
			this.HandleResponseTrade(response);
			return;
		case 12:
			switch (response.cmd)
			{
			case 4:
				this.combat.HandleCombatSpell((ResponseCombatSpell)response);
				return;
			case 5:
				this.combat.HandleCombatEffectPulse((ResponseCombatEffectPulse)response);
				return;
			case 6:
			case 7:
			case 9:
				return;
			case 8:
				this.combat.HandleMachineSpell((ResponseMachineSpell)response);
				return;
			case 10:
				this.combat.HandleResetSpellCD((ResponseResetCD)response);
				return;
			case 11:
				this.combat.HandleAuraUpdate((ResponseAuraUpdate)response);
				return;
			default:
				return;
			}
			break;
		case 15:
			this.HandleResponseQuest(response);
			return;
		case 16:
			if (response.cmd == 1)
			{
				ResponseLootAdd responseLootAdd = (ResponseLootAdd)response;
				this.AddLoot(responseLootAdd.Loot);
				return;
			}
			if (response.cmd == 2)
			{
				ResponseLootRemoveItem responseLootRemoveItem = (ResponseLootRemoveItem)response;
				LootBags.RemoveItem(responseLootRemoveItem.LootBagID, responseLootRemoveItem.LootItemID, responseLootRemoveItem.ItemID);
				return;
			}
			return;
		case 17:
			if (response.cmd == 1)
			{
				ResponseEntityAddGoldXP responseEntityAddGoldXP = (ResponseEntityAddGoldXP)response;
				if (this.entities.me.wrapper != null)
				{
					CombatPopup.PlayGoldXPPopups(this.entities.me.wrapper.transform.position, responseEntityAddGoldXP.dGold, responseEntityAddGoldXP.dXP, responseEntityAddGoldXP.dClassXP);
				}
				Session.MyPlayerData.UpdateGold(responseEntityAddGoldXP.fGold);
				Session.MyPlayerData.UpdateXP(responseEntityAddGoldXP.fXP);
				Session.MyPlayerData.UpdateClassXP(responseEntityAddGoldXP.classID, responseEntityAddGoldXP.fClassXP);
				return;
			}
			if (response.cmd == 32)
			{
				ResponseGloryXpUpdate responseGloryXpUpdate = (ResponseGloryXpUpdate)response;
				Session.MyPlayerData.UpdateGloryXP(responseGloryXpUpdate.ClassID, responseGloryXpUpdate.GloryXP);
				return;
			}
			if (response.cmd == 2)
			{
				ResponseEntityLevelUp responseEntityLevelUp = (ResponseEntityLevelUp)response;
				switch (responseEntityLevelUp.EntityType)
				{
				case 0:
					return;
				case 1:
				{
					Entity playerById2 = this.entities.GetPlayerById(responseEntityLevelUp.EntityID);
					playerById2.SetLevel(responseEntityLevelUp.Level, responseEntityLevelUp.ScaledLevel, responseEntityLevelUp.ExpectedStat);
					playerById2.ShowLevelUpParticles();
					AudioManager.PlaySfx(new AudioClipSettings("SFX_2SecondLevelUp", AudioClipSettings.CombatSfxType(playerById2.isMe), 0f, null, playerById2.wrapper.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
					if (!playerById2.isMe)
					{
						return;
					}
					GameAnalytics.NewProgressionEvent(GAProgressionStatus.Complete, "Level", responseEntityLevelUp.Level);
					if (responseEntityLevelUp.Level == 8)
					{
						base.StartCoroutine(this.ReportAdvertizerInstallAttribution());
					}
					playerById2.ShowLevelUp();
					Session.MyPlayerData.SetXP(responseEntityLevelUp.XP, responseEntityLevelUp.XPToLevel);
					if (Session.IsGuest && (responseEntityLevelUp.Level == 3 || responseEntityLevelUp.Level == 7))
					{
						UIAccountCreate.Instance.ShowConvertGuest("Congrats!", "You just leveled up\nCreate a login now to protect your progress!", true);
						return;
					}
					return;
				}
				case 2:
					this.entities.GetNpcById(responseEntityLevelUp.EntityID).SetLevel(responseEntityLevelUp.Level, responseEntityLevelUp.Level, responseEntityLevelUp.ExpectedStat);
					return;
				default:
					return;
				}
			}
			else if (response.cmd == 21)
			{
				ResponseEntityRankUp responseEntityRankUp = (ResponseEntityRankUp)response;
				Entity playerById3 = this.entities.GetPlayerById(responseEntityRankUp.EntityID);
				playerById3.SetClassXPAndTotalClassRank(responseEntityRankUp.ClassXP, responseEntityRankUp.TotalClassRank);
				playerById3.ShowRankUpParticles();
				AudioManager.PlaySfx(new AudioClipSettings("sfx_engine_powerhit", AudioClipSettings.CombatSfxType(playerById3.isMe), 0f, null, playerById3.wrapper.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
				if (playerById3.isMe)
				{
					playerById3.ShowRankUp();
					Session.MyPlayerData.UpdateClassXP(responseEntityRankUp.ClassID, responseEntityRankUp.ClassXP);
					Session.MyPlayerData.OnClassRankUpdated(responseEntityRankUp.ClassID);
					return;
				}
				return;
			}
			else
			{
				if (response.cmd == 3)
				{
					ComEntityUpdate entityUpdate = ((ResponseEntityUpdate)response).entityUpdate;
					Entity entity3 = this.entities.GetEntity(entityUpdate.entityType, entityUpdate.entityID);
					if (entity3 != null)
					{
						entity3.UpdateServerEffects(entityUpdate);
					}
					this.combat.HandleEntityUpdate(entityUpdate, true, true, Entity.EffectsToApply.All);
					return;
				}
				if (response.cmd == 4)
				{
					ComEntity entity4 = ((ResponsePlayerRespawn)response).entity;
					UnityEngine.Debug.Log("HandlePlayerRespawn > " + entity4.name);
					Player playerById4 = this.entities.GetPlayerById(entity4.ID);
					if (playerById4 == null)
					{
						return;
					}
					playerById4.Respawn(entity4);
					return;
				}
				else
				{
					if (response.cmd == 34)
					{
						this.HandleSpectate((ResponseSpectate)response);
						return;
					}
					if (response.cmd == 6)
					{
						ResponseEntityClass responseEntityClass = (ResponseEntityClass)response;
						this.combat.SetSkills(responseEntityClass.Spells);
						return;
					}
					if (response.cmd == 7)
					{
						ResponseMCUpdate responseMCUpdate = (ResponseMCUpdate)response;
						Session.MyPlayerData.UpdateMC(responseMCUpdate.MC);
						return;
					}
					if (response.cmd == 8)
					{
						ResponseGoldUpdate responseGoldUpdate = (ResponseGoldUpdate)response;
						Session.MyPlayerData.UpdateGold(responseGoldUpdate.Gold);
						return;
					}
					if (response.cmd == 9)
					{
						ResponseBitFlagUpdate responseBitFlagUpdate = (ResponseBitFlagUpdate)response;
						Session.MyPlayerData.SetBitFlag(responseBitFlagUpdate.Badge.BitFlagName, (byte)responseBitFlagUpdate.Badge.BitFlagIndex, responseBitFlagUpdate.Value);
						Badges.Add(responseBitFlagUpdate.Badge);
						Badge badge = Badges.Get(responseBitFlagUpdate.Badge.ID);
						SpellTemplate spellTemplate = (from x in SpellTemplates.GetHeroicSkills()
						where x.heroicSkillBadgeID == badge.ID
						select x).FirstOrDefault<SpellTemplate>();
						if (spellTemplate != null && responseBitFlagUpdate.Value)
						{
							UIHeroicSkillObtained.Show(spellTemplate);
						}
						else
						{
							if (responseBitFlagUpdate.ShowInChat)
							{
								Chat.Notify("\"" + responseBitFlagUpdate.Badge.Name + "\" unlocked!", "[FFB71C]", Chat.FilterType.Notification);
							}
							if (responseBitFlagUpdate.Notify)
							{
								FancyNotification.ShowText("Badge Unlocked!", responseBitFlagUpdate.Badge.Name);
							}
						}
						if (badge.IsVisible)
						{
							badge.isNew = true;
							return;
						}
						return;
					}
					else if (response.cmd == 10)
					{
						ResponseEntityAssetOverride responseEntityAssetOverride = (ResponseEntityAssetOverride)response;
						Entity entity5 = this.entities.GetEntity(responseEntityAssetOverride.etyp, responseEntityAssetOverride.EntityID);
						if (entity5 == null)
						{
							return;
						}
						entity5.UpdateOverrideAsset(responseEntityAssetOverride.overrideAsset);
						return;
					}
					else if (response.cmd == 15)
					{
						ResponseEntityAssetUpdate responseEntityAssetUpdate = (ResponseEntityAssetUpdate)response;
						Entity entity6 = this.entities.GetEntity(responseEntityAssetUpdate.etyp, responseEntityAssetUpdate.EntityID);
						if (entity6 == null)
						{
							return;
						}
						entity6.UpdateAsset(responseEntityAssetUpdate.asset);
						return;
					}
					else if (response.cmd == 11)
					{
						ResponseEntityCustomize responseEntityCustomize = (ResponseEntityCustomize)response;
						Entity entity7 = this.entities.GetEntity(responseEntityCustomize.etyp, responseEntityCustomize.EntityID);
						if (entity7 == null)
						{
							return;
						}
						entity7.UpdateCustomization(responseEntityCustomize.HairColor, responseEntityCustomize.SkinColorA, responseEntityCustomize.SkinColorB, responseEntityCustomize.EyeColor, responseEntityCustomize.LipColor, responseEntityCustomize.BrowColor, responseEntityCustomize.hair, responseEntityCustomize.braid, responseEntityCustomize.stache, responseEntityCustomize.beard);
						return;
					}
					else if (response.cmd == 24)
					{
						ResponseEntityGender responseEntityGender = (ResponseEntityGender)response;
						Entity entity8 = this.entities.GetEntity(responseEntityGender.etyp, responseEntityGender.EntityID);
						if (entity8 != null)
						{
							entity8.UpdateGender(responseEntityGender.gender);
							return;
						}
						return;
					}
					else
					{
						if (response.cmd == 12)
						{
							ResponseDataSync responseDataSync = (ResponseDataSync)response;
							Session.MyPlayerData.LoadedBanks.Clear();
							Session.MyPlayerData.LoadedBanks.Add(0);
							Session.MyPlayerData.SetAllItems(responseDataSync.items);
							Session.MyPlayerData.merges = ((responseDataSync.merges != null) ? responseDataSync.merges : new List<Merge>());
							Session.MyPlayerData.charClasses = ((responseDataSync.charClasses != null) ? responseDataSync.charClasses : new List<CharClass>());
							Session.MyPlayerData.BitFields = responseDataSync.BitFields;
							Session.MyPlayerData.Gold = responseDataSync.Gold;
							Session.MyPlayerData.MC = responseDataSync.MC;
							Session.MyPlayerData.XPMultiplier = responseDataSync.XPMultiplier;
							Session.MyPlayerData.GoldMultiplier = responseDataSync.GoldMultiplier;
							Session.MyPlayerData.CXPMultiplier = responseDataSync.CXPMultiplier;
							Session.MyPlayerData.DailyQuestMultiplier = responseDataSync.DailyQuestMultiplier;
							Session.MyPlayerData.DailyTaskMultiplier = responseDataSync.DailyTaskMultiplier;
							Session.MyPlayerData.OnDataSync();
							Session.MyPlayerData.BankVaultCount = responseDataSync.BankVault;
							return;
						}
						if (response.cmd == 16)
						{
							ResponseEntityPortraitUpdate responseEntityPortraitUpdate = (ResponseEntityPortraitUpdate)response;
							Entities.Instance.GetEntity(Entity.Type.Player, responseEntityPortraitUpdate.EntityID).UpdatePortrait(responseEntityPortraitUpdate.Portrait);
							return;
						}
						if (response.cmd == 17)
						{
							ResponseEntityTitleUpdate responseEntityTitleUpdate = (ResponseEntityTitleUpdate)response;
							Entities.Instance.GetEntity(Entity.Type.Player, responseEntityTitleUpdate.EntityID).UpdateTitle(responseEntityTitleUpdate.Title, responseEntityTitleUpdate.TitleName);
							return;
						}
						if (response.cmd == 18)
						{
							ResponseEntityLoadBadges responseEntityLoadBadges = (ResponseEntityLoadBadges)response;
							Badges.Init(responseEntityLoadBadges.Badges, responseEntityLoadBadges.Categories);
							return;
						}
						if (response.cmd == 19)
						{
							ResponsePetEquip responsePetEquip = (ResponsePetEquip)response;
							Entities.Instance.GetEntity(Entity.Type.Player, responsePetEquip.EntityID).EquipPet(responsePetEquip.PetEquipItem);
							return;
						}
						if (response.cmd == 25)
						{
							ResponsePetInteract responsePetInteract = (ResponsePetInteract)response;
							Player playerById5 = Entities.Instance.GetPlayerById(responsePetInteract.playerID);
							if (playerById5 == null)
							{
								return;
							}
							GameObject petGO = playerById5.petGO;
							if (!(petGO != null))
							{
								return;
							}
							PetMovementController component = petGO.GetComponent<PetMovementController>();
							if (component != null)
							{
								component.ProcessPetInteractions(playerById5, responsePetInteract.animation);
								return;
							}
							return;
						}
						else
						{
							if (response.cmd == 20)
							{
								ResponsePetUnequip responsePetUnequip = (ResponsePetUnequip)response;
								Entities.Instance.GetEntity(Entity.Type.Player, responsePetUnequip.EntityID).UnequipPet();
								return;
							}
							if (response.cmd == 22)
							{
								ResponseAFK responseAFK = (ResponseAFK)response;
								Entities.Instance.GetEntity(Entity.Type.Player, responseAFK.EntityID).SetNamePlateAFK(responseAFK.isAFK);
								return;
							}
							if (response.cmd == 23)
							{
								ResponseServerDisconnect responseServerDisconnect = (ResponseServerDisconnect)response;
								return;
							}
							if (response.cmd == 26)
							{
								ResponseEntityWeaponUpdate responseEntityWeaponUpdate = (ResponseEntityWeaponUpdate)response;
								Entity entity9 = Entities.Instance.GetEntity(responseEntityWeaponUpdate.entityType, responseEntityWeaponUpdate.entityID);
								if (entity9 != null)
								{
									entity9.UpdateWeaponAsset(responseEntityWeaponUpdate.equipItem);
									return;
								}
								return;
							}
							else if (response.cmd == 27)
							{
								ResponseEntityToolUpdate responseEntityToolUpdate = (ResponseEntityToolUpdate)response;
								Entity entity10 = Entities.Instance.GetEntity(responseEntityToolUpdate.entityType, responseEntityToolUpdate.entityID);
								if (entity10 != null)
								{
									entity10.UpdateToolAsset(responseEntityToolUpdate.equipItem);
									return;
								}
								return;
							}
							else
							{
								if (response.cmd == 28)
								{
									ResponsePlayerTradeSkillAddXP responsePlayerTradeSkillAddXP = response as ResponsePlayerTradeSkillAddXP;
									if (this.entities.me.wrapper != null)
									{
										Vector3 position2 = this.entities.me.wrapper.transform.position;
										CombatPopup.PlayTradeSkillXPPopup(responsePlayerTradeSkillAddXP.tradeSkillType, position2, responsePlayerTradeSkillAddXP.xpGained);
									}
									if (responsePlayerTradeSkillAddXP.xpGained > 0)
									{
										TradeSkillXPBar.Instance.Show(responsePlayerTradeSkillAddXP.tradeSkillType, responsePlayerTradeSkillAddXP.xpGained, responsePlayerTradeSkillAddXP.xpFinal);
									}
									Session.MyPlayerData.UpdateTradeSkillXP(responsePlayerTradeSkillAddXP.tradeSkillType, responsePlayerTradeSkillAddXP.xpFinal);
									return;
								}
								if (response.cmd == 29)
								{
									ResponsePlayerTradeSkillLevelUp responsePlayerTradeSkillLevelUp = response as ResponsePlayerTradeSkillLevelUp;
									Player playerById6 = Entities.Instance.GetPlayerById(responsePlayerTradeSkillLevelUp.playerID);
									if (playerById6 == null)
									{
										return;
									}
									playerById6.SetTradeSkillLevel(responsePlayerTradeSkillLevelUp.tradeSkillType, responsePlayerTradeSkillLevelUp.level);
									playerById6.ShowTradeSkillUpParticles(responsePlayerTradeSkillLevelUp.tradeSkillType);
									if (playerById6.isMe)
									{
										playerById6.ShowTradeSkillUp(responsePlayerTradeSkillLevelUp.tradeSkillType);
										Session.MyPlayerData.SetTradeSkillXP(responsePlayerTradeSkillLevelUp.tradeSkillType, responsePlayerTradeSkillLevelUp.xp, responsePlayerTradeSkillLevelUp.xpToLevel);
										return;
									}
									return;
								}
								else
								{
									if (response.cmd == 30)
									{
										ResponseEntityCapstoneBarFill responseEntityCapstoneBarFill = (ResponseEntityCapstoneBarFill)response;
										CapstoneFill.Show();
										return;
									}
									return;
								}
							}
						}
					}
				}
			}
			break;
		case 18:
			switch (response.cmd)
			{
			case 1:
			{
				ResponseNPCDespawn responseNPCDespawn = (ResponseNPCDespawn)response;
				if (responseNPCDespawn.GhostFade)
				{
					NPC npcById6 = this.entities.GetNpcById(responseNPCDespawn.ID);
					if (npcById6 != null)
					{
						npcById6.BeginGhostFadeOut();
					}
				}
				this.entities.RemoveNpcById(responseNPCDespawn.ID);
				return;
			}
			case 2:
			{
				ResponseNPCSpawn responseNPCSpawn = (ResponseNPCSpawn)response;
				NPC npc3 = new NPC(responseNPCSpawn.entity);
				this.entities.AddNpc(npc3);
				if (!this.isReady)
				{
					return;
				}
				npc3.Init(this.entitiesGO.transform, this.Spawns.ContainsKey(npc3.SpawnID) ? this.Spawns[npc3.SpawnID] : null, this.cam);
				npc3.Load();
				if (!string.IsNullOrEmpty(responseNPCSpawn.spellFx))
				{
					SpellFXContainer.mInstance.CreateEntityFX(npc3, false, responseNPCSpawn.spellFx, null, null, null, true);
					return;
				}
				return;
			}
			case 3:
				return;
			case 4:
				Entities.Instance.me.InteractingNPC = null;
				return;
			case 5:
			{
				ResponseNPCTurnTo responseNPCTurnTo = (ResponseNPCTurnTo)response;
				NPC npcBySpawnId = this.entities.GetNpcBySpawnId(responseNPCTurnTo.spawnID);
				if (npcBySpawnId == null || npcBySpawnId.wrapper == null)
				{
					return;
				}
				npcBySpawnId.isInteracting = responseNPCTurnTo.isInteracting;
				bool flag = true;
				if (npcBySpawnId.Spawn != null)
				{
					using (List<InteractionRequirement>.Enumerator enumerator5 = npcBySpawnId.Spawn.Requirements.GetEnumerator())
					{
						while (enumerator5.MoveNext())
						{
							if (!enumerator5.Current.IsRequirementMet(Session.MyPlayerData))
							{
								flag = false;
								break;
							}
						}
					}
				}
				if (!flag)
				{
					return;
				}
				Player playerById7 = this.entities.GetPlayerById(responseNPCTurnTo.playerID);
				bool flag2 = npcBySpawnId.entitycontroller.ContainsNPCStaticAnimations();
				if (playerById7 != null && playerById7.wrapper != null)
				{
					float angle = 0f;
					if (npcBySpawnId.CanRotate && !flag2)
					{
						Vector3 targetDirection = Vector3.Normalize(playerById7.wrapperTransform.position - npcBySpawnId.wrapperTransform.position);
						angle = npcBySpawnId.TurnTo(targetDirection, 1f);
					}
					if (responseNPCTurnTo.isInteracting)
					{
						npcBySpawnId.InteractWithPlayer(angle);
					}
					Vector3 targetDirection2 = Vector3.Normalize(npcBySpawnId.wrapperTransform.position - playerById7.wrapperTransform.position);
					playerById7.TurnTo(targetDirection2, 1f);
					return;
				}
				if (npcBySpawnId.CanRotate && !flag2)
				{
					Vector3 targetDirection3 = Vector3.Normalize(responseNPCTurnTo.position - npcBySpawnId.wrapperTransform.position);
					npcBySpawnId.TurnTo(targetDirection3, 1f);
					return;
				}
				return;
			}
			case 6:
			{
				ResponseNPCTeamEvent responseNPCTeamEvent = response as ResponseNPCTeamEvent;
				Scoreboard.UpdateTeamNPC(responseNPCTeamEvent.spawnID, responseNPCTeamEvent.teamID);
				return;
			}
			case 7:
			{
				ResponseNPCPlayAnimation responseNPCPlayAnimation = response as ResponseNPCPlayAnimation;
				NPC npcBySpawnId2 = Entities.Instance.GetNpcBySpawnId(responseNPCPlayAnimation.spawnID);
				if (npcBySpawnId2 != null)
				{
					npcBySpawnId2.PlayAnimation(responseNPCPlayAnimation.animation, 1f, -1, 0f, -1f);
					return;
				}
				return;
			}
			case 8:
			{
				ResponseNPCBaited responseNPCBaited = response as ResponseNPCBaited;
				NPC npcBySpawnId3 = Entities.Instance.GetNpcBySpawnId(responseNPCBaited.spawnID);
				if (npcBySpawnId3 != null)
				{
					npcBySpawnId3.BaitState = responseNPCBaited.baitState;
					return;
				}
				return;
			}
			case 9:
			{
				ResponseNPCMovementBehavior responseNPCMovementBehavior = response as ResponseNPCMovementBehavior;
				NPC npcBySpawnId4 = Entities.Instance.GetNpcBySpawnId(responseNPCMovementBehavior.spawnID);
				if (npcBySpawnId4 != null)
				{
					npcBySpawnId4.moveBehavior = responseNPCMovementBehavior.behavior;
					return;
				}
				return;
			}
			case 10:
			{
				ResponseNPCNotify responseNPCNotify = response as ResponseNPCNotify;
				NPC npcBySpawnId5 = this.entities.GetNpcBySpawnId(responseNPCNotify.spawnID);
				if (npcBySpawnId5 == null)
				{
					return;
				}
				npcBySpawnId5.NamePlateBubble(Entities.Instance.me.ScrubText(responseNPCNotify.message));
				string str2 = InterfaceColors.Chat.Yellow.ToBBCode() + npcBySpawnId5.name + ": " + InterfaceColors.Chat.Dark_White.ToBBCode();
				switch (responseNPCNotify.NotificationType)
				{
				case GameNotificationType.Standard:
					UINpcNotification.Show(npcBySpawnId5.name, responseNPCNotify.message);
					return;
				case GameNotificationType.Chat:
					Chat.Instance.AddText(str2 + responseNPCNotify.message + "[-]", Chat.FilterType.Notification);
					return;
				default:
					UINpcNotification.Show(npcBySpawnId5.name, responseNPCNotify.message);
					Chat.Instance.AddText(str2 + responseNPCNotify.message + "[-]", Chat.FilterType.Notification);
					return;
				}
				break;
			}
			default:
				return;
			}
			break;
		case 19:
			switch (response.cmd)
			{
			case 2:
				this.HandleMachineUpdate((ResponseMachineUpdate)response);
				return;
			case 3:
			case 4:
			case 5:
			case 11:
			case 18:
			case 20:
			case 24:
				return;
			case 6:
				this.HandleMachineCast((ResponseMachineCast)response);
				return;
			case 7:
				this.HandleMachinePlayAnimation((ResponseMachinePlayAnimation)response);
				return;
			case 8:
				this.HandleMachineAnimatorLayerWeight((ResponseMachineAnimatorLayerWeight)response);
				return;
			case 9:
				this.HandleMachineAnimatorParameter((ResponseMachineAnimatorParameter)response);
				return;
			case 10:
				this.HandleMachineAreaFlag((ResponseMachineAreaFlag)response);
				return;
			case 12:
				this.HandleMachineSetCTState((ResponseMachineSetCTState)response);
				return;
			case 13:
				this.HandleMachineCollision((ResponseMachineCollision)response);
				return;
			case 14:
				this.HandleMachineHarpoonSync(response as ResponseMachineHarpoonSync);
				return;
			case 15:
				this.HandleMachineHarpoonFire(response as ResponseMachineHarpoonFire);
				return;
			case 16:
				this.HandleMachineListenerUpdate((ResponseMachineListenerUpdate)response);
				return;
			case 17:
				this.HandleMachineResourceChannel((ResponseMachineResourceChannel)response);
				return;
			case 19:
				this.HandleMachineResourceDespawn((ResponseMachineResourceDespawn)response);
				return;
			case 21:
				this.HandleMachineResourceInteract((ResponseMachineResourceInteract)response);
				return;
			case 22:
				this.HandleMachineResourceInterrupt((ResponseMachineResourceInterrupt)response);
				return;
			case 23:
				this.HandleMachineResourceSpawn((ResponseMachineResourceSpawn)response);
				return;
			case 25:
				this.HandleMachineResourceUsed((ResponseMachineResourceUsageUpdate)response);
				return;
			case 26:
				this.HandleMachineCountUpdate((ResponseMachineCountUpdate)response);
				return;
			case 27:
				this.HandleMachineCinematic((ResponseMachineCinematic)response);
				return;
			case 28:
				this.HandleMachineDialogue((ResponseMachineDialogue)response);
				return;
			default:
				return;
			}
			break;
		case 20:
			this.HandleResponsePvP(response);
			return;
		case 21:
		{
			ResponseEmote responseEmote = (ResponseEmote)response;
			Player playerById8 = this.entities.GetPlayerById(responseEmote.ID);
			if (playerById8 != null)
			{
				playerById8.PlayEmote(responseEmote.em);
				return;
			}
			return;
		}
		case 22:
			this.handleDebugResponse((ResponseDebug)response);
			return;
		case 25:
		{
			ResponseMessageBox responseMessageBox = (ResponseMessageBox)response;
			if (responseMessageBox.upg)
			{
				Confirmation.Show(responseMessageBox.title, responseMessageBox.msg, delegate(bool confirm)
				{
					if (confirm)
					{
						UIIAPStore.Show(false);
					}
				}, false, true, false);
				return;
			}
			MessageBox.Show(responseMessageBox.title, responseMessageBox.msg, null);
			return;
		}
		case 26:
			switch (response.cmd)
			{
			case 1:
			{
				ResponseClassAdd responseClassAdd = (ResponseClassAdd)response;
				Session.MyPlayerData.AddClass(responseClassAdd.charClass);
				return;
			}
			case 2:
			{
				ResponseClassEquip responseClassEquip = (ResponseClassEquip)response;
				Entity entity11 = this.entities.GetEntity(responseClassEquip.etyp, responseClassEquip.EntityID);
				if (entity11 == null)
				{
					return;
				}
				entity11.SetClass(responseClassEquip.ClassID);
				entity11.SetClassXPAndTotalClassRank(responseClassEquip.ClassXP, entity11.TotalClassRank);
				if (entity11.isMe)
				{
					Session.MyPlayerData.EquipClass(responseClassEquip.ClassID);
					return;
				}
				return;
			}
			case 3:
				return;
			case 4:
			{
				ResponseSpellCooldowns responseSpellCooldowns = response as ResponseSpellCooldowns;
				if (responseSpellCooldowns.cooldowns == null)
				{
					return;
				}
				using (List<SpellCooldown>.Enumerator enumerator6 = responseSpellCooldowns.cooldowns.GetEnumerator())
				{
					while (enumerator6.MoveNext())
					{
						SpellCooldown spellCooldown = enumerator6.Current;
						this.combat.SetSpellTimestamp(spellCooldown.spellID, spellCooldown.timeStamp, spellCooldown.cooldown);
					}
					return;
				}
				break;
			}
			default:
				return;
			}
			break;
		case 27:
			if (response.cmd == 1)
			{
				ResponseNotify responseNotify = (ResponseNotify)response;
				this.Notify(responseNotify.Message, responseNotify.NotificationType);
			}
			if (response.cmd == 4)
			{
				ResponseEventDetails responseEventDetails = (ResponseEventDetails)response;
				Session.MyPlayerData.XPMultiplier = responseEventDetails.XPMultiplier;
				Session.MyPlayerData.GoldMultiplier = responseEventDetails.GoldMultiplier;
				Session.MyPlayerData.CXPMultiplier = responseEventDetails.CXPMultiplier;
				Session.MyPlayerData.DailyQuestMultiplier = responseEventDetails.DailyQuestMultiplier;
				Session.MyPlayerData.DailyTaskMultiplier = responseEventDetails.DailyTaskMultiplier;
				return;
			}
			return;
		case 28:
			if (response.cmd == 2)
			{
				ResponseMergeShopLoad responseMergeShopLoad = (ResponseMergeShopLoad)response;
				if (responseMergeShopLoad.mergeShop != null)
				{
					MergeShops.Add(responseMergeShopLoad.mergeShop);
				}
				if (this.MergeShopLoaded != null)
				{
					this.MergeShopLoaded(responseMergeShopLoad.mergeShop, responseMergeShopLoad.Message);
					return;
				}
				return;
			}
			else
			{
				if (response.cmd == 6)
				{
					ResponseMergeAdd responseMergeAdd = (ResponseMergeAdd)response;
					Session.MyPlayerData.MergeAdd(responseMergeAdd.merge);
					return;
				}
				if (response.cmd == 7)
				{
					ResponseMergeRemove responseMergeRemove = (ResponseMergeRemove)response;
					Session.MyPlayerData.MergeRemove(responseMergeRemove.MergeID);
					return;
				}
				return;
			}
			break;
		case 29:
			if (response.cmd == 6)
			{
				ResponseGoto rss = (ResponseGoto)response;
				string message = string.Concat(new string[]
				{
					"Would you like to join ",
					rss.ToPlayerName,
					" in ",
					rss.AreaName,
					"?"
				});
				Confirmation.Show("Summon", message, delegate(bool b)
				{
					if (b)
					{
						this.SendGotoRequest(rss.CharID, rss.Code);
					}
				}, false, true, false);
				return;
			}
			if (response.cmd == 4)
			{
				ResponseFriendList responseFriendList = (ResponseFriendList)response;
				if (responseFriendList.Friends != null)
				{
					Session.MyPlayerData.UpdateFriends(responseFriendList.Friends);
					return;
				}
				Session.MyPlayerData.UpdateFriends(new List<FriendData>());
				return;
			}
			else if (response.cmd == 1)
			{
				ResponseFriend responseFriend = (ResponseFriend)response;
				if (SettingsManager.CanGetFriendRequests)
				{
					Chat.Notify(responseFriend.From + " would like to be your friend.", "[FFB71C]", Chat.FilterType.Notification);
					Session.MyPlayerData.AddFriendRequest(responseFriend);
					return;
				}
				return;
			}
			else
			{
				if (response.cmd == 2)
				{
					Chat.Notify(((ResponseFriendAdd)response).friend.strName + " is now your friend.", "[FFB71C]", Chat.FilterType.Notification);
					return;
				}
				if (response.cmd == 5)
				{
					ResponseSummon responseSummon = (ResponseSummon)response;
					Chat.Notify(responseSummon.From + " wants you to join them.", "[00A700]", Chat.FilterType.Notification);
					Session.MyPlayerData.AddFriendRequest(responseSummon);
					return;
				}
				if (response.cmd == 7)
				{
					Chat.Notify(((ResponseFriendAdded)response).GetMessage(), "[FFB71C]", Chat.FilterType.Notification);
					return;
				}
				return;
			}
			break;
		case 31:
			if (response.cmd == 1)
			{
				ResponsePartyInvite responsePartyInvite = (ResponsePartyInvite)response;
				Chat.Notify(responsePartyInvite.GetMessage(), "[FFB71C]", Chat.FilterType.Notification);
				PartyManager.AddPartyInvite(responsePartyInvite);
				AudioManager.PlaySfx("Notif_Social");
				Confirmation.Show("Party Invitation", responsePartyInvite.GetMessage(), delegate(bool b)
				{
					int leaderID = PartyManager.PartyInvite.LeaderID;
					if (!b)
					{
						PartyManager.RemovePartyInvite();
					}
					this.SendPartyJoinRequest(leaderID, b);
				}, false, false, false);
				return;
			}
			if (response.cmd == 5)
			{
				ResponsePartyList responsePartyList = (ResponsePartyList)response;
				PartyManager.SetPartyData(responsePartyList.Data, responsePartyList.LeaderID, responsePartyList.IsPrivate);
				return;
			}
			if (response.cmd == 11)
			{
				PartyManager.UpdatePrivacy(((ResponsePartyPrivacy)response).IsPrivate);
				return;
			}
			if (response.cmd == 3)
			{
				PartyManager.Clear();
				return;
			}
			if (response.cmd == 8)
			{
				ResponseVoteKickStart responseVoteKick = (ResponseVoteKickStart)response;
				if (PartyManager.IsInParty)
				{
					UIGame uigame = this.uigame;
					if (!(((uigame != null) ? uigame.partyHUD : null) != null))
					{
						return;
					}
					UIPartyPortrait uipartyPortrait = this.uigame.partyHUD.portraits.FirstOrDefault((UIPartyPortrait member) => member.IsID(responseVoteKick.playerID));
					if (uipartyPortrait != null)
					{
						this.uigame.voteKick.StartVote();
						this.uigame.voteKick.Init(uipartyPortrait.GetMemberName(), this.uigame.voteKickButton);
						return;
					}
					return;
				}
				else
				{
					Player playerById9 = Entities.Instance.GetPlayerById(responseVoteKick.playerID);
					if (playerById9 != null)
					{
						this.uigame.voteKick.StartVote();
						this.uigame.voteKick.Init(playerById9.name, this.uigame.voteKickButton);
						return;
					}
					return;
				}
			}
			else
			{
				if (response.cmd == 10)
				{
					this.uigame.voteKick.TurnOff();
					return;
				}
				if (response.cmd == 12)
				{
					ResponsePartyDisconnect responsePartyDisconnect = response as ResponsePartyDisconnect;
					if (!PartyManager.IsInParty)
					{
						return;
					}
					UIPartyHUD partyHUD = this.uigame.partyHUD;
					if (!(partyHUD != null))
					{
						return;
					}
					using (List<UIPartyPortrait>.Enumerator enumerator7 = partyHUD.portraits.GetEnumerator())
					{
						while (enumerator7.MoveNext())
						{
							UIPartyPortrait uipartyPortrait2 = enumerator7.Current;
							if (uipartyPortrait2.IsID(responsePartyDisconnect.playerID))
							{
								uipartyPortrait2.ShowDisconnect();
								break;
							}
						}
						return;
					}
				}
				if (response.cmd != 13)
				{
					return;
				}
				ResponsePartyReconnect responsePartyReconnect = response as ResponsePartyReconnect;
				if (!PartyManager.IsInParty)
				{
					return;
				}
				UIPartyHUD partyHUD2 = this.uigame.partyHUD;
				if (partyHUD2 != null)
				{
					using (List<UIPartyPortrait>.Enumerator enumerator7 = partyHUD2.portraits.GetEnumerator())
					{
						while (enumerator7.MoveNext())
						{
							UIPartyPortrait uipartyPortrait3 = enumerator7.Current;
							if (uipartyPortrait3.IsID(responsePartyReconnect.playerID))
							{
								uipartyPortrait3.HideDisconnect();
								break;
							}
						}
						return;
					}
					goto IL_53C0;
				}
				return;
			}
			break;
		case 32:
			if (response.cmd == 1)
			{
				ResponseBankItems responseBankItems = (ResponseBankItems)response;
				Session.MyPlayerData.SetBankItems(responseBankItems.BankID, responseBankItems.Items);
				return;
			}
			if (response.cmd == 2)
			{
				ResponseItemTransfer responseItemTransfer = (ResponseItemTransfer)response;
				if (responseItemTransfer.Status != 0)
				{
					return;
				}
				Session.MyPlayerData.TransferItem(responseItemTransfer.CharItemID, responseItemTransfer.FromBankID, responseItemTransfer.ToBankID, responseItemTransfer.TransferID);
				return;
			}
			else if (response.cmd == 3)
			{
				ResponseBankPurchase responseBankPurchase = (ResponseBankPurchase)response;
				if (responseBankPurchase.ResponseType != 0)
				{
					return;
				}
				Session.MyPlayerData.SetBankCount(responseBankPurchase.BankCount);
				return;
			}
			else
			{
				if (response.cmd == 4)
				{
					ResponseAllBankItems responseAllBankItems = (ResponseAllBankItems)response;
					Session.MyPlayerData.SetAllBankItems(responseAllBankItems.allItems);
					return;
				}
				return;
			}
			break;
		case 34:
			if (response.cmd == 3)
			{
				Items.Clear();
				MergeShops.Clear();
				Shops.Clear();
				ApopMap.ClearApops(true);
				Dungeons.Clear();
				DailyRewards.Clear();
				this.ReloadQuestData();
				return;
			}
			if (response.cmd == 4)
			{
				MergeShops.Clear();
				Shops.Clear();
				return;
			}
			if (response.cmd == 5)
			{
				this.ReloadQuestData();
				return;
			}
			if (response.cmd == 6)
			{
				LoginManager.RefreshMongoData();
				Action onMongoReloaded = SpellEditorBridge.OnMongoReloaded;
				if (onMongoReloaded == null)
				{
					return;
				}
				onMongoReloaded();
				return;
			}
			else
			{
				if (response.cmd == 1)
				{
					ResponseAdminQSSet responseAdminQSSet = (ResponseAdminQSSet)response;
					Session.MyPlayerData.SetQSValue(responseAdminQSSet.index, responseAdminQSSet.value);
					Session.Clear();
					this.UsedMachines.Clear();
					this.UpdateAreaQuest(true);
					TutorialSequenceManager.EndSequence();
					UITutorialPopup.Clear();
					return;
				}
				if (response.cmd == 8)
				{
					Session.MyPlayerData.GetQSValue();
					return;
				}
				return;
			}
			break;
		case 35:
		{
			ResponseAdWatch responseAdWatch = (ResponseAdWatch)response;
			if (this.AdWatchRewardReceived != null)
			{
				this.AdWatchRewardReceived(responseAdWatch.Success);
				return;
			}
			return;
		}
		case 36:
			goto IL_53C0;
		case 37:
			this.HandleResponseSystemPerformance(response);
			return;
		case 39:
			this.HandleResponseResource(response);
			return;
		case 40:
			this.HandleResponseGuild(response);
			return;
		case 41:
			this.HandleResponseDailyTask(response);
			return;
		case 42:
			this.HandleResponseServerDailyTask(response);
			return;
		case 43:
			this.HandleResponseLeaderBoard(response);
			return;
		case 45:
			this.HandleResponseDailyQuestReset(response);
			return;
		case 46:
		{
			if (response.cmd == 11)
			{
				ResponseUpdatePosSpawn responseUpdatePosSpawn = response as ResponseUpdatePosSpawn;
				bool autoSpawn = true;
				foreach (ComSpawnMeta comSpawnMeta in Game.Instance.AreaData.spawnMetas)
				{
					if (comSpawnMeta.SpawnID == responseUpdatePosSpawn.SpawnID)
					{
						comSpawnMeta.Path[responseUpdatePosSpawn.PathID] = new ComVector3(responseUpdatePosSpawn.Pos);
						comSpawnMeta.RotationY[responseUpdatePosSpawn.PathID] = responseUpdatePosSpawn.RotationY;
						autoSpawn = comSpawnMeta.AutoSpawn;
						break;
					}
				}
				NPCSpawn spawn = NPCSpawn.GetSpawn(responseUpdatePosSpawn.SpawnID);
				if (spawn != null && Game.Instance.AreaData.dbSpawns != null && spawn.TargetTransform.parent == Game.Instance.AreaData.dbSpawns.transform)
				{
					spawn.AutoSpawn = autoSpawn;
					spawn.TargetTransform.position = new Vector3(responseUpdatePosSpawn.Pos.x, responseUpdatePosSpawn.Pos.y, responseUpdatePosSpawn.Pos.z);
					spawn.TargetTransform.rotation = Quaternion.Euler(0f, (float)responseUpdatePosSpawn.RotationY, 0f);
				}
				else
				{
					UINPCEditor.CreateSpawner(responseUpdatePosSpawn.SpawnID, new Vector3(responseUpdatePosSpawn.Pos.x, responseUpdatePosSpawn.Pos.y, responseUpdatePosSpawn.Pos.z), responseUpdatePosSpawn.RotationY, autoSpawn);
				}
			}
			else if (response.cmd == 12)
			{
				ResponseHijackSpawn responseHijackSpawn = response as ResponseHijackSpawn;
				ComSpawnMeta comSpawnMeta2 = (responseHijackSpawn.Meta != null && responseHijackSpawn.Meta.SpawnID == responseHijackSpawn.SpawnID && responseHijackSpawn.Meta.Path != null && responseHijackSpawn.Meta.Path.Count > 0) ? responseHijackSpawn.Meta : null;
				int i = 0;
				while (i < Game.Instance.AreaData.spawnMetas.Count)
				{
					if (Game.Instance.AreaData.spawnMetas[i].SpawnID == responseHijackSpawn.SpawnID)
					{
						if (comSpawnMeta2 != null)
						{
							Game.Instance.AreaData.spawnMetas[i] = comSpawnMeta2;
							break;
						}
						List<ComNPCMeta> collection = new List<ComNPCMeta>(Game.Instance.AreaData.spawnMetas[i].Spawns);
						Game.Instance.AreaData.spawnMetas[i] = new ComSpawnMeta(responseHijackSpawn.SpawnID, true);
						Game.Instance.AreaData.spawnMetas[i].IsMapOriginal = true;
						Game.Instance.AreaData.spawnMetas[i].Path.Add(responseHijackSpawn.PathID, responseHijackSpawn.Pos);
						Game.Instance.AreaData.spawnMetas[i].RotationY.Add(responseHijackSpawn.PathID, responseHijackSpawn.RotationY);
						Game.Instance.AreaData.spawnMetas[i].Spawns = new List<ComNPCMeta>(collection);
						break;
					}
					else
					{
						i++;
					}
				}
				UINPCEditor.CreateSpawner(responseHijackSpawn.SpawnID, new Vector3(responseHijackSpawn.Pos.x, responseHijackSpawn.Pos.y, responseHijackSpawn.Pos.z), responseHijackSpawn.RotationY, comSpawnMeta2 == null || comSpawnMeta2.AutoSpawn);
				if (comSpawnMeta2 != null)
				{
					try
					{
						UINPCEditor.CreateRequirements(responseHijackSpawn.SpawnID, comSpawnMeta2.Requirements);
						int key = comSpawnMeta2.Path.First<KeyValuePair<int, ComVector3>>().Key;
						foreach (KeyValuePair<int, ComVector3> keyValuePair in comSpawnMeta2.Path)
						{
							if (keyValuePair.Key != key)
							{
								UINPCEditor.CreatePathNode(responseHijackSpawn.SpawnID, keyValuePair.Key, new Vector3(keyValuePair.Value.x, keyValuePair.Value.y, keyValuePair.Value.z));
							}
						}
						UINPCEditor.LinkPaths(responseHijackSpawn.SpawnID);
					}
					catch (Exception ex)
					{
						string str3 = "ResHijackSpawn: the requirements or patrol nodes of spawn ";
						string str4 = responseHijackSpawn.SpawnID.ToString();
						string str5 = " are not shown: ";
						Exception ex2 = ex;
						UnityEngine.Debug.LogError(str3 + str4 + str5 + ((ex2 != null) ? ex2.ToString() : null));
					}
				}
				if (UINPCEditor.Instance != null)
				{
					UINPCEditor.Instance.UpdateAndRefresh(responseHijackSpawn.SpawnID);
				}
			}
			else if (response.cmd != 62)
			{
				if (response.cmd == 13)
				{
					ResponseAddSpawn responseAddSpawn = response as ResponseAddSpawn;
					Game.Instance.AreaData.spawnMetas.Add(new ComSpawnMeta(responseAddSpawn.SpawnID, true)
					{
						AllowRegeneration = true,
						Path = new Dictionary<int, ComVector3>
						{
							{
								responseAddSpawn.PathID,
								responseAddSpawn.Pos
							}
						},
						RotationY = new Dictionary<int, int>
						{
							{
								responseAddSpawn.PathID,
								responseAddSpawn.RotationY
							}
						}
					});
					UINPCEditor.CreateSpawner(responseAddSpawn.SpawnID, new Vector3(responseAddSpawn.Pos.x, responseAddSpawn.Pos.y, responseAddSpawn.Pos.z), responseAddSpawn.RotationY, true);
					if (UINPCEditor.Instance != null)
					{
						UINPCEditor.Instance.UpdateAndRefresh(responseAddSpawn.SpawnID);
					}
				}
				else if (response.cmd == 14)
				{
					ResponseDeleteSpawn responseDeleteSpawn = response as ResponseDeleteSpawn;
					foreach (ComSpawnMeta comSpawnMeta3 in Game.Instance.AreaData.spawnMetas)
					{
						if (comSpawnMeta3.SpawnID == responseDeleteSpawn.SpawnID)
						{
							if (!comSpawnMeta3.IsMapOriginal)
							{
								Game.Instance.AreaData.spawnMetas.Remove(comSpawnMeta3);
								break;
							}
							comSpawnMeta3.IsDB = false;
							comSpawnMeta3.Path = new Dictionary<int, ComVector3>();
							comSpawnMeta3.RotationY = new Dictionary<int, int>();
							NPCSpawn inactiveSpawn = NPCSpawn.GetInactiveSpawn(responseDeleteSpawn.SpawnID);
							if (inactiveSpawn != null)
							{
								comSpawnMeta3.Path.Add(-1, new ComVector3(inactiveSpawn.transform.position.x, inactiveSpawn.transform.position.y, inactiveSpawn.transform.position.z));
								comSpawnMeta3.RotationY.Add(-1, (int)inactiveSpawn.transform.rotation.eulerAngles.y);
								break;
							}
							break;
						}
					}
					UINPCEditor.DeleteSpawner(responseDeleteSpawn.SpawnID);
					if (UINPCEditor.Instance != null)
					{
						UINPCEditor.Instance.UpdateAndRefresh(responseDeleteSpawn.SpawnID);
					}
				}
				else if (response.cmd == 15)
				{
					ResponseAddNPC responseAddNPC = response as ResponseAddNPC;
					foreach (ComSpawnMeta comSpawnMeta4 in Game.Instance.AreaData.spawnMetas)
					{
						if (comSpawnMeta4.SpawnID == responseAddNPC.SpawnID)
						{
							comSpawnMeta4.Spawns.Add(new ComNPCMeta
							{
								SpawnListNpcID = responseAddNPC.SpawnListNpcID,
								NPCID = responseAddNPC.NpcID,
								Level = responseAddNPC.Level,
								NameOverride = responseAddNPC.Name,
								Rate = responseAddNPC.Rate,
								ReactionOverride = new int?(responseAddNPC.Reaction)
							});
							break;
						}
					}
					if (UINPCEditor.Instance != null)
					{
						UINPCEditor.Instance.UpdateAndRefresh(responseAddNPC.SpawnID);
					}
				}
				else if (response.cmd == 16)
				{
					ResponseDeleteNPC responseDeleteNPC = response as ResponseDeleteNPC;
					bool flag3 = false;
					foreach (ComSpawnMeta comSpawnMeta5 in Game.Instance.AreaData.spawnMetas)
					{
						if (comSpawnMeta5.SpawnID == responseDeleteNPC.SpawnID)
						{
							foreach (ComNPCMeta comNPCMeta in comSpawnMeta5.Spawns)
							{
								if (comNPCMeta.SpawnListNpcID == responseDeleteNPC.SpawnListNpcID)
								{
									comSpawnMeta5.Spawns.Remove(comNPCMeta);
									flag3 = true;
									break;
								}
							}
						}
						if (flag3)
						{
							break;
						}
					}
					if (UINPCEditor.Instance != null)
					{
						UINPCEditor.Instance.UpdateAndRefresh(responseDeleteNPC.SpawnID);
					}
				}
				else if (response.cmd == 17)
				{
					ResponseEditNPC responseEditNPC = response as ResponseEditNPC;
					foreach (ComSpawnMeta comSpawnMeta6 in Game.Instance.AreaData.spawnMetas)
					{
						if (comSpawnMeta6.SpawnID == responseEditNPC.relSpawnID)
						{
							comSpawnMeta6.AllowRegeneration = responseEditNPC.AllowRegen;
							comSpawnMeta6.KeepPhase = responseEditNPC.KeepPhase;
							comSpawnMeta6.PreloadAssets = responseEditNPC.PreloadAssets;
							comSpawnMeta6.AutoSpawn = responseEditNPC.AutoSpawn;
							comSpawnMeta6.RespawnTime = responseEditNPC.Respawn;
							comSpawnMeta6.DespawnTime = responseEditNPC.Despawn;
							comSpawnMeta6.AggroRadius = responseEditNPC.Aggro;
							comSpawnMeta6.LeashRadius = responseEditNPC.Leash;
							comSpawnMeta6.ChainRadius = responseEditNPC.Chain;
							comSpawnMeta6.AutoChain = responseEditNPC.AutoChain;
							comSpawnMeta6.MoveOverride = responseEditNPC.MoveOverride;
							comSpawnMeta6.Speed = responseEditNPC.Speed;
							comSpawnMeta6.UseRotation = responseEditNPC.UseRotation;
							comSpawnMeta6.Animations = responseEditNPC.Animations;
							comSpawnMeta6.SequentialAnimations = responseEditNPC.SequentialAnimations;
							comSpawnMeta6.MinTime = responseEditNPC.MinTime;
							comSpawnMeta6.MaxTime = responseEditNPC.MaxTime;
							foreach (ComNPCMeta comNPCMeta2 in comSpawnMeta6.Spawns)
							{
								if (comNPCMeta2.NPCID == responseEditNPC.relNpcID)
								{
									comNPCMeta2.Level = responseEditNPC.Level;
									comNPCMeta2.NameOverride = responseEditNPC.Name;
									comNPCMeta2.Rate = responseEditNPC.Rate;
									comNPCMeta2.ApopIDs = ((responseEditNPC.Apops != null) ? new List<int>(responseEditNPC.Apops) : new List<int>());
									comNPCMeta2.AnimationOverrides = ((responseEditNPC.AnimationOverrides != null) ? new Dictionary<string, string>(responseEditNPC.AnimationOverrides) : new Dictionary<string, string>());
									comNPCMeta2.TeamID = responseEditNPC.TeamID;
									comNPCMeta2.ReactionOverride = new int?(responseEditNPC.ReactionOverride);
									comNPCMeta2.NPCID = responseEditNPC.NpcID;
									break;
								}
							}
							comSpawnMeta6.SpawnID = responseEditNPC.SpawnID;
							break;
						}
					}
					if (UINPCEditor.Instance != null)
					{
						UINPCEditor.Instance.UpdateAndRefresh(responseEditNPC.SpawnID);
					}
				}
				else if (response.cmd == 18)
				{
					ResponseUpdatePathNPC responseUpdatePathNPC = response as ResponseUpdatePathNPC;
					foreach (ComSpawnMeta comSpawnMeta7 in Game.Instance.AreaData.spawnMetas)
					{
						if (comSpawnMeta7.SpawnID == responseUpdatePathNPC.SpawnID)
						{
							UINPCEditor.DeletePathNode(responseUpdatePathNPC.PathID);
							UINPCEditor.CreatePathNode(responseUpdatePathNPC.SpawnID, responseUpdatePathNPC.PathID, new Vector3(responseUpdatePathNPC.Pos.x, responseUpdatePathNPC.Pos.y, responseUpdatePathNPC.Pos.z));
							comSpawnMeta7.Path[responseUpdatePathNPC.PathID] = responseUpdatePathNPC.Pos;
							comSpawnMeta7.RotationY[responseUpdatePathNPC.PathID] = responseUpdatePathNPC.RotationY;
							break;
						}
					}
					UINPCEditor.LinkPaths(responseUpdatePathNPC.SpawnID);
					if (UINPCEditor.Instance != null)
					{
						UINPCEditor.Instance.UpdateAndRefresh(responseUpdatePathNPC.SpawnID);
					}
				}
				else if (response.cmd == 19)
				{
					ResponseDeletePathNPC responseDeletePathNPC = response as ResponseDeletePathNPC;
					foreach (ComSpawnMeta comSpawnMeta8 in Game.Instance.AreaData.spawnMetas)
					{
						if (comSpawnMeta8.SpawnID == responseDeletePathNPC.SpawnID)
						{
							UINPCEditor.DeletePathNode(responseDeletePathNPC.PathID);
							comSpawnMeta8.Path.Remove(responseDeletePathNPC.PathID);
							comSpawnMeta8.RotationY.Remove(responseDeletePathNPC.PathID);
							break;
						}
					}
					UINPCEditor.LinkPaths(responseDeletePathNPC.SpawnID);
					if (UINPCEditor.Instance != null)
					{
						UINPCEditor.Instance.UpdateAndRefresh(responseDeletePathNPC.SpawnID);
					}
				}
				else if (response.cmd == 21)
				{
					Application.OpenURL((response as ResponseOpenInAdmin).URL);
				}
				else if (response.cmd == 24)
				{
					ResponseUpdateRequirements responseUpdateRequirements = response as ResponseUpdateRequirements;
					foreach (ComSpawnMeta comSpawnMeta9 in Game.Instance.AreaData.spawnMetas)
					{
						if (comSpawnMeta9.SpawnID == responseUpdateRequirements.SpawnID)
						{
							comSpawnMeta9.Requirements = responseUpdateRequirements.Requirements;
							break;
						}
					}
					if (UINPCEditor.Instance != null)
					{
						UINPCEditor.Instance.UpdateAndRefresh(responseUpdateRequirements.SpawnID);
					}
					Action<int, string> onSpawnRequirementsUpdated = SpellEditorBridge.OnSpawnRequirementsUpdated;
					if (onSpawnRequirementsUpdated != null)
					{
						onSpawnRequirementsUpdated(responseUpdateRequirements.SpawnID, responseUpdateRequirements.Requirements);
					}
				}
				else if (response.cmd == 38)
				{
					ResponseUpdateNPCEvents responseUpdateNPCEvents = response as ResponseUpdateNPCEvents;
					foreach (ComSpawnMeta comSpawnMeta10 in Game.Instance.AreaData.spawnMetas)
					{
						if (comSpawnMeta10.SpawnID == responseUpdateNPCEvents.SpawnID)
						{
							comSpawnMeta10.Events = responseUpdateNPCEvents.Events;
							break;
						}
					}
					if (UINPCEditor.Instance != null)
					{
						UINPCEditor.Instance.UpdateAndRefresh(responseUpdateNPCEvents.SpawnID);
					}
					Action<int, string> onSpawnEventsUpdated = SpellEditorBridge.OnSpawnEventsUpdated;
					if (onSpawnEventsUpdated != null)
					{
						onSpawnEventsUpdated(responseUpdateNPCEvents.SpawnID, responseUpdateNPCEvents.Events);
					}
				}
				else if (response.cmd == 26)
				{
					ResponseAddMapEntity responseAddMapEntity = response as ResponseAddMapEntity;
					switch (responseAddMapEntity.Entity.Type)
					{
					case MapEntityTypes.PlayerSpawner:
						Game.Instance.AreaData.mapEntityPlayerSpawners.Add(responseAddMapEntity.Entity);
						UIMapEditor.CreatePlayerSpawnerPlatformGO(Game.Instance.AreaData.dbSpawns, responseAddMapEntity.Entity);
						break;
					case MapEntityTypes.TransferPad:
						Game.Instance.AreaData.mapEntityTransferPads.Add(responseAddMapEntity.Entity);
						base.StartCoroutine(UIMapEditor.LoadEntityAsset(Game.Instance.AreaData.dbSpawns, responseAddMapEntity.Entity));
						break;
					case MapEntityTypes.Machine:
						Game.Instance.AreaData.mapEntityMachines.Add(responseAddMapEntity.Entity);
						if (responseAddMapEntity.comMachine != null)
						{
							Game.Instance.ComMachines.Add(responseAddMapEntity.comMachine);
						}
						base.StartCoroutine(UIMapEditor.LoadEntityAsset(Game.Instance.AreaData.dbSpawns, responseAddMapEntity.Entity));
						if (UIMapEditor.Instance != null)
						{
							UIMapEditor.Instance.UpdateAndRefresh(responseAddMapEntity.Entity, true);
						}
						break;
					}
					Action<string, ComMapEntity> onMapEntityChanged = SpellEditorBridge.OnMapEntityChanged;
					if (onMapEntityChanged != null)
					{
						onMapEntityChanged("add", responseAddMapEntity.Entity);
					}
				}
				else if (response.cmd == 30)
				{
					ResponseUpdateMapEntity resUME = response as ResponseUpdateMapEntity;
					ComMapEntity comMapEntity;
					if (resUME.Entity.Type == MapEntityTypes.PlayerSpawner)
					{
						comMapEntity = Game.Instance.AreaData.mapEntityPlayerSpawners.FirstOrDefault((ComMapEntity o) => o.ID == resUME.Entity.ID);
					}
					else if (resUME.Entity.Type == MapEntityTypes.TransferPad)
					{
						comMapEntity = Game.Instance.AreaData.mapEntityTransferPads.FirstOrDefault((ComMapEntity o) => o.ID == resUME.Entity.ID);
					}
					else
					{
						comMapEntity = Game.Instance.AreaData.mapEntityMachines.FirstOrDefault((ComMapEntity o) => o.ID == resUME.Entity.ID);
					}
					if (comMapEntity != null)
					{
						comMapEntity.Position = resUME.Entity.Position;
						comMapEntity.RotationX = resUME.Entity.RotationX;
						comMapEntity.RotationY = resUME.Entity.RotationY;
						comMapEntity.RotationZ = resUME.Entity.RotationZ;
						comMapEntity.Data = resUME.Entity.Data;
					}
					GameObject gameObject2 = null;
					if (UIMapEditor.go_dict.ContainsKey(resUME.Entity.ID))
					{
						gameObject2 = UIMapEditor.go_dict[resUME.Entity.ID];
					}
					if (gameObject2 != null)
					{
						gameObject2.transform.position = resUME.Entity.Position;
						gameObject2.transform.rotation = Quaternion.Euler(resUME.Entity.RotationX, resUME.Entity.RotationY, resUME.Entity.RotationZ);
						if (resUME.Entity.Type == MapEntityTypes.TransferPad)
						{
							object arg = JsonConvert.DeserializeObject<object>(resUME.Entity.Data);
							Transform transform = gameObject2.transform;
							if (Game.<>o__238.<>p__1 == null)
							{
								Game.<>o__238.<>p__1 = CallSite<Func<CallSite, object, float>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(float), typeof(Game)));
							}
							Func<CallSite, object, float> target = Game.<>o__238.<>p__1.Target;
							CallSite <>p__ = Game.<>o__238.<>p__1;
							if (Game.<>o__238.<>p__0 == null)
							{
								Game.<>o__238.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(Game), new CSharpArgumentInfo[]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
								}));
							}
							float x2 = target(<>p__, Game.<>o__238.<>p__0.Target(Game.<>o__238.<>p__0, arg, "ScaleX"));
							if (Game.<>o__238.<>p__3 == null)
							{
								Game.<>o__238.<>p__3 = CallSite<Func<CallSite, object, float>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(float), typeof(Game)));
							}
							Func<CallSite, object, float> target2 = Game.<>o__238.<>p__3.Target;
							CallSite <>p__2 = Game.<>o__238.<>p__3;
							if (Game.<>o__238.<>p__2 == null)
							{
								Game.<>o__238.<>p__2 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(Game), new CSharpArgumentInfo[]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
								}));
							}
							float y = target2(<>p__2, Game.<>o__238.<>p__2.Target(Game.<>o__238.<>p__2, arg, "ScaleY"));
							if (Game.<>o__238.<>p__5 == null)
							{
								Game.<>o__238.<>p__5 = CallSite<Func<CallSite, object, float>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(float), typeof(Game)));
							}
							Func<CallSite, object, float> target3 = Game.<>o__238.<>p__5.Target;
							CallSite <>p__3 = Game.<>o__238.<>p__5;
							if (Game.<>o__238.<>p__4 == null)
							{
								Game.<>o__238.<>p__4 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(Game), new CSharpArgumentInfo[]
								{
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
									CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
								}));
							}
							transform.localScale = new Vector3(x2, y, target3(<>p__3, Game.<>o__238.<>p__4.Target(Game.<>o__238.<>p__4, arg, "ScaleZ")));
						}
					}
					for (int j = 0; j < Game.Instance.AreaData.mapEntityMachines.Count; j++)
					{
						if (Game.Instance.AreaData.mapEntityMachines[j].ID == resUME.Entity.ID)
						{
							Game.Instance.AreaData.mapEntityMachines[j] = resUME.Entity;
							UIMapEditor.go_dict.Remove(resUME.Entity.ID);
							UnityEngine.Object.Destroy(gameObject2);
							JObject jobject = JObject.Parse(resUME.Entity.Data);
							BaseMachine.Map.Remove((int)jobject["UniqueID"]);
							base.StartCoroutine(UIMapEditor.LoadEntityAsset(Game.Instance.AreaData.dbSpawns, resUME.Entity));
						}
					}
					if (UIMapEditor.Instance != null)
					{
						UIMapEditor.Instance.UpdateAndRefresh(resUME.Entity, false);
					}
					Action<string, ComMapEntity> onMapEntityChanged2 = SpellEditorBridge.OnMapEntityChanged;
					if (onMapEntityChanged2 != null)
					{
						onMapEntityChanged2("update", resUME.Entity);
					}
				}
				else if (response.cmd == 28)
				{
					ResponseDeleteMapEntity responseDeleteMapEntity = response as ResponseDeleteMapEntity;
					Action<string, ComMapEntity> onMapEntityChanged3 = SpellEditorBridge.OnMapEntityChanged;
					if (onMapEntityChanged3 != null)
					{
						onMapEntityChanged3("delete", new ComMapEntity
						{
							ID = responseDeleteMapEntity.ID
						});
					}
					foreach (ComMapEntity comMapEntity2 in Game.Instance.AreaData.mapEntityPlayerSpawners)
					{
						if (comMapEntity2.ID == responseDeleteMapEntity.ID)
						{
							Game.Instance.AreaData.mapEntityPlayerSpawners.Remove(comMapEntity2);
							break;
						}
					}
					foreach (ComMapEntity comMapEntity3 in Game.Instance.AreaData.mapEntityTransferPads)
					{
						if (comMapEntity3.ID == responseDeleteMapEntity.ID)
						{
							Game.Instance.AreaData.mapEntityTransferPads.Remove(comMapEntity3);
							break;
						}
					}
					foreach (ComMapEntity comMapEntity4 in Game.Instance.AreaData.mapEntityMachines)
					{
						if (comMapEntity4.ID == responseDeleteMapEntity.ID)
						{
							try
							{
								object arg2 = JsonConvert.DeserializeObject<object>(comMapEntity4.Data);
								if (Game.<>o__238.<>p__7 == null)
								{
									Game.<>o__238.<>p__7 = CallSite<Func<CallSite, object, string>>.Create(Binder.Convert(CSharpBinderFlags.ConvertExplicit, typeof(string), typeof(Game)));
								}
								Func<CallSite, object, string> target4 = Game.<>o__238.<>p__7.Target;
								CallSite <>p__4 = Game.<>o__238.<>p__7;
								if (Game.<>o__238.<>p__6 == null)
								{
									Game.<>o__238.<>p__6 = CallSite<Func<CallSite, object, string, object>>.Create(Binder.GetIndex(CSharpBinderFlags.None, typeof(Game), new CSharpArgumentInfo[]
									{
										CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
										CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
									}));
								}
								int key2 = int.Parse(target4(<>p__4, Game.<>o__238.<>p__6.Target(Game.<>o__238.<>p__6, arg2, "UniqueID")));
								BaseMachine baseMachine;
								if (BaseMachine.Map.TryGetValue(key2, out baseMachine))
								{
									BaseMachine.Map.Remove(key2);
								}
								if (baseMachine != null && baseMachine is InteractiveMachine)
								{
									foreach (MachineAction machineAction in ((InteractiveMachine)baseMachine).Actions)
									{
										if (machineAction is MAQuestObjective && SettingsManager.TrackedQuestID == ((MAQuestObjective)machineAction).QuestID)
										{
											Session.MyPlayerData.ClearTrackedQuest();
										}
									}
								}
							}
							catch (Exception ex3)
							{
								UnityEngine.Debug.LogError("error clearing tracked quest: " + ex3.ToString());
							}
							Game.Instance.AreaData.mapEntityMachines.Remove(comMapEntity4);
							break;
						}
					}
					UIMapEditor.DeleteGO(responseDeleteMapEntity.ID);
					if (UIMapEditor.Instance != null)
					{
						UIMapEditor.Instance.UpdateAndRefresh(null, false);
					}
				}
				else
				{
					if (response.cmd == 105)
					{
						ResponseMapEntityBatch responseMapEntityBatch = response as ResponseMapEntityBatch;
						if (responseMapEntityBatch == null)
						{
							goto IL_22A4;
						}
						List<Response> list = new List<Response>();
						if (responseMapEntityBatch.Deleted != null)
						{
							foreach (int id in responseMapEntityBatch.Deleted)
							{
								list.Add(new ResponseDeleteMapEntity(id));
							}
						}
						if (responseMapEntityBatch.Added != null)
						{
							foreach (ComMapEntityAdded comMapEntityAdded in responseMapEntityBatch.Added)
							{
								if (comMapEntityAdded != null && comMapEntityAdded.Entity != null)
								{
									list.Add(new ResponseAddMapEntity(comMapEntityAdded.Entity, comMapEntityAdded.comMachine));
								}
							}
						}
						if (responseMapEntityBatch.Updated != null)
						{
							foreach (ComMapEntity comMapEntity5 in responseMapEntityBatch.Updated)
							{
								if (comMapEntity5 != null)
								{
									list.Add(new ResponseUpdateMapEntity(comMapEntity5));
								}
							}
						}
						using (List<Response>.Enumerator enumerator15 = list.GetEnumerator())
						{
							while (enumerator15.MoveNext())
							{
								Response response2 = enumerator15.Current;
								try
								{
									this.OnReceiveResponse(response2);
								}
								catch (Exception ex4)
								{
									string str6 = "map entity batch: one entity was not applied: ";
									Exception ex5 = ex4;
									UnityEngine.Debug.LogError(str6 + ((ex5 != null) ? ex5.ToString() : null));
								}
							}
							goto IL_22A4;
						}
					}
					if (response.cmd == 64)
					{
						ResponseAggroDebug responseAggroDebug = response as ResponseAggroDebug;
						if (responseAggroDebug != null)
						{
							AggroDebug.OnServerData(responseAggroDebug.Npcs);
						}
					}
					else if (response.cmd == 66)
					{
						ResponseSaveItemColors responseSaveItemColors = response as ResponseSaveItemColors;
						if (responseSaveItemColors != null)
						{
							UIItemColorEditor.OnSaveResponse(responseSaveItemColors);
						}
					}
					else if (response.cmd == 68)
					{
						ResponseGetItemVisuals responseGetItemVisuals = response as ResponseGetItemVisuals;
						if (responseGetItemVisuals != null)
						{
							if (responseGetItemVisuals.ByIds || (ItemNameCache.Awaiting && (!(UIItemColorEditor.Instance != null) || !UIItemColorEditor.Instance.AwaitingItemSearch) && (!(UINPCColorEditor.Instance != null) || !UINPCColorEditor.Instance.AwaitingLookup)))
							{
								ItemNameCache.OnResults(responseGetItemVisuals);
							}
							else if (UIItemColorEditor.Instance != null && UIItemColorEditor.Instance.AwaitingItemSearch)
							{
								UIItemColorEditor.Instance.OnItemSearchResults(responseGetItemVisuals);
							}
							else if (UINPCColorEditor.Instance != null)
							{
								UINPCColorEditor.Instance.OnItemSearchResults(responseGetItemVisuals);
							}
						}
					}
					else if (response.cmd == 70)
					{
						ResponseGetNpcTemplates responseGetNpcTemplates = response as ResponseGetNpcTemplates;
						if (responseGetNpcTemplates != null && UINPCColorEditor.Instance != null)
						{
							UINPCColorEditor.Instance.OnTemplateSearchResults(responseGetNpcTemplates);
						}
						ResponseGetNpcTemplates responseGetNpcTemplates2 = response as ResponseGetNpcTemplates;
						if (responseGetNpcTemplates2 != null && UIDialogueEditor.Instance != null)
						{
							UIDialogueEditor.Instance.OnNpcTemplates(responseGetNpcTemplates2);
						}
					}
					else if (response.cmd == 72)
					{
						ResponseGetNpcTemplateVisual responseGetNpcTemplateVisual = response as ResponseGetNpcTemplateVisual;
						if (responseGetNpcTemplateVisual != null && UINPCColorEditor.Instance != null)
						{
							UINPCColorEditor.Instance.OnTemplateVisual(responseGetNpcTemplateVisual);
						}
					}
					else if (response.cmd == 74)
					{
						ResponseSaveNpcAppearance responseSaveNpcAppearance = response as ResponseSaveNpcAppearance;
						if (responseSaveNpcAppearance != null)
						{
							UINPCColorEditor.OnSaveResponse(responseSaveNpcAppearance);
						}
					}
					else if (response.cmd == 76)
					{
						ResponseGetBundles responseGetBundles = response as ResponseGetBundles;
						if (responseGetBundles != null)
						{
							ContentAssetPicker.OnBundleResults(responseGetBundles);
						}
					}
					else if (response.cmd == 78)
					{
						ResponseSaveDialogue responseSaveDialogue = response as ResponseSaveDialogue;
						if (responseSaveDialogue != null && DialogueSlotManager.Instance != null)
						{
							DialogueSlotManager.Instance.OnSaveResponse(responseSaveDialogue);
						}
					}
					else if (response.cmd == 42)
					{
						ResponseGetSpell responseGetSpell = response as ResponseGetSpell;
						if (responseGetSpell != null)
						{
							if (!responseGetSpell.Ok && SpellEditorBridge.QuietSaveDepth == 0)
							{
								MessageBox.Show("Error", responseGetSpell.Message, null);
							}
							SpellEditorBridge.LastLoadedHash = responseGetSpell.Hash;
							Action<bool, int, string> onSpellLoaded = SpellEditorBridge.OnSpellLoaded;
							if (onSpellLoaded != null)
							{
								onSpellLoaded(responseGetSpell.Ok, responseGetSpell.SpellID, responseGetSpell.Data);
							}
						}
					}
					else if (response.cmd == 44)
					{
						ResponseSaveSpell responseSaveSpell = response as ResponseSaveSpell;
						if (responseSaveSpell != null)
						{
							if (SpellEditorBridge.QuietSaveDepth == 0)
							{
								bool conflict = responseSaveSpell.Conflict;
								MessageBox.Show(responseSaveSpell.Ok ? "Spell Saved" : "Error", responseSaveSpell.Message, null);
							}
							SpellEditorBridge.LastWrittenHash = responseSaveSpell.Hash;
							SpellEditorBridge.LastWriteConflict = responseSaveSpell.Conflict;
							Action<bool, int, string> onSpellSaved = SpellEditorBridge.OnSpellSaved;
							if (onSpellSaved != null)
							{
								onSpellSaved(responseSaveSpell.Ok, responseSaveSpell.SpellID, responseSaveSpell.Message);
							}
						}
					}
					else if (response.cmd == 46)
					{
						ResponseDeleteSpell responseDeleteSpell = response as ResponseDeleteSpell;
						if (responseDeleteSpell != null)
						{
							if (SpellEditorBridge.QuietSaveDepth == 0)
							{
								MessageBox.Show(responseDeleteSpell.Ok ? "Spell Deleted" : "Error", responseDeleteSpell.Message, null);
							}
							Action<bool, int, string> onSpellDeleted = SpellEditorBridge.OnSpellDeleted;
							if (onSpellDeleted != null)
							{
								onSpellDeleted(responseDeleteSpell.Ok, responseDeleteSpell.SpellID, responseDeleteSpell.Message);
							}
						}
					}
					else if (response.cmd == 48)
					{
						ResponseGetMachineSpell responseGetMachineSpell = response as ResponseGetMachineSpell;
						if (responseGetMachineSpell != null)
						{
							if (!responseGetMachineSpell.Ok && SpellEditorBridge.QuietSaveDepth == 0)
							{
								MessageBox.Show("Error", responseGetMachineSpell.Message, null);
							}
							SpellEditorBridge.LastLoadedHash = responseGetMachineSpell.Hash;
							Action<bool, int, string> onMachineSpellLoaded = SpellEditorBridge.OnMachineSpellLoaded;
							if (onMachineSpellLoaded != null)
							{
								onMachineSpellLoaded(responseGetMachineSpell.Ok, responseGetMachineSpell.SpellID, responseGetMachineSpell.Data);
							}
						}
					}
					else if (response.cmd == 50)
					{
						ResponseSaveMachineSpell responseSaveMachineSpell = response as ResponseSaveMachineSpell;
						if (responseSaveMachineSpell != null)
						{
							if (SpellEditorBridge.QuietSaveDepth == 0)
							{
								bool conflict2 = responseSaveMachineSpell.Conflict;
								MessageBox.Show(responseSaveMachineSpell.Ok ? "Machine Spell Saved" : "Error", responseSaveMachineSpell.Message, null);
							}
							SpellEditorBridge.LastWrittenHash = responseSaveMachineSpell.Hash;
							SpellEditorBridge.LastWriteConflict = responseSaveMachineSpell.Conflict;
							Action<bool, int, string> onMachineSpellSaved = SpellEditorBridge.OnMachineSpellSaved;
							if (onMachineSpellSaved != null)
							{
								onMachineSpellSaved(responseSaveMachineSpell.Ok, responseSaveMachineSpell.SpellID, responseSaveMachineSpell.Message);
							}
						}
					}
					else if (response.cmd == 52)
					{
						ResponseDeleteMachineSpell responseDeleteMachineSpell = response as ResponseDeleteMachineSpell;
						if (responseDeleteMachineSpell != null)
						{
							if (SpellEditorBridge.QuietSaveDepth == 0)
							{
								MessageBox.Show(responseDeleteMachineSpell.Ok ? "Machine Spell Deleted" : "Error", responseDeleteMachineSpell.Message, null);
							}
							Action<bool, int, string> onMachineSpellDeleted = SpellEditorBridge.OnMachineSpellDeleted;
							if (onMachineSpellDeleted != null)
							{
								onMachineSpellDeleted(responseDeleteMachineSpell.Ok, responseDeleteMachineSpell.SpellID, responseDeleteMachineSpell.Message);
							}
						}
					}
					else if (response.cmd == 54)
					{
						ResponseCastMachineSpell responseCastMachineSpell = response as ResponseCastMachineSpell;
						if (responseCastMachineSpell != null && !responseCastMachineSpell.Ok)
						{
							MessageBox.Show("Error", responseCastMachineSpell.Message, null);
						}
					}
					else if (response.cmd == 56)
					{
						ResponseGetEffect responseGetEffect = response as ResponseGetEffect;
						if (responseGetEffect != null)
						{
							if (!responseGetEffect.Ok && SpellEditorBridge.QuietSaveDepth == 0)
							{
								MessageBox.Show("Error", responseGetEffect.Message, null);
							}
							SpellEditorBridge.LastLoadedHash = responseGetEffect.Hash;
							Action<bool, int, string> onEffectLoaded = SpellEditorBridge.OnEffectLoaded;
							if (onEffectLoaded != null)
							{
								onEffectLoaded(responseGetEffect.Ok, responseGetEffect.EffectID, responseGetEffect.Data);
							}
						}
					}
					else if (response.cmd == 58)
					{
						ResponseSaveEffect responseSaveEffect = response as ResponseSaveEffect;
						if (responseSaveEffect != null)
						{
							if (SpellEditorBridge.QuietSaveDepth == 0)
							{
								bool conflict3 = responseSaveEffect.Conflict;
								MessageBox.Show(responseSaveEffect.Ok ? "Effect Saved" : "Error", responseSaveEffect.Message, null);
							}
							SpellEditorBridge.LastWrittenHash = responseSaveEffect.Hash;
							SpellEditorBridge.LastWriteConflict = responseSaveEffect.Conflict;
							Action<bool, int, string> onEffectSaved = SpellEditorBridge.OnEffectSaved;
							if (onEffectSaved != null)
							{
								onEffectSaved(responseSaveEffect.Ok, responseSaveEffect.EffectID, responseSaveEffect.Message);
							}
						}
					}
					else if (response.cmd == 60)
					{
						ResponseDeleteEffect responseDeleteEffect = response as ResponseDeleteEffect;
						if (responseDeleteEffect != null)
						{
							if (SpellEditorBridge.QuietSaveDepth == 0)
							{
								MessageBox.Show(responseDeleteEffect.Ok ? "Effect Deleted" : "Error", responseDeleteEffect.Message, null);
							}
							Action<bool, int, string> onEffectDeleted = SpellEditorBridge.OnEffectDeleted;
							if (onEffectDeleted != null)
							{
								onEffectDeleted(responseDeleteEffect.Ok, responseDeleteEffect.EffectID, responseDeleteEffect.Message);
							}
						}
					}
					else if (response.cmd == 80)
					{
						ResponseValidateDoc responseValidateDoc = response as ResponseValidateDoc;
						if (responseValidateDoc != null)
						{
							Action<string, bool, int, string> onDocValidated = SpellEditorBridge.OnDocValidated;
							if (onDocValidated != null)
							{
								onDocValidated(responseValidateDoc.Kind, responseValidateDoc.Ok, responseValidateDoc.ID, responseValidateDoc.Message);
							}
						}
					}
					else if (response.cmd == 90)
					{
						ResponseLogEngineRequest responseLogEngineRequest = response as ResponseLogEngineRequest;
						if (responseLogEngineRequest != null)
						{
							Action<ResponseLogEngineRequest> onEngineRequestLogged = SpellEditorBridge.OnEngineRequestLogged;
							if (onEngineRequestLogged != null)
							{
								onEngineRequestLogged(responseLogEngineRequest);
							}
						}
					}
					else if (response.cmd == 92)
					{
						ResponseGetEngineRequests responseGetEngineRequests = response as ResponseGetEngineRequests;
						if (responseGetEngineRequests != null)
						{
							Action<ResponseGetEngineRequests> onEngineRequests = SpellEditorBridge.OnEngineRequests;
							if (onEngineRequests != null)
							{
								onEngineRequests(responseGetEngineRequests);
							}
						}
					}
					else if (response.cmd == 34)
					{
						ResponseMapAssets responseMapAssets = response as ResponseMapAssets;
						if (UIMapEditor.Instance != null)
						{
							UIMapEditor.Instance.SetMapAssetChoices(responseMapAssets.mapAssets);
						}
					}
					else if (response.cmd != 40 && response.cmd == 36)
					{
						ResponseFavoriteMapAssets responseFavoriteMapAssets = response as ResponseFavoriteMapAssets;
						if (UIMapEditor.Instance != null)
						{
							UIMapEditor.Instance.SetMapAssetFavorites(responseFavoriteMapAssets.mapAssets);
						}
					}
				}
			}
			IL_22A4:
			Action<Response> onServerToolsResponse = SpellEditorBridge.OnServerToolsResponse;
			if (onServerToolsResponse == null)
			{
				return;
			}
			onServerToolsResponse(response);
			return;
		}
		case 47:
		{
			ResponsePlayAudioClip responsePlayAudioClip = (ResponsePlayAudioClip)response;
			float num = (float)(DateTime.UtcNow.Ticks - responsePlayAudioClip.TimeStamp.Ticks) / 10000000f;
			num = num.Clamp(0f, float.MaxValue);
			float num2 = responsePlayAudioClip.Delay - num;
			num2 = num2.Clamp(0f, float.MaxValue);
			if (response.cmd == 1)
			{
				string clipName = responsePlayAudioClip.ClipName;
				SFXType sfxType = SFXType.NotClassified;
				float delay = responsePlayAudioClip.Delay;
				AudioManager.PlaySfx(new AudioClipSettings(clipName, sfxType, responsePlayAudioClip.Volume, null, null, delay, 1f, 0f, true, false, false, false, -1f, false));
				return;
			}
			if (response.cmd != 2 || Entities.Instance == null)
			{
				return;
			}
			Entity entityByID = Entities.Instance.GetEntityByID(responsePlayAudioClip.EntityID);
			if (entityByID != null && entityByID.wrapperTransform != null)
			{
				string clipName2 = responsePlayAudioClip.ClipName;
				SFXType sfxType2 = SFXType.UI;
				Transform wrapperTransform = entityByID.wrapperTransform;
				float delay = num2;
				AudioManager.PlaySfx(new AudioClipSettings(clipName2, sfxType2, responsePlayAudioClip.Volume, null, wrapperTransform, delay, 1f, 0f, true, false, false, false, -1f, false));
				return;
			}
			return;
		}
		case 48:
			this.HandleResponseSheathing(response);
			return;
		case 50:
			HousingManager.Instance.HandleHousingResponse(response);
			return;
		case 51:
			if (response.cmd == 1)
			{
				ResponseMail responseMail = (ResponseMail)response;
				Session.MyPlayerData.mailbox = ((responseMail.mailbox == null) ? new List<MailMessage>() : responseMail.mailbox);
				if (responseMail.rewardItems != null && responseMail.rewardItems.Count > 0)
				{
					foreach (Item item2 in responseMail.rewardItems)
					{
						Items.Add(item2);
					}
				}
				Action onResponseMail = UIMail.OnResponseMail;
				if (onResponseMail == null)
				{
					return;
				}
				onResponseMail();
				return;
			}
			else
			{
				if (response.cmd == 8)
				{
					Session.MyPlayerData.mailSetting = ((ResponseMailSettingUpdate)response).MailSetting;
					return;
				}
				if (response.cmd != 2)
				{
					return;
				}
				Action<ResponseMailSend> onResponseMailSend = UIMail.OnResponseMailSend;
				if (onResponseMailSend == null)
				{
					return;
				}
				onResponseMailSend((ResponseMailSend)response);
				return;
			}
			break;
		case 52:
		{
			ResponseBagSpaceUpdate rBagSpace = (ResponseBagSpaceUpdate)response;
			Session.MyPlayerData.UpdateBagSpace(rBagSpace);
			return;
		}
		case 53:
		{
			ResponseEntityPhaseChange responseEntityPhaseChange = (ResponseEntityPhaseChange)response;
			Player playerById10 = this.entities.GetPlayerById(responseEntityPhaseChange.ID);
			if (playerById10 == null)
			{
				return;
			}
			EntityController entitycontroller = playerById10.entitycontroller;
			if (entitycontroller == null)
			{
				return;
			}
			entitycontroller.SetAnimPhaseState((Entity.PhaseState)responseEntityPhaseChange.newPhase);
			return;
		}
		case 54:
			if (response.cmd == 2)
			{
				ResponseLiveEventEditor response3 = (ResponseLiveEventEditor)response;
				Session.MyPlayerData.OpenLiveEventEditor(response3);
				return;
			}
			if (response.cmd == 3)
			{
				ResponseLiveEventEditorAddUpdate response4 = (ResponseLiveEventEditorAddUpdate)response;
				Session.MyPlayerData.LiveEventAddUpdate(response4);
				return;
			}
			if (response.cmd == 4)
			{
				ResponseLiveEventPlay responseLiveEventPlay = (ResponseLiveEventPlay)response;
				Session.MyPlayerData.LiveEventAddPlayer(responseLiveEventPlay);
				LiveEventClientPlayer player3;
				if (Game.Instance.IsLiveEventsReady && Session.MyPlayerData.LiveEventsData.LiveEventPlayers.TryGetValue(responseLiveEventPlay.LiveEventID, out player3))
				{
					Game.Instance.LiveEventMonobehaviour.StartLiveEvent(responseLiveEventPlay.LiveEventID, player3);
					return;
				}
				return;
			}
			else
			{
				if (response.cmd == 6)
				{
					ResponseLiveEventStop responseLiveEventStop = (ResponseLiveEventStop)response;
					Session.MyPlayerData.LiveEventStop(responseLiveEventStop.LiveEventID);
					return;
				}
				if (response.cmd == 7)
				{
					ResponseLiveEventData response5 = (ResponseLiveEventData)response;
					Session.MyPlayerData.LiveEventData(response5);
					return;
				}
				return;
			}
			break;
		default:
			return;
		}
		if (response.cmd == 2)
		{
			ResponseCommandDialog dComm = (ResponseCommandDialog)response;
			DialogueSlotManager.Instance.IncomingMessage(dComm);
			return;
		}
		if (response.cmd == 4)
		{
			ChatCommands.ShowHelp(((ResponseCommandHelp)response).chatCmd);
			return;
		}
		if (response.cmd == 5)
		{
			ChatCommands.SetServerCommands(((ResponseGetChatCommands)response).commands);
			return;
		}
		return;
		IL_53C0:
		this.HandleResponsePlayer(response);
	}

	// Token: 0x06001912 RID: 6418 RVA: 0x000A0C50 File Offset: 0x0009EE50
	public void SendItemUseRequest(InventoryItem iItem)
	{
		if (iItem.SpellID > 0)
		{
			this.combat.CastItem(iItem);
			return;
		}
		if (iItem.Action == null)
		{
			return;
		}
		if (iItem.Action is ItemActionTransfer)
		{
			this.SendItemTransferRequest(iItem);
		}
		if (iItem.Action is ItemActionChatCommand)
		{
			ChatCommands.ProcessCommand(((ItemActionChatCommand)iItem.Action).Command.Split(new char[]
			{
				'/',
				' '
			}, StringSplitOptions.RemoveEmptyEntries).ToList<string>());
			this.aec.sendRequest(new RequestItemUse(iItem.CharItemID));
			return;
		}
		this.aec.sendRequest(new RequestItemUse(iItem.CharItemID));
	}

	// Token: 0x06001913 RID: 6419 RVA: 0x000A0CFC File Offset: 0x0009EEFC
	private void SendItemTransferRequest(InventoryItem iItem)
	{
		ItemActionTransfer itemActionTransfer = iItem.Action as ItemActionTransfer;
		if (itemActionTransfer == null)
		{
			return;
		}
		if (this.entities.me.serverState == Entity.State.InCombat)
		{
			Notification.ShowText("Cannot travel during combat", 3f);
			return;
		}
		if (this.entities.me.serverState == Entity.State.Dead)
		{
			Notification.ShowText("Cannot travel while dead", 3f);
			return;
		}
		if (itemActionTransfer.MapID == this.areaData.id && itemActionTransfer.CellID == this.areaData.currentCellID)
		{
			Notification.ShowText("You are already in " + this.areaData.displayName, 3f);
			return;
		}
		if (this.areaData.isDungeon)
		{
			Confirmation.Show("Warning", "You will lose any unsaved progress in this dungeon. Are you sure you want to leave this area?", delegate(bool conf)
			{
				if (conf)
				{
					this.aec.sendRequest(new RequestItemUse(iItem.CharItemID));
				}
			}, false, true, false);
			return;
		}
		this.aec.sendRequest(new RequestItemUse(iItem.CharItemID));
	}

	// Token: 0x06001914 RID: 6420 RVA: 0x000A0E05 File Offset: 0x0009F005
	public void SendInfuseItemRequest(InventoryItem item)
	{
		this.aec.sendRequest(new RequestItemInfuse(item.CharItemID));
	}

	// Token: 0x06001915 RID: 6421 RVA: 0x000A0E1D File Offset: 0x0009F01D
	public void SendExtractItemRequest(InventoryItem item)
	{
		this.aec.sendRequest(new RequestItemExtract(item.CharItemID));
	}

	// Token: 0x06001916 RID: 6422 RVA: 0x000A0E35 File Offset: 0x0009F035
	public void SendItemModiferRerollRequest(InventoryItem item)
	{
		this.aec.sendRequest(new RequestItemModifierReroll(item.CharItemID));
	}

	// Token: 0x06001917 RID: 6423 RVA: 0x000A0E4D File Offset: 0x0009F04D
	public void SendItemModifierRerollConfirmation()
	{
		this.aec.sendRequest(new RequestItemModifierConfirm());
	}

	// Token: 0x06001918 RID: 6424 RVA: 0x000A0E5F File Offset: 0x0009F05F
	public void SendLeaderboardRefreshRequest(int boardType)
	{
		this.aec.sendRequest(new RequestLeaderboard(boardType));
	}

	// Token: 0x06001919 RID: 6425 RVA: 0x000A0E72 File Offset: 0x0009F072
	public void SendEquipBestRequest()
	{
		this.aec.sendRequest(new Request(10, 12));
	}

	// Token: 0x0600191A RID: 6426 RVA: 0x000A0E88 File Offset: 0x0009F088
	public void SendEquipRequest(long CharItemID, InventoryItem.Equip equipId)
	{
		RequestItemEquip requestItemEquip = new RequestItemEquip();
		requestItemEquip.CharItemID = CharItemID;
		requestItemEquip.EquipID = equipId;
		this.aec.sendRequest(requestItemEquip);
	}

	// Token: 0x0600191B RID: 6427 RVA: 0x000A0EB8 File Offset: 0x0009F0B8
	public void ReportErrorToDB_Socket(string errorTitle, string errorMessage, string stacktrace, string context, string form)
	{
		RequestReportError requestReportError = ErrorReporting.Instance.GetRequestReportError("SOCKET REPORT: " + errorTitle, errorMessage, stacktrace, context, form);
		if (this.aec != null)
		{
			this.aec.sendRequest(requestReportError);
		}
	}

	// Token: 0x0600191C RID: 6428 RVA: 0x000A0EFB File Offset: 0x0009F0FB
	private IEnumerator ReportAdvertizerInstallAttribution()
	{
		using (UnityWebRequest www = UnityWebRequest.Get(string.Concat(new string[]
		{
			Main.WebServiceURL,
			"/Game/SaveUserEvent?CharID=",
			Session.MyPlayerData.ID.ToString(),
			"&UserID=",
			Session.MyPlayerData.UserID.ToString(),
			"&Session=",
			UnityWebRequest.EscapeURL(Session.Account.strToken)
		})))
		{
			"URL: " + www.url;
			yield return www.SendWebRequest();
			if (www.error != null)
			{
				UnityEngine.Debug.LogError("ReportAdvertizerInstallAttribution error: " + www.error);
				yield break;
			}
			UnityEngine.Debug.Log("ReportAdvertizerInstallAttribution success");
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x0600191D RID: 6429 RVA: 0x000A0F04 File Offset: 0x0009F104
	public void SendUnequipRequest(long CharItemID)
	{
		RequestItemUnequip requestItemUnequip = new RequestItemUnequip();
		requestItemUnequip.CharItemID = CharItemID;
		if (this.aec != null)
		{
			this.aec.sendRequest(requestItemUnequip);
		}
	}

	// Token: 0x0600191E RID: 6430 RVA: 0x000A0F38 File Offset: 0x0009F138
	public void SendItemRemoveRequest(long CharItemID)
	{
		RequestItemRemove requestItemRemove = new RequestItemRemove();
		requestItemRemove.CharItemID = CharItemID;
		this.aec.sendRequest(requestItemRemove);
	}

	// Token: 0x0600191F RID: 6431 RVA: 0x000A0F5E File Offset: 0x0009F15E
	public void SendItemDustRequest(long CharItemID)
	{
		this.aec.sendRequest(new RequestDustLootBoxItem(CharItemID));
	}

	// Token: 0x06001920 RID: 6432 RVA: 0x000A0F71 File Offset: 0x0009F171
	public void SendShopLoadRequest(int ShopID, ShopType shopType = ShopType.Shop)
	{
		this.aec.sendRequest(new RequestShopLoad(ShopID, shopType));
	}

	// Token: 0x06001921 RID: 6433 RVA: 0x000A0F88 File Offset: 0x0009F188
	public void SendBuyRequest(int ShopID, int shopItemID, int Qty, ShopType shopType = ShopType.Shop)
	{
		RequestTradeBuy requestTradeBuy = new RequestTradeBuy();
		requestTradeBuy.ShopID = ShopID;
		requestTradeBuy.ShopType = shopType;
		requestTradeBuy.ShopItemID = shopItemID;
		requestTradeBuy.Qty = Qty;
		this.aec.sendRequest(requestTradeBuy);
	}

	// Token: 0x06001922 RID: 6434 RVA: 0x000A0FC4 File Offset: 0x0009F1C4
	public void SendSellRequest(long CharItemID, int qty = 1)
	{
		RequestTradeSell requestTradeSell = new RequestTradeSell();
		requestTradeSell.CharItemID = CharItemID;
		requestTradeSell.Qty = qty;
		this.aec.sendRequest(requestTradeSell);
	}

	// Token: 0x06001923 RID: 6435 RVA: 0x000A0FF4 File Offset: 0x0009F1F4
	public void SendQuestLoadRequest(List<int> questIDs)
	{
		if (questIDs == null || questIDs.Count < 0)
		{
			return;
		}
		RequestQuestLoad requestQuestLoad = new RequestQuestLoad();
		requestQuestLoad.QuestIDs = questIDs;
		this.aec.sendRequest(requestQuestLoad);
	}

	// Token: 0x06001924 RID: 6436 RVA: 0x000A1028 File Offset: 0x0009F228
	public void SendHouseQuestAcceptRequest()
	{
		RequestHouseCommand r = new RequestHouseCommand(Com.CmdHousing.HouseQuest, 0, 0, 0, 0);
		this.aec.sendRequest(r);
	}

	// Token: 0x06001925 RID: 6437 RVA: 0x000A1050 File Offset: 0x0009F250
	public void SendQuestAcceptRequest(int questID)
	{
		RequestQuestAccept requestQuestAccept = new RequestQuestAccept();
		requestQuestAccept.QuestID = questID;
		this.aec.sendRequest(requestQuestAccept);
	}

	// Token: 0x06001926 RID: 6438 RVA: 0x000A1078 File Offset: 0x0009F278
	public void SendQuestAbandonRequest(int questID)
	{
		RequestQuestAbandon requestQuestAbandon = new RequestQuestAbandon();
		requestQuestAbandon.QuestID = questID;
		this.aec.sendRequest(requestQuestAbandon);
	}

	// Token: 0x06001927 RID: 6439 RVA: 0x000A10A0 File Offset: 0x0009F2A0
	public void SendQuestCompleteRequest(int questID)
	{
		RequestQuestComplete requestQuestComplete = new RequestQuestComplete();
		requestQuestComplete.QuestID = questID;
		this.aec.sendRequest(requestQuestComplete);
	}

	// Token: 0x06001928 RID: 6440 RVA: 0x000A10C8 File Offset: 0x0009F2C8
	public void SendQuestCompleteRequest(int questID, Queue<int> itemIDs)
	{
		RequestQuestComplete requestQuestComplete = new RequestQuestComplete();
		requestQuestComplete.QuestID = questID;
		requestQuestComplete.ChosenRewardIDs = itemIDs;
		this.aec.sendRequest(requestQuestComplete);
	}

	// Token: 0x06001929 RID: 6441 RVA: 0x000A10F5 File Offset: 0x0009F2F5
	public void SendLootItemRequest(int lootBagID, int lootItemID)
	{
		this.aec.sendRequest(new RequestLootItem(lootBagID, lootItemID));
	}

	// Token: 0x0600192A RID: 6442 RVA: 0x000A1109 File Offset: 0x0009F309
	public void SendLootBagRequest(int lootBagID)
	{
		this.aec.sendRequest(new RequestLootBag(lootBagID));
	}

	// Token: 0x0600192B RID: 6443 RVA: 0x000A111C File Offset: 0x0009F31C
	public void SendLootAllItemsRequest()
	{
		this.aec.sendRequest(new Request(16, 5));
	}

	// Token: 0x0600192C RID: 6444 RVA: 0x000A1134 File Offset: 0x0009F334
	public void SendClassEquipRequest(int id)
	{
		RequestClassEquip requestClassEquip = new RequestClassEquip();
		requestClassEquip.ClassID = id;
		this.aec.sendRequest(requestClassEquip);
	}

	// Token: 0x0600192D RID: 6445 RVA: 0x000A115C File Offset: 0x0009F35C
	public void SendClassAddRequest(int id)
	{
		RequestClassAdd requestClassAdd = new RequestClassAdd();
		requestClassAdd.ClassID = id;
		this.aec.sendRequest(requestClassAdd);
	}

	// Token: 0x0600192E RID: 6446 RVA: 0x000A1182 File Offset: 0x0009F382
	public void SendEmoteRequest(int em)
	{
		this.aec.sendRequest(new RequestEmote(em));
	}

	// Token: 0x0600192F RID: 6447 RVA: 0x000A1195 File Offset: 0x0009F395
	public void SendEntityPhaseChangeRequest(int newPhase)
	{
		this.aec.sendRequest(new RequestEntityPhaseChange(newPhase));
	}

	// Token: 0x06001930 RID: 6448 RVA: 0x000A11A8 File Offset: 0x0009F3A8
	public void SendSheatheRequest()
	{
	}

	// Token: 0x06001931 RID: 6449 RVA: 0x000A11AA File Offset: 0x0009F3AA
	public void SendUnsheatheRequest()
	{
	}

	// Token: 0x06001932 RID: 6450 RVA: 0x000A11AC File Offset: 0x0009F3AC
	public void SendRespawnRequest()
	{
		this.aec.sendRequest(new RequestPlayerRespawn());
	}

	// Token: 0x06001933 RID: 6451 RVA: 0x000A11BE File Offset: 0x0009F3BE
	public void SendPvPMatchLeaveRequest()
	{
		this.aec.sendRequest(new RequestPvpMatchLeave());
	}

	// Token: 0x06001934 RID: 6452 RVA: 0x000A11D0 File Offset: 0x0009F3D0
	public void SendBitFlagUpdateRequest(string name, byte index, bool value)
	{
		if (string.IsNullOrEmpty(name) || index == 0)
		{
			return;
		}
		if (Session.MyPlayerData.CheckBitFlag(name, index) == value)
		{
			return;
		}
		this.aec.sendRequest(new RequestBitFlagUpdate(name, index, value));
	}

	// Token: 0x06001935 RID: 6453 RVA: 0x000A1204 File Offset: 0x0009F404
	public void SendMapsListRequest()
	{
		RequestAreaList r = new RequestAreaList();
		this.aec.sendRequest(r);
	}

	// Token: 0x06001936 RID: 6454 RVA: 0x000A1224 File Offset: 0x0009F424
	public void SendPartyGotoRequest(int charID)
	{
		if (this.entities.me.serverState == Entity.State.InCombat)
		{
			Notification.ShowText("Cannot travel during combat", 3f);
			return;
		}
		if (this.entities.me.serverState == Entity.State.Dead)
		{
			Notification.ShowText("Cannot travel while dead", 3f);
			return;
		}
		if (this.entities.me.serverState == Entity.State.Interacting)
		{
			Notification.ShowText("Cannot travel during interactions", 3f);
			return;
		}
		this.aec.sendRequest(new RequestPartyGoto(charID));
	}

	// Token: 0x06001937 RID: 6455 RVA: 0x000A12AC File Offset: 0x0009F4AC
	public void SendGotoRequest(int charID, string code)
	{
		if (this.entities.me.serverState == Entity.State.InCombat)
		{
			Notification.ShowText("Cannot travel during combat", 3f);
			return;
		}
		if (this.entities.me.serverState == Entity.State.Dead)
		{
			Notification.ShowText("Cannot travel while dead", 3f);
			return;
		}
		if (this.entities.me.serverState == Entity.State.Interacting)
		{
			Notification.ShowText("Cannot travel during interactions", 3f);
			return;
		}
		this.aec.sendRequest(new RequestGoto(charID, code));
	}

	// Token: 0x06001938 RID: 6456 RVA: 0x000A1334 File Offset: 0x0009F534
	public void SendPvPDuelChallengeRequest(string challengeeName)
	{
		if (this.entities.me.serverState == Entity.State.InCombat)
		{
			Chat.AddMessage("Cannot start a duel during combat");
			return;
		}
		if (this.entities.me.serverState == Entity.State.Dead)
		{
			Chat.AddMessage("Cannot start a duel while dead");
			return;
		}
		Chat.AddMessage(InterfaceColors.Chat.Yellow.ToBBCode() + string.Format("You have challenged {0} to a duel.", challengeeName));
		this.aec.sendRequest(new RequestPvPDuelChallenge(challengeeName));
	}

	// Token: 0x06001939 RID: 6457 RVA: 0x000A13B0 File Offset: 0x0009F5B0
	public void SendPvPDuelAcceptRequest(int challengerId, bool accept)
	{
		if (accept && this.entities.me.serverState == Entity.State.InCombat)
		{
			Notification.ShowText("Cannot start a duel during combat", 3f);
			return;
		}
		if (accept && this.entities.me.serverState == Entity.State.Dead)
		{
			Notification.ShowText("Cannot start a duel while dead", 3f);
			return;
		}
		this.aec.sendRequest(new RequestPvPDuelAccept(challengerId, accept));
	}

	// Token: 0x0600193A RID: 6458 RVA: 0x000A141B File Offset: 0x0009F61B
	public void SendDuelForfeitRequest()
	{
		if (Entities.Instance.me.DuelOpponentID == -1)
		{
			return;
		}
		this.aec.sendRequest(new RequestDuelForfeit());
	}

	// Token: 0x0600193B RID: 6459 RVA: 0x000A1440 File Offset: 0x0009F640
	public void SendAreaJoinCommand(string areaname)
	{
		if (this.entities.me.serverState == Entity.State.InCombat)
		{
			Notification.ShowText("Cannot travel during combat", 3f);
			return;
		}
		if (this.entities.me.serverState == Entity.State.Dead)
		{
			Notification.ShowText("Cannot travel while dead", 3f);
			return;
		}
		if (this.areaData.isDungeon)
		{
			Confirmation.Show("Warning", "You will lose any unsaved progress in this dungeon. Are you sure you want to leave this area?", delegate(bool conf)
			{
				if (conf)
				{
					RequestCmd requestCmd2 = new RequestCmd();
					requestCmd2.cmd = 2;
					requestCmd2.args.Add(areaname);
					this.aec.sendRequest(requestCmd2);
				}
			}, false, true, false);
			return;
		}
		RequestCmd requestCmd = new RequestCmd();
		requestCmd.cmd = 2;
		requestCmd.args.Add(areaname);
		this.aec.sendRequest(requestCmd);
	}

	// Token: 0x0600193C RID: 6460 RVA: 0x000A1500 File Offset: 0x0009F700
	public void SendVoteKickCommand(string player)
	{
		RequestCmd requestCmd = new RequestCmd();
		requestCmd.cmd = 3;
		requestCmd.args.Add(player);
		this.aec.sendRequest(requestCmd);
	}

	// Token: 0x0600193D RID: 6461 RVA: 0x000A1532 File Offset: 0x0009F732
	public void SendItemDailyRewardRequest()
	{
		this.aec.sendRequest(new RequestItemDailyReward());
	}

	// Token: 0x0600193E RID: 6462 RVA: 0x000A1544 File Offset: 0x0009F744
	public void SendAreaJoinRequest(int id, bool isPrivate = false, bool enterScaled = false)
	{
		if (this.entities.me.serverState == Entity.State.InCombat)
		{
			Notification.ShowText("Cannot travel during combat", 3f);
			return;
		}
		if (this.entities.me.serverState == Entity.State.Dead)
		{
			Notification.ShowText("Cannot travel while dead", 3f);
			return;
		}
		if (!this.areaData.isDungeon)
		{
			this.aec.sendRequest(new RequestAreaJoin(id, isPrivate, enterScaled));
			return;
		}
		if (!isPrivate && PartyManager.IsInParty)
		{
			Confirmation.Show("Public Dungeon.", "Entering a public dungeon instance will remove you from the current party. Would you like to continue?", delegate(bool b)
			{
				if (b)
				{
					this.aec.sendRequest(new RequestAreaJoin(id, isPrivate, enterScaled));
				}
			}, false, true, false);
			return;
		}
		Confirmation.Show("Warning", "You will lose any unsaved progress in this dungeon. Are you sure you want to leave this area?", delegate(bool conf)
		{
			if (conf)
			{
				this.aec.sendRequest(new RequestAreaJoin(id, isPrivate, enterScaled));
			}
		}, false, true, false);
	}

	// Token: 0x0600193F RID: 6463 RVA: 0x000A1638 File Offset: 0x0009F838
	public void SendTransferMapRequest(int mapID, int cellID, int spawnID, bool showConfirmation)
	{
		if (this.entities.me.serverState == Entity.State.Dead)
		{
			Notification.ShowText("Cannot travel while dead", 3f);
			return;
		}
		if (this.areaData.isDungeon && mapID != Game.instance.areaData.id)
		{
			Confirmation.Show("Warning", "You will lose any unsaved progress in this dungeon. Are you sure you want to leave this area?", delegate(bool conf)
			{
				if (conf)
				{
					this.aec.sendRequest(new RequestEntityTransferMap(mapID, cellID, spawnID));
				}
			}, false, true, false);
			return;
		}
		if (showConfirmation)
		{
			Confirmation.Show("Travel", "Are you sure you want to leave this area?", delegate(bool conf)
			{
				if (conf)
				{
					this.aec.sendRequest(new RequestEntityTransferMap(mapID, cellID, spawnID));
				}
			}, false, true, false);
			return;
		}
		this.aec.sendRequest(new RequestEntityTransferMap(mapID, cellID, spawnID));
	}

	// Token: 0x06001940 RID: 6464 RVA: 0x000A1712 File Offset: 0x0009F912
	public void SendExitInstanceRequest()
	{
		if (this.areaData.IsInstance)
		{
			this.aec.sendRequest(new Request(7, 6));
		}
	}

	// Token: 0x06001941 RID: 6465 RVA: 0x000A1734 File Offset: 0x0009F934
	public void SendIATransferPadRequest(string id, int areaID, int cellID, int spawnID)
	{
		RequestIATransferPad requestIATransferPad = new RequestIATransferPad();
		requestIATransferPad.UniqueID = id;
		requestIATransferPad.AreaID = areaID;
		requestIATransferPad.CellID = cellID;
		requestIATransferPad.SpawnID = spawnID;
		this.aec.sendRequest(requestIATransferPad);
	}

	// Token: 0x06001942 RID: 6466 RVA: 0x000A1770 File Offset: 0x0009F970
	public void SendRequestEffectRemove(int effectID)
	{
		this.aec.sendRequest(new RequestEffectRemove(effectID));
	}

	// Token: 0x06001943 RID: 6467 RVA: 0x000A1783 File Offset: 0x0009F983
	public void SendEntityKillRequest()
	{
		this.aec.sendRequest(new Request(17, 13));
	}

	// Token: 0x06001944 RID: 6468 RVA: 0x000A1799 File Offset: 0x0009F999
	public void SendEntityPortraitUpdateRequest(int portrait)
	{
		this.aec.sendRequest(new RequestEntityPortraitUpdate(portrait));
	}

	// Token: 0x06001945 RID: 6469 RVA: 0x000A17AC File Offset: 0x0009F9AC
	public void SendEntityTitleUpdateRequest(int title)
	{
		this.aec.sendRequest(new RequestEntityTitleUpdate(title));
	}

	// Token: 0x06001946 RID: 6470 RVA: 0x000A17C0 File Offset: 0x0009F9C0
	internal void SendMergeShopsRequest(int msid)
	{
		RequestMergeShopLoad requestMergeShopLoad = new RequestMergeShopLoad();
		requestMergeShopLoad.MergeShopID = msid;
		this.aec.sendRequest(requestMergeShopLoad);
	}

	// Token: 0x06001947 RID: 6471 RVA: 0x000A17E8 File Offset: 0x0009F9E8
	internal void SendMergeRequest(int msid, int mid)
	{
		RequestMerge requestMerge = new RequestMerge();
		requestMerge.ShopID = msid;
		requestMerge.MergeID = mid;
		this.aec.sendRequest(requestMerge);
	}

	// Token: 0x06001948 RID: 6472 RVA: 0x000A1818 File Offset: 0x0009FA18
	public void SendMergeClaimRequest(int mergeID)
	{
		RequestMergeClaim requestMergeClaim = new RequestMergeClaim();
		requestMergeClaim.MergeID = mergeID;
		this.aec.sendRequest(requestMergeClaim);
	}

	// Token: 0x06001949 RID: 6473 RVA: 0x000A1840 File Offset: 0x0009FA40
	public void SendMergeBuyOutRequest(int shopID, int mergeID)
	{
		RequestMergeBuyOut requestMergeBuyOut = new RequestMergeBuyOut();
		requestMergeBuyOut.ShopID = shopID;
		requestMergeBuyOut.MergeID = mergeID;
		this.aec.sendRequest(requestMergeBuyOut);
	}

	// Token: 0x0600194A RID: 6474 RVA: 0x000A1870 File Offset: 0x0009FA70
	public void SendMergeSpeedupRequest(int mergeID)
	{
		RequestMergeSpeedup requestMergeSpeedup = new RequestMergeSpeedup();
		requestMergeSpeedup.MergeID = mergeID;
		this.aec.sendRequest(requestMergeSpeedup);
	}

	// Token: 0x0600194B RID: 6475 RVA: 0x000A1898 File Offset: 0x0009FA98
	public void SendFriendListRequest()
	{
		RequestFriendList requestFriendList = new RequestFriendList();
		requestFriendList.CharID = Session.MyPlayerData.ID;
		this.aec.sendRequest(requestFriendList);
	}

	// Token: 0x0600194C RID: 6476 RVA: 0x000A18C8 File Offset: 0x0009FAC8
	public void SendFriendRequest(int id)
	{
		if (Session.MyPlayerData.CanAddMoreFriends)
		{
			RequestFriend requestFriend = new RequestFriend();
			requestFriend.CharID = Session.MyPlayerData.ID;
			requestFriend.FriendID = id;
			this.aec.sendRequest(requestFriend);
		}
	}

	// Token: 0x0600194D RID: 6477 RVA: 0x000A190C File Offset: 0x0009FB0C
	public void SendFriendRequest(string name)
	{
		if (Session.MyPlayerData.CanAddMoreFriends)
		{
			RequestFriend requestFriend = new RequestFriend();
			requestFriend.CharID = Session.MyPlayerData.ID;
			requestFriend.FriendID = -1;
			requestFriend.Name = name;
			this.aec.sendRequest(requestFriend);
		}
	}

	// Token: 0x0600194E RID: 6478 RVA: 0x000A1958 File Offset: 0x0009FB58
	public void SendPartyInviteRequest(string name)
	{
		RequestPartyInvite requestPartyInvite = new RequestPartyInvite();
		requestPartyInvite.FromID = Session.MyPlayerData.ID;
		requestPartyInvite.To = name;
		this.aec.sendRequest(requestPartyInvite);
	}

	// Token: 0x0600194F RID: 6479 RVA: 0x000A1990 File Offset: 0x0009FB90
	public void SendGuildInviteRequest(string name)
	{
		RequestGuildInvite r = new RequestGuildInvite(Session.MyPlayerData.ID, name);
		this.aec.sendRequest(r);
	}

	// Token: 0x06001950 RID: 6480 RVA: 0x000A19BC File Offset: 0x0009FBBC
	public void SendPartyJoinRequest(int leaderid, bool accept = true)
	{
		RequestPartyJoin requestPartyJoin = new RequestPartyJoin();
		requestPartyJoin.LeaderID = leaderid;
		requestPartyJoin.Accept = accept;
		this.aec.sendRequest(requestPartyJoin);
	}

	// Token: 0x06001951 RID: 6481 RVA: 0x000A19EC File Offset: 0x0009FBEC
	public void SendPartyRemoveRequest(int charID)
	{
		RequestPartyRemove requestPartyRemove = new RequestPartyRemove();
		requestPartyRemove.CharID = charID;
		this.aec.sendRequest(requestPartyRemove);
	}

	// Token: 0x06001952 RID: 6482 RVA: 0x000A1A14 File Offset: 0x0009FC14
	public void SendPartyPromoteRequest(int charID)
	{
		RequestPartyPromote requestPartyPromote = new RequestPartyPromote();
		requestPartyPromote.CharID = charID;
		this.aec.sendRequest(requestPartyPromote);
	}

	// Token: 0x06001953 RID: 6483 RVA: 0x000A1A3C File Offset: 0x0009FC3C
	public void SendNPCDialogueStartRequest(int spawnID, bool objective)
	{
		RequestNPCDialogueStart r = new RequestNPCDialogueStart(spawnID, objective);
		this.aec.sendRequest(r);
	}

	// Token: 0x06001954 RID: 6484 RVA: 0x000A1A60 File Offset: 0x0009FC60
	public void SendNPCDialogueEndRequest(int spawnID)
	{
		RequestNPCDialogueEnd r = new RequestNPCDialogueEnd(spawnID);
		this.aec.sendRequest(r);
	}

	// Token: 0x06001955 RID: 6485 RVA: 0x000A1A80 File Offset: 0x0009FC80
	private void SyncIgnore()
	{
		RequestFriendSyncIgnore requestFriendSyncIgnore = new RequestFriendSyncIgnore();
		requestFriendSyncIgnore.CharID = Session.MyPlayerData.ID;
		requestFriendSyncIgnore.ignoreList = SettingsManager.ignoreList;
		requestFriendSyncIgnore.isFriendRequestEnabled = SettingsManager.CanGetFriendRequests;
		requestFriendSyncIgnore.isWhisperEnabled = SettingsManager.CanGetWhispers;
		requestFriendSyncIgnore.isPartyInviteEnabled = SettingsManager.CanGetPartyInvites;
		requestFriendSyncIgnore.isGuildInviteEnabled = SettingsManager.CanGetGuildInvites;
		requestFriendSyncIgnore.isGotoEnabled = SettingsManager.IsGotoOn;
		this.aec.sendRequest(requestFriendSyncIgnore);
	}

	// Token: 0x06001956 RID: 6486 RVA: 0x000A1B0A File Offset: 0x0009FD0A
	public void SendCreateGuildRequest(string guildName, string tag)
	{
		if (Session.MyPlayerData.Guild == null)
		{
			this.aec.sendRequest(new RequestJoinGuild(guildName, tag));
			return;
		}
		Chat.AddMessage("You are already in a guild.");
	}

	// Token: 0x06001957 RID: 6487 RVA: 0x000A1B35 File Offset: 0x0009FD35
	public void SendJoinGuildRequest(int charID, int guildID, byte role = 0, bool accepted = true)
	{
		if (!accepted)
		{
			return;
		}
		if (Session.MyPlayerData.Guild == null)
		{
			this.aec.sendRequest(new RequestJoinGuild(charID, guildID, role));
			return;
		}
		Chat.AddMessage("You are already in a guild.");
	}

	// Token: 0x06001958 RID: 6488 RVA: 0x000A1B68 File Offset: 0x0009FD68
	public void SendLeaveGuildRequest()
	{
		if (Session.MyPlayerData.Guild != null)
		{
			this.aec.sendRequest(new RequestLeaveGuild(Session.MyPlayerData.ID, Session.MyPlayerData.Guild.guildID));
			return;
		}
		Chat.AddMessage("You are not in a guild.");
	}

	// Token: 0x06001959 RID: 6489 RVA: 0x000A1BB8 File Offset: 0x0009FDB8
	public void SendKickGuildMemberRequest(int memberID)
	{
		if (Session.MyPlayerData.Guild != null)
		{
			this.aec.sendRequest(new RequestLeaveGuild(memberID, Session.MyPlayerData.ID, Session.MyPlayerData.Guild.guildID));
			return;
		}
		Chat.AddMessage("You are not in a guild.");
	}

	// Token: 0x0600195A RID: 6490 RVA: 0x000A1C06 File Offset: 0x0009FE06
	public void SendDailyTaskUpdateRequest(int taskID)
	{
		this.aec.sendRequest(new ResponseDailyTaskCompleteButton(taskID));
	}

	// Token: 0x0600195B RID: 6491 RVA: 0x000A1C19 File Offset: 0x0009FE19
	public void SendGetChatCommandsRequest()
	{
		this.aec.sendRequest(new RequestGetChatCommands());
	}

	// Token: 0x0600195C RID: 6492 RVA: 0x000A1C2C File Offset: 0x0009FE2C
	private void HandleResponsePlayer(Response response)
	{
		switch (response.cmd)
		{
		case 1:
		{
			ResponseProductOfferSet responseProductOfferSet = (ResponseProductOfferSet)response;
			Session.MyPlayerData.SetStarterPack(responseProductOfferSet.ProductID, responseProductOfferSet.ExpireUTC);
			return;
		}
		case 2:
		{
			ResponseTimedChoice responseTimedChoice = response as ResponseTimedChoice;
			if (responseTimedChoice != null)
			{
				if (this.uigame != null)
				{
					if (responseTimedChoice.choiceType == ResponseTimedChoice.ChoiceType.QueueReadyCheck)
					{
						AudioManager.PlaySfx("SFX_PVP_QueueReady");
					}
					this.uigame.timePanel.Init(responseTimedChoice.title, responseTimedChoice.description, responseTimedChoice.time);
					return;
				}
				Game.Instance.DelayedUIResponses.Add(response);
				return;
			}
			break;
		}
		case 3:
			this.uigame.timePanel.TurnOff();
			return;
		case 4:
		case 5:
		case 7:
			break;
		case 6:
		{
			if (!(this.uigame != null))
			{
				Game.Instance.AddDelayedResponse(response);
				return;
			}
			ResponseQueueStatus responseQueueStatus = (ResponseQueueStatus)response;
			if (responseQueueStatus.hasLeft)
			{
				Chat.Notify("You have left the queue", InterfaceColors.Chat.Red.ToBBCode(), Chat.FilterType.ServerMessage);
			}
			this.uigame.queueNotification.UpdateQueueInfo(responseQueueStatus.showNotification, responseQueueStatus.currentPlayers, responseQueueStatus.maxPlayers, responseQueueStatus.delayPenalty);
			Session.MyPlayerData.queueCount = responseQueueStatus.currentPlayers;
			Session.MyPlayerData.maxQueueCount = responseQueueStatus.maxPlayers;
			Session.MyPlayerData.isPvp = responseQueueStatus.isPvp;
			Session.MyPlayerData.hasLeft = responseQueueStatus.hasLeft;
			Session.MyPlayerData.showNotification = responseQueueStatus.showNotification;
			Session.MyPlayerData.queueDelayPenalty = responseQueueStatus.delayPenalty;
			if (UIPvPMainMenu.instance != null)
			{
				UIPvPMainMenu.instance.UpdateQueueDisplay();
				return;
			}
			break;
		}
		case 8:
		{
			ResponseUpdatePvPRecords responseUpdatePvPRecords = (ResponseUpdatePvPRecords)response;
			Session.MyPlayerData.UpdatePvpRecords(responseUpdatePvPRecords.records);
			return;
		}
		case 9:
		{
			ResponseActionSlotUpdate rSlotUpdate = (ResponseActionSlotUpdate)response;
			Session.MyPlayerData.UpdateActionSlot(rSlotUpdate);
			break;
		}
		default:
			return;
		}
	}

	// Token: 0x0600195D RID: 6493 RVA: 0x000A1E10 File Offset: 0x000A0010
	private void HandleResponsePvP(Response response)
	{
		switch (response.cmd)
		{
		case 1:
		{
			ResponsePvPToggle responsePvPToggle = (ResponsePvPToggle)response;
			Entities.Instance.GetPlayerById(responsePvPToggle.ID).isPvPFlagged = responsePvPToggle.isPvPFlagged;
			return;
		}
		case 2:
		{
			ResponsePvPDuelChallenge responsePvPDuelChallenge = response as ResponsePvPDuelChallenge;
			if (!SettingsManager.CanGetPvPDuelRequests)
			{
				this.SendPvPDuelAcceptRequest(responsePvPDuelChallenge.ChallengerId, false);
				return;
			}
			Player challenger = Entities.Instance.GetPlayerById(responsePvPDuelChallenge.ChallengerId);
			if (challenger != null)
			{
				Confirmation.Show("Duel Request", challenger.name + " has challenged you to a duel! Do you accept their challenge?", delegate(bool accept)
				{
					this.SendPvPDuelAcceptRequest(challenger.ID, accept);
				}, false, true, false);
				return;
			}
			break;
		}
		case 3:
		case 7:
		case 14:
			break;
		case 4:
			DuelStart.Show();
			return;
		case 5:
		{
			ResponsePvPDuelStart responsePvPDuelStart = response as ResponsePvPDuelStart;
			int num = (Entities.Instance.me.ID == responsePvPDuelStart.ChallengerId) ? responsePvPDuelStart.ChallengeeId : responsePvPDuelStart.ChallengerId;
			Player me = Entities.Instance.me;
			me.DuelOpponentID = num;
			me.CheckPvpState();
			Player playerById = Entities.Instance.GetPlayerById(num);
			if (playerById != null)
			{
				playerById.DuelOpponentID = me.ID;
				playerById.RefreshReaction();
				return;
			}
			break;
		}
		case 6:
		{
			ResponsePvPDuelComplete responsePvPDuelComplete = response as ResponsePvPDuelComplete;
			Session.MyPlayerData.duelResult = new DuelResult(responsePvPDuelComplete.IsWinner);
			if (responsePvPDuelComplete.endImmediately)
			{
				DuelResult duelResult = Session.MyPlayerData.duelResult;
				if (duelResult == null)
				{
					return;
				}
				duelResult.Show();
				return;
			}
			break;
		}
		case 8:
		{
			ResponsePvPScoreUpdate responsePvPScoreUpdate = (ResponsePvPScoreUpdate)response;
			Player me2 = Entities.Instance.me;
			if (UIPvPScore.instance != null)
			{
				UIPvPScore.instance.updateScore(responsePvPScoreUpdate.values);
				return;
			}
			break;
		}
		case 9:
		{
			ResponseUpdateCapturePointStatus responseUpdateCapturePointStatus = (ResponseUpdateCapturePointStatus)response;
			Player me3 = Entities.Instance.me;
			if (UIPvPScore.instance != null)
			{
				UIPvPScore.instance.updateCaptureUI(responseUpdateCapturePointStatus.values);
				return;
			}
			break;
		}
		case 10:
		{
			ResponsePvPCaptureBarUpdate responsePvPCaptureBarUpdate = (ResponsePvPCaptureBarUpdate)response;
			Player me4 = Entities.Instance.me;
			if (UIPvPScore.instance != null)
			{
				UIPvPScore.instance.updateCaptureProgressBar(responsePvPCaptureBarUpdate.capturePointID, responsePvPCaptureBarUpdate.capturePointVals);
				return;
			}
			break;
		}
		case 11:
		{
			ResponsePvpMatchSoundTrackCountdown responsePvpMatchSoundTrackCountdown = response as ResponsePvpMatchSoundTrackCountdown;
			base.StartCoroutine(SoundTracks.Instance.Play(responsePvpMatchSoundTrackCountdown.soundTrackID, false));
			this.AreaData.SoundTrackID = responsePvpMatchSoundTrackCountdown.soundTrackID;
			AudioManager.PlaySfx("SFX_PVP_Count_54321");
			return;
		}
		case 12:
			AudioManager.PlaySfx("SFX_PVP_MatchStart_Count_0");
			return;
		case 13:
		{
			ResponsePvpMatchEnd responsePvpMatchEnd = response as ResponsePvpMatchEnd;
			UIPvpMatchScreen.Instance.Init(responsePvpMatchEnd.matchInfo, responsePvpMatchEnd.rewardInfo);
			AudioManager.PlaySfx("SFX_PVP_MatchEnd");
			return;
		}
		case 15:
		{
			ResponsePvPTimerStart responsePvPTimerStart = (ResponsePvPTimerStart)response;
			if (UIPvPScore.instance != null)
			{
				UIPvPScore.instance.startTimer(responsePvPTimerStart.timeRemaining);
				return;
			}
			break;
		}
		case 16:
			foreach (KeyValuePair<int, bool> keyValuePair in (response as ResponsePvpFlagPlayers).Players)
			{
				Player playerById2 = Entities.Instance.GetPlayerById(keyValuePair.Key);
				if (playerById2 != null)
				{
					foreach (NPC npc in playerById2.Summons)
					{
						npc.isPvPFlagged = keyValuePair.Value;
					}
					playerById2.isPvPFlagged = keyValuePair.Value;
				}
			}
			foreach (Player player in Entities.Instance.PlayerList)
			{
				foreach (NPC npc2 in player.Summons)
				{
					if (Entities.Instance.me.target == npc2)
					{
						npc2.Unhighlight();
						npc2.Highlight(npc2.GetReactionColor(Entities.Instance.me));
					}
					Action<Entity> reactUpdated = npc2.ReactUpdated;
					if (reactUpdated != null)
					{
						reactUpdated(npc2);
					}
				}
				if (Entities.Instance.me.target == player)
				{
					player.Unhighlight();
					player.Highlight(player.GetReactionColor(Entities.Instance.me));
				}
				Action<Entity> reactUpdated2 = player.ReactUpdated;
				if (reactUpdated2 != null)
				{
					reactUpdated2(player);
				}
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x0600195E RID: 6494 RVA: 0x000A22E0 File Offset: 0x000A04E0
	private void LoadQuests(Dictionary<int, Quest> quests)
	{
		foreach (KeyValuePair<int, Quest> keyValuePair in quests)
		{
			Quests.Add(keyValuePair.Key, keyValuePair.Value);
			if (keyValuePair.Value != null)
			{
				foreach (QuestRewardItem item in keyValuePair.Value.ClaimableRewards)
				{
					Items.Add(item);
				}
			}
		}
		if (this.QuestLoaded != null)
		{
			this.QuestLoaded();
		}
		Session.MyPlayerData.UpdateTrackedQuest();
		this.UpdateAreaQuest(true);
	}

	// Token: 0x0600195F RID: 6495 RVA: 0x000A23AC File Offset: 0x000A05AC
	private void HandleResponseQuest(Response response)
	{
		switch (response.cmd)
		{
		case 1:
		{
			ResponseQuestLoad responseQuestLoad = response as ResponseQuestLoad;
			this.LoadQuests(responseQuestLoad.Quests);
			return;
		}
		case 2:
		{
			Quest quest = (response as ResponseQuestAccept).Quest;
			if (quest != null)
			{
				Quests.Add(quest.ID, quest);
				foreach (QuestRewardItem item in quest.ClaimableRewards)
				{
					Items.Add(item);
				}
				Session.MyPlayerData.AddQuest(quest.ID);
				Session.MyPlayerData.TrackQuest(quest.ID);
				UIGame.Instance.QuestTracker.Blink();
				this.UpdateAreaQuest(true);
				return;
			}
			break;
		}
		case 3:
		{
			ResponseQuestAbandon responseQuestAbandon = response as ResponseQuestAbandon;
			Session.MyPlayerData.RemoveQuest(responseQuestAbandon.QuestID);
			this.UpdateAreaQuest(true);
			return;
		}
		case 4:
		{
			ResponseQuestComplete responseQuestComplete = response as ResponseQuestComplete;
			Session.MyPlayerData.TurnInQuest(responseQuestComplete.QuestID, responseQuestComplete.QSInc);
			if (!responseQuestComplete.HasNextQuest)
			{
				this.UpdateAreaQuest(true);
				return;
			}
			break;
		}
		case 5:
		{
			ResponseQuestProgress responseQuestProgress = response as ResponseQuestProgress;
			Session.MyPlayerData.UpdateQuestObjective(responseQuestProgress.QOID, responseQuestProgress.Qty);
			QuestObjective objective = Quests.GetObjective(responseQuestProgress.QOID);
			if (objective == null)
			{
				return;
			}
			Quest quest2 = Quests.Get(objective.QuestID);
			if (quest2 == null)
			{
				return;
			}
			if (quest2.TurnInType == QuestTurnInType.Auto && (objective.Type != QuestObjectiveType.Talk || quest2.EndDialogID == 0) && Session.MyPlayerData.IsQuestComplete(objective.QuestID) && (quest2.ClaimableRewards == null || quest2.ClaimableRewards.Count == 0))
			{
				this.SendQuestCompleteRequest(quest2.ID);
			}
			if (objective.Type == QuestObjectiveType.Talk)
			{
				NPC npcBySpawnId = Entities.Instance.GetNpcBySpawnId(objective.RefID);
				if (npcBySpawnId != null && Entities.Instance.me.InteractingNPC != npcBySpawnId)
				{
					npcBySpawnId.NPCInteract();
					return;
				}
			}
			break;
		}
		case 6:
		{
			ResponseQuestMeta responseQuestMeta = response as ResponseQuestMeta;
			Session.MyPlayerData.QuestStrings = responseQuestMeta.QuestStrings;
			Session.MyPlayerData.QuestChains = responseQuestMeta.QuestChains;
			Session.MyPlayerData.CurQuestObjectives = responseQuestMeta.QuestObjectives;
			break;
		}
		default:
			return;
		}
	}

	// Token: 0x06001960 RID: 6496 RVA: 0x000A25F4 File Offset: 0x000A07F4
	private void HandleResponseResource(Response response)
	{
		switch (response.cmd)
		{
		case 1:
		{
			ResponseFishingBobberDespawn responseFishingBobberDespawn = response as ResponseFishingBobberDespawn;
			if (BaseMachine.Map != null && BaseMachine.Map.ContainsKey(responseFishingBobberDespawn.machineID))
			{
				ResourceMachine resourceMachine = BaseMachine.Map[responseFishingBobberDespawn.machineID] as ResourceMachine;
				if (resourceMachine != null)
				{
					resourceMachine.DespawnBobber(responseFishingBobberDespawn.playerID, false);
					return;
				}
			}
			break;
		}
		case 2:
		{
			ResponseFishingBobberSpawn responseFishingBobberSpawn = response as ResponseFishingBobberSpawn;
			if (BaseMachine.Map != null && BaseMachine.Map.ContainsKey(responseFishingBobberSpawn.machineID))
			{
				ResourceMachine resourceMachine2 = BaseMachine.Map[responseFishingBobberSpawn.machineID] as ResourceMachine;
				if (resourceMachine2 != null)
				{
					resourceMachine2.SpawnBobber(responseFishingBobberSpawn.playerID);
					return;
				}
			}
			break;
		}
		case 3:
		{
			ResponseFishingFishCatch responseFishingFishCatch = response as ResponseFishingFishCatch;
			if (BaseMachine.Map != null && BaseMachine.Map.ContainsKey(responseFishingFishCatch.machineID))
			{
				ResourceMachine resourceMachine3 = BaseMachine.Map[responseFishingFishCatch.machineID] as ResourceMachine;
				if (resourceMachine3 != null)
				{
					resourceMachine3.CatchFish(responseFishingFishCatch.playerID);
					return;
				}
			}
			break;
		}
		case 4:
		{
			ResponseFishingFishHook responseFishingFishHook = response as ResponseFishingFishHook;
			if (BaseMachine.Map != null && BaseMachine.Map.ContainsKey(responseFishingFishHook.machineID))
			{
				ResourceMachine resourceMachine4 = BaseMachine.Map[responseFishingFishHook.machineID] as ResourceMachine;
				if (resourceMachine4 != null)
				{
					resourceMachine4.HookFish(responseFishingFishHook.playerID, responseFishingFishHook.rarity);
					return;
				}
			}
			break;
		}
		case 5:
		{
			ResponseFishingFishRelease responseFishingFishRelease = response as ResponseFishingFishRelease;
			if (BaseMachine.Map != null && BaseMachine.Map.ContainsKey(responseFishingFishRelease.machineID))
			{
				ResourceMachine resourceMachine5 = BaseMachine.Map[responseFishingFishRelease.machineID] as ResourceMachine;
				if (resourceMachine5 != null)
				{
					resourceMachine5.ReleaseFish(responseFishingFishRelease.playerID, false);
				}
			}
			break;
		}
		default:
			return;
		}
	}

	// Token: 0x06001961 RID: 6497 RVA: 0x000A27E4 File Offset: 0x000A09E4
	private void HandleResponseSystemPerformance(Response response)
	{
		Com.CmdSystemPerformance cmd = (Com.CmdSystemPerformance)response.cmd;
		if (cmd != Com.CmdSystemPerformance.Ping)
		{
			return;
		}
		ResponsePing responsePing = (ResponsePing)response;
		this.ping.OnPingResponse(responsePing.ID);
	}

	// Token: 0x06001962 RID: 6498 RVA: 0x000A281C File Offset: 0x000A0A1C
	private void HandleResponseTrade(Response response)
	{
		switch (response.cmd)
		{
		case 1:
			Notification.ShowText("Purchase Successful!", 3f);
			return;
		case 2:
		{
			ResponseTradeSell responseTradeSell = (ResponseTradeSell)response;
			Session.MyPlayerData.SellItem(responseTradeSell.CharItemID, (int)responseTradeSell.Quantity);
			Session.MyPlayerData.AddGold(responseTradeSell.Amount);
			return;
		}
		case 3:
		{
			Shop shop = ((ResponseShopLoad)response).shop;
			string message = ((ResponseShopLoad)response).Message;
			if (shop != null)
			{
				if (shop.Items == null)
				{
					shop.Items = new List<ShopItem>();
				}
				foreach (ShopItem item in shop.Items)
				{
					Items.Add(item);
				}
				if (shop.Type == ShopType.Shop)
				{
					shop.Items = (from p in shop.Items
					orderby p.SortOrder
					select p).ToList<ShopItem>();
				}
				else
				{
					shop.Items = (from p in shop.Items
					orderby p.Rarity descending, p.ID descending
					select p).ToList<ShopItem>();
				}
				if (shop.CurrencyItems != null)
				{
					foreach (Item item2 in shop.CurrencyItems)
					{
						Items.Add(item2);
					}
					shop.CurrencyItems = null;
				}
				Shops.Add(shop);
				if (shop.ID == 569)
				{
					UIGuild uiguild = UIGuild.instance;
					if (uiguild != null)
					{
						uiguild.LoadMemberShop();
					}
				}
			}
			if (this.ShopLoaded != null)
			{
				this.ShopLoaded(shop, message);
			}
			return;
		}
		default:
			return;
		}
	}

	// Token: 0x06001963 RID: 6499 RVA: 0x000A2A18 File Offset: 0x000A0C18
	private void HandleResponseGuild(Response response)
	{
		if (response.cmd == 2)
		{
			ResponseGuildInfo responseGuildInfo = (ResponseGuildInfo)response;
			Session.MyPlayerData.UpdateGuildInfo(responseGuildInfo.Guild);
		}
		if (response.cmd == 16)
		{
			Guild.GuildLeaderboardEntries = ((ResponseGuildLeaderboardEntries)response).LeaderboardEntries;
			Session.MyPlayerData.UpdateGuildInfo(Session.MyPlayerData.Guild);
		}
		if (response.cmd == 15)
		{
			ResponseGuildGoldXpInfo responseGuildGoldXpInfo = (ResponseGuildGoldXpInfo)response;
			if (Session.MyPlayerData.Guild != null)
			{
				Session.MyPlayerData.Guild.TotalXP = responseGuildGoldXpInfo.TotalXP;
				Session.MyPlayerData.Guild.MonthlyXP = responseGuildGoldXpInfo.MonthlyXP;
				Session.MyPlayerData.Guild.Gold = responseGuildGoldXpInfo.Gold;
				Session.MyPlayerData.UpdateGuildInfo(Session.MyPlayerData.Guild);
				return;
			}
		}
		else
		{
			if (response.cmd == 4)
			{
				ResponseGuildInvite rgi = (ResponseGuildInvite)response;
				Chat.Notify(rgi.GetMessage(), "[FFB71C]", Chat.FilterType.Notification);
				Session.MyPlayerData.guildInvite = rgi;
				AudioManager.PlaySfx("Notif_Social");
				Confirmation.Show("Guild Invitation", rgi.GetMessage(), delegate(bool b)
				{
					if (!b)
					{
						rgi = null;
						return;
					}
					this.SendJoinGuildRequest(Session.MyPlayerData.ID, rgi.guildID, 0, b);
				}, false, false, false);
				return;
			}
			if (response.cmd == 5)
			{
				ResponseEntityGuildUpdate responseEntityGuildUpdate = response as ResponseEntityGuildUpdate;
				Player player = Entities.Instance.GetEntity(Entity.Type.Player, responseEntityGuildUpdate.entityID) as Player;
				if (player == null)
				{
					return;
				}
				player.UpdateGuildIDNameTag(responseEntityGuildUpdate.guildID, responseEntityGuildUpdate.guildTag, responseEntityGuildUpdate.guildName);
				return;
			}
			else
			{
				if (response.cmd == 6)
				{
					ResponseGuildChangeRole responseGuildChangeRole = response as ResponseGuildChangeRole;
					Session.MyPlayerData.Guild.UpdateMemberRole(responseGuildChangeRole.memberID, (GuildRole)responseGuildChangeRole.newRole);
					Session.MyPlayerData.UpdateGuildInfo(false);
					return;
				}
				if (response.cmd == 3)
				{
					ResponseLeaveGuild responseLeaveGuild = response as ResponseLeaveGuild;
					Session.MyPlayerData.Guild.RemoveGuildMember(responseLeaveGuild.memberID);
					Session.MyPlayerData.UpdateGuildInfo(true);
					return;
				}
				if (response.cmd == 7)
				{
					ResponseGuildMemberStatus responseGuildMemberStatus = response as ResponseGuildMemberStatus;
					if (responseGuildMemberStatus.isNewPlayer)
					{
						Session.MyPlayerData.Guild.guildMembers.Add(responseGuildMemberStatus.ID, responseGuildMemberStatus.guildMember);
					}
					else if (Session.MyPlayerData.Guild.guildMembers.ContainsKey(responseGuildMemberStatus.ID))
					{
						Session.MyPlayerData.Guild.guildMembers[responseGuildMemberStatus.ID] = responseGuildMemberStatus.guildMember;
					}
					Session.MyPlayerData.UpdateGuildInfo(false);
					return;
				}
				if (response.cmd == 8)
				{
					ResponseUpdateGuildName responseUpdateGuildName = response as ResponseUpdateGuildName;
					Session.MyPlayerData.ChangeGuildNameTag(responseUpdateGuildName.newName, null);
					return;
				}
				if (response.cmd == 14)
				{
					ResponseUpdateGuildTax responseUpdateGuildTax = response as ResponseUpdateGuildTax;
					Session.MyPlayerData.ChangeGuildTax(responseUpdateGuildTax.newTax);
					return;
				}
				if (response.cmd == 9)
				{
					ResponseUpdateGuildTag responseUpdateGuildTag = response as ResponseUpdateGuildTag;
					Session.MyPlayerData.Guild.tag = responseUpdateGuildTag.newTag;
					Session.MyPlayerData.ChangeGuildNameTag(null, responseUpdateGuildTag.newTag);
					return;
				}
				if (response.cmd == 10)
				{
					ResponseMOTDUpdate responseMOTDUpdate = response as ResponseMOTDUpdate;
					Session.MyPlayerData.Guild.MOTD = responseMOTDUpdate.motd;
					Session.MyPlayerData.MOTDUpdated(responseMOTDUpdate.motd);
					if (Session.MyPlayerData.Guild.MyGuildRole == GuildRole.Leader)
					{
						MessageBox.Show("MOTD Updated", "The MOTD has been updated!", null);
					}
				}
			}
		}
	}

	// Token: 0x06001964 RID: 6500 RVA: 0x000A2D78 File Offset: 0x000A0F78
	public void SendGuildUpdateRequest()
	{
		RequestUpdateGuild r = new RequestUpdateGuild(Session.MyPlayerData.Guild.guildID);
		this.aec.sendRequest(r);
	}

	// Token: 0x06001965 RID: 6501 RVA: 0x000A2DA8 File Offset: 0x000A0FA8
	public void HandleResponseDailyTask(Response response)
	{
		if (response.cmd == 1)
		{
			ResponseDailyTaskInfo responseDailyTaskInfo = (ResponseDailyTaskInfo)response;
			Session.MyPlayerData.UpdateDailyTaskInfo(responseDailyTaskInfo.charDaily);
		}
	}

	// Token: 0x06001966 RID: 6502 RVA: 0x000A2DD8 File Offset: 0x000A0FD8
	public void HandleResponseServerDailyTask(Response response)
	{
		if (response.cmd == 1)
		{
			ResponseServerDailyTaskInitialize responseServerDailyTaskInitialize = (ResponseServerDailyTaskInitialize)response;
			Session.MyPlayerData.UpdateServerDailyTaskInitialization(responseServerDailyTaskInitialize.dailyTasks, responseServerDailyTaskInitialize.charDailyTasks);
		}
	}

	// Token: 0x06001967 RID: 6503 RVA: 0x000A2E0C File Offset: 0x000A100C
	public void HandleResponseLeaderBoard(Response response)
	{
		if (response.cmd == 1)
		{
			ResponseLeaderboard responseLeaderboard = (ResponseLeaderboard)response;
			if (Session.MyPlayerData.leaderboards.Count < 1)
			{
				Session.MyPlayerData.leaderboards.Add(responseLeaderboard.leaderboard);
			}
			else
			{
				Session.MyPlayerData.leaderboards[0] = responseLeaderboard.leaderboard;
			}
			UILeaderboard.Instance.updatePlayerScore(responseLeaderboard.myPos, responseLeaderboard.myScore);
			UILeaderboard.Instance.Refresh(Session.MyPlayerData.leaderboards[0], true);
		}
		if (response.cmd == 2)
		{
			ResponsePlayerLeaderboardScore responsePlayerLeaderboardScore = (ResponsePlayerLeaderboardScore)response;
			UILeaderboard.Instance.updatePlayerScore(responsePlayerLeaderboardScore.leaderboardPos, responsePlayerLeaderboardScore.score);
		}
	}

	// Token: 0x06001968 RID: 6504 RVA: 0x000A2EC0 File Offset: 0x000A10C0
	public void HandleResponseDailyQuestReset(Response response)
	{
		Session.MyPlayerData.BitFields["id0"] = 0L;
		Session.MyPlayerData.BitFields["id1"] = 0L;
		Session.MyPlayerData.BitFields["id2"] = 0L;
	}

	// Token: 0x06001969 RID: 6505 RVA: 0x000A2F10 File Offset: 0x000A1110
	public void HandleResponseSheathing(Response response)
	{
		ResponseSheathing responseSheathing = (ResponseSheathing)response;
		Player playerById = Entities.Instance.GetPlayerById(responseSheathing.playerID);
		Sheathing.Instance.Sheathe(playerById, responseSheathing.isSheathed);
	}

	// Token: 0x0600196A RID: 6506 RVA: 0x000A2F48 File Offset: 0x000A1148
	public void SendGuildChangeRoleRequest(int requesterID, int guildMemberID, int guildID, byte guildRole, bool swap = false)
	{
		RequestGuildChangeRole r = new RequestGuildChangeRole(requesterID, guildMemberID, guildID, (GuildRole)guildRole, swap);
		this.aec.sendRequest(r);
	}

	// Token: 0x0600196B RID: 6507 RVA: 0x000A2F6E File Offset: 0x000A116E
	public void SendGuildChangeNameRequest(string newName, int guildID)
	{
		if (Session.MyPlayerData.Guild != null)
		{
			this.aec.sendRequest(new RequestUpdateGuildName(newName, guildID));
		}
	}

	// Token: 0x0600196C RID: 6508 RVA: 0x000A2F8E File Offset: 0x000A118E
	public void SendGuildChangeTagRequest(string newTag, int guildID)
	{
		if (Session.MyPlayerData.Guild != null)
		{
			this.aec.sendRequest(new RequestUpdateGuildTag(newTag, guildID));
		}
	}

	// Token: 0x0600196D RID: 6509 RVA: 0x000A2FAE File Offset: 0x000A11AE
	public void SendGuildMOTDUpdate(string motd, int guildID)
	{
		if (Session.MyPlayerData.Guild != null)
		{
			this.aec.sendRequest(new RequestMOTDUpdate(motd, guildID));
		}
	}

	// Token: 0x0600196E RID: 6510 RVA: 0x000A2FCE File Offset: 0x000A11CE
	public void SendApopUpdateRequest(int ApopID, string UpdatedText)
	{
		this.aec.sendRequest(new RequestEditApopText(ApopID, UpdatedText));
	}

	// Token: 0x0600196F RID: 6511 RVA: 0x000A2FE4 File Offset: 0x000A11E4
	public void SendDeleteMailRequest(int mailid)
	{
		RequestMailDelete requestMailDelete = new RequestMailDelete();
		requestMailDelete.MailID = mailid;
		this.aec.sendRequest(requestMailDelete);
	}

	// Token: 0x06001970 RID: 6512 RVA: 0x000A300C File Offset: 0x000A120C
	public void SendSendMailRequest(string recipient, string subject, string message)
	{
		RequestMailSend requestMailSend = new RequestMailSend();
		requestMailSend.recipient = recipient;
		requestMailSend.subject = subject;
		requestMailSend.message = message;
		this.aec.sendRequest(requestMailSend);
	}

	// Token: 0x06001971 RID: 6513 RVA: 0x000A3040 File Offset: 0x000A1240
	public void SendMailItemClaimRequest(int mailID)
	{
		RequestMailItemClaim requestMailItemClaim = new RequestMailItemClaim();
		requestMailItemClaim.MailID = mailID;
		this.aec.sendRequest(requestMailItemClaim);
	}

	// Token: 0x06001972 RID: 6514 RVA: 0x000A3068 File Offset: 0x000A1268
	public void SendSeenMailRequest(int mailID)
	{
		RequestMailSeen requestMailSeen = new RequestMailSeen();
		requestMailSeen.MailID = mailID;
		this.aec.sendRequest(requestMailSeen);
	}

	// Token: 0x06001973 RID: 6515 RVA: 0x000A308E File Offset: 0x000A128E
	public void SendMailSettingUpdateRequest(Player.MailSettingType mailSetting)
	{
		this.aec.sendRequest(new RequestMailSettingUpdate(mailSetting));
	}

	// Token: 0x04001278 RID: 4728
	private bool isReady;

	// Token: 0x04001279 RID: 4729
	public bool isInputEnabled;

	// Token: 0x0400127A RID: 4730
	public AEC aec;

	// Token: 0x0400127B RID: 4731
	public TargetReticleScript TargetReticle;

	// Token: 0x0400127C RID: 4732
	private Transform baseTF;

	// Token: 0x0400127D RID: 4733
	private GameObject cellGO;

	// Token: 0x0400127E RID: 4734
	private GameObject entitiesGO;

	// Token: 0x0400127F RID: 4735
	private GameObject fxGO;

	// Token: 0x04001280 RID: 4736
	public SpellFXContainer field;

	// Token: 0x04001281 RID: 4737
	public Entities entities;

	// Token: 0x04001282 RID: 4738
	public List<ComMachine> ComMachines;

	// Token: 0x04001283 RID: 4739
	public List<ComMachineListener> ComMachineListeners;

	// Token: 0x04001284 RID: 4740
	public List<int> UsedMachines = new List<int>();

	// Token: 0x04001285 RID: 4741
	public List<ComLoot> ComLootBags;

	// Token: 0x04001286 RID: 4742
	public List<LocatorTransfer> LocatorTransfers;

	// Token: 0x04001287 RID: 4743
	public List<TransferPadControl> transferPads;

	// Token: 0x04001288 RID: 4744
	public Dictionary<int, NPCSpawn> Spawns = new Dictionary<int, NPCSpawn>();

	// Token: 0x04001289 RID: 4745
	private List<Collider> waterBodies;

	// Token: 0x0400128A RID: 4746
	public Camera cam;

	// Token: 0x0400128B RID: 4747
	public CameraController camController;

	// Token: 0x0400128C RID: 4748
	public Camera uiCamera;

	// Token: 0x0400128D RID: 4749
	public CameraWaterRaycast cameraWaterRaycast;

	// Token: 0x0400128E RID: 4750
	public Camera selectionCamera;

	// Token: 0x0400128F RID: 4751
	public Camera UICamera3D;

	// Token: 0x04001290 RID: 4752
	public UIGame uigame;

	// Token: 0x04001291 RID: 4753
	public SpectateController spectate;

	// Token: 0x04001292 RID: 4754
	private AreaData areaData;

	// Token: 0x04001294 RID: 4756
	public CombatSolver combat;

	// Token: 0x04001295 RID: 4757
	public HousingManager housing;

	// Token: 0x04001296 RID: 4758
	public Action<Vector2> onDrag;

	// Token: 0x04001297 RID: 4759
	public Action<bool> onPress;

	// Token: 0x04001298 RID: 4760
	public Action onBackgroundClick;

	// Token: 0x04001299 RID: 4761
	private List<Response> DelayedUIResponses = new List<Response>();

	// Token: 0x0400129A RID: 4762
	public DataPrefab CurrentCell;

	// Token: 0x0400129B RID: 4763
	public bool TesterMode;

	// Token: 0x0400129C RID: 4764
	private static Game instance;

	// Token: 0x0400129D RID: 4765
	private AssetBundleLoader sountrackloader;

	// Token: 0x0400129E RID: 4766
	private AssetBundleLoader maploader;

	// Token: 0x0400129F RID: 4767
	private int CurrentSoundTrackID;

	// Token: 0x040012A0 RID: 4768
	private GameObject CurrentSoundTackGO;

	// Token: 0x040012A1 RID: 4769
	private bool firstCell;

	// Token: 0x040012A2 RID: 4770
	private static bool alreadyAskedGuestToConvert = false;

	// Token: 0x040012A3 RID: 4771
	private Action<Quest> OnShowSagaQuest;

	// Token: 0x040012A4 RID: 4772
	public global::Ping ping;

	// Token: 0x040012A5 RID: 4773
	public Game.LiveEventMonoBehaviour LiveEventMonobehaviour;

	// Token: 0x040012A6 RID: 4774
	public Dictionary<string, List<LiveEventTag>> LiveEventTags = new Dictionary<string, List<LiveEventTag>>();

	// Token: 0x040012A7 RID: 4775
	public Dictionary<string, List<LiveEventColor>> LiveEventColors = new Dictionary<string, List<LiveEventColor>>();

	// Token: 0x040012A8 RID: 4776
	public Dictionary<string, List<AudioSource>> LiveEventAudioSources = new Dictionary<string, List<AudioSource>>();

	// Token: 0x040012A9 RID: 4777
	public Dictionary<string, List<ParticleSystem>> LiveEventParticleSystems = new Dictionary<string, List<ParticleSystem>>();

	// Token: 0x040012AA RID: 4778
	public bool IsLiveEventsReady;

	// Token: 0x040012AB RID: 4779
	private GameObject lastClickedObject;

	// Token: 0x040012AC RID: 4780
	private float lastClickedTime;

	// Token: 0x040012AD RID: 4781
	private int lastTouchId = int.MinValue;

	// Token: 0x040012AE RID: 4782
	public const float MAX_CLICK_DISTANCE_DEFAULT = 40f;

	// Token: 0x040012AF RID: 4783
	public static float Max_Click_Distance;

	// Token: 0x040012B0 RID: 4784
	public const float MAX_INTERACTABLE_DISTANCE = 100f;

	// Token: 0x040012B1 RID: 4785
	public const float MAX_LOOT_DISTANCE = 15f;

	// Token: 0x040012B2 RID: 4786
	public const float Double_Click_Time = 0.35f;

	// Token: 0x040012B3 RID: 4787
	public IInteractable CurrentInteractable;

	// Token: 0x040012B4 RID: 4788
	private Game.InteractableRaycastResult currentInteractablePress1;

	// Token: 0x040012B5 RID: 4789
	private Game.InteractableRaycastResult currentInteractablePress2;

	// Token: 0x040012B6 RID: 4790
	private Vector2 screenPos;

	// Token: 0x040012B7 RID: 4791
	private bool isUIVisible = true;

	// Token: 0x040012B8 RID: 4792
	private Game.InteractableRaycastResult HoverInteractableCast;

	// Token: 0x040012BA RID: 4794
	public bool isHoveringOverUI;

	// Token: 0x040012BB RID: 4795
	private AdamTools adamTools;

	// Token: 0x040012BC RID: 4796
	private static int nextLocalPreviewNpcID = -1000;

	// Token: 0x040012BD RID: 4797
	public static bool IngoreResponses;

	// Token: 0x02000ABE RID: 2750
	public class LiveEventMonoBehaviour : MonoBehaviour
	{
		// Token: 0x060043C0 RID: 17344 RVA: 0x001B2210 File Offset: 0x001B0410
		public void AddSpawn(Entity entity)
		{
			List<Entity> list;
			if (this.entities.TryGetValue(entity.LiveEventSpawnTag, out list))
			{
				entity.Destroyed += delegate()
				{
					this.RemoveSpawn(entity);
				};
				list.Add(entity);
				return;
			}
			this.entities[entity.LiveEventSpawnTag] = new List<Entity>
			{
				entity
			};
		}

		// Token: 0x060043C1 RID: 17345 RVA: 0x001B2298 File Offset: 0x001B0498
		public void RemoveSpawn(Entity entity)
		{
			List<Entity> list;
			if (this.entities.TryGetValue(entity.LiveEventSpawnTag, out list))
			{
				list.Remove(entity);
			}
		}

		// Token: 0x060043C2 RID: 17346 RVA: 0x001B22C4 File Offset: 0x001B04C4
		public List<Entity> GetEntitiesWithTag(string entityTag)
		{
			List<Entity> result;
			if (this.entities.TryGetValue(entityTag, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x060043C3 RID: 17347 RVA: 0x001B22E4 File Offset: 0x001B04E4
		private void Update()
		{
			foreach (int key in this.removeList)
			{
				this.players.Remove(key);
			}
			if (this.removeList.Count > 0)
			{
				this.removeList.Clear();
			}
			foreach (ValueTuple<int, LiveEventClientPlayer> valueTuple in this.addList)
			{
				this.players[valueTuple.Item1] = valueTuple.Item2;
			}
			if (this.addList.Count > 0)
			{
				this.addList.Clear();
			}
			foreach (KeyValuePair<int, LiveEventClientPlayer> keyValuePair in this.players)
			{
				try
				{
					if (keyValuePair.Value.IsAllStopped)
					{
						this.removeList.Add(keyValuePair.Key);
					}
					else
					{
						keyValuePair.Value.Play(GameTime.ServerTime);
					}
				}
				catch (Exception ex)
				{
					Chat.SendAdminMessage(ex.Message, "[FF0000]", Chat.FilterType.Notification);
				}
			}
		}

		// Token: 0x060043C4 RID: 17348 RVA: 0x001B2454 File Offset: 0x001B0654
		public void StopLiveEvent(int liveEventID)
		{
			LiveEventClientPlayer liveEventClientPlayer;
			if (this.players.TryGetValue(liveEventID, out liveEventClientPlayer))
			{
				liveEventClientPlayer.Stop();
			}
		}

		// Token: 0x060043C5 RID: 17349 RVA: 0x001B2478 File Offset: 0x001B0678
		public void StopAllLiveEvents()
		{
			foreach (KeyValuePair<int, LiveEventClientPlayer> keyValuePair in this.players)
			{
				keyValuePair.Value.Stop();
			}
			base.StopAllCoroutines();
		}

		// Token: 0x060043C6 RID: 17350 RVA: 0x001B24D8 File Offset: 0x001B06D8
		public void StartLiveEvent(int liveEventID, LiveEventClientPlayer player)
		{
			this.addList.Add(new ValueTuple<int, LiveEventClientPlayer>(liveEventID, player));
		}

		// Token: 0x04004359 RID: 17241
		private Dictionary<int, LiveEventClientPlayer> players = new Dictionary<int, LiveEventClientPlayer>();

		// Token: 0x0400435A RID: 17242
		private Dictionary<string, List<Entity>> entities = new Dictionary<string, List<Entity>>();

		// Token: 0x0400435B RID: 17243
		private List<int> removeList = new List<int>();

		// Token: 0x0400435C RID: 17244
		private List<ValueTuple<int, LiveEventClientPlayer>> addList = new List<ValueTuple<int, LiveEventClientPlayer>>();
	}

	// Token: 0x02000ABF RID: 2751
	public class InteractableRaycastResult
	{
		// Token: 0x060043C8 RID: 17352 RVA: 0x001B2520 File Offset: 0x001B0720
		public InteractableRaycastResult(IInteractable ia, Ray ray, RaycastHit hit, Vector2 screenPos, bool isOccluded)
		{
			this.HitInteractable = ia;
			this.Ray = ray;
			this.Hit = hit;
			this.ScreenPos = screenPos;
			this.IsOccluded = isOccluded;
		}

		// Token: 0x0400435D RID: 17245
		public readonly IInteractable HitInteractable;

		// Token: 0x0400435E RID: 17246
		public IInteractable[] HitInteractables;

		// Token: 0x0400435F RID: 17247
		public readonly Ray Ray;

		// Token: 0x04004360 RID: 17248
		public readonly RaycastHit Hit;

		// Token: 0x04004361 RID: 17249
		public readonly Vector2 ScreenPos;

		// Token: 0x04004362 RID: 17250
		public readonly bool IsOccluded;
	}

	// Token: 0x02000AC0 RID: 2752
	private enum QuestTrackPrority
	{
		// Token: 0x04004364 RID: 17252
		SideQuests,
		// Token: 0x04004365 RID: 17253
		SagaQuests,
		// Token: 0x04004366 RID: 17254
		CurrentMapSideQuests,
		// Token: 0x04004367 RID: 17255
		ObjectiveInCurrentMap,
		// Token: 0x04004368 RID: 17256
		TurnInNpcInCurrentMap
	}
}
