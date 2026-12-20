using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Game;
using Assets.Scripts.NetworkClient.CommClasses;
using Assets.Scripts.UI;
using StatCurves;
using UnityEngine;

// Token: 0x020002E6 RID: 742
public class CombatSolver : MonoBehaviour
{
	// Token: 0x170002B8 RID: 696
	// (get) Token: 0x0600161D RID: 5661 RVA: 0x00088DC7 File Offset: 0x00086FC7
	// (set) Token: 0x0600161E RID: 5662 RVA: 0x00088DD0 File Offset: 0x00086FD0
	private SpellTemplate queuedSpell
	{
		get
		{
			return this._queuedSpell;
		}
		set
		{
			if (this._queuedSpell == value)
			{
				return;
			}
			this._queuedSpell = value;
			if (this.QueuedSpellChange != null)
			{
				SpellTemplate queuedSpell = this._queuedSpell;
				int obj = (queuedSpell != null) ? queuedSpell.ID : -1;
				this.QueuedSpellChange(obj);
			}
		}
	}

	// Token: 0x14000024 RID: 36
	// (add) Token: 0x0600161F RID: 5663 RVA: 0x00088E18 File Offset: 0x00087018
	// (remove) Token: 0x06001620 RID: 5664 RVA: 0x00088E50 File Offset: 0x00087050
	public event Action<SpellTemplate> CastRequest;

	// Token: 0x14000025 RID: 37
	// (add) Token: 0x06001621 RID: 5665 RVA: 0x00088E88 File Offset: 0x00087088
	// (remove) Token: 0x06001622 RID: 5666 RVA: 0x00088EC0 File Offset: 0x000870C0
	public event Action<Dictionary<InputAction, int>> SpellsUpdated;

	// Token: 0x14000026 RID: 38
	// (add) Token: 0x06001623 RID: 5667 RVA: 0x00088EF8 File Offset: 0x000870F8
	// (remove) Token: 0x06001624 RID: 5668 RVA: 0x00088F30 File Offset: 0x00087130
	public event Action<bool> AAStateChanged;

	// Token: 0x14000027 RID: 39
	// (add) Token: 0x06001625 RID: 5669 RVA: 0x00088F68 File Offset: 0x00087168
	// (remove) Token: 0x06001626 RID: 5670 RVA: 0x00088FA0 File Offset: 0x000871A0
	public event Action<float> GCDTrigger;

	// Token: 0x14000028 RID: 40
	// (add) Token: 0x06001627 RID: 5671 RVA: 0x00088FD8 File Offset: 0x000871D8
	// (remove) Token: 0x06001628 RID: 5672 RVA: 0x00089010 File Offset: 0x00087210
	public event Action<int, float> CDTrigger;

	// Token: 0x14000029 RID: 41
	// (add) Token: 0x06001629 RID: 5673 RVA: 0x00089048 File Offset: 0x00087248
	// (remove) Token: 0x0600162A RID: 5674 RVA: 0x00089080 File Offset: 0x00087280
	public event Action<int, float> ResetSpellCD;

	// Token: 0x1400002A RID: 42
	// (add) Token: 0x0600162B RID: 5675 RVA: 0x000890B8 File Offset: 0x000872B8
	// (remove) Token: 0x0600162C RID: 5676 RVA: 0x000890F0 File Offset: 0x000872F0
	public event Action<int> QueuedSpellChange;

	// Token: 0x0600162D RID: 5677 RVA: 0x00089125 File Offset: 0x00087325
	private void Update()
	{
		this.TryCastQueuedSpell();
		this.ReleaseOverdueCast();
	}

	// Token: 0x0600162E RID: 5678 RVA: 0x00089134 File Offset: 0x00087334
	private void ReleaseOverdueCast()
	{
		Entity entity = (this.entities != null) ? this.entities.me : null;
		SpellCastData spellCastData = (entity != null) ? entity.spellCastData : null;
		if (spellCastData != this.watchedCast)
		{
			this.watchedCast = spellCastData;
			this.watchedCastStart = Time.realtimeSinceStartup;
			return;
		}
		if (spellCastData == null)
		{
			return;
		}
		float num = 0f;
		if (spellCastData.state == SpellCastData.State.Charging)
		{
			num = spellCastData.chargeTime;
		}
		else if (spellCastData.state == SpellCastData.State.Channeling)
		{
			num = spellCastData.channelTime;
		}
		if (Time.realtimeSinceStartup - this.watchedCastStart < num + 2f)
		{
			return;
		}
		if (spellCastData.state == SpellCastData.State.Channeling && Time.realtimeSinceStartup - this.myLastChannelPulse < 2f)
		{
			return;
		}
		this.watchedCast = null;
		Debug.LogWarning(string.Concat(new string[]
		{
			"Releasing an overdue spellcast: spell ",
			spellCastData.spellTemplateID.ToString(),
			", ",
			spellCastData.state.ToString(),
			", due after ",
			num.ToString(),
			" s"
		}));
		int num2 = spellCastData.spellTemplateID;
		if (this.spellIDs != null && !this.spellIDs.Values.Contains(num2))
		{
			num2 = this.spellIDs.Values.FirstOrDefault((int id) => id > 0);
		}
		if (num2 > 0)
		{
			RequestCombat request = this.GetRequest(3);
			request.rct = RequestCombatType.Cancel;
			request.spellTemplateID = num2;
			AEC.getInstance().sendRequest(request);
			this.CloseRequestByID(request.ID);
		}
		entity.CastCancel();
	}

	// Token: 0x0600162F RID: 5679 RVA: 0x000892D1 File Offset: 0x000874D1
	protected void OnAAStateChanged(bool isEnabled)
	{
		Action<bool> aastateChanged = this.AAStateChanged;
		if (aastateChanged == null)
		{
			return;
		}
		aastateChanged(isEnabled);
	}

	// Token: 0x06001630 RID: 5680 RVA: 0x000892E4 File Offset: 0x000874E4
	public void SetSkills(List<int> spells)
	{
		this.spellIDs = new Dictionary<InputAction, int>();
		foreach (InputAction key in this.actionMap.Keys)
		{
			this.spellIDs.Add(key, spells[this.actionMap[key]]);
		}
		Action<Dictionary<InputAction, int>> spellsUpdated = this.SpellsUpdated;
		if (spellsUpdated == null)
		{
			return;
		}
		spellsUpdated(this.spellIDs);
	}

	// Token: 0x06001631 RID: 5681 RVA: 0x00089374 File Offset: 0x00087574
	public void SetGCDTrigger(float timestamp, float newGCDLength)
	{
		if (newGCDLength <= 0f)
		{
			if (newGCDLength == 0f)
			{
				this.lastGCDLength = 0f;
				this.lastGCDtrigger = timestamp;
			}
			return;
		}
		this.lastGCDLength = newGCDLength;
		this.lastGCDtrigger = timestamp;
		Action<float> gcdtrigger = this.GCDTrigger;
		if (gcdtrigger == null)
		{
			return;
		}
		gcdtrigger(newGCDLength);
	}

	// Token: 0x06001632 RID: 5682 RVA: 0x000893C4 File Offset: 0x000875C4
	public void SetSpellTimestamp(int spellId, float timestamp, float cooldown)
	{
		if (this.spellTimestamps.ContainsKey(spellId))
		{
			this.spellTimestamps[spellId] = timestamp;
		}
		else
		{
			this.spellTimestamps.Add(spellId, timestamp);
		}
		if (this.spellCooldowns.ContainsKey(spellId))
		{
			this.spellCooldowns[spellId] = cooldown;
		}
		else
		{
			this.spellCooldowns.Add(spellId, cooldown);
		}
		if (cooldown > 0f)
		{
			Action<int, float> cdtrigger = this.CDTrigger;
			if (cdtrigger == null)
			{
				return;
			}
			cdtrigger(spellId, cooldown);
		}
	}

	// Token: 0x06001633 RID: 5683 RVA: 0x0008943F File Offset: 0x0008763F
	public float GetSpellTimestamp(SpellTemplate spellT)
	{
		if (!this.spellTimestamps.ContainsKey(spellT.ID))
		{
			return -1f;
		}
		return this.spellTimestamps[spellT.ID];
	}

	// Token: 0x06001634 RID: 5684 RVA: 0x0008946C File Offset: 0x0008766C
	public float GetRemainingCooldown(SpellTemplate spellT)
	{
		float num = GameTime.realtimeSinceServerStartup - this.GetSpellTimestamp(spellT);
		float spellCooldown = this.GetSpellCooldown(spellT);
		if (spellCooldown == -1f)
		{
			return 0f;
		}
		return Mathf.Clamp(spellCooldown - num, 0f, spellCooldown);
	}

	// Token: 0x06001635 RID: 5685 RVA: 0x000894AB File Offset: 0x000876AB
	public float GetSpellCooldown(SpellTemplate spellT)
	{
		if (!this.spellCooldowns.ContainsKey(spellT.ID))
		{
			return -1f;
		}
		return this.spellCooldowns[spellT.ID];
	}

	// Token: 0x06001636 RID: 5686 RVA: 0x000894D7 File Offset: 0x000876D7
	public bool IsSpellCooldownOver(SpellTemplate spellT)
	{
		return this.GetSpellTimestamp(spellT) <= 0f || this.GetSpellTimestamp(spellT) + this.GetSpellCooldown(spellT) <= GameTime.realtimeSinceServerStartup;
	}

	// Token: 0x06001637 RID: 5687 RVA: 0x00089502 File Offset: 0x00087702
	public bool IsGcdOver()
	{
		return this.lastGCDLength <= 0f || this.lastGCDLength + this.lastGCDtrigger <= GameTime.realtimeSinceServerStartup;
	}

	// Token: 0x06001638 RID: 5688 RVA: 0x0008952A File Offset: 0x0008772A
	public bool IsCoreSpell(int spellID)
	{
		return this.spellIDs.Values.Contains(spellID);
	}

	// Token: 0x06001639 RID: 5689 RVA: 0x00089542 File Offset: 0x00087742
	public void Init()
	{
		this.requestMap = new Dictionary<int, RequestCombat>();
		this.entities = Entities.Instance;
	}

	// Token: 0x0600163A RID: 5690 RVA: 0x0008955C File Offset: 0x0008775C
	public RequestCombat GetRequest(byte combatCommand)
	{
		RequestCombat requestCombat = new RequestCombat(combatCommand);
		requestCombat.ID = CombatSolver._ID++;
		this.requestMap.Add(requestCombat.ID, requestCombat);
		return requestCombat;
	}

	// Token: 0x0600163B RID: 5691 RVA: 0x00089596 File Offset: 0x00087796
	public void CloseRequestByID(int requestID)
	{
		this.requestMap.Remove(requestID);
	}

	// Token: 0x0600163C RID: 5692 RVA: 0x000895A8 File Offset: 0x000877A8
	public void TargetNextEnemy()
	{
		List<Entity> list = this.entities.me.FindTabTargets(30f, SettingsManager.PrioritizePvpTargets, false, null, null);
		if (list.Count == 0)
		{
			return;
		}
		if (this.entities.me.Target == null)
		{
			this.entities.me.Target = list[0];
			return;
		}
		this.entities.me.Target = list[(list.IndexOf(this.entities.me.Target) + 1) % list.Count];
	}

	// Token: 0x0600163D RID: 5693 RVA: 0x00089640 File Offset: 0x00087840
	public void TargetPreviousEnemy()
	{
		List<Entity> list = this.entities.me.FindTabTargets(30f, SettingsManager.PrioritizePvpTargets, false, null, null);
		if (list.Count == 0)
		{
			return;
		}
		if (this.entities.me.Target == null)
		{
			this.entities.me.Target = list[0];
			return;
		}
		this.entities.me.Target = list[ArtixMath.Mod(list.IndexOf(this.entities.me.Target) - 1, list.Count)];
	}

	// Token: 0x0600163E RID: 5694 RVA: 0x000896DC File Offset: 0x000878DC
	public void TargetClosestEnemy()
	{
		Entity closestTarget = this.entities.me.GetClosestTarget(30f, null, null);
		if (closestTarget == null)
		{
			return;
		}
		this.entities.me.Target = closestTarget;
	}

	// Token: 0x0600163F RID: 5695 RVA: 0x00089718 File Offset: 0x00087918
	public void TryCastSpell(InputAction action, bool allowAltCast = true)
	{
		SpellTemplate mySpellTemplate = this.GetMySpellTemplate(action);
		if (mySpellTemplate == null)
		{
			return;
		}
		this.TryCastSpell(mySpellTemplate, allowAltCast);
		Game.Instance.camController.panToTarget = true;
	}

	// Token: 0x06001640 RID: 5696 RVA: 0x0008974C File Offset: 0x0008794C
	public SpellTemplate GetMySpellTemplate(InputAction action)
	{
		ActionBar.ActionSlotNumber slotFromInputAction = InputManager.GetSlotFromInputAction(action);
		ActionSlot actionSlot = Session.MyPlayerData.CurrentActionBar.GetActionSlot(slotFromInputAction);
		int num = 0;
		if (actionSlot != null)
		{
			num = actionSlot.GetSpellID();
		}
		if (num > 0)
		{
			return SpellTemplates.Get(num, this.entities.me.effects, this.entities.me.ScaledClassRank, this.entities.me.EquippedClassID, this.entities.me.comboState.Get(num));
		}
		if (this.spellIDs.TryGetValue(action, out num))
		{
			return SpellTemplates.Get(num, this.entities.me.effects, this.entities.me.ScaledClassRank, this.entities.me.EquippedClassID, this.entities.me.comboState.Get(num));
		}
		return null;
	}

	// Token: 0x06001641 RID: 5697 RVA: 0x0008982C File Offset: 0x00087A2C
	public void RemoveSheathingEffects()
	{
		(from x in this.entities.me.effects
		where x.template.ID == 159
		select x).ToList<Effect>().ForEach(delegate(Effect sheatheEffect)
		{
			Game.Instance.SendRequestEffectRemove(sheatheEffect.ID);
		});
	}

	// Token: 0x06001642 RID: 5698 RVA: 0x00089898 File Offset: 0x00087A98
	public void TryCastSpell(SpellTemplate spellT, bool allowAltCast = true)
	{
		if (spellT == null)
		{
			return;
		}
		if (this.entities.me.serverState == Entity.State.Dead)
		{
			return;
		}
		if (allowAltCast && spellT.isAA && this.IsAA && spellT.altSpellID > 0)
		{
			SpellTemplate spellTemplate = SpellTemplates.Get(spellT.altSpellID, this.entities.me.effects, this.entities.me.ScaledClassRank, this.entities.me.EquippedClassID, this.entities.me.comboState.Get(spellT.altSpellID));
			if (spellTemplate != null)
			{
				this.TryCastSpell(spellTemplate, false);
				return;
			}
		}
		Effect effect = this.entities.me.effects.FirstOrDefault((Effect p) => p.template.isTravelForm);
		if (effect != null && !spellT.castInTravelMode)
		{
			Game.Instance.SendRequestEffectRemove(effect.ID);
			return;
		}
		SpellAction firstCastableAction = spellT.GetFirstCastableAction(this.entities.me);
		if (firstCastableAction == null)
		{
			this.TryQueueingSpell(spellT, null);
			return;
		}
		if (!this.CanPlayerCastSpell(spellT, null))
		{
			return;
		}
		bool flag = firstCastableAction.makesAura && (firstCastableAction.targetType == CombatSolver.TargetType.Self || (firstCastableAction.targetType == CombatSolver.TargetType.Friendly && (this.entities.me.Target == null || this.entities.me.CanAttack(this.entities.me.Target))));
		bool flag2 = firstCastableAction.isAoe || flag;
		bool flag3 = (SettingsManager.AreaSpellCastAutorun && flag2) || (SettingsManager.SingleSpellCastAutorun && !flag2);
		bool flag4 = firstCastableAction.isHarmful && (this.entities.me.Target == null || !this.entities.me.CanAttack(this.entities.me.Target));
		bool flag5 = firstCastableAction.isHarmful && this.entities.me.Target != null && this.entities.me.CanAttack(this.entities.me.Target);
		if (flag4)
		{
			this.entities.me.Target = this.entities.me.GetClosestTarget(30f, null, null);
		}
		else if (flag5)
		{
			float actionRange = this.entities.me.GetActionRange(spellT, firstCastableAction, this.entities.me.Target);
			if ((this.entities.me.TargetTransform.position - this.entities.me.position).magnitude >= actionRange + 11f)
			{
				this.entities.me.Target = this.entities.me.GetClosestTarget(30f, null, null);
			}
		}
		if (this.entities.me.Target != null && this.entities.me.Target.wrapper != null && this.entities.me.CanAttackWithSpell(this.entities.me.Target, spellT) && (!spellT.isUlt || this.entities.me.statsCurrent[Stat.UltCharge] >= 1000f) && this.IsSpellCooldownOver(spellT))
		{
			float num = this.entities.me.GetActionRange(spellT, firstCastableAction, this.entities.me.Target) - 0.25f;
			if ((this.entities.me.TargetTransform.position - this.entities.me.position).magnitude > num)
			{
				if (flag3)
				{
					this.AutoRunToCast(spellT.ID, this.entities.me.Target.wrapper.transform, num);
					return;
				}
				if (!firstCastableAction.isAoe)
				{
					Notification.ShowSpellWarning("Target is out of range", 0.75f);
					return;
				}
			}
		}
		Entity entity;
		this.PlayerHasValidTarget(spellT, out entity);
		if (this.entities.me.Target == null && entity != Entities.Instance.me)
		{
			bool flag6 = spellT.requireTarget || spellT.isUlt || spellT.GetCooldown() >= 20f || !SettingsManager.CanAttackWithoutTarget || this.entities.me.IsInPvp;
			if (!firstCastableAction.isAoe && !firstCastableAction.makesAura && flag6)
			{
				Notification.ShowSpellWarning("Target required", 0.75f);
				return;
			}
		}
		if (spellT.isAA && this.IsAA)
		{
			return;
		}
		this.CastSpell(spellT.ID);
	}

	// Token: 0x06001643 RID: 5699 RVA: 0x00089D64 File Offset: 0x00087F64
	public void SetMoveController(OmniMovementController controller)
	{
		if (this.moveController != null)
		{
			this.moveController.TargetInRange -= this.OnTargetInRange;
		}
		this.moveController = controller;
		this.moveController.TargetInRange += this.OnTargetInRange;
	}

	// Token: 0x06001644 RID: 5700 RVA: 0x00089DB4 File Offset: 0x00087FB4
	private void AutoRunToCast(int spellID, Transform target, float range)
	{
		if (this.moveController != null)
		{
			this.pendingSpellID = spellID;
			this.moveController.TargetAutoRun(target, range, AutoRun.Combat);
		}
	}

	// Token: 0x06001645 RID: 5701 RVA: 0x00089DDC File Offset: 0x00087FDC
	private void OnTargetInRange(AutoRun autoRun)
	{
		switch (autoRun)
		{
		case AutoRun.Combat:
			this.CastSpell(this.pendingSpellID);
			return;
		case AutoRun.NPCInteract:
			if (this.entities.me.Target != null)
			{
				this.entities.me.Target.Interact();
				return;
			}
			break;
		case AutoRun.ResourceInteract:
			if (this.entities.me.TargetNode != null)
			{
				this.entities.me.TargetNode.Interact();
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x06001646 RID: 5702 RVA: 0x00089E60 File Offset: 0x00088060
	private void CastSpell(int spellID)
	{
		Debug.Log("CastSpell(" + spellID.ToString() + ")");
		SpellTemplate spellTemplate = SpellTemplates.Get(spellID, this.entities.me.effects, this.entities.me.ScaledClassRank, this.entities.me.EquippedClassID, this.entities.me.comboState.Get(spellID));
		if (!this.CanPlayerCastSpell(spellTemplate, null))
		{
			return;
		}
		RequestCombat request = this.GetRequest(1);
		Entity entity;
		if (!this.PlayerHasValidTarget(spellTemplate, out entity))
		{
			return;
		}
		if (entity != null)
		{
			request.targetType = entity.type;
			request.targetID = entity.ID;
		}
		if (this.moveController != null)
		{
			if (entity != null && entity != this.entities.me && !this.moveController.IsMoving())
			{
				SpellAction firstCastableAction = spellTemplate.GetFirstCastableAction(this.entities.me);
				if ((!firstCastableAction.isAoe && !firstCastableAction.makesAura) || SettingsManager.AoeFaceTarget)
				{
					this.moveController.LookAt2D(entity.wrapper.transform);
				}
				else if (!SettingsManager.AoeFaceTarget)
				{
					OmniMovementController omniMovementController = this.entities.me.moveController as OmniMovementController;
					if (omniMovementController != null)
					{
						omniMovementController.SnapToCameraOrientation();
					}
				}
			}
			this.moveController.BroadcastMovement(true, false, false);
		}
		request.rct = RequestCombatType.Cast;
		request.spellTemplateID = spellTemplate.ID;
		AEC.getInstance().sendRequest(request);
		this.queuedSpell = null;
		this.queuedItem = null;
		this.aaResponseDelay = 0.2f;
		if (spellTemplate.isAA)
		{
			this.aaRequestID = request.ID;
		}
		Action<SpellTemplate> castRequest = this.CastRequest;
		if (castRequest == null)
		{
			return;
		}
		castRequest(spellTemplate);
	}

	// Token: 0x06001647 RID: 5703 RVA: 0x0008A028 File Offset: 0x00088228
	private void TryQueueingSpell(SpellTemplate spellT, InventoryItem item = null)
	{
		float num = this.lastGCDtrigger + this.lastGCDLength - GameTime.realtimeSinceServerStartup;
		float num2 = this.GetSpellTimestamp(spellT) + this.GetSpellCooldown(spellT) - GameTime.realtimeSinceServerStartup;
		bool flag = num > 0f && num < 0.5f && this.IsSpellCooldownOver(spellT);
		bool flag2 = num2 > 0f && num2 < 0.5f;
		bool flag3 = !spellT.isAA && (flag || flag2) && !Entities.Instance.me.IsChanneling;
		this.queuedSpell = (flag3 ? spellT : null);
		this.queuedItem = (flag3 ? item : null);
	}

	// Token: 0x06001648 RID: 5704 RVA: 0x0008A0D0 File Offset: 0x000882D0
	private void TryCastQueuedSpell()
	{
		if (this.queuedSpell == null || !this.IsSpellCooldownOver(this.queuedSpell) || !this.IsGcdOver())
		{
			return;
		}
		if (this.queuedItem != null)
		{
			this.CastItem(this.queuedItem);
			return;
		}
		this.TryCastSpell(this.queuedSpell, true);
	}

	// Token: 0x06001649 RID: 5705 RVA: 0x0008A120 File Offset: 0x00088320
	public bool CastItem(InventoryItem iItem)
	{
		if (iItem.SpellID == 0)
		{
			Debug.Log("This item is not useable!");
			return false;
		}
		if (iItem.TravelParams != null && Game.Instance.CellData.MorphMode == MorphMode.Disabled)
		{
			Notification.ShowSpellWarning("Travel Forms are not allowed in this map.", 1f);
			return false;
		}
		SpellTemplate spellTemplate = SpellTemplates.Get(iItem.SpellID, this.entities.me.effects, this.entities.me.ScaledClassRank, this.entities.me.EquippedClassID, 0);
		if (!this.CanPlayerCastSpell(spellTemplate, iItem))
		{
			return false;
		}
		Effect effect = this.entities.me.effects.FirstOrDefault((Effect p) => p.template.isTravelForm);
		if (effect != null)
		{
			Game.Instance.SendRequestEffectRemove(effect.ID);
			return false;
		}
		Entity entity;
		if (!this.PlayerHasValidTarget(spellTemplate, out entity))
		{
			return false;
		}
		RequestCombat request = this.GetRequest(1);
		if (entity != null)
		{
			request.targetType = entity.type;
			request.targetID = entity.ID;
		}
		else if (!spellTemplate.primaryAction.isAoe && !spellTemplate.primaryAction.makesAura)
		{
			Notification.ShowSpellWarning("Target required", 0.75f);
		}
		request.charItemID = iItem.CharItemID;
		request.rct = RequestCombatType.Cast;
		AEC.getInstance().sendRequest(request);
		return true;
	}

	// Token: 0x0600164A RID: 5706 RVA: 0x0008A27C File Offset: 0x0008847C
	private bool CanPlayerCastSpell(SpellTemplate spellT, InventoryItem item = null)
	{
		if (spellT == null)
		{
			return false;
		}
		if (spellT.reqClassRank > Session.MyPlayerData.ScaledClassRank)
		{
			Notification.ShowWarning("Unlocked at " + this.entities.me.CombatClass.Name + " Rank " + spellT.reqClassRank.ToString(), 3f);
			return false;
		}
		this.TryQueueingSpell(spellT, item);
		if (this.entities.me.IsCharging)
		{
			return false;
		}
		if (spellT.isOnGCD && !this.IsGcdOver())
		{
			return false;
		}
		if (spellT.isUlt && this.entities.me.statsCurrent[Stat.UltCharge] < 1000f)
		{
			return false;
		}
		if (!this.IsSpellCooldownOver(spellT))
		{
			return false;
		}
		if (this.entities.me.statsCurrent[Stat.Resource] < (float)spellT.GetResourceCost(this.entities.me))
		{
			Notification.ShowSpellWarning("Not enough " + this.entities.me.CombatClass.GetResourceString(0), 1f);
			return false;
		}
		if (this.entities.me.HasStatus(Entity.StatusType.NoSpells) && !spellT.isAA && !spellT.canUseDuringCC)
		{
			Notification.ShowSpellWarning("Cannot use skills while Silenced", 1f);
			return false;
		}
		if (this.entities.me.HasStatus(Entity.StatusType.NoAA) && spellT.isAA && !spellT.canUseDuringCC)
		{
			return false;
		}
		if (!spellT.canUseInCombat && this.entities.me.serverState == Entity.State.InCombat)
		{
			Notification.ShowSpellWarning("Cannot be used while in combat", 1f);
			return false;
		}
		if (this.entities.me.serverState == Entity.State.Dead)
		{
			return false;
		}
		if (this.entities.me.IsInPvp && item != null && !item.IsTravelForm)
		{
			return false;
		}
		if (!this.entities.me.IsInPvp && !Game.Instance.AreaData.IsPvpLobby && spellT.isPvpAction)
		{
			return false;
		}
		if (!this.entities.me.TryMove())
		{
			return false;
		}
		string text = "";
		foreach (SpellAction spellAction in spellT.GetStartingActions())
		{
			List<SpellRequirement> source = (from req in spellAction.requirements
			where req.targetType == SpellRequirement.TargetType.Caster
			select req).ToList<SpellRequirement>();
			if (source.Any((SpellRequirement req) => this.entities.me.HealthPercent > req.maxHp && req.maxHp < 1f))
			{
				text = "Your Health is too ";
				text += ((this.entities.me.HealthPercent >= 1f) ? "full" : "too high");
			}
			else if (source.Any((SpellRequirement req) => this.entities.me.HealthPercent < req.minHp) && this.entities.me.HealthPercent > 0f)
			{
				text = "Your Health is too low";
			}
			else if (source.Any((SpellRequirement req) => !req.MeetsResourceCheck(this.entities.me)))
			{
				text = "Resource requirement not met";
			}
			else
			{
				if (spellAction.effectReq == null || spellAction.CheckCasterEffectReqs(this.entities.me))
				{
					text = "";
					break;
				}
				if (spellAction.effectReq.mustNotHave)
				{
					text = "This effect is already active";
				}
				else
				{
					text = "Requirements not met";
				}
			}
		}
		if (text != "")
		{
			Notification.ShowSpellWarning(text, 1f);
			return false;
		}
		return true;
	}

	// Token: 0x0600164B RID: 5707 RVA: 0x0008A610 File Offset: 0x00088810
	public bool IsSpellVisibleOnParty(SpellTemplate spellT)
	{
		if (spellT == null)
		{
			return false;
		}
		if (!spellT.showOnParty)
		{
			return false;
		}
		if (spellT.reqClassRank > Session.MyPlayerData.ScaledClassRank)
		{
			return false;
		}
		if (spellT.isUlt && this.entities.me.statsCurrent[Stat.UltCharge] < 1000f)
		{
			return false;
		}
		if (!this.IsSpellCooldownOver(spellT))
		{
			return false;
		}
		if (!spellT.canUseInCombat && this.entities.me.serverState == Entity.State.InCombat)
		{
			return false;
		}
		if (this.entities.me.serverState == Entity.State.Dead)
		{
			return false;
		}
		bool flag = true;
		foreach (SpellAction spellAction in spellT.GetStartingActions())
		{
			if (spellAction.effectReq == null || spellAction.CheckCasterEffectReqs(this.entities.me))
			{
				flag = false;
				break;
			}
		}
		return !flag;
	}

	// Token: 0x0600164C RID: 5708 RVA: 0x0008A70C File Offset: 0x0008890C
	public List<AoeLocation> GetActionAoeLocations(Entity caster, SpellTemplate spellT, SpellAction spellAction)
	{
		List<AoeLocation> list = new List<AoeLocation>();
		foreach (Entity target in this.GetTargetsByRootAction(spellT, spellAction, caster))
		{
			Entity aoeSource = spellT.GetAoeSource(spellAction, caster, target);
			foreach (AoeShape aoeShape in spellAction.GetAllAoes())
			{
				Vector3 zero = Vector3.zero;
				if (aoeShape.randomOffsetRadius > 0f)
				{
					float x;
					float z;
					ArtixRandom.RandomPositionInCircle(aoeShape.randomOffsetRadius, out x, out z);
					zero = new Vector3(x, 0f, z);
				}
				if (aoeShape.isFixed)
				{
					Vector3 positionBySource = aoeShape.GetPositionBySource(caster, aoeSource);
					float yrotation = aoeShape.GetYRotation(caster, aoeSource);
					list.Add(new AoeLocation(spellAction.ID, aoeShape.ID, aoeShape.isAura, positionBySource, zero, yrotation, aoeSource));
				}
				else
				{
					list.Add(new AoeLocation(spellAction.ID, aoeShape.ID, aoeShape.isAura, Vector3.zero, zero, 0f, aoeSource));
				}
			}
		}
		return list;
	}

	// Token: 0x0600164D RID: 5709 RVA: 0x0008A88C File Offset: 0x00088A8C
	public List<Entity> GetTargetsByRootAction(SpellTemplate spellT, SpellAction spellAction, Entity caster)
	{
		List<Entity> list = new List<Entity>();
		SpellAction castableRootAction = spellT.GetCastableRootAction(spellAction, caster);
		if (castableRootAction != spellAction && castableRootAction.isAoe)
		{
			list = CombatSolver.FindPossibleTargetsInAoeRadius(caster, spellT, castableRootAction, castableRootAction.aoes.First<AoeShape>());
		}
		else
		{
			list.Add(Game.Instance.combat.GetValidTarget(spellT, castableRootAction, caster, caster.Target));
		}
		return list;
	}

	// Token: 0x0600164E RID: 5710 RVA: 0x0008A8EC File Offset: 0x00088AEC
	public Entity GetValidTarget(SpellTemplate spellT, SpellAction spellAction, Entity caster, Entity currentTarget)
	{
		if (!spellAction.IsCastable(caster))
		{
			return currentTarget;
		}
		Entity entity = currentTarget;
		bool flag = spellT.HasHybridTargets(caster);
		if (caster.Target == null && flag)
		{
			entity = caster;
		}
		if (spellAction.isHarmful)
		{
			if (entity == null && caster.isMe)
			{
				entity = this.entities.me.GetClosestTarget(spellAction.range, spellT, spellAction);
			}
		}
		else if (spellAction.targetType == CombatSolver.TargetType.Self || entity == null || (!flag && caster.CanAttack(entity)))
		{
			entity = caster;
		}
		return entity;
	}

	// Token: 0x0600164F RID: 5711 RVA: 0x0008A968 File Offset: 0x00088B68
	private bool PlayerHasValidTarget(SpellTemplate spellT, out Entity target)
	{
		string text = "";
		target = this.entities.me.Target;
		foreach (SpellAction spellAction in spellT.GetStartingActions())
		{
			if (spellAction.IsCastable(this.entities.me))
			{
				target = this.GetValidTarget(spellT, spellAction, this.entities.me, this.entities.me.Target);
				if (spellAction.isAoe)
				{
					return true;
				}
				if (target != null)
				{
					List<SpellRequirement> source = (from req in spellAction.requirements
					where req.targetType == SpellRequirement.TargetType.Target
					select req).ToList<SpellRequirement>();
					float targetHpPercent = target.HealthPercent;
					if (source.Any((SpellRequirement req) => targetHpPercent > req.maxHp && req.maxHp < 1f))
					{
						text = (target.isMe ? "Your" : "Target's");
						text += " Health is ";
						text += ((targetHpPercent >= 1f) ? "full" : "too high");
						continue;
					}
					if (source.Any((SpellRequirement req) => targetHpPercent < req.minHp) && targetHpPercent > 0f)
					{
						text = (target.isMe ? "Your" : "Target's");
						text += " Health is too low";
						continue;
					}
					Entity targetCopy = target;
					if (source.Any((SpellRequirement req) => !req.MeetsResourceCheck(targetCopy)))
					{
						if (target.resource == Entity.Resource.None)
						{
							text = (target.isMe ? "Current class does not use Mana" : "Target does not use Mana");
							continue;
						}
						text = (target.isMe ? "Resource requirement not met" : "Target's Resource requirement not met");
						continue;
					}
					else
					{
						if (source.Any((SpellRequirement req) => req.notMaxLevel) && target.Level >= Session.MyPlayerData.LevelCap)
						{
							text = "Congratulations! You are already Max Level!";
							continue;
						}
						if (source.Any((SpellRequirement req) => req.notMaxRank) && target.EquippedClassRank >= 100)
						{
							text = "Congratulations! " + target.CombatClass.Name + " is already Max Rank!";
							continue;
						}
					}
				}
				if (target != null && target.serverState != Entity.State.Dead && target.react != Entity.Reaction.PassiveAggressive)
				{
					if (spellAction.isHarmful && !this.entities.me.CanAttack(target))
					{
						text = "Target is friendly";
					}
					else
					{
						float magnitude = (target.position - this.entities.me.position).magnitude;
						if (magnitude > this.entities.me.GetActionRange(spellT, spellAction, target))
						{
							text = "Target is out of range";
						}
						else if (!this.entities.me.HasLineOfSight(target))
						{
							text = "Target out of sight";
							LineOfSightDebug.LogFailure(this.entities.me, target);
						}
						else if (spellAction.isHarmful && magnitude > 4f && !this.entities.me.IsFacingTarget(target) && (Game.Instance.AreaData.HasPvp || Game.Instance.AreaData.IsPvpLobby || target.ID == this.entities.me.DuelOpponentID))
						{
							text = "Not facing target";
						}
						else
						{
							if (spellAction.effectReq == null || spellAction.CheckTargetEffectReqs(this.entities.me, target))
							{
								text = "";
								break;
							}
							if (spellAction.effectReq.mustNotHave)
							{
								text = "This effect is already active";
							}
							else
							{
								text = "Requirements not met";
							}
						}
					}
				}
			}
		}
		if (target != null && target.serverState == Entity.State.Dead)
		{
			return false;
		}
		if (target != this.entities.me)
		{
			this.entities.me.Target = target;
		}
		if (text != "")
		{
			Notification.ShowSpellWarning(text, 1f);
			return false;
		}
		return true;
	}

	// Token: 0x06001650 RID: 5712 RVA: 0x0008ADD0 File Offset: 0x00088FD0
	public static List<Entity> FindPossibleTargetsInAoeRadius(Entity caster, SpellTemplate spellT, SpellAction spellAction, AoeShape aoe)
	{
		List<Entity> list = new List<Entity>();
		foreach (Entity entity in Entities.Instance.AllEntities)
		{
			Entity aoeSource = spellT.GetAoeSource(spellAction, caster, entity);
			float num = aoe.GetRadius(caster, aoeSource);
			float num2 = aoe.GetMinRadius(caster, aoeSource);
			num *= num;
			num2 *= num2;
			if (entity.serverState != Entity.State.Dead && caster.CanTargetWithAction(spellAction, entity) && spellAction.CheckRequirements(caster, entity))
			{
				if (entity.type == Entity.Type.NPC)
				{
					num += entity.combatRadius;
				}
				float sqrMagnitude = (entity.position.xz() - caster.position.xz()).sqrMagnitude;
				if (sqrMagnitude <= num && sqrMagnitude >= num2)
				{
					list.Add(entity);
				}
			}
		}
		if (list.Count == 0)
		{
			return list;
		}
		return CombatSolver.GetTargetsByTargetType(list, spellAction.areaTarget).Distinct<Entity>().Take(spellAction.maxTargets).ToList<Entity>();
	}

	// Token: 0x06001651 RID: 5713 RVA: 0x0008AEE8 File Offset: 0x000890E8
	public static List<Entity> GetTargetsByTargetType(List<Entity> startTargets, CombatSolver.AreaTarget areaTarget)
	{
		List<Entity> result = new List<Entity>();
		switch (areaTarget)
		{
		case CombatSolver.AreaTarget.All:
			result = startTargets;
			break;
		case CombatSolver.AreaTarget.LowestHealth:
			result = (from t in startTargets
			orderby t.HealthPercent
			select t).ToList<Entity>();
			break;
		case CombatSolver.AreaTarget.Random:
			result = ArtixRandom.ShuffleList<Entity>(startTargets).ToList<Entity>();
			break;
		}
		return result;
	}

	// Token: 0x06001652 RID: 5714 RVA: 0x0008AF50 File Offset: 0x00089150
	public void HandleMachineSpell(ResponseMachineSpell e)
	{
		Debug.Log("CombatSolver.handleMachineSpell()");
		if (e.EntityUpdates == null)
		{
			return;
		}
		foreach (ComEntityUpdate comEntityUpdate in e.EntityUpdates)
		{
			Entity entity = this.entities.GetEntity(comEntityUpdate.entityType, comEntityUpdate.entityID);
			if (entity != null)
			{
				MachineSpellTemplate machineSpellTemplate = MachineSpellTemplates.Get(e.SpellId);
				if (machineSpellTemplate == null)
				{
					entity.UpdateServerEffects(comEntityUpdate);
					this.HandleEntityUpdate(comEntityUpdate, true, true, Entity.EffectsToApply.All);
					if (entity.isMe || entity == Entities.Instance.me.Target)
					{
						entity.ShowCombatPopups(comEntityUpdate, false, true);
					}
				}
				else
				{
					if (machineSpellTemplate.isHarmful && machineSpellTemplate.damageMult != 0f)
					{
						entity.PlayAnimation(EntityAnimations.Get("Hit"), 0f, false, 1f, -1f);
					}
					entity.UpdateServerEffects(comEntityUpdate);
					this.HandleEntityUpdate(comEntityUpdate, true, true, Entity.EffectsToApply.All);
					SpellFXContainer.mInstance.HandleImpactFX(entity, machineSpellTemplate.impactFX, false, null);
					if (entity.isMe && machineSpellTemplate.isHarmful)
					{
						Game.Instance.camController.PlayCameraShake(machineSpellTemplate.camShakes, SpellCamShake.Trigger.Impact, SpellCamShake.Target.Target, 0.1f);
					}
					if (entity.isMe || entity == Entities.Instance.me.Target)
					{
						entity.ShowCombatPopups(comEntityUpdate, false, true);
					}
				}
			}
		}
	}

	// Token: 0x06001653 RID: 5715 RVA: 0x0008B0D4 File Offset: 0x000892D4
	public void HandleCombatSpell(ResponseCombatSpell e)
	{
		try
		{
			this.ApplyCombatSpell(e);
		}
		finally
		{
			this.EnsureCastsEnded(e);
		}
	}

	// Token: 0x06001654 RID: 5716 RVA: 0x0008B104 File Offset: 0x00089304
	private void EnsureCastsEnded(ResponseCombatSpell e)
	{
		if (this.entities == null)
		{
			return;
		}
		Entity entity = this.entities.GetEntity(e.casterType, e.casterID);
		if (entity != null && entity.isMe && e.rcst == ResponseCombatSpellType.ChannelPulse)
		{
			this.myLastChannelPulse = Time.realtimeSinceStartup;
		}
		if (entity != null && entity.spellCastData != null && e.code != 1)
		{
			ResponseCombatSpellType rcst = e.rcst;
			if (rcst != ResponseCombatSpellType.Cast)
			{
				if (rcst != ResponseCombatSpellType.Cancel)
				{
					if (rcst == ResponseCombatSpellType.ChannelEnd)
					{
						if (entity.IsChanneling)
						{
							entity.EndChannel();
						}
					}
				}
				else
				{
					entity.CastCancel();
				}
			}
			else
			{
				entity.EndCharge();
			}
		}
		if (e.entityUpdates != null)
		{
			foreach (ComEntityUpdate comEntityUpdate in e.entityUpdates)
			{
				if (comEntityUpdate.isCastCancel)
				{
					Entity entity2 = this.entities.GetEntity(comEntityUpdate.entityType, comEntityUpdate.entityID);
					if (entity2 != null && entity2.spellCastData != null && (e.code == 1 || entity2.isMe))
					{
						entity2.CastCancel();
					}
				}
			}
		}
	}

	// Token: 0x06001655 RID: 5717 RVA: 0x0008B228 File Offset: 0x00089428
	private void ApplyCombatSpell(ResponseCombatSpell e)
	{
		Debug.Log("CombatSolver.handleCombatSpell()");
		if (e.code == 1)
		{
			this.HandleSpellFailure(e);
			return;
		}
		foreach (ComEntityUpdate comEntityUpdate in e.entityUpdates)
		{
			Entity entity = this.entities.GetEntity(comEntityUpdate.entityType, comEntityUpdate.entityID);
			if (entity != null)
			{
				entity.serverState = comEntityUpdate.state;
				entity.UpdateServerEffects(comEntityUpdate);
				entity.ApplyEffectOperations(comEntityUpdate, Entity.EffectsToApply.Immediate);
				if (comEntityUpdate.respawnTime > 0f)
				{
					Player player = entity as Player;
					if (player != null)
					{
						player.respawnTime = comEntityUpdate.respawnTime;
						player.spectateLocked = comEntityUpdate.spectateLock;
					}
				}
			}
		}
		Entity entity2 = this.entities.GetEntity(e.casterType, e.casterID);
		if (entity2 == this.entities.me)
		{
			this.HandleMyCombatSpell(e);
		}
		ComEntityUpdate comEntityUpdate2 = e.entityUpdates.FirstOrDefault((ComEntityUpdate u) => u.isCasterUpdate);
		if (comEntityUpdate2 != null && entity2 != null && comEntityUpdate2.entityType == Entity.Type.NPC && comEntityUpdate2.targetType != Entity.Type.Undefined)
		{
			Entity entity3 = this.entities.GetEntity(comEntityUpdate2.targetType, comEntityUpdate2.targetID);
			if (entity3 != entity2)
			{
				entity2.Target = entity3;
			}
		}
		this.ApplyCasterUpdates(e);
	}

	// Token: 0x06001656 RID: 5718 RVA: 0x0008B39C File Offset: 0x0008959C
	private void HandleSpellFailure(ResponseCombatSpell e)
	{
		SpellTemplate baseSpell = SpellTemplates.GetBaseSpell(e.spellTemplateID);
		if (!string.IsNullOrEmpty(e.messageWarning) && (baseSpell == null || !baseSpell.isAA) && this.entities.me != null && this.entities.GetEntity(e.casterType, e.casterID) == this.entities.me)
		{
			Notification.ShowSpellWarning(e.messageWarning, 1f);
		}
		if (e.entityUpdates != null)
		{
			foreach (ComEntityUpdate comEntityUpdate in e.entityUpdates)
			{
				Entity entity = this.entities.GetEntity(comEntityUpdate.entityType, comEntityUpdate.entityID);
				if (entity != null)
				{
					entity.UpdateServerEffects(comEntityUpdate);
				}
				this.HandleEntityUpdate(comEntityUpdate, false, false, Entity.EffectsToApply.All);
			}
		}
		if (e.ID == this.aaRequestID)
		{
			this.aaResponseDelay = 0.2f;
		}
	}

	// Token: 0x06001657 RID: 5719 RVA: 0x0008B49C File Offset: 0x0008969C
	public void HandleResetSpellCD(ResponseResetCD response)
	{
		foreach (int num in response.spellTemplateIDs)
		{
			this.SetSpellTimestamp(num, GameTime.realtimeSinceServerStartup, response.cooldown);
			Action<int, float> resetSpellCD = this.ResetSpellCD;
			if (resetSpellCD != null)
			{
				resetSpellCD(num, response.cooldown);
			}
		}
	}

	// Token: 0x06001658 RID: 5720 RVA: 0x0008B514 File Offset: 0x00089714
	public void HandleAuraUpdate(ResponseAuraUpdate response)
	{
		Entity entity = this.entities.GetEntity(response.entityType, response.entityID);
		if (entity != null)
		{
			entity.UpdateAuras(response.auraUpdate);
		}
	}

	// Token: 0x06001659 RID: 5721 RVA: 0x0008B548 File Offset: 0x00089748
	private void ApplyCasterUpdates(ResponseCombatSpell e)
	{
		Entity entity = this.entities.GetEntity(e.casterType, e.casterID);
		if (entity == null)
		{
			return;
		}
		entity.comboState = (e.comboState ?? new SpellComboState());
		SpellTemplate spellT = SpellTemplates.Get(e.spellTemplateID, entity.effects, entity.ScaledClassRank, entity.EquippedClassID, entity.comboState.Get(e.spellTemplateID));
		if (spellT == null)
		{
			Debug.LogWarning("ApplyCasterUpdates: unknown spell " + e.spellTemplateID.ToString() + ", applying its updates without animation");
			if (e.entityUpdates != null)
			{
				foreach (ComEntityUpdate entityUpdate in e.entityUpdates)
				{
					this.HandleEntityUpdate(entityUpdate, false, false, Entity.EffectsToApply.Delayed);
				}
			}
			return;
		}
		SpellAction firstAction = spellT.GetFirstAction(entity, e.entityUpdates);
		List<Entity> list = new List<Entity>();
		if (e.entityUpdates != null)
		{
			list = (from update in e.entityUpdates
			where update.spellActionId == firstAction.ID && update.SpellID == spellT.ID
			select update into actionUpdate
			select this.entities.GetEntity(actionUpdate.entityType, actionUpdate.entityID)).ToList<Entity>();
		}
		if (this.entities.me == null)
		{
			Debug.LogException(new Exception("AQ3DException: CombatSolver.cs - entities.me is null."));
			return;
		}
		if (entity.isMe && firstAction.isHarmful && e.rcst == ResponseCombatSpellType.Cast && list.Count > 0)
		{
			if (this.entities.me.Target == null && list[0] != entity && list[0].wrapper != null)
			{
				this.entities.me.Target = list[0];
			}
			if (this.entities.me.CanAttack(this.entities.me.Target) && list.Contains(this.entities.me.Target))
			{
				this.IsAA = true;
			}
		}
		ComEntityUpdate comEntityUpdate = e.entityUpdates.FirstOrDefault((ComEntityUpdate u) => u.isCasterUpdate);
		if (comEntityUpdate != null && comEntityUpdate.statsCurrent == null)
		{
			entity.ApplyStatValues(comEntityUpdate, (Stat stat) => stat == Stat.Resource || stat == Stat.UltCharge);
		}
		switch (e.rcst)
		{
		case ResponseCombatSpellType.Cast:
		{
			entity.spellCastData = e.spellCastData;
			List<ComEntityUpdate> entityUpdates = e.entityUpdates;
			Entity caster = entity;
			SpellTemplate spellT5 = spellT;
			List<Entity> targets = list;
			SpellCastData spellCastData = e.spellCastData;
			KeyframeSpellData newSpellData = new KeyframeSpellData(entityUpdates, caster, spellT5, targets, (spellCastData != null) ? spellCastData.aoeLocations : null, false);
			entity.StoreKeyframeSpellData(newSpellData);
			entity.HandleCast(spellT, firstAction, list);
			return;
		}
		case ResponseCombatSpellType.StartCharge:
			entity.InterruptKeyframeSpell();
			entity.spellCastData = e.spellCastData;
			entity.spellCastData.spellT = SpellTemplates.Get(e.spellCastData.spellTemplateID, entity.effects, entity.ScaledClassRank, entity.EquippedClassID, entity.comboState.Get(e.spellCastData.spellTemplateID));
			if (comEntityUpdate != null && comEntityUpdate.entityType == Entity.Type.NPC && comEntityUpdate.targetType != Entity.Type.Undefined)
			{
				entity.Target = this.entities.GetEntity(comEntityUpdate.targetType, comEntityUpdate.targetID);
			}
			entity.StartCharge(spellT, firstAction, e.spellCastData.chargeTime);
			return;
		case ResponseCombatSpellType.Cancel:
			entity.CastCancel();
			return;
		case ResponseCombatSpellType.AuraPulse:
			using (List<int>.Enumerator enumerator2 = e.pulseActionIds.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					int spellActionId = enumerator2.Current;
					List<ComEntityUpdate> entityUpdates2 = e.entityUpdates;
					Entity caster2 = entity;
					SpellTemplate spellT2 = spellT;
					List<Entity> targets2 = list;
					SpellCastData spellCastData2 = e.spellCastData;
					KeyframeSpellData spellData = new KeyframeSpellData(entityUpdates2, caster2, spellT2, targets2, (spellCastData2 != null) ? spellCastData2.aoeLocations : null, false);
					entity.StartNewActionImpact(spellData, spellT.GetActionById(spellActionId), Entity.ImpactSource.Aura);
				}
				return;
			}
			break;
		case ResponseCombatSpellType.ChannelPulse:
			break;
		case ResponseCombatSpellType.ChannelEnd:
			goto IL_46E;
		default:
			return;
		}
		using (List<int>.Enumerator enumerator2 = e.pulseActionIds.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				int spellActionId2 = enumerator2.Current;
				List<ComEntityUpdate> entityUpdates3 = e.entityUpdates;
				Entity caster3 = entity;
				SpellTemplate spellT3 = spellT;
				List<Entity> targets3 = list;
				SpellCastData spellCastData3 = e.spellCastData;
				KeyframeSpellData tickData = new KeyframeSpellData(entityUpdates3, caster3, spellT3, targets3, (spellCastData3 != null) ? spellCastData3.aoeLocations : null, false);
				entity.HandleChannelTick(tickData, spellT.GetActionById(spellActionId2));
			}
			return;
		}
		IL_46E:
		entity.EndChannel();
		foreach (int spellActionId3 in e.pulseActionIds)
		{
			List<ComEntityUpdate> entityUpdates4 = e.entityUpdates;
			Entity caster4 = entity;
			SpellTemplate spellT4 = spellT;
			List<Entity> targets4 = list;
			SpellCastData spellCastData4 = e.spellCastData;
			KeyframeSpellData tickData2 = new KeyframeSpellData(entityUpdates4, caster4, spellT4, targets4, (spellCastData4 != null) ? spellCastData4.aoeLocations : null, false);
			entity.HandleChannelTick(tickData2, spellT.GetActionById(spellActionId3));
		}
	}

	// Token: 0x0600165A RID: 5722 RVA: 0x0008BA6C File Offset: 0x00089C6C
	public void HandleCombatEffectPulse(ResponseCombatEffectPulse response)
	{
		Entity entity = this.entities.GetEntity(response.casterType, response.casterID);
		foreach (ComEntityUpdate comEntityUpdate in response.entityUpdates)
		{
			Entity entity2 = this.entities.GetEntity(comEntityUpdate.entityType, comEntityUpdate.entityID);
			if (entity2 != null)
			{
				Debug.Log(entity2.name + "/" + entity2.ID.ToString() + " handleCombatEffectPulse");
				entity2.UpdateServerEffects(comEntityUpdate);
				this.HandleEntityUpdate(comEntityUpdate, true, true, Entity.EffectsToApply.All);
				if (entity == this.entities.me || entity2.isMe)
				{
					entity2.ShowCombatPopups(comEntityUpdate, false, true);
				}
			}
		}
	}

	// Token: 0x0600165B RID: 5723 RVA: 0x0008BB44 File Offset: 0x00089D44
	private void HandleMyCombatSpell(ResponseCombatSpell e)
	{
		if (this.entities.me == null)
		{
			return;
		}
		SpellTemplate spellT = SpellTemplates.Get(e.spellTemplateID, this.entities.me.effects, this.entities.me.ScaledClassRank, this.entities.me.EquippedClassID, this.entities.me.comboState.Get(e.spellTemplateID));
		if (e.ID > -1 && this.requestMap.ContainsKey(e.ID) && e.spellCastData == null)
		{
			this.CloseRequestByID(e.ID);
		}
		if (e.gcdLength >= 0f)
		{
			this.SetGCDTrigger(GameTime.realtimeSinceServerStartup, e.gcdLength);
		}
		if (spellT == null)
		{
			return;
		}
		if (e.cooldown > 0f)
		{
			this.SetSpellTimestamp(spellT.ID, GameTime.realtimeSinceServerStartup, e.cooldown);
		}
		else if (e.cooldown == 0f)
		{
			this.SetSpellTimestamp(spellT.ID, GameTime.realtimeSinceServerStartup, 0f);
			Action<int, float> resetSpellCD = this.ResetSpellCD;
			if (resetSpellCD != null)
			{
				resetSpellCD(spellT.ID, 0f);
			}
		}
		List<SpellCamShake> list = (from update in e.entityUpdates
		where spellT.GetActionById(update.spellActionId) != null
		select update).SelectMany((ComEntityUpdate update) => spellT.GetActionById(update.spellActionId).camShakes).ToList<SpellCamShake>();
		if (list.Count > 0)
		{
			Game.Instance.camController.PlayCameraShake(list, SpellCamShake.Trigger.Cast, SpellCamShake.Target.Caster, 0.1f);
		}
	}

	// Token: 0x0600165C RID: 5724 RVA: 0x0008BCDC File Offset: 0x00089EDC
	public void HandleEntityUpdate(ComEntityUpdate entityUpdate, bool updateServerState = false, bool updateVisualState = false, Entity.EffectsToApply effectsToApply = Entity.EffectsToApply.All)
	{
		Debug.Log("HandleEntityUpdate() > ");
		Entity entity = this.entities.GetEntity(entityUpdate.entityType, entityUpdate.entityID);
		if (entity == null)
		{
			return;
		}
		Debug.Log(entity.name + "/" + entity.ID.ToString());
		if (entityUpdate.isCastCancel)
		{
			entity.CastCancel();
		}
		if (updateServerState)
		{
			entity.serverState = entityUpdate.state;
		}
		if (entityUpdate.respawnTime > 0f)
		{
			Player player = entity as Player;
			if (player != null)
			{
				player.respawnTime = entityUpdate.respawnTime;
				player.spectateLocked = entityUpdate.spectateLock;
			}
		}
		entity.ApplyStatusEffects(entityUpdate, effectsToApply);
		entity.UpdateAuras(entityUpdate);
		entity.ApplyStatChanges(entityUpdate, updateVisualState);
	}

	// Token: 0x0600165D RID: 5725 RVA: 0x0008BD93 File Offset: 0x00089F93
	public static bool DoesProjTypeCreateCastSpotFX(CombatSolver.ProjectileType projType)
	{
		switch (projType)
		{
		case CombatSolver.ProjectileType.None:
		case CombatSolver.ProjectileType.Meteor:
		case CombatSolver.ProjectileType.Reverse:
			return false;
		case CombatSolver.ProjectileType.Caster:
			return true;
		default:
			throw new ArgumentOutOfRangeException("projType", projType, null);
		}
	}

	// Token: 0x170002B9 RID: 697
	// (get) Token: 0x0600165E RID: 5726 RVA: 0x0008BDC2 File Offset: 0x00089FC2
	// (set) Token: 0x0600165F RID: 5727 RVA: 0x0008BDCC File Offset: 0x00089FCC
	public bool IsAA
	{
		get
		{
			return this.isAA;
		}
		set
		{
			if (this.isAA == value)
			{
				return;
			}
			this.isAA = value;
			this.OnAAStateChanged(this.isAA);
			if (this.aaRoutine != null)
			{
				base.StopCoroutine(this.aaRoutine);
			}
			if (this.isAA)
			{
				this.aaRoutine = base.StartCoroutine(this.AutoAttackRoutine());
				return;
			}
			this.entities.me.ClearCombatEvents();
		}
	}

	// Token: 0x06001660 RID: 5728 RVA: 0x0008BE38 File Offset: 0x0008A038
	public static int GetBaseResourceAmount(Entity.Resource resource)
	{
		switch (resource)
		{
		case Entity.Resource.None:
			return 0;
		case Entity.Resource.Mana:
		case Entity.Resource.ManaNoRegen:
			return 1000;
		case Entity.Resource.Spirit:
		case Entity.Resource.Determination:
		case Entity.Resource.Souls:
		case Entity.Resource.Chi:
		case Entity.Resource.Focus:
		case Entity.Resource.Fury:
			return 100;
		case Entity.Resource.Bullets:
		case Entity.Resource.Bullet:
			return 6;
		}
		return 0;
	}

	// Token: 0x06001661 RID: 5729 RVA: 0x0008BE8B File Offset: 0x0008A08B
	public void Destroy()
	{
		this.IsAA = false;
	}

	// Token: 0x06001662 RID: 5730 RVA: 0x0008BE94 File Offset: 0x0008A094
	private IEnumerator AutoAttackRoutine()
	{
		while (this.IsAA)
		{
			if (this.entities.me.Target == null || this.entities.me.Target.serverState == Entity.State.Dead)
			{
				this.IsAA = false;
				yield break;
			}
			this.aaResponseDelay -= Time.deltaTime;
			if (this.aaResponseDelay <= 0f)
			{
				this.RequestAutoAttack();
			}
			yield return null;
		}
		yield break;
		yield break;
	}

	// Token: 0x06001663 RID: 5731 RVA: 0x0008BEA4 File Offset: 0x0008A0A4
	private void RequestAutoAttack()
	{
		if (!this.CanCastAutoAttack())
		{
			return;
		}
		int spellID = this.spellIDs[InputAction.Spell_1];
		this.CastSpell(spellID);
	}

	// Token: 0x06001664 RID: 5732 RVA: 0x0008BED0 File Offset: 0x0008A0D0
	private bool CanCastAutoAttack()
	{
		int num = this.spellIDs[InputAction.Spell_1];
		SpellTemplate spellTemplate = SpellTemplates.Get(num, this.entities.me.effects, this.entities.me.ScaledClassRank, this.entities.me.EquippedClassID, this.entities.me.comboState.Get(num));
		SpellAction firstCastableAction = spellTemplate.GetFirstCastableAction(this.entities.me);
		return firstCastableAction != null && this.IsSpellCooldownOver(spellTemplate) && this.IsGcdOver() && this.queuedSpell == null && this.entities.me.spellCastData == null && this.entities.me.Target != null && (this.entities.me.TargetTransform.position - this.entities.me.position).magnitude <= this.entities.me.GetActionRange(spellTemplate, firstCastableAction, this.entities.me.Target);
	}

	// Token: 0x06001665 RID: 5733 RVA: 0x0008BFED File Offset: 0x0008A1ED
	public void ClearQueuedSpell()
	{
		this.queuedSpell = null;
		this.queuedItem = null;
	}

	// Token: 0x040010F9 RID: 4345
	public const float Max_Target_Distance = 30f;

	// Token: 0x040010FA RID: 4346
	public const float Target_Out_Of_Range_Padding = 11f;

	// Token: 0x040010FB RID: 4347
	public const float GCDBaseLength = 1f;

	// Token: 0x040010FC RID: 4348
	public const float Spell_Queue_Window = 0.5f;

	// Token: 0x040010FD RID: 4349
	public const float Auto_Attack_Response_Delay = 0.2f;

	// Token: 0x040010FE RID: 4350
	public const float Cast_Overdue_Grace = 2f;

	// Token: 0x040010FF RID: 4351
	private static int _ID = 1;

	// Token: 0x04001100 RID: 4352
	private Dictionary<int, RequestCombat> requestMap;

	// Token: 0x04001101 RID: 4353
	private Entities entities;

	// Token: 0x04001102 RID: 4354
	private bool isAA;

	// Token: 0x04001103 RID: 4355
	private int aaRequestID;

	// Token: 0x04001104 RID: 4356
	private float aaResponseDelay;

	// Token: 0x04001105 RID: 4357
	private Coroutine aaRoutine;

	// Token: 0x04001106 RID: 4358
	private float lastGCDtrigger = -999f;

	// Token: 0x04001107 RID: 4359
	private float lastGCDLength;

	// Token: 0x04001108 RID: 4360
	private Dictionary<int, float> spellTimestamps = new Dictionary<int, float>();

	// Token: 0x04001109 RID: 4361
	private Dictionary<int, float> spellCooldowns = new Dictionary<int, float>();

	// Token: 0x0400110A RID: 4362
	private InventoryItem queuedItem;

	// Token: 0x0400110B RID: 4363
	private SpellTemplate _queuedSpell;

	// Token: 0x0400110C RID: 4364
	private SpellTemplate queuedSpellAfterUnsheathe;

	// Token: 0x0400110D RID: 4365
	public Dictionary<InputAction, int> spellIDs;

	// Token: 0x0400110E RID: 4366
	private Dictionary<InputAction, int> actionMap = new Dictionary<InputAction, int>
	{
		{
			InputAction.Spell_1,
			0
		},
		{
			InputAction.Spell_2,
			1
		},
		{
			InputAction.Spell_3,
			2
		},
		{
			InputAction.Spell_4,
			3
		},
		{
			InputAction.Spell_5,
			4
		}
	};

	// Token: 0x04001116 RID: 4374
	private SpellCastData watchedCast;

	// Token: 0x04001117 RID: 4375
	private float watchedCastStart;

	// Token: 0x04001118 RID: 4376
	private float myLastChannelPulse = -999f;

	// Token: 0x04001119 RID: 4377
	private OmniMovementController moveController;

	// Token: 0x0400111A RID: 4378
	private int pendingSpellID = -1;

	// Token: 0x02000A89 RID: 2697
	public enum Element
	{
		// Token: 0x04004246 RID: 16966
		None,
		// Token: 0x04004247 RID: 16967
		Fire,
		// Token: 0x04004248 RID: 16968
		Energy,
		// Token: 0x04004249 RID: 16969
		Nature,
		// Token: 0x0400424A RID: 16970
		Ice,
		// Token: 0x0400424B RID: 16971
		Water,
		// Token: 0x0400424C RID: 16972
		Light,
		// Token: 0x0400424D RID: 16973
		Darkness,
		// Token: 0x0400424E RID: 16974
		Dragon,
		// Token: 0x0400424F RID: 16975
		Heal,
		// Token: 0x04004250 RID: 16976
		Undead
	}

	// Token: 0x02000A8A RID: 2698
	public enum AreaTarget
	{
		// Token: 0x04004252 RID: 16978
		All,
		// Token: 0x04004253 RID: 16979
		LowestHealth,
		// Token: 0x04004254 RID: 16980
		Random
	}

	// Token: 0x02000A8B RID: 2699
	public enum DamageModel
	{
		// Token: 0x04004256 RID: 16982
		None,
		// Token: 0x04004257 RID: 16983
		Damage,
		// Token: 0x04004258 RID: 16984
		Heal,
		// Token: 0x04004259 RID: 16985
		Resource,
		// Token: 0x0400425A RID: 16986
		Kill,
		// Token: 0x0400425B RID: 16987
		DoT,
		// Token: 0x0400425C RID: 16988
		HoT,
		// Token: 0x0400425D RID: 16989
		Berserk,
		// Token: 0x0400425E RID: 16990
		PercentHpBonus,
		// Token: 0x0400425F RID: 16991
		PercentHp,
		// Token: 0x04004260 RID: 16992
		PercentCurrentHp,
		// Token: 0x04004261 RID: 16993
		CasterHealByTargetHp,
		// Token: 0x04004262 RID: 16994
		BerserkHeal,
		// Token: 0x04004263 RID: 16995
		UltChargePercent
	}

	// Token: 0x02000A8C RID: 2700
	public enum SpellResult
	{
		// Token: 0x04004265 RID: 16997
		None,
		// Token: 0x04004266 RID: 16998
		Hit,
		// Token: 0x04004267 RID: 16999
		Crit,
		// Token: 0x04004268 RID: 17000
		Tick,
		// Token: 0x04004269 RID: 17001
		Miss,
		// Token: 0x0400426A RID: 17002
		Dodge
	}

	// Token: 0x02000A8D RID: 2701
	public enum DamageSource
	{
		// Token: 0x0400426C RID: 17004
		All,
		// Token: 0x0400426D RID: 17005
		Spell,
		// Token: 0x0400426E RID: 17006
		Dot
	}

	// Token: 0x02000A8E RID: 2702
	public enum TargetType
	{
		// Token: 0x04004270 RID: 17008
		Hostile,
		// Token: 0x04004271 RID: 17009
		Friendly,
		// Token: 0x04004272 RID: 17010
		Self,
		// Token: 0x04004273 RID: 17011
		Ally
	}

	// Token: 0x02000A8F RID: 2703
	public enum MachineTargetType
	{
		// Token: 0x04004275 RID: 17013
		Hostile,
		// Token: 0x04004276 RID: 17014
		Friendly,
		// Token: 0x04004277 RID: 17015
		Both
	}

	// Token: 0x02000A90 RID: 2704
	public enum ProjectileType
	{
		// Token: 0x04004279 RID: 17017
		None,
		// Token: 0x0400427A RID: 17018
		Caster,
		// Token: 0x0400427B RID: 17019
		Meteor,
		// Token: 0x0400427C RID: 17020
		Reverse
	}
}
