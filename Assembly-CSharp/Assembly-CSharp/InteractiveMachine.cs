using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

// Token: 0x02000196 RID: 406
public abstract class InteractiveMachine : BaseMachine
{
	// Token: 0x1400000A RID: 10
	// (add) Token: 0x06000699 RID: 1689 RVA: 0x0001E4A0 File Offset: 0x0001C6A0
	// (remove) Token: 0x0600069A RID: 1690 RVA: 0x0001E4D4 File Offset: 0x0001C6D4
	public static event Action<InteractiveMachine> AnyMachineActiveUpdated;

	// Token: 0x0600069B RID: 1691 RVA: 0x0001E507 File Offset: 0x0001C707
	public override void Init(ComMachine comMachine)
	{
		base.Init(comMachine);
		this.Areas = comMachine.Areas;
		this.AddAreaIDs();
	}

	// Token: 0x0600069C RID: 1692 RVA: 0x0001E524 File Offset: 0x0001C724
	public virtual bool HasQuestObjective(int qoid)
	{
		foreach (MachineAction machineAction in this.Actions)
		{
			MAQuestObjective maquestObjective = machineAction as MAQuestObjective;
			if (maquestObjective != null)
			{
				if (maquestObjective.QOID == qoid)
				{
					return true;
				}
			}
			else
			{
				MARandomAction marandomAction = machineAction as MARandomAction;
				if (marandomAction != null)
				{
					using (List<MachineAction>.Enumerator enumerator2 = marandomAction.Actions.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							MachineAction machineAction2 = enumerator2.Current;
							MAQuestObjective maquestObjective2 = machineAction2 as MAQuestObjective;
							if (maquestObjective2 != null && maquestObjective2.QOID == qoid)
							{
								return true;
							}
						}
						continue;
					}
				}
				CompletionAction completionAction = machineAction as CompletionAction;
				if (completionAction != null)
				{
					foreach (MachineAction machineAction3 in completionAction.completionActions)
					{
						MAQuestObjective maquestObjective3 = machineAction3 as MAQuestObjective;
						if (maquestObjective3 != null && maquestObjective3.QOID == qoid)
						{
							return true;
						}
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600069D RID: 1693 RVA: 0x0001E65C File Offset: 0x0001C85C
	private void AddAreaIDs()
	{
		foreach (ClientTriggerAction clientTriggerAction in this.CTActions)
		{
			if (clientTriggerAction is CTATransferMap)
			{
				int mapID = (clientTriggerAction as CTATransferMap).MapID;
				if (!this.Areas.Contains(mapID))
				{
					this.Areas.Add(mapID);
				}
			}
			if (clientTriggerAction is CTANPCIA)
			{
				(clientTriggerAction as CTANPCIA).ApopsLoaded += this.OnApopsLoaded;
			}
		}
		foreach (MachineAction machineAction in this.Actions)
		{
			if (machineAction is MATransferMap)
			{
				int mapID2 = (machineAction as MATransferMap).MapID;
				if (!this.Areas.Contains(mapID2))
				{
					this.Areas.Add(mapID2);
				}
			}
		}
	}

	// Token: 0x0600069E RID: 1694 RVA: 0x0001E764 File Offset: 0x0001C964
	private void OnApopsLoaded(NPCIA root)
	{
		foreach (ClientTriggerAction clientTriggerAction in this.CTActions)
		{
			if (clientTriggerAction is CTANPCIA)
			{
				CTANPCIA ctanpcia = clientTriggerAction as CTANPCIA;
				if (ctanpcia.Apops != null && ctanpcia.Apops.Count > 0 && ctanpcia.Apops[0] == root)
				{
					ctanpcia.ApopsLoaded -= this.OnApopsLoaded;
					this.RecursiveAddArea(root);
				}
			}
		}
	}

	// Token: 0x0600069F RID: 1695 RVA: 0x0001E800 File Offset: 0x0001CA00
	private void RecursiveAddArea(NPCIA npcia)
	{
		if (npcia is NPCIAAction)
		{
			NPCIAAction npciaaction = npcia as NPCIAAction;
			if (npciaaction.Action is CTATransferMapCore)
			{
				int mapID = (npciaaction.Action as CTATransferMapCore).MapID;
				if (!this.Areas.Contains(mapID))
				{
					this.Areas.Add(mapID);
				}
			}
		}
		foreach (NPCIA npcia2 in npcia.children)
		{
			this.RecursiveAddArea(npcia2);
		}
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x0001E89C File Offset: 0x0001CA9C
	protected override void OnActiveUpdated(bool active)
	{
		base.OnActiveUpdated(active);
		if (InteractiveMachine.AnyMachineActiveUpdated != null)
		{
			InteractiveMachine.AnyMachineActiveUpdated(this);
		}
	}

	// Token: 0x060006A1 RID: 1697 RVA: 0x0001E8B8 File Offset: 0x0001CAB8
	public override void Trigger(bool checkRequirements)
	{
		if (!this.CanInteract() || !this.IsInteractive())
		{
			return;
		}
		AEC.getInstance().sendRequest(new RequestMachineClick(this.ID));
		foreach (ClientTriggerAction clientTriggerAction in this.CTActions)
		{
			clientTriggerAction.Execute();
		}
		if (!string.IsNullOrEmpty(this.SfxTrigger))
		{
			AudioManager.PlaySfx(this.SfxTrigger);
		}
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x0001E948 File Offset: 0x0001CB48
	public void LoadDBData(string jsonActions, string jsonCTActions, string jsonRequirements)
	{
		base.gameObject.SetActive(false);
		this.LoadActions(jsonActions, this.Actions);
		this.LoadCTActions(jsonCTActions, this.CTActions);
		this.LoadRequirements(jsonRequirements);
		base.gameObject.SetActive(true);
	}

	// Token: 0x060006A3 RID: 1699 RVA: 0x0001E984 File Offset: 0x0001CB84
	protected void LoadActions(string jsonActions, List<MachineAction> actionList)
	{
		if (!string.IsNullOrEmpty(jsonActions))
		{
			actionList.Clear();
			try
			{
				foreach (JToken jtoken in JArray.Parse(jsonActions.Replace("Core", "")))
				{
					string a = jtoken["$type"].ToString();
					if (a == "MATriggerMachine")
					{
						MATriggerMachine item = base.gameObject.AddComponent<MATriggerMachine>();
						int.Parse(jtoken["MachineID"].ToString());
						actionList.Add(item);
					}
					if (a == "MASetMachineState")
					{
						MASetMachineState masetMachineState = base.gameObject.AddComponent<MASetMachineState>();
						int targetMachineID = int.Parse(jtoken["MachineID"].ToString());
						masetMachineState.TargetMachineID = targetMachineID;
						actionList.Add(masetMachineState);
					}
					if (a == "MAAdjustScore")
					{
						MAAdjustScore maadjustScore = base.gameObject.AddComponent<MAAdjustScore>();
						maadjustScore.teamID = int.Parse(jtoken["teamID"].ToString());
						maadjustScore.adjustment = int.Parse(jtoken["adjustment"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							maadjustScore.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							maadjustScore.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(maadjustScore);
					}
					else if (a == "MAAdjustCount")
					{
						MAAdjustCount maadjustCount = base.gameObject.AddComponent<MAAdjustCount>();
						maadjustCount.MachineID = int.Parse(jtoken["MachineID"].ToString());
						maadjustCount.Adjustment = int.Parse(jtoken["Adjustment"].ToString());
						if (jtoken["Absolute"] != null)
						{
							bool.TryParse(jtoken["Absolute"].ToString(), out maadjustCount.Absolute);
						}
						if (jtoken["MinDelay"] != null)
						{
							maadjustCount.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							maadjustCount.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(maadjustCount);
					}
					else if (a == "MAAdjustWarMeter")
					{
						MAAdjustWarMeter maadjustWarMeter = base.gameObject.AddComponent<MAAdjustWarMeter>();
						maadjustWarMeter.warID = int.Parse(jtoken["warID"].ToString());
						maadjustWarMeter.adjustment = int.Parse(jtoken["adjustment"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							maadjustWarMeter.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							maadjustWarMeter.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(maadjustWarMeter);
					}
					else if (a == "MACloseInstance maCloseInstance")
					{
						MACloseInstance macloseInstance = base.gameObject.AddComponent<MACloseInstance>();
						macloseInstance.MapID = int.Parse(jtoken["MapID"].ToString());
						macloseInstance.CellID = int.Parse(jtoken["CellID"].ToString());
						macloseInstance.SpawnID = int.Parse(jtoken["SpawnID"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							macloseInstance.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							macloseInstance.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(macloseInstance);
					}
					else if (a == "MACompleteCell")
					{
						MACompleteCell macompleteCell = base.gameObject.AddComponent<MACompleteCell>();
						if (jtoken["MinDelay"] != null)
						{
							macompleteCell.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							macompleteCell.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(macompleteCell);
					}
					else if (a == "MAEquipItem")
					{
						MAEquipItem maequipItem = base.gameObject.AddComponent<MAEquipItem>();
						maequipItem.ItemID = int.Parse(jtoken["ItemID"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							maequipItem.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							maequipItem.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(maequipItem);
					}
					else if (a == "MAExitInstance")
					{
						MAExitInstance maexitInstance = base.gameObject.AddComponent<MAExitInstance>();
						if (jtoken["MinDelay"] != null)
						{
							maexitInstance.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							maexitInstance.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(maexitInstance);
					}
					else if (a == "MAGiveItem maGiveItem")
					{
						MAGiveItem magiveItem = base.gameObject.AddComponent<MAGiveItem>();
						magiveItem.ItemID = int.Parse(jtoken["ItemID"].ToString());
						magiveItem.Quantity = int.Parse(jtoken["Quantity"].ToString());
						magiveItem.AutoEquip = bool.Parse(jtoken["maGiveItem.AutoEquip"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							magiveItem.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							magiveItem.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(magiveItem);
					}
					else if (a == "MANotifyCell")
					{
						MANotifyCell manotifyCell = base.gameObject.AddComponent<MANotifyCell>();
						manotifyCell.Message = jtoken["Message"].ToString();
						manotifyCell.NotificationType = Enum.Parse<GameNotificationType>(jtoken["NotificationType"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							manotifyCell.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							manotifyCell.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(manotifyCell);
					}
					else if (a == "MANotifyTeamCell")
					{
						MANotifyTeamCell manotifyTeamCell = base.gameObject.AddComponent<MANotifyTeamCell>();
						manotifyTeamCell.Message = jtoken["Message"].ToString();
						manotifyTeamCell.NotificationType = Enum.Parse<GameNotificationType>(jtoken["NotificationType"].ToString());
						manotifyTeamCell.teamID = int.Parse(jtoken["maNotifyTeamCell.teamID"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							manotifyTeamCell.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							manotifyTeamCell.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(manotifyTeamCell);
					}
					else if (a == "MANpcNotifyCell")
					{
						NPCSpawn spawn = NPCSpawn.GetSpawn(int.Parse(jtoken["NPCSpawnID"].ToString()));
						if (spawn == null)
						{
							this.SendDBErrorMessage();
						}
						else
						{
							MANpcNotifyCell manpcNotifyCell = base.gameObject.AddComponent<MANpcNotifyCell>();
							manpcNotifyCell.npc = spawn;
							manpcNotifyCell.cellID = int.Parse(jtoken["cellID"].ToString());
							manpcNotifyCell.Message = jtoken["Message"].ToString();
							manpcNotifyCell.NotificationType = Enum.Parse<GameNotificationType>(jtoken["NotificationType"].ToString());
							if (jtoken["MinDelay"] != null)
							{
								manpcNotifyCell.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
							}
							if (jtoken["MaxDelay"] != null)
							{
								manpcNotifyCell.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
							}
							actionList.Add(manpcNotifyCell);
						}
					}
					else if (a == "MAQuestObjective")
					{
						MAQuestObjective maquestObjective = base.gameObject.AddComponent<MAQuestObjective>();
						maquestObjective.QuestID = int.Parse(jtoken["QuestID"].ToString());
						maquestObjective.QOID = int.Parse(jtoken["QOID"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							maquestObjective.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							maquestObjective.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(maquestObjective);
					}
					else if (a == "MAQuestStringSet")
					{
						MAQuestStringSet maquestStringSet = base.gameObject.AddComponent<MAQuestStringSet>();
						maquestStringSet.QSIndex = int.Parse(jtoken["QSIndex"].ToString());
						maquestStringSet.QSValue = int.Parse(jtoken["QSValue"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							maquestStringSet.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							maquestStringSet.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(maquestStringSet);
					}
					else if (a == "MARemoveItem")
					{
						MARemoveItem maremoveItem = base.gameObject.AddComponent<MARemoveItem>();
						maremoveItem.ItemID = int.Parse(jtoken["ItemID"].ToString());
						maremoveItem.Quantity = int.Parse(jtoken["Quantity"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							maremoveItem.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							maremoveItem.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(maremoveItem);
					}
					else if (a == "MASetAreaFlag")
					{
						MASetAreaFlag masetAreaFlag = base.gameObject.AddComponent<MASetAreaFlag>();
						masetAreaFlag.key = jtoken["key"].ToString();
						masetAreaFlag.value = jtoken["value"].ToString();
						if (jtoken["MinDelay"] != null)
						{
							masetAreaFlag.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							masetAreaFlag.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(masetAreaFlag);
					}
					else if (a == "MASetAreaLock")
					{
						MASetAreaLock masetAreaLock = base.gameObject.AddComponent<MASetAreaLock>();
						masetAreaLock.lockState = bool.Parse(jtoken["lockState"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							masetAreaLock.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							masetAreaLock.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(masetAreaLock);
					}
					else if (a == "MASetNPCLevel")
					{
						NPCSpawn spawn2 = NPCSpawn.GetSpawn(int.Parse(jtoken["NPCSpawnID"].ToString()));
						if (spawn2 == null)
						{
							this.SendDBErrorMessage();
						}
						else
						{
							MASetNPCLevel masetNPCLevel = base.gameObject.AddComponent<MASetNPCLevel>();
							masetNPCLevel.NPCSpawn = spawn2;
							masetNPCLevel.level = int.Parse(jtoken["level"].ToString());
							if (jtoken["MinDelay"] != null)
							{
								masetNPCLevel.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
							}
							if (jtoken["MaxDelay"] != null)
							{
								masetNPCLevel.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
							}
							actionList.Add(masetNPCLevel);
						}
					}
					else if (a == "MASetNPCMovementBehavior")
					{
						NPCSpawn spawn3 = NPCSpawn.GetSpawn(int.Parse(jtoken["NPCSpawnID"].ToString()));
						if (spawn3 == null)
						{
							this.SendDBErrorMessage();
						}
						else
						{
							MASetNPCMovementBehavior masetNPCMovementBehavior = base.gameObject.AddComponent<MASetNPCMovementBehavior>();
							masetNPCMovementBehavior.spawn = spawn3;
							masetNPCMovementBehavior.behavior = (NPCMovementBehavior)int.Parse(jtoken["behavior"].ToString());
							if (jtoken["MinDelay"] != null)
							{
								masetNPCMovementBehavior.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
							}
							if (jtoken["MaxDelay"] != null)
							{
								masetNPCMovementBehavior.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
							}
							actionList.Add(masetNPCMovementBehavior);
						}
					}
					else if (a == "MASetNPCPathing")
					{
						NPCSpawn spawn4 = NPCSpawn.GetSpawn(int.Parse(jtoken["NPCSpawnID"].ToString()));
						if (spawn4 == null)
						{
							this.SendDBErrorMessage();
						}
						else
						{
							MASetNPCPathing masetNPCPathing = base.gameObject.AddComponent<MASetNPCPathing>();
							masetNPCPathing.spawn = spawn4;
							masetNPCPathing.pathingActive = bool.Parse(jtoken["pathingActive"].ToString());
							masetNPCPathing.duration = float.Parse(jtoken["duration"].ToString());
							if (jtoken["MinDelay"] != null)
							{
								masetNPCPathing.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
							}
							if (jtoken["MaxDelay"] != null)
							{
								masetNPCPathing.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
							}
							actionList.Add(masetNPCPathing);
						}
					}
					else if (a == "MASetNPCReaction")
					{
						NPCSpawn spawn5 = NPCSpawn.GetSpawn(int.Parse(jtoken["NPCSpawnID"].ToString()));
						if (spawn5 == null)
						{
							this.SendDBErrorMessage();
						}
						else
						{
							MASetNPCReaction masetNPCReaction = base.gameObject.AddComponent<MASetNPCReaction>();
							masetNPCReaction.NPCSpawn = spawn5;
							masetNPCReaction.Reaction = (Entity.Reaction)Enum.Parse(typeof(Entity.Reaction), jtoken["Reaction"].ToString());
							if (jtoken["MinDelay"] != null)
							{
								masetNPCReaction.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
							}
							if (jtoken["MaxDelay"] != null)
							{
								masetNPCReaction.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
							}
							actionList.Add(masetNPCReaction);
						}
					}
					else if (a == "MASetNPCRegeneration")
					{
						NPCSpawn spawn6 = NPCSpawn.GetSpawn(int.Parse(jtoken["NPCSpawnID"].ToString()));
						if (spawn6 == null)
						{
							this.SendDBErrorMessage();
						}
						else
						{
							MASetNPCRegeneration masetNPCRegeneration = base.gameObject.AddComponent<MASetNPCRegeneration>();
							masetNPCRegeneration.NPCSpawn = spawn6;
							masetNPCRegeneration.allowRegeneration = bool.Parse(jtoken["allowRegeneration"].ToString());
							if (jtoken["MinDelay"] != null)
							{
								masetNPCRegeneration.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
							}
							if (jtoken["MaxDelay"] != null)
							{
								masetNPCRegeneration.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
							}
							actionList.Add(masetNPCRegeneration);
						}
					}
					else if (a == "MASetNPCState")
					{
						NPCSpawn spawn7 = NPCSpawn.GetSpawn(int.Parse(jtoken["NPCSpawnID"].ToString()));
						if (spawn7 == null)
						{
							this.SendDBErrorMessage();
						}
						else
						{
							MASetNPCState masetNPCState = base.gameObject.AddComponent<MASetNPCState>();
							masetNPCState.NPCSpawn = spawn7;
							masetNPCState.State = byte.Parse(jtoken["State"].ToString());
							if (jtoken["MinDelay"] != null)
							{
								masetNPCState.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
							}
							if (jtoken["MaxDelay"] != null)
							{
								masetNPCState.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
							}
							actionList.Add(masetNPCState);
						}
					}
					else if (a == "MAAbandonQuestCore")
					{
						MAAbandonQuest maabandonQuest = base.gameObject.AddComponent<MAAbandonQuest>();
						maabandonQuest.questID = int.Parse(jtoken["questID"].ToString());
						actionList.Add(maabandonQuest);
					}
					else if (a == "MASetPlayerSpawn")
					{
						MASetPlayerSpawn masetPlayerSpawn = base.gameObject.AddComponent<MASetPlayerSpawn>();
						masetPlayerSpawn.spawnID = int.Parse(jtoken["spawnID"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							masetPlayerSpawn.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							masetPlayerSpawn.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(masetPlayerSpawn);
					}
					else if (a == "MATeleport")
					{
						MATeleport mateleport = base.gameObject.AddComponent<MATeleport>();
						mateleport.SpawnID = int.Parse(jtoken["SpawnID"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							mateleport.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							mateleport.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(mateleport);
					}
					else if (a == "MATransferCell")
					{
						MATransferCell matransferCell = base.gameObject.AddComponent<MATransferCell>();
						matransferCell.CellID = int.Parse(jtoken["CellID"].ToString());
						matransferCell.SpawnID = int.Parse(jtoken["SpawnID"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							matransferCell.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							matransferCell.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(matransferCell);
					}
					else if (a == "MATransferMap")
					{
						MATransferMap matransferMap = base.gameObject.AddComponent<MATransferMap>();
						matransferMap.MapID = int.Parse(jtoken["MapID"].ToString());
						matransferMap.CellID = int.Parse(jtoken["CellID"].ToString());
						matransferMap.SpawnID = int.Parse(jtoken["SpawnID"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							matransferMap.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							matransferMap.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(matransferMap);
					}
					else if (a == "MATransferTeamToMap")
					{
						MATransferTeamToMap matransferTeamToMap = base.gameObject.AddComponent<MATransferTeamToMap>();
						matransferTeamToMap.MapID = int.Parse(jtoken["MapID"].ToString());
						matransferTeamToMap.CellID = int.Parse(jtoken["CellID"].ToString());
						matransferTeamToMap.SpawnID = int.Parse(jtoken["SpawnID"].ToString());
						matransferTeamToMap.teamID = int.Parse(jtoken["teamID"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							matransferTeamToMap.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							matransferTeamToMap.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(matransferTeamToMap);
					}
					else if (a == "MACastSpell")
					{
						MACastSpell macastSpell = base.gameObject.AddComponent<MACastSpell>();
						macastSpell.SpellId = int.Parse(jtoken["SpellId"].ToString());
						Enum.TryParse<MachineSpellMode>(jtoken["SpellMode"].ToString(), out macastSpell.SpellMode);
						macastSpell.SpellModeValue = int.Parse(jtoken["SpellModeValue"].ToString());
						macastSpell.CastAsLevelMultiplier = float.Parse(jtoken["CastAsLevelMultiplier"].ToString());
						macastSpell.IsAOE = bool.Parse(jtoken["IsAOE"].ToString());
						Enum.TryParse<CombatSolver.MachineTargetType>(jtoken["TargetType"].ToString(), out macastSpell.TargetType);
						if (jtoken["MinDelay"] != null)
						{
							macastSpell.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							macastSpell.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						actionList.Add(macastSpell);
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				Chat.SendAdminMessage("DB Machine Error - Failed to parse Machine Actions for Database Machine ID " + this.MachineID.ToString() + " . Please check admin", "[FF0000]", Chat.FilterType.Notification);
			}
		}
	}

	// Token: 0x060006A4 RID: 1700 RVA: 0x00020038 File Offset: 0x0001E238
	protected void LoadCTActions(string jsonCTActions, List<ClientTriggerAction> ctActionList)
	{
		if (!string.IsNullOrEmpty(jsonCTActions))
		{
			ctActionList.Clear();
			try
			{
				foreach (JToken jtoken in JArray.Parse(jsonCTActions.Replace("Core", "")))
				{
					string a = jtoken["$type"].ToString();
					if (a == "CTASetBadge")
					{
						CTASetBadge ctasetBadge = base.gameObject.AddComponent<CTASetBadge>();
						ctasetBadge.BadgeID = int.Parse(jtoken["BadgeID"].ToString());
						ctasetBadge.Value = bool.Parse(jtoken["Value"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							ctasetBadge.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							ctasetBadge.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						ctActionList.Add(ctasetBadge);
					}
					else if (a == "CTADialogue")
					{
						CTADialogue ctadialogue = base.gameObject.AddComponent<CTADialogue>();
						ctadialogue.ID = int.Parse(jtoken["ID"].ToString());
						ctadialogue.SkipCompleteAction = bool.Parse(jtoken["SkipCompleteAction"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							ctadialogue.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							ctadialogue.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						ctActionList.Add(ctadialogue);
					}
					else if (a == "CTAOpenApop")
					{
						CTAOpenApop ctaopenApop = base.gameObject.AddComponent<CTAOpenApop>();
						ctaopenApop.ApopID = int.Parse(jtoken["ApopID"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							ctaopenApop.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							ctaopenApop.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						ctActionList.Add(ctaopenApop);
					}
					else if (a == "CTATransferMap")
					{
						CTATransferMap ctatransferMap = base.gameObject.AddComponent<CTATransferMap>();
						ctatransferMap.MapID = int.Parse(jtoken["MapID"].ToString());
						ctatransferMap.CellID = int.Parse(jtoken["CellID"].ToString());
						ctatransferMap.SpawnID = int.Parse(jtoken["SpawnID"].ToString());
						ctatransferMap.ShowConfirmation = bool.Parse(jtoken["ShowConfirmation"].ToString());
						if (jtoken["MinDelay"] != null)
						{
							ctatransferMap.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							ctatransferMap.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						ctActionList.Add(ctatransferMap);
					}
					else if (a == "CTACustomize")
					{
						CTACustomize ctacustomize = base.gameObject.AddComponent<CTACustomize>();
						if (jtoken["MinDelay"] != null)
						{
							ctacustomize.MinDelay = float.Parse(jtoken["MinDelay"].ToString());
						}
						if (jtoken["MaxDelay"] != null)
						{
							ctacustomize.MaxDelay = float.Parse(jtoken["MaxDelay"].ToString());
						}
						ctActionList.Add(ctacustomize);
					}
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				Chat.SendAdminMessage("DB Machine Error - Failed to parse CT Actions for Database Machine ID " + this.MachineID.ToString() + " . Please check admin", "[FF0000]", Chat.FilterType.Notification);
			}
		}
	}

	// Token: 0x060006A5 RID: 1701 RVA: 0x00020460 File Offset: 0x0001E660
	protected virtual void LoadRequirements(string jsonRequirements)
	{
		this.Requirements.Clear();
		if (!string.IsNullOrEmpty(jsonRequirements))
		{
			jsonRequirements = jsonRequirements.Replace(">=", "GreaterThanOrEqual");
			jsonRequirements = jsonRequirements.Replace("<=", "LessThanOrEqual");
			jsonRequirements = jsonRequirements.Replace("!=", "NotEqual");
			jsonRequirements = jsonRequirements.Replace("=", "Equal");
			jsonRequirements = jsonRequirements.Replace(">", "GreaterThan");
			jsonRequirements = jsonRequirements.Replace("<", "LessThan");
			try
			{
				List<IARequiredCore> deserializedRequirements = JsonConvert.DeserializeObject<List<IARequiredCore>>(jsonRequirements, InteractiveMachine.RequirementsSerializeSettings);
				this.Requirements = this.CreateRequirementsFromDeserializedRequirements(deserializedRequirements);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				Chat.SendAdminMessage("DB Machine Error - Failed to parse Requirements for Database Machine ID " + this.MachineID.ToString() + " . Please check admin", "[FF0000]", Chat.FilterType.Notification);
			}
		}
	}

	// Token: 0x060006A6 RID: 1702 RVA: 0x00020548 File Offset: 0x0001E748
	private List<InteractionRequirement> CreateRequirementsFromDeserializedRequirements(List<IARequiredCore> deserializedRequirements)
	{
		List<InteractionRequirement> list = new List<InteractionRequirement>();
		foreach (IARequiredCore iarequiredCore in deserializedRequirements)
		{
			IAAndCore iaandCore = iarequiredCore as IAAndCore;
			if (iaandCore != null)
			{
				IAAnd iaand = base.gameObject.AddComponent<IAAnd>();
				iaand.Requirements = this.CreateRequirementsFromDeserializedRequirements(iaandCore.Requirements);
				iaand.Not = iaandCore.Not;
				list.Add(iaand);
			}
			else if (iarequiredCore is IAAllMonstersClearedCore)
			{
				list.Add(base.gameObject.AddComponent<IAAllMonstersCleared>());
			}
			else if (iarequiredCore is IAMatchStateRequiredCore)
			{
				list.Add(base.gameObject.AddComponent<IAMatchStateRequired>());
			}
			else
			{
				IAAreaFlagRequiredCore iaareaFlagRequiredCore = iarequiredCore as IAAreaFlagRequiredCore;
				if (iaareaFlagRequiredCore != null)
				{
					IAAreaFlagRequired iaareaFlagRequired = base.gameObject.AddComponent<IAAreaFlagRequired>();
					iaareaFlagRequired.key = iaareaFlagRequiredCore.key;
					iaareaFlagRequired.value = iaareaFlagRequiredCore.value;
					list.Add(iaareaFlagRequired);
				}
				else
				{
					IABagSlotRequiredCore iabagSlotRequiredCore = iarequiredCore as IABagSlotRequiredCore;
					if (iabagSlotRequiredCore != null)
					{
						IABagSlotRequired iabagSlotRequired = base.gameObject.AddComponent<IABagSlotRequired>();
						iabagSlotRequired.Quantity = iabagSlotRequiredCore.Quantity;
						iabagSlotRequired.Comparison = iabagSlotRequiredCore.Comparison;
						list.Add(iabagSlotRequired);
					}
					else
					{
						IABitFlagRequiredCore iabitFlagRequiredCore = iarequiredCore as IABitFlagRequiredCore;
						if (iabitFlagRequiredCore != null)
						{
							IABitFlagRequired iabitFlagRequired = base.gameObject.AddComponent<IABitFlagRequired>();
							iabitFlagRequired.BitFlagName = iabitFlagRequiredCore.BitFlagName;
							iabitFlagRequired.BitFlagIndex = iabitFlagRequiredCore.BitFlagIndex;
							list.Add(iabitFlagRequired);
						}
						else
						{
							IABitFlagValueRequiredCore iabitFlagValueRequiredCore = iarequiredCore as IABitFlagValueRequiredCore;
							if (iabitFlagValueRequiredCore != null)
							{
								IABitFlagValueRequired iabitFlagValueRequired = base.gameObject.AddComponent<IABitFlagValueRequired>();
								iabitFlagValueRequired.BitFlagName = iabitFlagValueRequiredCore.BitFlagName;
								iabitFlagValueRequired.BitFlagIndex = iabitFlagValueRequiredCore.BitFlagIndex;
								iabitFlagValueRequired.Value = iabitFlagValueRequiredCore.Value;
								list.Add(iabitFlagValueRequired);
							}
							else
							{
								IAClassEquippedRequiredCore iaclassEquippedRequiredCore = iarequiredCore as IAClassEquippedRequiredCore;
								if (iaclassEquippedRequiredCore != null)
								{
									IAClassEquippedRequired iaclassEquippedRequired = base.gameObject.AddComponent<IAClassEquippedRequired>();
									iaclassEquippedRequired.ClassID = iaclassEquippedRequiredCore.ClassID;
									iaclassEquippedRequired.Not = iaclassEquippedRequiredCore.Not;
									list.Add(iaclassEquippedRequired);
								}
								else
								{
									IADistanceRequiredCore iadistanceRequiredCore = iarequiredCore as IADistanceRequiredCore;
									if (iadistanceRequiredCore != null)
									{
										IADistanceRequired iadistanceRequired = base.gameObject.AddComponent<IADistanceRequired>();
										iadistanceRequired.Distance = iadistanceRequiredCore.Distance;
										list.Add(iadistanceRequired);
									}
									else
									{
										IAEffectRequiredCore iaeffectRequiredCore = iarequiredCore as IAEffectRequiredCore;
										if (iaeffectRequiredCore != null)
										{
											IAEffectRequired iaeffectRequired = base.gameObject.AddComponent<IAEffectRequired>();
											iaeffectRequired.EffectIDs = iaeffectRequiredCore.EffectIDs;
											iaeffectRequired.Not = iaeffectRequiredCore.Not;
											list.Add(iaeffectRequired);
										}
										else
										{
											IAItemEquippedRequiredCore iaitemEquippedRequiredCore = iarequiredCore as IAItemEquippedRequiredCore;
											if (iaitemEquippedRequiredCore != null)
											{
												IAItemEquippedRequired iaitemEquippedRequired = base.gameObject.AddComponent<IAItemEquippedRequired>();
												iaitemEquippedRequired.ItemID = iaitemEquippedRequiredCore.ItemID;
												iaitemEquippedRequired.Not = iaitemEquippedRequiredCore.Not;
												list.Add(iaitemEquippedRequired);
											}
											else
											{
												IAItemRequiredCore iaitemRequiredCore = iarequiredCore as IAItemRequiredCore;
												if (iaitemRequiredCore != null)
												{
													IAItemRequired iaitemRequired = base.gameObject.AddComponent<IAItemRequired>();
													iaitemRequired.ItemID = iaitemRequiredCore.ItemID;
													iaitemRequired.Quantity = iaitemRequiredCore.Quantity;
													iaitemRequired.Comparison = iaitemRequiredCore.Comparison;
													list.Add(iaitemRequired);
												}
												else
												{
													IALevelRequiredCore ialevelRequiredCore = iarequiredCore as IALevelRequiredCore;
													if (ialevelRequiredCore != null)
													{
														IALevelRequired ialevelRequired = base.gameObject.AddComponent<IALevelRequired>();
														ialevelRequired.Level = ialevelRequiredCore.Level;
														ialevelRequired.Comparison = ialevelRequiredCore.Comparison;
														list.Add(ialevelRequired);
													}
													else
													{
														IAMapRequiredCore iamapRequiredCore = iarequiredCore as IAMapRequiredCore;
														if (iamapRequiredCore != null)
														{
															IAMapRequired iamapRequired = base.gameObject.AddComponent<IAMapRequired>();
															iamapRequired.MapID = iamapRequiredCore.MapID;
															list.Add(iamapRequired);
														}
														else
														{
															IANotCore ianotCore = iarequiredCore as IANotCore;
															if (ianotCore != null)
															{
																IANot ianot = base.gameObject.AddComponent<IANot>();
																ianot.Requirements = this.CreateRequirementsFromDeserializedRequirements(ianotCore.Requirements);
																list.Add(ianot);
															}
															else
															{
																IANPCAggroRequiredCore ianpcaggroRequiredCore = iarequiredCore as IANPCAggroRequiredCore;
																if (ianpcaggroRequiredCore != null)
																{
																	NPCSpawn spawn = NPCSpawn.GetSpawn(ianpcaggroRequiredCore.NPCSpawnID);
																	if (spawn == null)
																	{
																		this.SendDBErrorMessage();
																	}
																	else
																	{
																		IANPCAggroRequired ianpcaggroRequired = base.gameObject.AddComponent<IANPCAggroRequired>();
																		ianpcaggroRequired.Spawn = spawn;
																		ianpcaggroRequired.HasAggro = ianpcaggroRequiredCore.HasAggro;
																		list.Add(ianpcaggroRequired);
																	}
																}
																else
																{
																	IANPCEffectRequiredCore ianpceffectRequiredCore = iarequiredCore as IANPCEffectRequiredCore;
																	if (ianpceffectRequiredCore != null)
																	{
																		NPCSpawn spawn2 = NPCSpawn.GetSpawn(ianpceffectRequiredCore.NPCSpawnID);
																		if (spawn2 == null)
																		{
																			this.SendDBErrorMessage();
																		}
																		else
																		{
																			IANPCEffectRequired ianpceffectRequired = base.gameObject.AddComponent<IANPCEffectRequired>();
																			ianpceffectRequired.spawn = spawn2;
																			ianpceffectRequired.effectID = ianpceffectRequiredCore.effectID;
																			ianpceffectRequired.hasEffect = ianpceffectRequiredCore.hasEffect;
																			list.Add(ianpceffectRequired);
																		}
																	}
																	else
																	{
																		IANPCHealthPercentRequiredCore ianpchealthPercentRequiredCore = iarequiredCore as IANPCHealthPercentRequiredCore;
																		if (ianpchealthPercentRequiredCore != null)
																		{
																			NPCSpawn spawn3 = NPCSpawn.GetSpawn(ianpchealthPercentRequiredCore.NPCSpawnID);
																			if (spawn3 == null)
																			{
																				this.SendDBErrorMessage();
																			}
																			else
																			{
																				IANPCHealthPercentRequired ianpchealthPercentRequired = base.gameObject.AddComponent<IANPCHealthPercentRequired>();
																				ianpchealthPercentRequired.spawn = spawn3;
																				ianpchealthPercentRequired.ComparisonType = ianpchealthPercentRequiredCore.ComparisonType;
																				ianpchealthPercentRequired.percent = ianpchealthPercentRequiredCore.percent;
																				list.Add(ianpchealthPercentRequired);
																			}
																		}
																		else
																		{
																			IANPCReactionRequiredCore ianpcreactionRequiredCore = iarequiredCore as IANPCReactionRequiredCore;
																			if (ianpcreactionRequiredCore != null)
																			{
																				NPCSpawn spawn4 = NPCSpawn.GetSpawn(ianpcreactionRequiredCore.NPCSpawnID);
																				if (spawn4 == null)
																				{
																					this.SendDBErrorMessage();
																				}
																				else
																				{
																					IANPCReactionRequired ianpcreactionRequired = base.gameObject.AddComponent<IANPCReactionRequired>();
																					ianpcreactionRequired.spawn = spawn4;
																					ianpcreactionRequired.reaction = ianpcreactionRequiredCore.reaction;
																					list.Add(ianpcreactionRequired);
																				}
																			}
																			else
																			{
																				IANPCStateRequiredCore ianpcstateRequiredCore = iarequiredCore as IANPCStateRequiredCore;
																				if (ianpcstateRequiredCore != null)
																				{
																					NPCSpawn spawn5 = NPCSpawn.GetSpawn(ianpcstateRequiredCore.NPCSpawnID);
																					if (spawn5 == null)
																					{
																						this.SendDBErrorMessage();
																					}
																					else
																					{
																						IANPCStateRequired ianpcstateRequired = base.gameObject.AddComponent<IANPCStateRequired>();
																						ianpcstateRequired.Spawn = spawn5;
																						ianpcstateRequired.NPCSpawnID = ianpcstateRequiredCore.NPCSpawnID;
																						ianpcstateRequired.State = ianpcstateRequiredCore.State;
																						list.Add(ianpcstateRequired);
																					}
																				}
																				else
																				{
																					IAStateOnMultipleNPCsRequiredCore iastateOnMultipleNPCsRequiredCore = iarequiredCore as IAStateOnMultipleNPCsRequiredCore;
																					if (iastateOnMultipleNPCsRequiredCore != null)
																					{
																						IAStateOnMultipleNPCsRequired iastateOnMultipleNPCsRequired = base.gameObject.AddComponent<IAStateOnMultipleNPCsRequired>();
																						iastateOnMultipleNPCsRequired.NPCSpawnIDs = iastateOnMultipleNPCsRequiredCore.NPCSpawnIDs;
																						iastateOnMultipleNPCsRequired.Spawns = new NPCSpawn[iastateOnMultipleNPCsRequired.NPCSpawnIDs.Length];
																						for (int i = 0; i < iastateOnMultipleNPCsRequired.NPCSpawnIDs.Length; i++)
																						{
																							NPCSpawn spawn6 = NPCSpawn.GetSpawn(iastateOnMultipleNPCsRequired.NPCSpawnIDs[i]);
																							if (spawn6 == null)
																							{
																								this.SendDBErrorMessage();
																							}
																							else
																							{
																								iastateOnMultipleNPCsRequired.Spawns[i] = spawn6;
																							}
																						}
																						iastateOnMultipleNPCsRequired.State = iastateOnMultipleNPCsRequiredCore.State;
																						list.Add(iastateOnMultipleNPCsRequired);
																					}
																					else
																					{
																						IAOrCore iaorCore = iarequiredCore as IAOrCore;
																						if (iaorCore != null)
																						{
																							IAOr iaor = base.gameObject.AddComponent<IAOr>();
																							iaor.Requirements = this.CreateRequirementsFromDeserializedRequirements(iaorCore.Requirements);
																							iaor.Not = iaorCore.Not;
																							list.Add(iaor);
																						}
																						else
																						{
																							IAPlayerCountRequiredCore iaplayerCountRequiredCore = iarequiredCore as IAPlayerCountRequiredCore;
																							if (iaplayerCountRequiredCore != null)
																							{
																								IAPlayerCountRequired iaplayerCountRequired = base.gameObject.AddComponent<IAPlayerCountRequired>();
																								iaplayerCountRequired.TargetCount = iaplayerCountRequiredCore.TargetCount;
																								iaplayerCountRequired.Comparison = iaplayerCountRequiredCore.Comparison;
																								list.Add(iaplayerCountRequired);
																							}
																							else
																							{
																								IAQuestCompletedCore iaquestCompletedCore = iarequiredCore as IAQuestCompletedCore;
																								if (iaquestCompletedCore != null)
																								{
																									IAQuestCompleted iaquestCompleted = base.gameObject.AddComponent<IAQuestCompleted>();
																									iaquestCompleted.QuestID = iaquestCompletedCore.QuestID;
																									iaquestCompleted.Not = iaquestCompletedCore.Not;
																									list.Add(iaquestCompleted);
																								}
																								else
																								{
																									IAQuestObjectiveCompletedCore iaquestObjectiveCompletedCore = iarequiredCore as IAQuestObjectiveCompletedCore;
																									if (iaquestObjectiveCompletedCore != null)
																									{
																										IAQuestObjectiveCompleted iaquestObjectiveCompleted = base.gameObject.AddComponent<IAQuestObjectiveCompleted>();
																										iaquestObjectiveCompleted.QuestID = iaquestObjectiveCompletedCore.QuestID;
																										iaquestObjectiveCompleted.QOID = iaquestObjectiveCompletedCore.QOID;
																										iaquestObjectiveCompleted.Not = iaquestObjectiveCompletedCore.Not;
																										list.Add(iaquestObjectiveCompleted);
																									}
																									else
																									{
																										IAQuestObjectiveRequiredCore iaquestObjectiveRequiredCore = iarequiredCore as IAQuestObjectiveRequiredCore;
																										if (iaquestObjectiveRequiredCore != null)
																										{
																											IAQuestObjectiveRequired iaquestObjectiveRequired = base.gameObject.AddComponent<IAQuestObjectiveRequired>();
																											iaquestObjectiveRequired.QuestID = iaquestObjectiveRequiredCore.QuestID;
																											iaquestObjectiveRequired.QOID = iaquestObjectiveRequiredCore.QOID;
																											iaquestObjectiveRequired.Not = iaquestObjectiveRequiredCore.Not;
																											list.Add(iaquestObjectiveRequired);
																										}
																										else
																										{
																											IAQuestRequiredCore iaquestRequiredCore = iarequiredCore as IAQuestRequiredCore;
																											if (iaquestRequiredCore != null)
																											{
																												IAQuestRequired iaquestRequired = base.gameObject.AddComponent<IAQuestRequired>();
																												iaquestRequired.QuestID = iaquestRequiredCore.QuestID;
																												iaquestRequired.Not = iaquestRequiredCore.Not;
																												list.Add(iaquestRequired);
																											}
																											else
																											{
																												IAQuestStringRequiredCore iaquestStringRequiredCore = iarequiredCore as IAQuestStringRequiredCore;
																												if (iaquestStringRequiredCore != null)
																												{
																													IAQuestStringRequired iaquestStringRequired = base.gameObject.AddComponent<IAQuestStringRequired>();
																													iaquestStringRequired.QSIndex = iaquestStringRequiredCore.QSIndex;
																													iaquestStringRequired.QSValue = iaquestStringRequiredCore.QSValue;
																													iaquestStringRequired.Comparison = iaquestStringRequiredCore.Comparison;
																													list.Add(iaquestStringRequired);
																												}
																												else
																												{
																													IASessionDataRequiredCore iasessionDataRequiredCore = iarequiredCore as IASessionDataRequiredCore;
																													if (iasessionDataRequiredCore != null)
																													{
																														IASessionDataRequired iasessionDataRequired = base.gameObject.AddComponent<IASessionDataRequired>();
																														iasessionDataRequired.Key = iasessionDataRequiredCore.Key;
																														iasessionDataRequired.Value = iasessionDataRequiredCore.Value;
																														list.Add(iasessionDataRequired);
																													}
																													else
																													{
																														IATargetScoreRequiredCore iatargetScoreRequiredCore = iarequiredCore as IATargetScoreRequiredCore;
																														if (iatargetScoreRequiredCore != null)
																														{
																															IATargetScoreRequired iatargetScoreRequired = base.gameObject.AddComponent<IATargetScoreRequired>();
																															iatargetScoreRequired.teamID = iatargetScoreRequiredCore.teamID;
																															iatargetScoreRequired.targetScore = iatargetScoreRequiredCore.targetScore;
																															list.Add(iatargetScoreRequired);
																														}
																														else
																														{
																															IATradeSkillLevelRequiredCore iatradeSkillLevelRequiredCore = iarequiredCore as IATradeSkillLevelRequiredCore;
																															if (iatradeSkillLevelRequiredCore != null)
																															{
																																IATradeSkillLevelRequired iatradeSkillLevelRequired = base.gameObject.AddComponent<IATradeSkillLevelRequired>();
																																iatradeSkillLevelRequired.level = iatradeSkillLevelRequiredCore.level;
																																iatradeSkillLevelRequired.tradeSkillType = iatradeSkillLevelRequiredCore.tradeSkillType;
																																iatradeSkillLevelRequired.comparison = iatradeSkillLevelRequiredCore.comparison;
																																list.Add(iatradeSkillLevelRequired);
																															}
																															else
																															{
																																IAWarProgressRequiredCore iawarProgressRequiredCore = iarequiredCore as IAWarProgressRequiredCore;
																																if (iawarProgressRequiredCore != null)
																																{
																																	IAWarProgressRequired iawarProgressRequired = base.gameObject.AddComponent<IAWarProgressRequired>();
																																	iawarProgressRequired.WarID = iawarProgressRequiredCore.WarID;
																																	iawarProgressRequired.WarProgress = iawarProgressRequiredCore.WarProgress;
																																	iawarProgressRequired.Comparison = iawarProgressRequiredCore.Comparison;
																																	list.Add(iawarProgressRequired);
																																}
																																else
																																{
																																	IAMachineStateRequiredCore iamachineStateRequiredCore = iarequiredCore as IAMachineStateRequiredCore;
																																	if (iamachineStateRequiredCore != null)
																																	{
																																		IAMachineStateRequired iamachineStateRequired = base.gameObject.AddComponent<IAMachineStateRequired>();
																																		iamachineStateRequired.State = iamachineStateRequiredCore.State;
																																		iamachineStateRequired.MachineID = iamachineStateRequiredCore.MachineID;
																																		list.Add(iamachineStateRequired);
																																	}
																																	else
																																	{
																																		IASpawnInteractRequiredCore iaspawnInteractRequiredCore = iarequiredCore as IASpawnInteractRequiredCore;
																																		if (iaspawnInteractRequiredCore != null)
																																		{
																																			IASpawnInteractRequired iaspawnInteractRequired = base.gameObject.AddComponent<IASpawnInteractRequired>();
																																			iaspawnInteractRequired.SpawnID = iaspawnInteractRequiredCore.SpawnID;
																																			iaspawnInteractRequired.Not = iaspawnInteractRequiredCore.Not;
																																			list.Add(iaspawnInteractRequired);
																																		}
																																	}
																																}
																															}
																														}
																													}
																												}
																											}
																										}
																									}
																								}
																							}
																						}
																					}
																				}
																			}
																		}
																	}
																}
															}
														}
													}
												}
											}
										}
									}
								}
							}
						}
					}
				}
			}
		}
		return list;
	}

	// Token: 0x060006A7 RID: 1703 RVA: 0x00020F80 File Offset: 0x0001F180
	private void SendDBErrorMessage()
	{
		if (AccessLevels.CanReceiveErrorMessages(Entities.Instance.me))
		{
			Chat.SendAdminMessage("NPC Spawn ID not found for requirement/action on Machine ID# " + this.MachineID.ToString() + ".", "[FF0000]", Chat.FilterType.Notification);
		}
	}

	// Token: 0x04000569 RID: 1385
	private static JsonSerializerSettings RequirementsSerializeSettings = new JsonSerializerSettings
	{
		TypeNameHandling = TypeNameHandling.Auto,
		Binder = new AddCoreToApproriateTypes()
	};

	// Token: 0x0400056A RID: 1386
	public List<MachineAction> Actions = new List<MachineAction>();

	// Token: 0x0400056B RID: 1387
	public List<ClientTriggerAction> CTActions = new List<ClientTriggerAction>();

	// Token: 0x0400056C RID: 1388
	public bool useDatabaseRecord;

	// Token: 0x0400056D RID: 1389
	public int databaseID;
}
