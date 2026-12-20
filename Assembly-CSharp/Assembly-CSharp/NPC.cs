using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Game;
using StatCurves;
using UnityEngine;

// Token: 0x02000322 RID: 802
public class NPC : Entity, ITrackable
{
	// Token: 0x17000391 RID: 913
	// (get) Token: 0x06001B77 RID: 7031 RVA: 0x000AC6EA File Offset: 0x000AA8EA
	// (set) Token: 0x06001B78 RID: 7032 RVA: 0x000AC6F2 File Offset: 0x000AA8F2
	public bool BaitState
	{
		get
		{
			return this.baitState;
		}
		set
		{
			if (this.baitState != value)
			{
				this.baitState = value;
				if (this.Spawn != null)
				{
					this.Spawn.UpdateBaitState();
				}
			}
		}
	}

	// Token: 0x17000392 RID: 914
	// (get) Token: 0x06001B79 RID: 7033 RVA: 0x000AC71D File Offset: 0x000AA91D
	// (set) Token: 0x06001B7A RID: 7034 RVA: 0x000AC725 File Offset: 0x000AA925
	public NPCSpawn Spawn { get; private set; }

	// Token: 0x17000393 RID: 915
	// (get) Token: 0x06001B7B RID: 7035 RVA: 0x000AC72E File Offset: 0x000AA92E
	// (set) Token: 0x06001B7C RID: 7036 RVA: 0x000AC736 File Offset: 0x000AA936
	public NPCIATrigger npciatrigger { get; private set; }

	// Token: 0x14000088 RID: 136
	// (add) Token: 0x06001B7D RID: 7037 RVA: 0x000AC740 File Offset: 0x000AA940
	// (remove) Token: 0x06001B7E RID: 7038 RVA: 0x000AC774 File Offset: 0x000AA974
	public static event Action AnyNPCStateUpdated;

	// Token: 0x06001B7F RID: 7039 RVA: 0x000AC7A8 File Offset: 0x000AA9A8
	public NPC(ComEntity comEntity) : base(comEntity)
	{
		if (NPC.beamPrefab == null)
		{
			NPC.beamPrefab = (Resources.Load("Particles/IndicatorBeam_HD") as GameObject);
		}
		if (NPC.sparklesPrefab == null)
		{
			NPC.sparklesPrefab = (Resources.Load("Particles/IndicatorSparkles") as GameObject);
		}
		this.type = Entity.Type.NPC;
		this.SpawnID = comEntity.SpawnID;
		this.NPCID = comEntity.NPCID;
		this.NamePlate = comEntity.NamePlate;
		this.moveBehavior = comEntity.MoveBehavior;
		this.ApopIDs = comEntity.ApopIDs;
		this.AnimationOverrides = comEntity.AnimationOverrides;
		this.questObjectiveItems = comEntity.questObjectiveItems;
		if (!string.IsNullOrEmpty(comEntity.NodeAnimations))
		{
			this.PopulateNodeAnimations(comEntity.NodeAnimations);
			this.NodeSequentialAnimations = comEntity.NodeSequentialAnimations;
		}
		if (comEntity.Path != null)
		{
			this.Path = (from p in comEntity.Path
			select new Vector3(p.x, p.y, p.z)).ToList<Vector3>();
			this.PathSpeed = comEntity.PathSpeed;
			this.PathTS = comEntity.PathTS;
			this.NodeUseRotation = comEntity.NodeUseRotation;
			this.NodeRotationY = comEntity.NodeRotationY;
		}
		this.MaxHealthScale = comEntity.MaxHealthScale;
		this.AttackScale = comEntity.AttackScale;
		this.ArmorScale = comEntity.ArmorScale;
		this.CritScale = comEntity.CritScale;
		this.HasteScale = comEntity.HasteScale;
		this.ForceDynamicScaling = comEntity.ForceDynamicScaling;
		this.DynamicPlayerCount = comEntity.DynamicPlayerCount;
		this.sfxAttack = comEntity.sfxAttack;
		this.sfxDeath = comEntity.sfxDeath;
		this.Spells = (comEntity.npcSpells ?? new List<NpcSpell>());
		this.summoner = Entities.Instance.GetEntity(comEntity.summonerType, comEntity.summonerId);
		if (this.summoner != null)
		{
			this.summoner.Summons.Add(this);
		}
		if (this.teamID != 0 && this.summoner == null)
		{
			Scoreboard.UpdateTeamNPC(this.SpawnID, this.teamID);
		}
	}

	// Token: 0x17000394 RID: 916
	// (get) Token: 0x06001B80 RID: 7040 RVA: 0x000AC9E3 File Offset: 0x000AABE3
	public bool IsDynamicScaling
	{
		get
		{
			return Game.Instance.AreaData.IsDynamicScaling || this.ForceDynamicScaling;
		}
	}

	// Token: 0x06001B81 RID: 7041 RVA: 0x000ACA00 File Offset: 0x000AAC00
	private void PopulateNodeAnimations(string nodeAnimations)
	{
		if (string.IsNullOrEmpty(nodeAnimations))
		{
			return;
		}
		string[] array = nodeAnimations.Split(',', StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Split(':', StringSplitOptions.None);
			string anim = array2[0];
			float nextAnimDelay;
			if (array2.Length == 1 || !float.TryParse(array2[1], out nextAnimDelay))
			{
				nextAnimDelay = 15f;
			}
			this.AllNodeAnimations.Add(new NPCNodeAnimation(anim, nextAnimDelay));
		}
	}

	// Token: 0x06001B82 RID: 7042 RVA: 0x000ACA6C File Offset: 0x000AAC6C
	private void UpdateNodeAnimations()
	{
		this.NodeAnimations.Clear();
		foreach (NPCNodeAnimation npcnodeAnimation in this.AllNodeAnimations)
		{
			EntityAnimation entityAnimation = EntityAnimations.Get(npcnodeAnimation.anim);
			if (entityAnimation != null && this.entitycontroller.HasAnimatorState(entityAnimation.name, entityAnimation.layer))
			{
				this.NodeAnimations.Add(npcnodeAnimation);
			}
		}
	}

	// Token: 0x06001B83 RID: 7043 RVA: 0x000ACAF8 File Offset: 0x000AACF8
	public void Track(IndicatorFX indicatorFX)
	{
		this.UpdateState(true, indicatorFX);
	}

	// Token: 0x06001B84 RID: 7044 RVA: 0x000ACB02 File Offset: 0x000AAD02
	public void Untrack()
	{
		this.UpdateState(false, IndicatorFX.None);
	}

	// Token: 0x06001B85 RID: 7045 RVA: 0x000ACB0C File Offset: 0x000AAD0C
	private void UpdateState(bool active, IndicatorFX indicatorFX = IndicatorFX.None)
	{
		if (!active && this.waypointGameObject != null)
		{
			UnityEngine.Object.Destroy(this.waypointGameObject);
		}
		if (this.waypointGameObject != null || this.wrapperTransform == null)
		{
			return;
		}
		Vector3 position = this.wrapperTransform.position;
		switch (indicatorFX)
		{
		case IndicatorFX.None:
			return;
		case IndicatorFX.Beam:
			this.waypointGameObject = UnityEngine.Object.Instantiate<GameObject>(NPC.beamPrefab, position, Quaternion.identity);
			break;
		case IndicatorFX.Sparkles:
			this.waypointGameObject = UnityEngine.Object.Instantiate<GameObject>(NPC.sparklesPrefab, position, Quaternion.identity);
			break;
		case IndicatorFX.BeamAndSparkles:
			this.waypointGameObject = new GameObject();
			this.waypointGameObject.transform.SetPositionAndRotation(position, Quaternion.identity);
			UnityEngine.Object.Instantiate<GameObject>(NPC.beamPrefab, position, Quaternion.identity, this.waypointGameObject.transform);
			UnityEngine.Object.Instantiate<GameObject>(NPC.sparklesPrefab, position, Quaternion.identity, this.waypointGameObject.transform);
			break;
		}
		this.waypointParticles = this.waypointGameObject.GetComponentsInChildren<ParticleSystem>();
		this.waypointGameObject.transform.SetParent(this.wrapperTransform);
		this.waypointGameObject.SetLayerRecursively(Layers.CLICKIES);
		ParticleSystem[] array = this.waypointParticles;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Play();
		}
	}

	// Token: 0x17000395 RID: 917
	// (get) Token: 0x06001B86 RID: 7046 RVA: 0x000ACC59 File Offset: 0x000AAE59
	public override string ClassIcon
	{
		get
		{
			if (!Entities.Instance.me.CanAttack(this))
			{
				return "Ico_Warrior_64";
			}
			if (!this.isBoss)
			{
				return "icon_class_enemymob";
			}
			return "icon_class_enemyboss";
		}
	}

	// Token: 0x06001B87 RID: 7047 RVA: 0x000ACC88 File Offset: 0x000AAE88
	public void Load()
	{
		if (base.wrapper != null)
		{
			return;
		}
		if (this.parentTform == null || this.mainCamera == null)
		{
			return;
		}
		if (this.Spawn != null && !this.Spawn.IsRequirementMet())
		{
			return;
		}
		GameObject gameObject = new GameObject("npc_" + this.ID.ToString());
		gameObject.layer = Layers.OTHER_PLAYERS;
		gameObject.transform.SetParent(this.parentTform, false);
		gameObject.transform.localPosition = this.position;
		gameObject.transform.localRotation = this.rotation;
		base.SetCamera(this.mainCamera);
		base.SetWrapper(gameObject);
		base.BuildController();
		if (this.Path != null)
		{
			(this.moveController as NPCMovementController).Move(this.Path, this.PathType, this.PathSpeed, this.PathTS, this.NodeUseRotation, (float)this.NodeRotationY);
		}
		this.BuildNamePlate();
		this.BuildNPCPlate();
		Action anyNPCStateUpdated = NPC.AnyNPCStateUpdated;
		if (anyNPCStateUpdated == null)
		{
			return;
		}
		anyNPCStateUpdated();
	}

	// Token: 0x06001B88 RID: 7048 RVA: 0x000ACDA8 File Offset: 0x000AAFA8
	protected override void OnVisualStateChanged()
	{
		if (this.Spawn != null)
		{
			this.Spawn.SetState((base.visualState != Entity.State.Dead) ? 1 : 0);
		}
		base.OnVisualStateChanged();
	}

	// Token: 0x06001B89 RID: 7049 RVA: 0x000ACDD8 File Offset: 0x000AAFD8
	public void Init(Transform parentTform, NPCSpawn spawn, Camera mainCamera)
	{
		this.parentTform = parentTform;
		this.mainCamera = mainCamera;
		if (spawn != null)
		{
			this.Spawn = spawn;
			this.Spawn.RequirementUpdated += this.SpawnRequirementUpdated;
			this.Spawn.SetState((base.serverState != Entity.State.Dead) ? 1 : 0);
		}
	}

	// Token: 0x06001B8A RID: 7050 RVA: 0x000ACE33 File Offset: 0x000AB033
	private void SpawnRequirementUpdated(bool isReqmtMet)
	{
		if (isReqmtMet)
		{
			this.Load();
			return;
		}
		this.Destroy();
	}

	// Token: 0x06001B8B RID: 7051 RVA: 0x000ACE48 File Offset: 0x000AB048
	public override void OnAssetUpdated(GameObject asset)
	{
		base.OnAssetUpdated(asset);
		Animator component = asset.GetComponent<Animator>();
		this.SetAnimationOverrides(asset, component);
		if (this.npciatrigger != null)
		{
			this.npciatrigger.transform.position = this.HeadSpot.position + Vector3.up * 0.75f;
			this.npciatrigger.SetCameraAndFocus(this.CameraSpot, this.HeadSpot);
		}
		this.UpdateNodeAnimations();
	}

	// Token: 0x17000396 RID: 918
	// (get) Token: 0x06001B8C RID: 7052 RVA: 0x000ACEC5 File Offset: 0x000AB0C5
	public override bool IsNamePlateHidden
	{
		get
		{
			return this.NamePlate == 1;
		}
	}

	// Token: 0x17000397 RID: 919
	// (get) Token: 0x06001B8D RID: 7053 RVA: 0x000ACED0 File Offset: 0x000AB0D0
	public override bool CanRotate
	{
		get
		{
			return this.moveBehavior != NPCMovementBehavior.Static;
		}
	}

	// Token: 0x17000398 RID: 920
	// (get) Token: 0x06001B8E RID: 7054 RVA: 0x000ACEDE File Offset: 0x000AB0DE
	public override bool CanMove
	{
		get
		{
			return this.moveBehavior != NPCMovementBehavior.Static && this.moveBehavior != NPCMovementBehavior.Stationary;
		}
	}

	// Token: 0x06001B8F RID: 7055 RVA: 0x000ACEF7 File Offset: 0x000AB0F7
	public bool HasAggro()
	{
		return base.target != null;
	}

	// Token: 0x17000399 RID: 921
	// (get) Token: 0x06001B90 RID: 7056 RVA: 0x000ACF02 File Offset: 0x000AB102
	public Transform TrackedTransform
	{
		get
		{
			return this.wrapperTransform;
		}
	}

	// Token: 0x1700039A RID: 922
	// (get) Token: 0x06001B91 RID: 7057 RVA: 0x000ACF0A File Offset: 0x000AB10A
	public override Transform HeadSpot
	{
		get
		{
			if (this.Spawn != null && this.Spawn.HeadSpot != null)
			{
				return this.Spawn.HeadSpot;
			}
			return base.HeadSpot;
		}
	}

	// Token: 0x1700039B RID: 923
	// (get) Token: 0x06001B92 RID: 7058 RVA: 0x000ACF3F File Offset: 0x000AB13F
	public override Transform CameraSpot
	{
		get
		{
			if (this.Spawn != null && this.Spawn.CameraSpot != null)
			{
				return this.Spawn.CameraSpot;
			}
			return base.CameraSpot;
		}
	}

	// Token: 0x06001B93 RID: 7059 RVA: 0x000ACF74 File Offset: 0x000AB174
	private void BuildNPCPlate()
	{
		if (this.ApopIDs != null && this.ApopIDs.Count > 0)
		{
			this.CreateNPCPlate();
			this.npciatrigger.Init(this.ApopIDs, this.name, this.CameraSpot, this.HeadSpot, this.SpawnID);
		}
	}

	// Token: 0x06001B94 RID: 7060 RVA: 0x000ACFC8 File Offset: 0x000AB1C8
	private void CreateNPCPlate()
	{
		if (this.npciatrigger != null)
		{
			this.npciatrigger.Click -= this.NpciatriggerOnClick;
			this.npciatrigger.OnApopLoad -= this.NpciatriggerOnApopLoad;
			UnityEngine.Object.Destroy(this.npciatrigger.gameObject);
		}
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load("NPCPlate"));
		gameObject.name = "npcPlate";
		gameObject.transform.position = this.HeadSpot.position + Vector3.up * 0.75f;
		gameObject.transform.SetParent(base.wrapper.transform);
		this.npciatrigger = gameObject.GetComponent<NPCIATrigger>();
		this.npciatrigger.Click += this.NpciatriggerOnClick;
		this.npciatrigger.OnApopLoad += this.NpciatriggerOnApopLoad;
	}

	// Token: 0x06001B95 RID: 7061 RVA: 0x000AD0BC File Offset: 0x000AB2BC
	protected override string GetChargeAnimationBySpell(SpellTemplate spellT, SpellAction spellAction)
	{
		if (this.entitycontroller.isStandardRig)
		{
			string elementOfList = ArtixRandom.GetElementOfList<string>(spellT.chargeAnims);
			if (!string.IsNullOrEmpty(elementOfList))
			{
				return elementOfList;
			}
			return "CastLoop";
		}
		else
		{
			int num = -1;
			if (this.spellCastData != null)
			{
				NpcSpell npcSpell = this.Spells.FirstOrDefault((NpcSpell spell) => spell.ID == this.spellCastData.npcSpellID);
				if (npcSpell != null)
				{
					num = npcSpell.AnimSlot;
				}
			}
			if (num == -1)
			{
				List<int> list = (from spell in this.Spells
				where spell.SpellID == spellT.ID
				select spell.AnimSlot).ToList<int>();
				if (list.Count > 0)
				{
					num = ArtixRandom.GetElementOfList<int>(list);
				}
			}
			if (num == -1)
			{
				return "";
			}
			if (this.entitycontroller.HasOverrideAnimation("D_Cast" + num.ToString()))
			{
				return "Cast" + num.ToString();
			}
			if (this.entitycontroller.HasOverrideAnimation("D_CastLoop"))
			{
				return "CastLoop";
			}
			return "Idle";
		}
	}

	// Token: 0x06001B96 RID: 7062 RVA: 0x000AD1E8 File Offset: 0x000AB3E8
	protected override List<string> GetSpellAnimations(SpellTemplate spellT, SpellAction spellAction)
	{
		if (base.currentAsset == null || spellT == null)
		{
			return new List<string>();
		}
		if (this.entitycontroller.isStandardRig)
		{
			return new List<string>(base.ShouldSpellUseRepeatAnim(spellT) ? spellT.animsRepeat : (base.ShouldSpellUseAltAnim(spellT) ? spellT.animsAlt : spellT.anims));
		}
		List<int> list = new List<int>();
		if (this.spellCastData != null)
		{
			NpcSpell npcSpell = this.Spells.FirstOrDefault((NpcSpell spell) => spell.ID == this.spellCastData.npcSpellID);
			if (npcSpell != null)
			{
				list.Add(npcSpell.AnimSlot);
			}
		}
		if (list.Count == 0)
		{
			list = (from spell in this.Spells
			where spell.SpellID == spellT.ID
			select spell.AnimSlot).ToList<int>();
		}
		return (from slot in list
		select "Skill" + slot.ToString()).ToList<string>();
	}

	// Token: 0x06001B97 RID: 7063 RVA: 0x000AD31B File Offset: 0x000AB51B
	private void NpciatriggerOnClick()
	{
		this.Interact();
	}

	// Token: 0x06001B98 RID: 7064 RVA: 0x000AD323 File Offset: 0x000AB523
	private void NpciatriggerOnApopLoad()
	{
		if (this.npciatrigger == null || this.npciatrigger.CurrentApop == null)
		{
			return;
		}
		base.UpdateTitle(0, this.npciatrigger.CurrentApop.Subtitle);
	}

	// Token: 0x06001B99 RID: 7065 RVA: 0x000AD358 File Offset: 0x000AB558
	public override void Interact()
	{
		base.Interact();
		if (Game.Instance.TesterMode && UINPCEditor.Instance != null)
		{
			UINPCEditor.Instance.OnNpcClickedInScene(this);
		}
		if (Game.Instance.TesterMode && UINPCEditorV2.Instance != null)
		{
			UINPCEditorV2.Instance.OnNpcClickedInScene(this);
		}
		if (!this.IsInteractive)
		{
			return;
		}
		if (Entities.Instance.me.visualState == Entity.State.InCombat)
		{
			Notification.ShowText("Cannot interact while in combat", 3f);
			return;
		}
		if (Entities.Instance.me.visualState == Entity.State.Dead)
		{
			Notification.ShowText("Cannot interact while dead", 3f);
			return;
		}
		if ((Entities.Instance.me.position - this.position).magnitude <= 7f + this.combatRadius)
		{
			if (this.Spawn != null)
			{
				foreach (InteractiveObject interactiveObject in this.Spawn.InteractiveObjects)
				{
					if (interactiveObject.IsActive)
					{
						interactiveObject.Trigger(true);
						return;
					}
				}
			}
			this.NPCInteract();
			Game.Instance.camController.panToTarget = false;
			return;
		}
		if (this.npciatrigger != null)
		{
			((ClientMovementController)Entities.Instance.me.moveController).TargetAutoRun(this.wrapperTransform, 5f, AutoRun.NPCInteract);
		}
	}

	// Token: 0x1700039C RID: 924
	// (get) Token: 0x06001B9A RID: 7066 RVA: 0x000AD4E0 File Offset: 0x000AB6E0
	private bool IsInteractive
	{
		get
		{
			if (this.npciatrigger != null && this.npciatrigger.gameObject.activeSelf)
			{
				return true;
			}
			if (this.Spawn != null)
			{
				return this.Spawn.InteractiveObjects.Any((InteractiveObject io) => io.IsActive);
			}
			return false;
		}
	}

	// Token: 0x1700039D RID: 925
	// (get) Token: 0x06001B9B RID: 7067 RVA: 0x000AD550 File Offset: 0x000AB750
	public bool HasTalkObjective
	{
		get
		{
			foreach (int id in Session.MyPlayerData.CurQuests)
			{
				Quest quest = Quests.Get(id);
				if (quest != null)
				{
					foreach (QuestObjective questObjective in quest.Objectives)
					{
						if (questObjective.MapID == Game.Instance.AreaData.id && questObjective.CellID == this.cellID && questObjective.Type == QuestObjectiveType.Talk && questObjective.RefID == this.SpawnID && !Session.MyPlayerData.IsQuestObjectiveCompleted(quest.ID, questObjective.ID))
						{
							return true;
						}
					}
				}
			}
			return false;
		}
	}

	// Token: 0x06001B9C RID: 7068 RVA: 0x000AD64C File Offset: 0x000AB84C
	public bool HasActiveApop()
	{
		List<NPCIA> apops = this.npciatrigger.Apops;
		for (int i = 0; i < apops.Count; i++)
		{
			if (apops[i].IsAvailable())
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06001B9D RID: 7069 RVA: 0x000AD688 File Offset: 0x000AB888
	public void NPCInteract()
	{
		if (this.npciatrigger == null)
		{
			return;
		}
		if (!this.HasActiveApop() && !this.HasTalkObjective)
		{
			return;
		}
		Player me = Entities.Instance.me;
		Game.Instance.SendNPCDialogueStartRequest(this.SpawnID, this.HasTalkObjective);
		ClientMovementController clientMovementController = me.moveController as ClientMovementController;
		if (clientMovementController != null)
		{
			clientMovementController.BroadcastMovement(true, false, false);
		}
		me.InteractingNPC = this;
	}

	// Token: 0x06001B9E RID: 7070 RVA: 0x000AD6FC File Offset: 0x000AB8FC
	public void OnDialogComplete(Quest quest, NPCIATrigger npciatrigger)
	{
		if (quest.TurnInType == QuestTurnInType.Auto && Session.MyPlayerData.IsQuestComplete(quest.ID) && (quest.ClaimableRewards == null || quest.ClaimableRewards.Count == 0))
		{
			Game.Instance.SendQuestCompleteRequest(quest.ID);
		}
		npciatrigger.Trigger();
	}

	// Token: 0x06001B9F RID: 7071 RVA: 0x000AD74F File Offset: 0x000AB94F
	private void OnTargetInRange(bool isCombatAutoRun)
	{
		if (!isCombatAutoRun)
		{
			this.Interact();
		}
	}

	// Token: 0x06001BA0 RID: 7072 RVA: 0x000AD75C File Offset: 0x000AB95C
	public void Move(List<ComVector3> path, ResponseMovePath.PathType pathType, float speed, float ts, string animations, bool useRotation, float finalRotation, bool sequentialAnimations)
	{
		if (!string.IsNullOrEmpty(animations))
		{
			this.PopulateNodeAnimations(animations);
			this.currentIdleAnim = "";
			this.NodeSequentialAnimations = sequentialAnimations;
		}
		List<Vector3> list = new List<Vector3>();
		foreach (ComVector3 comVector in path)
		{
			list.Add(new Vector3(comVector.x, comVector.y, comVector.z));
		}
		this.Path = list;
		this.PathSpeed = speed;
		this.PathTS = ts;
		this.PathType = pathType;
		if (this.moveController != null)
		{
			(this.moveController as NPCMovementController).Move(this.Path, pathType, this.PathSpeed, this.PathTS, useRotation, finalRotation);
		}
	}

	// Token: 0x06001BA1 RID: 7073 RVA: 0x000AD83C File Offset: 0x000ABA3C
	public void BeginGhostFadeOut()
	{
		GameObject gameObject = (base.assetController != null) ? base.assetController.currentAsset : null;
		if (gameObject == null)
		{
			return;
		}
		NPCGhostFade npcghostFade = gameObject.GetComponent<NPCGhostFade>();
		if (npcghostFade == null)
		{
			npcghostFade = gameObject.AddComponent<NPCGhostFade>();
		}
		if (!npcghostFade.HasGhostRenderers)
		{
			return;
		}
		base.assetController.currentAsset = null;
		gameObject.transform.SetParent(null, true);
		Collider[] componentsInChildren = gameObject.GetComponentsInChildren<Collider>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = false;
		}
		npcghostFade.FadeOut(true);
	}

	// Token: 0x06001BA2 RID: 7074 RVA: 0x000AD8CF File Offset: 0x000ABACF
	public override void Dispose()
	{
		if (this.Spawn != null)
		{
			this.Spawn.RequirementUpdated -= this.SpawnRequirementUpdated;
		}
		base.Dispose();
	}

	// Token: 0x06001BA3 RID: 7075 RVA: 0x000AD8FC File Offset: 0x000ABAFC
	protected override void Destroy()
	{
		if (this.npciatrigger != null)
		{
			this.npciatrigger.Click -= this.NpciatriggerOnClick;
			this.npciatrigger.OnApopLoad -= this.NpciatriggerOnApopLoad;
		}
		base.Destroy();
		if (NPC.AnyNPCStateUpdated != null)
		{
			NPC.AnyNPCStateUpdated();
		}
	}

	// Token: 0x06001BA4 RID: 7076 RVA: 0x000AD95C File Offset: 0x000ABB5C
	private void SetAnimationOverrides(GameObject asset, Animator assetAnimator)
	{
		if (this.AnimationOverrides != null && this.AnimationOverrides.Count > 0)
		{
			RuntimeAnimatorController runtimeAnimatorController = assetAnimator.runtimeAnimatorController;
			AnimatorOverrideController animatorOverrideController = new AnimatorOverrideController();
			if (assetAnimator.runtimeAnimatorController.GetType() == typeof(AnimatorOverrideController))
			{
				animatorOverrideController = (UnityEngine.Object.Instantiate<RuntimeAnimatorController>(runtimeAnimatorController) as AnimatorOverrideController);
			}
			else
			{
				animatorOverrideController.runtimeAnimatorController = runtimeAnimatorController;
			}
			foreach (KeyValuePair<string, string> keyValuePair in this.AnimationOverrides)
			{
				string key = keyValuePair.Key;
				string value = keyValuePair.Value;
				AnimationClip animationClip = null;
				AnimationOverrides component = asset.GetComponent<AnimationOverrides>();
				if (component != null)
				{
					foreach (AnimationClip animationClip2 in component.Animations)
					{
						if (animationClip2.name == value)
						{
							animationClip = animationClip2;
							break;
						}
					}
				}
				if (animationClip == null)
				{
					foreach (AnimationClip animationClip3 in runtimeAnimatorController.animationClips)
					{
						if (animationClip3.name == value)
						{
							animationClip = animationClip3;
							break;
						}
					}
				}
				if (animationClip != null)
				{
					animatorOverrideController[key] = animationClip;
				}
			}
			assetAnimator.runtimeAnimatorController = animatorOverrideController;
		}
	}

	// Token: 0x06001BA5 RID: 7077 RVA: 0x000ADAC8 File Offset: 0x000ABCC8
	protected override void IdleAI()
	{
		base.IdleAI();
		if (this.isInteracting)
		{
			return;
		}
		NPCMovementController npcmovementController = this.moveController as NPCMovementController;
		if (base.assetController == null || !base.assetController.IsAssetLoadComplete || this.NodeAnimations == null || this.NodeAnimations.Count <= 0 || npcmovementController == null || npcmovementController.IsMoving() || base.visualState != Entity.State.Normal || GameTime.realtimeSinceServerStartup < this.tsIdleAnim + this.nextIdleAnimDelay)
		{
			return;
		}
		this.nextIdleAnim = null;
		if (this.NodeSequentialAnimations)
		{
			int index = this.currentAnimationNode + 1 % this.NodeAnimations.Count;
			this.nextIdleAnim = this.NodeAnimations[index];
		}
		else
		{
			this.possibleIdleAnims.Clear();
			foreach (NPCNodeAnimation npcnodeAnimation in this.NodeAnimations)
			{
				if (npcnodeAnimation.anim != this.currentIdleAnim)
				{
					this.possibleIdleAnims.Add(npcnodeAnimation);
				}
			}
			if (this.possibleIdleAnims.Count > 0)
			{
				this.nextIdleAnim = ArtixRandom.GetElementOfList<NPCNodeAnimation>(this.possibleIdleAnims);
			}
		}
		if (this.nextIdleAnim == null)
		{
			return;
		}
		if (base.PlayAnimation(this.nextIdleAnim.anim, 0.35f, -1, 0f, -1f))
		{
			this.currentIdleAnim = this.nextIdleAnim.anim;
			this.nextIdleAnimDelay = this.nextIdleAnim.nextAnimDelay;
			this.tsIdleAnim = GameTime.realtimeSinceServerStartup;
		}
	}

	// Token: 0x06001BA6 RID: 7078 RVA: 0x000ADC68 File Offset: 0x000ABE68
	public override bool CanAttack(Entity target)
	{
		if (target == null || target == this)
		{
			return false;
		}
		if (target.react == Entity.Reaction.Passive || target.react == Entity.Reaction.Neutral || target.react == Entity.Reaction.PassiveAggressive || this.react == Entity.Reaction.Passive || this.react == Entity.Reaction.Neutral || this.react == Entity.Reaction.PassiveAggressive)
		{
			return false;
		}
		if (this.react == Entity.Reaction.AgroAll)
		{
			return true;
		}
		if (this.react == Entity.Reaction.AgroOtherKind)
		{
			return target.type != Entity.Type.NPC || ((NPC)target).NPCID != this.NPCID;
		}
		if (this.teamID > 0 && target.teamID > 0)
		{
			return this.teamID != target.teamID;
		}
		return this.react != target.react;
	}

	// Token: 0x1700039E RID: 926
	// (get) Token: 0x06001BA7 RID: 7079 RVA: 0x000ADD21 File Offset: 0x000ABF21
	public override bool IsInPvp
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06001BA8 RID: 7080 RVA: 0x000ADD24 File Offset: 0x000ABF24
	public override int GetExpectedStatAt(int level)
	{
		return Mathf.CeilToInt(GameCurves.GetNPCStatCurve((float)level));
	}

	// Token: 0x06001BA9 RID: 7081 RVA: 0x000ADD34 File Offset: 0x000ABF34
	public override int CalculateDisplayStat(Stat stat)
	{
		if (stat == Stat.MaxResource)
		{
			return Mathf.CeilToInt(this.statsCurrent[stat]);
		}
		if (stat == Stat.Resource)
		{
			return Mathf.CeilToInt(Mathf.Clamp(this.statsCurrent[stat], 0f, (float)this.CalculateDisplayStat(Stat.MaxResource)));
		}
		if (stat == Stat.Health)
		{
			return Mathf.CeilToInt((float)this.CalculateDisplayStat(Stat.MaxHealth) * base.HealthPercent);
		}
		float statMultiplier = this.GetStatMultiplier(stat);
		float num = GameCurves.GetNPCStatCurve((float)base.ScaledLevel) * statMultiplier;
		float num2 = this.statsCurrent[stat] - num;
		float num3 = GameCurves.GetNPCStatCurve((float)base.DisplayLevel) / GameCurves.GetNPCStatCurve((float)base.ScaledLevel);
		return Mathf.CeilToInt(GameCurves.GetNPCStatCurve((float)base.DisplayLevel) * statMultiplier + num2 * num3);
	}

	// Token: 0x06001BAA RID: 7082 RVA: 0x000ADDF0 File Offset: 0x000ABFF0
	private float GetStatMultiplier(Stat stat)
	{
		switch (stat)
		{
		case Stat.Health:
		case Stat.MaxHealth:
			return this.MaxHealthScale;
		case Stat.Resource:
		case Stat.MaxResource:
		case Stat.CritPower:
		case Stat.RunSpeed:
		case Stat.DamageBonus:
		case Stat.DefenseBonus:
		case Stat.DodgeBonus:
		case Stat.CritBonus:
		case Stat.CastSpeedBonus:
		case Stat.UltCharge:
		case Stat.AoeRadiusBonus:
			return 1f;
		case Stat.Attack:
			return this.AttackScale;
		case Stat.Armor:
			return this.ArmorScale;
		case Stat.Evasion:
		case Stat.XPBoost:
		case Stat.GoldBoost:
		case Stat.ClassXPBoost:
			return 0f;
		case Stat.Crit:
			return this.CritScale;
		case Stat.Haste:
			return this.HasteScale;
		default:
			return 1f;
		}
	}

	// Token: 0x06001BAB RID: 7083 RVA: 0x000ADE90 File Offset: 0x000AC090
	public void HotBuildStats(float maxHealthMultiplier)
	{
		float num = this.statsCurrent[Stat.MaxHealth];
		this.statsCurrent[Stat.MaxHealth] = this.statsBaseline[Stat.MaxHealth] * maxHealthMultiplier;
		EntityStats statsCurrent = this.statsCurrent;
		statsCurrent[Stat.Health] = statsCurrent[Stat.Health] * (this.statsCurrent[Stat.MaxHealth] / num);
		base.OnStatUpdate();
	}

	// Token: 0x06001BAC RID: 7084 RVA: 0x000ADEF0 File Offset: 0x000AC0F0
	public void InteractWithPlayer(float angle)
	{
		Transform cameraSpot = this.CameraSpot;
		if (cameraSpot != null)
		{
			cameraSpot.RotateAround(this.wrapperTransform.position, Vector3.up, angle);
		}
		NPCIA npcia = this.npciatrigger.Apops.FirstOrDefault((NPCIA p) => p.IsAvailable() && p.TurnInQuest != null);
		Quest TurninQuest = (npcia == null) ? null : npcia.TurnInQuest;
		Quest turninQuest = TurninQuest;
		if (turninQuest != null && turninQuest.EndDialogID > 0)
		{
			DialogueSlotManager.Show(TurninQuest.EndDialogID, delegate()
			{
				this.OnDialogComplete(TurninQuest, this.npciatrigger);
			}, false, 0);
		}
		else
		{
			this.npciatrigger.Trigger();
			if (this.npciatrigger.Apops.Count == 1 && this.npciatrigger.Apops[0].parent == null)
			{
				Entities instance = Entities.Instance;
				AudioManager.PlayNpcGreeting((instance != null) ? instance.GetNpcBySpawnId(this.SpawnID) : null);
			}
		}
		if (cameraSpot != null)
		{
			cameraSpot.RotateAround(this.wrapperTransform.position, Vector3.up, -angle);
		}
	}

	// Token: 0x06001BAD RID: 7085 RVA: 0x000AE01D File Offset: 0x000AC21D
	public NpcSpell GetCurrentNpcSpell()
	{
		if (this.spellCastData == null)
		{
			return null;
		}
		return this.Spells.FirstOrDefault((NpcSpell spell) => spell.ID == this.spellCastData.npcSpellID);
	}

	// Token: 0x06001BAE RID: 7086 RVA: 0x000AE040 File Offset: 0x000AC240
	protected override void Die()
	{
		base.Die();
		Action anyNPCStateUpdated = NPC.AnyNPCStateUpdated;
		if (anyNPCStateUpdated == null)
		{
			return;
		}
		anyNPCStateUpdated();
	}

	// Token: 0x0400146A RID: 5226
	public const float IATrigger_Icon_Offset = 0.75f;

	// Token: 0x0400146B RID: 5227
	public static readonly string[] StaticAnimations = new string[]
	{
		"Chillout",
		"CrossSit",
		"DeathForever",
		"DramaticNooo",
		"Eating",
		"FishCast",
		"FishCasting",
		"Fishing",
		"FishingCatch",
		"FishingLoop",
		"Flailing",
		"IdleInjured",
		"IdleInjuredEnd",
		"IdleScared",
		"Idle-Shivering",
		"Kneel",
		"Kneeling",
		"KneelEnd",
		"LyingDown",
		"Meditate",
		"Reeling",
		"ReelingLoop",
		"Seated",
		"SeatedThrone",
		"Sit",
		"Sit2",
		"SitEnd",
		"SitEnd2",
		"Sitting",
		"Sitting2"
	};

	// Token: 0x0400146C RID: 5228
	public int SpawnID;

	// Token: 0x0400146D RID: 5229
	public int NPCID;

	// Token: 0x0400146E RID: 5230
	public List<Vector3> Path;

	// Token: 0x0400146F RID: 5231
	public float PathTS;

	// Token: 0x04001470 RID: 5232
	public float PathSpeed;

	// Token: 0x04001471 RID: 5233
	private List<NPCNodeAnimation> AllNodeAnimations = new List<NPCNodeAnimation>();

	// Token: 0x04001472 RID: 5234
	private List<NPCNodeAnimation> NodeAnimations = new List<NPCNodeAnimation>();

	// Token: 0x04001473 RID: 5235
	private bool NodeSequentialAnimations;

	// Token: 0x04001474 RID: 5236
	private int currentAnimationNode;

	// Token: 0x04001475 RID: 5237
	private bool NodeUseRotation;

	// Token: 0x04001476 RID: 5238
	public int NodeRotationY;

	// Token: 0x04001477 RID: 5239
	public ResponseMovePath.PathType PathType;

	// Token: 0x04001478 RID: 5240
	private string currentIdleAnim;

	// Token: 0x04001479 RID: 5241
	private float tsIdleAnim;

	// Token: 0x0400147A RID: 5242
	private float nextIdleAnimDelay;

	// Token: 0x0400147B RID: 5243
	public string sfxAttack;

	// Token: 0x0400147C RID: 5244
	public string sfxDeath;

	// Token: 0x0400147D RID: 5245
	private GameObject waypointGameObject;

	// Token: 0x0400147E RID: 5246
	private static GameObject beamPrefab;

	// Token: 0x0400147F RID: 5247
	private static GameObject sparklesPrefab;

	// Token: 0x04001480 RID: 5248
	private ParticleSystem[] waypointParticles;

	// Token: 0x04001481 RID: 5249
	public bool isInteracting;

	// Token: 0x04001482 RID: 5250
	private bool baitState;

	// Token: 0x04001483 RID: 5251
	public NPCMovementBehavior moveBehavior;

	// Token: 0x04001484 RID: 5252
	public List<int> ApopIDs;

	// Token: 0x04001485 RID: 5253
	public Dictionary<string, string> AnimationOverrides;

	// Token: 0x04001486 RID: 5254
	public Dictionary<int, List<int>> questObjectiveItems;

	// Token: 0x04001487 RID: 5255
	public List<NpcSpell> Spells;

	// Token: 0x04001489 RID: 5257
	private Transform parentTform;

	// Token: 0x0400148B RID: 5259
	public int NamePlate;

	// Token: 0x0400148C RID: 5260
	public float MaxHealthScale;

	// Token: 0x0400148D RID: 5261
	public float AttackScale;

	// Token: 0x0400148E RID: 5262
	public float ArmorScale;

	// Token: 0x0400148F RID: 5263
	public float CritScale;

	// Token: 0x04001490 RID: 5264
	public float HasteScale;

	// Token: 0x04001491 RID: 5265
	public bool ForceDynamicScaling;

	// Token: 0x04001492 RID: 5266
	public int DynamicPlayerCount;

	// Token: 0x04001493 RID: 5267
	public Entity summoner;

	// Token: 0x04001494 RID: 5268
	public bool SpawnedFromLiveEvent;

	// Token: 0x04001496 RID: 5270
	private NPCNodeAnimation nextIdleAnim;

	// Token: 0x04001497 RID: 5271
	private List<NPCNodeAnimation> possibleIdleAnims = new List<NPCNodeAnimation>();
}
