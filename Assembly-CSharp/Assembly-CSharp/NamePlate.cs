using System;
using System.Collections;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x020005FA RID: 1530
public class NamePlate : MonoBehaviour, IClickable, IInteractable
{
	// Token: 0x17000472 RID: 1138
	// (get) Token: 0x06002687 RID: 9863 RVA: 0x000E345D File Offset: 0x000E165D
	public Entity Entity
	{
		get
		{
			return this.entity;
		}
	}

	// Token: 0x17000473 RID: 1139
	// (get) Token: 0x06002688 RID: 9864 RVA: 0x000E3465 File Offset: 0x000E1665
	private float MaxVisibleDistance
	{
		get
		{
			return (37f + Game.Instance.camController.cameraDistanceCurrent) * this.PvpVisibilityMultiplier;
		}
	}

	// Token: 0x17000474 RID: 1140
	// (get) Token: 0x06002689 RID: 9865 RVA: 0x000E3483 File Offset: 0x000E1683
	private float CloseDistance
	{
		get
		{
			return (33f + Game.Instance.camController.cameraDistanceCurrent) * this.PvpVisibilityMultiplier;
		}
	}

	// Token: 0x17000475 RID: 1141
	// (get) Token: 0x0600268A RID: 9866 RVA: 0x000E34A1 File Offset: 0x000E16A1
	private float PvpVisibilityMultiplier
	{
		get
		{
			AreaData areaData = Game.Instance.AreaData;
			if (areaData == null || !areaData.HasPvp)
			{
				return 1f;
			}
			return 2f;
		}
	}

	// Token: 0x0600268B RID: 9867 RVA: 0x000E34C8 File Offset: 0x000E16C8
	public void Init(Entity setEntity, Camera MainCamera)
	{
		base.gameObject.SetActive(true);
		this.entity = setEntity;
		this.mainCamera = MainCamera;
		Entity entity = this.entity;
		entity.ReactUpdated = (Action<Entity>)Delegate.Combine(entity.ReactUpdated, new Action<Entity>(this.OnEntityReactUpdate));
		this.entity.StatUpdateEvent += this.OnEntityStatUpdate;
		this.entity.VisualStateChanged += this.OnEntityVisualStateChanged;
		this.entity.ServerStateChanged += this.OnServerStateChanged;
		this.entity.TitleUpdated += this.UpdateTitle;
		this.entity.ChangeAFKStatus += this.OnAfkStatusUpdate;
		this.entity.ClassUpdated += this.OnClassUpdated;
		Session.MyPlayerData.FriendsUpdated += this.OnFriendUpdated;
		PartyManager.PartyUpdated += this.OnPartyUpdated;
		SettingsManager.NamePlateSettingUpdate += this.OnNamePlateSettingUpdated;
		Transform headSpot = this.entity.HeadSpot;
		this.headSpotOffset = this.entity.wrapper.transform.InverseTransformPoint(headSpot.position);
		GameObject gameObject = (this.entity.assetController != null) ? this.entity.assetController.currentAsset : null;
		this.model = ((gameObject != null && headSpot.IsChildOf(gameObject.transform)) ? gameObject.transform : null);
		if (this.model != null)
		{
			this.headSpotModelOffset = this.model.InverseTransformPoint(headSpot.position);
		}
		this.UpdateNameColor();
		this.UpdateName();
		this.SetMyTarget(Entities.Instance.me.Target == this.entity);
		this.TitleLabel.text = this.entity.TitleName;
		this.healthMid.color = (this.entity.isMe ? new Color32(byte.MaxValue, 87, 57, 172) : new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue));
		this.clickCollider.enabled = (!this.entity.isMe && this.IsVisible);
		this.bossBorder.gameObject.SetActive(this.entity.isBoss);
		if (this.entity.isBoss)
		{
			this.hpbarGO.gameObject.transform.localScale = new Vector3(800f, 800f, 800f);
			this.hpbarGO.gameObject.transform.localPosition = new Vector3(0f, -50f, 0f);
		}
		else
		{
			this.hpbarGO.gameObject.transform.localScale = new Vector3(420f, 420f, 420f);
			this.hpbarGO.gameObject.transform.localPosition = new Vector3(0f, -30f, 0f);
		}
		this.UpdateVisibility();
	}

	// Token: 0x0600268C RID: 9868 RVA: 0x000E37F8 File Offset: 0x000E19F8
	public void RemoveNamePlate()
	{
		Entity entity = this.entity;
		entity.ReactUpdated = (Action<Entity>)Delegate.Remove(entity.ReactUpdated, new Action<Entity>(this.OnEntityReactUpdate));
		this.entity.StatUpdateEvent -= this.OnEntityStatUpdate;
		this.entity.VisualStateChanged -= this.OnEntityVisualStateChanged;
		this.entity.ServerStateChanged -= this.OnServerStateChanged;
		this.entity.TitleUpdated -= this.UpdateTitle;
		this.entity.ChangeAFKStatus -= this.OnAfkStatusUpdate;
		this.entity.ClassUpdated -= this.OnClassUpdated;
		Session.MyPlayerData.FriendsUpdated -= this.OnFriendUpdated;
		PartyManager.PartyUpdated -= this.OnPartyUpdated;
		SettingsManager.NamePlateSettingUpdate -= this.OnNamePlateSettingUpdated;
		this.ChatBubbleClear();
	}

	// Token: 0x0600268D RID: 9869 RVA: 0x000E38F4 File Offset: 0x000E1AF4
	public void Awake()
	{
		this.clickCollider = base.gameObject.GetComponent<Collider>();
	}

	// Token: 0x0600268E RID: 9870 RVA: 0x000E3907 File Offset: 0x000E1B07
	public void Start()
	{
		NGUITools.UpdateWidgetCollider(base.gameObject);
	}

	// Token: 0x0600268F RID: 9871 RVA: 0x000E3914 File Offset: 0x000E1B14
	private void LateUpdate()
	{
		if (this.entity.wrapper == null)
		{
			return;
		}
		this.UpdatePositionAndVisibility();
		if (this.IsVisible)
		{
			this.UpdateSlider(this.healthSlider, this.healthDmgSlider, this.entity.HealthPercent, ref this.hpBotSliderDelay, ref this.hpBotSliderTotalDelay);
		}
		this.UpdateScale();
		this.DevButtonsToggle();
	}

	// Token: 0x06002690 RID: 9872 RVA: 0x000E3978 File Offset: 0x000E1B78
	private void OnNamePlateSettingUpdated()
	{
		this.UpdateName();
		this.UpdateVisibility();
	}

	// Token: 0x06002691 RID: 9873 RVA: 0x000E3986 File Offset: 0x000E1B86
	private void UpdateTitle(int _, string __)
	{
		this.TitleLabel.text = this.entity.TitleName;
		this.UpdateVisibility();
	}

	// Token: 0x06002692 RID: 9874 RVA: 0x000E39A4 File Offset: 0x000E1BA4
	private void UpdateVisibility()
	{
		this.TitleLabel.gameObject.SetActive(this.ShouldShowTitle && !this.ShouldShowHealthBar);
		this.UpdateHealthBarVisibility();
		NGUITools.UpdateWidgetCollider(base.gameObject);
	}

	// Token: 0x06002693 RID: 9875 RVA: 0x000E39DC File Offset: 0x000E1BDC
	public void SetMyTarget(bool isMyTarget)
	{
		if (isMyTarget)
		{
			this.label.fontStyle = FontStyle.Bold;
			bool flag;
			if (SettingsManager.IsTargetArrowOn)
			{
				NPC npc = this.entity as NPC;
				flag = (npc == null || !(npc.npciatrigger != null));
			}
			else
			{
				flag = false;
			}
			bool active = flag;
			this.targetArrow.gameObject.SetActive(active);
			this.UpdateNameColor();
			return;
		}
		this.label.fontStyle = FontStyle.Normal;
		this.targetArrow.gameObject.SetActive(false);
	}

	// Token: 0x06002694 RID: 9876 RVA: 0x000E3A5E File Offset: 0x000E1C5E
	public void OnClick(Vector3 hitpoint)
	{
		this.entity.Interact();
	}

	// Token: 0x06002695 RID: 9877 RVA: 0x000E3A6B File Offset: 0x000E1C6B
	public void OnDoubleClick()
	{
		if (Entities.Instance.me.CanAttack(this.entity))
		{
			Game.Instance.ApplyAction(InputAction.Spell_1, false);
		}
	}

	// Token: 0x06002696 RID: 9878 RVA: 0x000E3A90 File Offset: 0x000E1C90
	public void OnPress(Game.InteractableRaycastResult raycastResult, bool state)
	{
	}

	// Token: 0x06002697 RID: 9879 RVA: 0x000E3A94 File Offset: 0x000E1C94
	public void OnHover()
	{
		if (Entities.Instance.me.CanAttack(this.entity))
		{
			CursorManager.Instance.SetCursor(CursorManager.Icon.Combat);
			return;
		}
		NPC npc = this.entity as NPC;
		if (npc != null)
		{
			NPCIATrigger npciatrigger = npc.npciatrigger;
			if (((npciatrigger != null) ? npciatrigger.CurrentApop : null) != null)
			{
				CursorManager.Instance.SetCursor(CursorManager.Icon.Talk);
				return;
			}
		}
		CursorManager.Instance.SetCursor(CursorManager.Icon.Interact);
	}

	// Token: 0x17000476 RID: 1142
	// (get) Token: 0x06002698 RID: 9880 RVA: 0x000E3AFE File Offset: 0x000E1CFE
	// (set) Token: 0x06002699 RID: 9881 RVA: 0x000E3B08 File Offset: 0x000E1D08
	private bool IsVisible
	{
		get
		{
			return this.isVisible;
		}
		set
		{
			if (this.isVisible == value)
			{
				return;
			}
			this.isVisible = value;
			this.label.enabled = value;
			this.TitleLabel.enabled = value;
			this.chatBubble.enabled = value;
			this.chatText.enabled = value;
			this.chatTail.enabled = value;
			this.emojiSprite.enabled = value;
			this.targetArrow.enabled = value;
			this.healthBack.enabled = value;
			this.healthTop.enabled = value;
			this.healthSlider.enabled = value;
			this.bossBorder.enabled = value;
			this.healthDmgSlider.enabled = value;
			this.healthMid.enabled = value;
			this.samMarkerBot.enabled = value;
			this.samMarkerTop.enabled = value;
			this.apopButton.enabled = value;
			this.npcButton.enabled = value;
			this.apopIcon.enabled = value;
			this.npcIcon.enabled = value;
			if (value && this.ShouldShowHealthBar)
			{
				this.healthDmgSlider.value = this.entity.HealthPercent;
				this.healthSlider.value = this.entity.HealthPercent;
			}
			if (!this.entity.isMe)
			{
				this.clickCollider.enabled = value;
				NGUITools.UpdateWidgetCollider(base.gameObject);
			}
		}
	}

	// Token: 0x0600269A RID: 9882 RVA: 0x000E3C65 File Offset: 0x000E1E65
	private int GetLayerMask()
	{
		if (!this.entity.isMe)
		{
			return Layers.MASK_NAMEPLATE;
		}
		return Layers.MASK_MY_NAMEPLATE;
	}

	// Token: 0x0600269B RID: 9883 RVA: 0x000E3C80 File Offset: 0x000E1E80
	private static bool IsFinite(Vector3 v)
	{
		return !float.IsNaN(v.x) && !float.IsNaN(v.y) && !float.IsNaN(v.z) && !float.IsInfinity(v.x) && !float.IsInfinity(v.y) && !float.IsInfinity(v.z);
	}

	// Token: 0x0600269C RID: 9884 RVA: 0x000E3CE0 File Offset: 0x000E1EE0
	private void UpdatePositionAndVisibility()
	{
		Vector3 vector = (this.model != null) ? this.model.TransformPoint(this.headSpotModelOffset) : this.entity.wrapper.transform.TransformPoint(this.headSpotOffset);
		Vector3 vector2 = this.mainCamera.WorldToViewportPoint(vector);
		vector.y = Mathf.Max(vector.y, this.entity.HeadSpot.position.y);
		float num = (this.ShouldShowTitle || this.ShouldShowHealthBar) ? 0.4f : 0.2f;
		if (this.entity.isBoss && this.ShouldShowHealthBar)
		{
			num += 0.3f;
		}
		num *= Math.Min(vector2.z, this.CloseDistance) / 12f;
		vector += Vector3.up * num;
		vector += Vector3.down * 0.2f * (float)this.TextLinesVisible * (1f - this.GetSizeFromDistance(vector2.z)) * 3f;
		NPC npc = this.entity as NPC;
		if (npc != null && npc.npciatrigger != null)
		{
			if (npc.teamID > 0 && Entities.Instance.me.teamID > 0 && npc.teamID != Entities.Instance.me.teamID)
			{
				npc.npciatrigger.gameObject.SetActive(false);
			}
			else
			{
				npc.npciatrigger.gameObject.SetActive(npc.HasActiveApop() || npc.HasTalkObjective);
			}
			Vector3 position = vector + Vector3.up * 0.2f * 2.5f;
			if (!this.ShouldShowName)
			{
				position += Vector3.down * 0.2f;
			}
			npc.npciatrigger.transform.position = position;
		}
		if (vector2.z < 0f || vector2.z > this.MaxVisibleDistance || vector2.x < 0f || vector2.x > 1f || vector2.y < 0f || vector2.y > 1f)
		{
			this.frameCount = 0;
			this.IsVisible = false;
			return;
		}
		if (vector2.z < this.mainCamera.nearClipPlane)
		{
			this.frameCount = 0;
			this.IsVisible = false;
			return;
		}
		Vector3 planePoint = NamePlate.IsFinite(base.transform.position) ? base.transform.position : vector;
		if (!MathUtil.LinePlaneIntersection(out this.uiPos, this.mainCamera.transform.position, vector - this.mainCamera.transform.position, this.mainCamera.transform.forward, planePoint) || !NamePlate.IsFinite(this.uiPos))
		{
			this.frameCount = 0;
			this.IsVisible = false;
			return;
		}
		base.transform.position = this.uiPos;
		Vector3 localPosition = base.transform.localPosition;
		localPosition.z = 0f;
		base.transform.localPosition = localPosition;
		this.healthTop.depth = (int)(-(int)vector2.z);
		if (this.entity.isMe)
		{
			this.healthTop.depth += 3;
		}
		this.samMarkerBot.depth = this.healthTop.depth;
		this.samMarkerTop.depth = this.healthTop.depth;
		this.chatBubble.depth = this.healthTop.depth;
		this.emojiSprite.depth = this.healthTop.depth;
		this.chatText.depth = this.healthTop.depth + 1;
		this.chatTail.depth = this.healthTop.depth - 1;
		this.bossBorder.depth = this.healthTop.depth + 1;
		this.healthMid.depth = this.healthTop.depth - 1;
		this.healthBack.depth = this.healthMid.depth - 1;
		this.label.depth = this.healthTop.depth;
		this.TitleLabel.depth = this.healthTop.depth;
		this.apopButton.depth = this.healthTop.depth + 2;
		this.npcButton.depth = this.healthTop.depth + 2;
		this.apopIcon.depth = this.healthTop.depth + 3;
		this.npcIcon.depth = this.healthTop.depth + 3;
		if (this.entity == Entities.Instance.me.Target)
		{
			this.IsVisible = true;
			return;
		}
		if (this.frameCount == 0)
		{
			if (this.entity.isMe)
			{
				this.IsVisible = true;
			}
			else
			{
				bool flag = !this.entity.IsNamePlateHidden || this.entity.visualState > Entity.State.Normal;
				this.IsVisible = (flag && !Physics.Linecast(this.mainCamera.transform.position, vector, this.GetLayerMask()));
			}
		}
		this.frameCount = (this.frameCount + 1) % 5;
	}

	// Token: 0x0600269D RID: 9885 RVA: 0x000E4248 File Offset: 0x000E2448
	private void UpdateScale()
	{
		if (!this.IsVisible)
		{
			return;
		}
		float z = this.mainCamera.transform.InverseTransformPoint(this.entity.wrapper.transform.position).z;
		float num = this.GetSizeFromDistance(z);
		float num2 = Mathf.Tan(0.008726646f * this.mainCamera.fieldOfView) / Mathf.Tan(0.36651915f);
		num *= num2;
		base.transform.localScale = new Vector3(num, num, 1f);
	}

	// Token: 0x0600269E RID: 9886 RVA: 0x000E42D0 File Offset: 0x000E24D0
	private float GetSizeFromDistance(float distance)
	{
		if (distance < this.CloseDistance)
		{
			return 1f - (0f + 0.4f * distance / this.CloseDistance);
		}
		if (distance < this.MaxVisibleDistance)
		{
			return 1f - (0.4f + 0.6f * (distance - this.CloseDistance) / (this.MaxVisibleDistance - this.CloseDistance));
		}
		return 0f;
	}

	// Token: 0x0600269F RID: 9887 RVA: 0x000E4338 File Offset: 0x000E2538
	private void OnEntityReactUpdate(Entity entity)
	{
		this.UpdateNameColor();
	}

	// Token: 0x060026A0 RID: 9888 RVA: 0x000E4340 File Offset: 0x000E2540
	private void OnEntityStatUpdate()
	{
		this.UpdateVisibility();
	}

	// Token: 0x060026A1 RID: 9889 RVA: 0x000E4348 File Offset: 0x000E2548
	private void OnEntityVisualStateChanged(Entity entity)
	{
		this.UpdateNameColor();
		this.UpdateVisibility();
	}

	// Token: 0x060026A2 RID: 9890 RVA: 0x000E4358 File Offset: 0x000E2558
	private void UpdateHealthBarVisibility()
	{
		if (!this.IsHealthBarOn)
		{
			this.hpbarGO.SetActive(false);
			return;
		}
		this.hpbarGO.SetActive(this.ShouldShowHealthBar);
		if (this.entity.isMe)
		{
			this.UpdateHealthBarColor(InterfaceColors.Names.Staff);
		}
		else if (this.entity.type == Entity.Type.Player)
		{
			if (this.entity.CanAttack(Entities.Instance.me))
			{
				this.UpdateHealthBarColor(InterfaceColors.EntityReaction.Hostile);
			}
			else
			{
				this.UpdateHealthBarColor(InterfaceColors.EntityReaction.Inactive);
			}
		}
		else
		{
			this.UpdateHealthBarColor(this.entity.GetNamePlateColor());
		}
		if (this.entity != Entities.Instance.me)
		{
			if (Session.MyPlayerData.EquippedClassID == 24 || Session.MyPlayerData.EquippedClassID == 25)
			{
				this.SamuraiExecuteMarkerGO.SetActive(true);
				if ((double)this.entity.HealthPercent <= 0.4)
				{
					this.healthTop.color = Color.yellow;
					return;
				}
				this.healthTop.color = this.entity.GetNamePlateColor();
				return;
			}
		}
		else
		{
			this.SamuraiExecuteMarkerGO.SetActive(false);
		}
	}

	// Token: 0x060026A3 RID: 9891 RVA: 0x000E447F File Offset: 0x000E267F
	private void UpdateHealthBarColor(Color32 color)
	{
		this.healthTop.color = color;
	}

	// Token: 0x060026A4 RID: 9892 RVA: 0x000E4492 File Offset: 0x000E2692
	private void OnServerStateChanged(Entity.State previousState, Entity.State newState)
	{
		if (newState == Entity.State.Dead)
		{
			this.clickCollider.enabled = false;
		}
	}

	// Token: 0x060026A5 RID: 9893 RVA: 0x000E44A4 File Offset: 0x000E26A4
	private void OnFriendUpdated()
	{
		if (this.entity.type == Entity.Type.Player)
		{
			this.UpdateNameColor();
			this.UpdateHealthBarColor(this.entity.GetNamePlateColor());
		}
	}

	// Token: 0x060026A6 RID: 9894 RVA: 0x000E44CB File Offset: 0x000E26CB
	private void OnPartyUpdated()
	{
		if (this.entity.type == Entity.Type.Player)
		{
			this.UpdateNameColor();
			this.UpdateHealthBarColor(this.entity.GetNamePlateColor());
		}
	}

	// Token: 0x060026A7 RID: 9895 RVA: 0x000E44F2 File Offset: 0x000E26F2
	private void OnAfkStatusUpdate(bool _)
	{
		this.UpdateName();
	}

	// Token: 0x060026A8 RID: 9896 RVA: 0x000E44FA File Offset: 0x000E26FA
	private void OnClassUpdated()
	{
		this.UpdateName();
	}

	// Token: 0x17000477 RID: 1143
	// (get) Token: 0x060026A9 RID: 9897 RVA: 0x000E4504 File Offset: 0x000E2704
	private bool ShouldShowName
	{
		get
		{
			return (this.entity.isMe && SettingsManager.IsMyNameOn) || (!this.entity.isMe && this.entity.type == Entity.Type.Player && SettingsManager.IsPlayerNameOn) || (this.entity.type == Entity.Type.NPC && SettingsManager.IsNPCNameOn);
		}
	}

	// Token: 0x17000478 RID: 1144
	// (get) Token: 0x060026AA RID: 9898 RVA: 0x000E4570 File Offset: 0x000E2770
	private bool ShouldShowGuildTag
	{
		get
		{
			Player player = this.entity as Player;
			return player != null && player.IsInGuild && (player.teamID == Entities.Instance.me.teamID || !Game.Instance.AreaData.HasPvp) && ((player.isMe && SettingsManager.IsMyGuildTagOn) || (!player.isMe && SettingsManager.IsPlayerGuildTagOn));
		}
	}

	// Token: 0x17000479 RID: 1145
	// (get) Token: 0x060026AB RID: 9899 RVA: 0x000E45E8 File Offset: 0x000E27E8
	private bool ShouldShowTitle
	{
		get
		{
			bool flag = (this.entity.isMe && SettingsManager.IsMyTitleOn) || (!this.entity.isMe && this.entity.type == Entity.Type.Player && SettingsManager.IsPlayerTitleOn) || (this.entity.type == Entity.Type.NPC && SettingsManager.IsNPCTitleOn);
			bool flag2 = this.entity.IsInPvp && this.entity.CanAttack(Entities.Instance.me);
			return flag && !string.IsNullOrEmpty(this.entity.TitleName) && !flag2;
		}
	}

	// Token: 0x1700047A RID: 1146
	// (get) Token: 0x060026AC RID: 9900 RVA: 0x000E4694 File Offset: 0x000E2894
	private bool IsHealthBarOn
	{
		get
		{
			return (this.entity.isMe && SettingsManager.IsMyHealthBarOn) || (!this.entity.isMe && this.entity.type == Entity.Type.Player && SettingsManager.IsPlayerHealthBarOn) || (this.entity.type == Entity.Type.NPC && SettingsManager.IsNpcHealthBarOn);
		}
	}

	// Token: 0x1700047B RID: 1147
	// (get) Token: 0x060026AD RID: 9901 RVA: 0x000E4700 File Offset: 0x000E2900
	private bool ShouldShowHealthBar
	{
		get
		{
			bool flag = Entities.Instance.me.CanAttack(this.entity) && this.entity.visualState == Entity.State.InCombat;
			bool flag2 = !Entities.Instance.me.CanAttack(this.entity) && this.entity.HealthPercent < 1f && this.entity.visualState != Entity.State.Dead;
			return this.IsHealthBarOn && (flag || flag2);
		}
	}

	// Token: 0x1700047C RID: 1148
	// (get) Token: 0x060026AE RID: 9902 RVA: 0x000E4784 File Offset: 0x000E2984
	private int TextLinesVisible
	{
		get
		{
			int num = 0;
			if (!string.IsNullOrEmpty(this.TitleLabel.text) && this.ShouldShowTitle)
			{
				num++;
			}
			if (!string.IsNullOrEmpty(this.entity.name) && this.ShouldShowName)
			{
				num++;
			}
			return num;
		}
	}

	// Token: 0x060026AF RID: 9903 RVA: 0x000E47D0 File Offset: 0x000E29D0
	private void UpdateName()
	{
		if (!this.ShouldShowName && !this.ShouldShowGuildTag)
		{
			this.label.text = "";
			return;
		}
		string text = "";
		if (this.entity.isAFK)
		{
			text += "<AFK> ";
		}
		if (this.ShouldShowName)
		{
			if (this.entity.IsInPvp && this.entity.CanAttack(Entities.Instance.me))
			{
				text += this.entity.CombatClass.Name;
				this.label.text = text;
				return;
			}
			text += this.entity.name;
		}
		if (this.ShouldShowGuildTag)
		{
			Player player = this.entity as Player;
			if (player != null)
			{
				if (this.ShouldShowName)
				{
					text += " ";
				}
				text = text + "[" + player.guildTag + "]";
			}
		}
		this.label.text = text;
	}

	// Token: 0x060026B0 RID: 9904 RVA: 0x000E48CD File Offset: 0x000E2ACD
	private void UpdateNameColor()
	{
		this.label.color = this.entity.GetNamePlateColor();
		this.targetArrow.color = this.entity.GetNamePlateColor();
	}

	// Token: 0x060026B1 RID: 9905 RVA: 0x000E4908 File Offset: 0x000E2B08
	public void ChatBubble(string msg)
	{
		if (!SettingsManager.IsChatBubbleOn)
		{
			return;
		}
		if (msg.Length > 20)
		{
			int num = msg.Length / 20;
			for (int i = 1; i < num; i++)
			{
				num = msg.Length / 20;
				string text = msg.Substring((i - 1) * 20, 20);
				if (!text.Contains(" ") && i > 1)
				{
					msg = msg.Insert(20 * i + (i - 1), "\n");
				}
				else if (!text.Contains(" ") && i == 1)
				{
					msg = msg.Insert(20 * i, "\n");
				}
			}
			num = msg.Length / 20;
			if (msg.Length > num * 20 + num && !msg.Substring(20 * (num - 1)).Contains(" "))
			{
				msg = msg.Insert(20 * num + (num - 1), "\n");
			}
		}
		this.chatText.text = msg;
		this.timerSeconds = 2f + (float)msg.Length / 30f;
		if (this.timerSeconds > 7f)
		{
			this.timerSeconds = 7f;
		}
		this.a = this.ChatAndTimer(this.timerSeconds, this.chatObject);
		base.StopAllCoroutines();
		base.StartCoroutine(this.a);
	}

	// Token: 0x060026B2 RID: 9906 RVA: 0x000E4A55 File Offset: 0x000E2C55
	public void ChatBubbleClear()
	{
		base.StopAllCoroutines();
		this.chatObject.SetActive(false);
		this.emojiObject.SetActive(false);
	}

	// Token: 0x060026B3 RID: 9907 RVA: 0x000E4A75 File Offset: 0x000E2C75
	private IEnumerator ChatAndTimer(float waitTime, GameObject go)
	{
		go.SetActive(true);
		while (waitTime > 0f)
		{
			yield return new WaitForSeconds(1f);
			float num = waitTime;
			waitTime = num - 1f;
		}
		go.SetActive(false);
		yield break;
	}

	// Token: 0x060026B4 RID: 9908 RVA: 0x000E4A8B File Offset: 0x000E2C8B
	public void CutsceneStart()
	{
		this.chatText.text = "...";
		this.chatObject.SetActive(true);
	}

	// Token: 0x060026B5 RID: 9909 RVA: 0x000E4AA9 File Offset: 0x000E2CA9
	public void CutsceneStop()
	{
		this.chatObject.SetActive(false);
	}

	// Token: 0x060026B6 RID: 9910 RVA: 0x000E4AB8 File Offset: 0x000E2CB8
	public void EmojiShow(string name)
	{
		this.chatObject.SetActive(false);
		if (!(name == "Cry"))
		{
			if (name == ":)")
			{
				this.emojiSprite.spriteName = this.emojis[3].name;
			}
		}
		else
		{
			this.emojiSprite.spriteName = this.emojis[4].name;
		}
		this.a = this.ChatAndTimer(this.timerSeconds, this.emojiObject);
		base.StopAllCoroutines();
		base.StartCoroutine(this.a);
	}

	// Token: 0x060026B7 RID: 9911 RVA: 0x000E4B4C File Offset: 0x000E2D4C
	private void UpdateSlider(UISlider topSlider, UISlider botSlider, float newValue, ref float botSliderDelay, ref float botSliderTotalDelay)
	{
		if (topSlider.value > newValue)
		{
			topSlider.value += this.GetSliderDelta(3.5f, newValue, topSlider.value);
			botSliderDelay = 0.5f;
		}
		else
		{
			topSlider.value += this.GetSliderDelta(1.75f, newValue, topSlider.value);
		}
		if (botSliderDelay > 0f)
		{
			botSliderDelay -= Time.deltaTime;
			botSliderTotalDelay += Time.deltaTime;
		}
		if ((botSliderDelay <= 0f || botSliderTotalDelay >= 2.5f) && botSlider.value > topSlider.value)
		{
			botSlider.value += this.GetSliderDelta(1f, topSlider.value, botSlider.value);
			if (botSlider.value <= topSlider.value)
			{
				botSliderTotalDelay = 0f;
			}
		}
		if (botSlider.value < topSlider.value)
		{
			botSlider.value = topSlider.value;
		}
	}

	// Token: 0x060026B8 RID: 9912 RVA: 0x000E4C44 File Offset: 0x000E2E44
	private float GetSliderDelta(float rate, float newValue, float oldValue)
	{
		float num = Time.deltaTime * rate;
		num = Mathf.Clamp(num, 0f, Mathf.Abs(newValue - oldValue));
		return (newValue - oldValue > 0f) ? num : (-num);
	}

	// Token: 0x060026B9 RID: 9913 RVA: 0x000E4C80 File Offset: 0x000E2E80
	public void DevButtonsToggle()
	{
		if (!Session.MyPlayerData.devMode)
		{
			this.apopButton.gameObject.SetActive(false);
			this.npcButton.gameObject.SetActive(false);
		}
		if (Entities.Instance.me.AccessLevel >= 100 && Main.Environment == global::Environment.Content && this.entity.type == Entity.Type.NPC && this.npcRef != null && this.apopRef != null && Session.MyPlayerData.devMode)
		{
			if (((NPC)this.entity).ApopIDs != null)
			{
				this.apopButton.gameObject.SetActive(true);
			}
			else
			{
				this.apopButton.gameObject.SetActive(false);
			}
			this.npcButton.gameObject.SetActive(true);
			this.apopRef.ButtonType = 1;
			this.npcRef.ButtonType = 2;
			this.npcRef.entity = this.entity;
			this.apopRef.entity = this.entity;
		}
	}

	// Token: 0x060026BA RID: 9914 RVA: 0x000E4DA0 File Offset: 0x000E2FA0
	public bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return !raycastResult.IsOccluded && raycastResult.Hit.distance <= Game.Instance.GetMaxClickDistance();
	}

	// Token: 0x060026BB RID: 9915 RVA: 0x000E4DD4 File Offset: 0x000E2FD4
	public IInteractable.Priority GetPriority()
	{
		return IInteractable.Priority.NPC;
	}

	// Token: 0x060026BC RID: 9916 RVA: 0x000E4DD7 File Offset: 0x000E2FD7
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
	}

	// Token: 0x04002471 RID: 9329
	private const int Visibility_Check_Frame_Interval = 5;

	// Token: 0x04002472 RID: 9330
	private const float Bot_Slider_Delay = 0.5f;

	// Token: 0x04002473 RID: 9331
	private const float Bot_Slider_Max_Delay = 2.5f;

	// Token: 0x04002474 RID: 9332
	private const float Top_Slider_Percent_Rate = 3.5f;

	// Token: 0x04002475 RID: 9333
	private const float Top_Slider_Increase_Rate = 1.75f;

	// Token: 0x04002476 RID: 9334
	private const float Bot_Slider_Percent_Rate = 1f;

	// Token: 0x04002477 RID: 9335
	private const float Max_Visibility_Distance_From_Player = 37f;

	// Token: 0x04002478 RID: 9336
	private const float Close_Distance_From_Player = 33f;

	// Token: 0x04002479 RID: 9337
	private const float Pvp_Visibility_Multiplier = 2f;

	// Token: 0x0400247A RID: 9338
	private const float Text_Size = 0.2f;

	// Token: 0x0400247B RID: 9339
	private Camera mainCamera;

	// Token: 0x0400247C RID: 9340
	private Vector3 uiPos;

	// Token: 0x0400247D RID: 9341
	private Entity entity;

	// Token: 0x0400247E RID: 9342
	public UILabel label;

	// Token: 0x0400247F RID: 9343
	public UILabel TitleLabel;

	// Token: 0x04002480 RID: 9344
	public UILabel chatText;

	// Token: 0x04002481 RID: 9345
	public UIWidget chatBubble;

	// Token: 0x04002482 RID: 9346
	public UIWidget chatTail;

	// Token: 0x04002483 RID: 9347
	public GameObject chatObject;

	// Token: 0x04002484 RID: 9348
	public UISprite targetArrow;

	// Token: 0x04002485 RID: 9349
	public GameObject emojiObject;

	// Token: 0x04002486 RID: 9350
	public UISprite emojiSprite;

	// Token: 0x04002487 RID: 9351
	public Texture2D[] emojis;

	// Token: 0x04002488 RID: 9352
	public GameObject hpbarGO;

	// Token: 0x04002489 RID: 9353
	public UISprite healthTop;

	// Token: 0x0400248A RID: 9354
	public UISprite healthBack;

	// Token: 0x0400248B RID: 9355
	public UISprite healthMid;

	// Token: 0x0400248C RID: 9356
	public UISprite bossBorder;

	// Token: 0x0400248D RID: 9357
	public UISlider healthSlider;

	// Token: 0x0400248E RID: 9358
	public UISlider healthDmgSlider;

	// Token: 0x0400248F RID: 9359
	public UISprite samMarkerTop;

	// Token: 0x04002490 RID: 9360
	public UISprite samMarkerBot;

	// Token: 0x04002491 RID: 9361
	public UISprite npcButton;

	// Token: 0x04002492 RID: 9362
	public UISprite apopButton;

	// Token: 0x04002493 RID: 9363
	public UISprite npcIcon;

	// Token: 0x04002494 RID: 9364
	public UISprite apopIcon;

	// Token: 0x04002495 RID: 9365
	public UISprite GuardianBadge;

	// Token: 0x04002496 RID: 9366
	public GameObject SamuraiExecuteMarkerGO;

	// Token: 0x04002497 RID: 9367
	public DevButton npcRef;

	// Token: 0x04002498 RID: 9368
	public DevButton apopRef;

	// Token: 0x04002499 RID: 9369
	private Vector3 headSpotOffset;

	// Token: 0x0400249A RID: 9370
	private Transform model;

	// Token: 0x0400249B RID: 9371
	private Vector3 headSpotModelOffset;

	// Token: 0x0400249C RID: 9372
	private Collider clickCollider;

	// Token: 0x0400249D RID: 9373
	private float timerSeconds = 5f;

	// Token: 0x0400249E RID: 9374
	private IEnumerator a;

	// Token: 0x0400249F RID: 9375
	private float hpBotSliderDelay;

	// Token: 0x040024A0 RID: 9376
	private float hpBotSliderTotalDelay;

	// Token: 0x040024A1 RID: 9377
	private bool isVisible = true;

	// Token: 0x040024A2 RID: 9378
	private int frameCount = ArtixRandom.Range(1, 5);
}
