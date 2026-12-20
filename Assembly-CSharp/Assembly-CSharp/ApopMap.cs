using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using StatCurves;
using UnityEngine;

// Token: 0x020001B5 RID: 437
public static class ApopMap
{
	// Token: 0x1400000D RID: 13
	// (add) Token: 0x06000743 RID: 1859 RVA: 0x00023598 File Offset: 0x00021798
	// (remove) Token: 0x06000744 RID: 1860 RVA: 0x000235CC File Offset: 0x000217CC
	public static event Action Cleared;

	// Token: 0x06000745 RID: 1861 RVA: 0x00023600 File Offset: 0x00021800
	public static IEnumerable<NPCIA> GetAllApops()
	{
		return from kvp in ApopMap.npcias
		where kvp.Value != null
		select kvp.Value;
	}

	// Token: 0x06000746 RID: 1862 RVA: 0x0002365A File Offset: 0x0002185A
	public static NPCIA GetApop(int id)
	{
		if (!ApopMap.npcias.ContainsKey(id))
		{
			return null;
		}
		if (ApopMap.npcias[id] == null)
		{
			ApopMap.npcias.Remove(id);
			return null;
		}
		return ApopMap.npcias[id];
	}

	// Token: 0x06000747 RID: 1863 RVA: 0x00023694 File Offset: 0x00021894
	public static void AddApop(int id, int parentID, NPCIA npcia)
	{
		if (ApopMap.npcias.ContainsKey(id))
		{
			return;
		}
		List<NPCIA> collection;
		if (ApopMap.waitingForParent.TryGetValue(id, out collection))
		{
			npcia.children.AddRange(collection);
			ApopMap.waitingForParent.Remove(id);
		}
		if (parentID >= 0)
		{
			NPCIA apop = ApopMap.GetApop(parentID);
			if (apop == null)
			{
				List<NPCIA> list;
				if (ApopMap.waitingForParent.TryGetValue(parentID, out list))
				{
					if (!list.Contains(npcia))
					{
						list.Add(npcia);
					}
				}
				else
				{
					List<NPCIA> list2 = new List<NPCIA>();
					list2.Add(npcia);
					ApopMap.waitingForParent.Add(parentID, list2);
				}
			}
			else
			{
				apop.children.Add(npcia);
			}
		}
		ApopMap.npcias.Add(id, npcia);
	}

	// Token: 0x06000748 RID: 1864 RVA: 0x00023738 File Offset: 0x00021938
	public static void ClearApops(bool destroyNews = false)
	{
		ApopMap.npcias.Clear();
		ApopMap.waitingForParent.Clear();
		Action cleared = ApopMap.Cleared;
		if (cleared == null)
		{
			return;
		}
		cleared();
	}

	// Token: 0x06000749 RID: 1865 RVA: 0x00023760 File Offset: 0x00021960
	public static List<NPCIA> BuildApops(List<ApopData> datas)
	{
		List<NPCIA> list = new List<NPCIA>();
		if (datas.Count < 1)
		{
			return list;
		}
		foreach (ApopData apopData in datas)
		{
			if (ApopMap.GetApop(apopData.ID) == null)
			{
				if (apopData.Type == 2)
				{
					NPCIATalk npciatalk = new NPCIATalk();
					npciatalk.Title = apopData.NpcName;
					npciatalk.Subtitle = apopData.NpcTitle;
					npciatalk.SortingOrder = apopData.SortingOrder;
					npciatalk.icon = apopData.Icon;
					npciatalk.Label = apopData.Label;
					npciatalk.Text = apopData.Action;
					npciatalk.IsAutoTrigger = apopData.IsAutoTrigger;
					npciatalk.ImageUrl = apopData.ImageUrl;
					npciatalk.DontHideWhenLocked = apopData.DontHideWhenLocked;
					npciatalk.RequirementsText = apopData.RequirementsText;
					npciatalk.ID = apopData.ID;
					npciatalk.sagaID = apopData.sagaID;
					npciatalk.ImageTitle = apopData.ImageTitle;
					npciatalk.ImageDesc = apopData.ImageDescription;
					npciatalk.bStaff = apopData.bStaff;
					npciatalk.DateStart = apopData.DateStart;
					npciatalk.DateEnd = apopData.DateEnd;
					npciatalk.StrMeta = apopData.StrMeta;
					if (apopData.ParentID < 0 && ApopMap.ShowApop(apopData))
					{
						list.Add(npciatalk);
					}
					ApopMap.AddRequirements(npciatalk, apopData.Requirements);
					ApopMap.AddApop(apopData.ID, apopData.ParentID, npciatalk);
				}
				else if (apopData.Type == 1)
				{
					NPCIAAction npciaaction = new NPCIAAction();
					npciaaction.Title = apopData.NpcName;
					npciaaction.Subtitle = apopData.NpcTitle;
					npciaaction.SortingOrder = apopData.SortingOrder;
					npciaaction.icon = apopData.Icon;
					npciaaction.Label = apopData.Label;
					npciaaction.IsAutoTrigger = apopData.IsAutoTrigger;
					npciaaction.ImageUrl = apopData.ImageUrl;
					npciaaction.DontHideWhenLocked = apopData.DontHideWhenLocked;
					npciaaction.RequirementsText = apopData.RequirementsText;
					npciaaction.sagaID = apopData.sagaID;
					npciaaction.ImageTitle = apopData.ImageTitle;
					npciaaction.ImageDesc = apopData.ImageDescription;
					npciaaction.ID = apopData.ID;
					npciaaction.bStaff = apopData.bStaff;
					npciaaction.StrMeta = apopData.StrMeta;
					if (apopData.ParentID < 0 && ApopMap.ShowApop(apopData))
					{
						list.Add(npciaaction);
					}
					ApopMap.AddRequirements(npciaaction, apopData.Requirements);
					ApopMap.AddAction(npciaaction, apopData.Action);
					ApopMap.AddApop(apopData.ID, apopData.ParentID, npciaaction);
				}
			}
		}
		foreach (NPCIA npcia in list)
		{
			ApopMap.SortChildrenRecursive(npcia);
			npcia.InitializeSelfAndChildren();
		}
		foreach (KeyValuePair<int, List<NPCIA>> keyValuePair in ApopMap.waitingForParent)
		{
			foreach (NPCIA npcia2 in keyValuePair.Value)
			{
				list.Add(npcia2);
				ApopMap.SortChildrenRecursive(npcia2);
				npcia2.InitializeSelfAndChildren();
			}
		}
		return list;
	}

	// Token: 0x0600074A RID: 1866 RVA: 0x00023B14 File Offset: 0x00021D14
	private static bool ShowApop(ApopData data)
	{
		return !data.bStaff || (data.bStaff && Session.MyPlayerData.AccessLevel >= 100 && Main.Environment == global::Environment.Content);
	}

	// Token: 0x0600074B RID: 1867 RVA: 0x00023B40 File Offset: 0x00021D40
	private static void SortChildrenRecursive(NPCIA rootApops)
	{
		rootApops.children = (from x in rootApops.children
		orderby x.SortingOrder
		select x).ToList<NPCIA>();
		foreach (NPCIA rootApops2 in rootApops.children)
		{
			ApopMap.SortChildrenRecursive(rootApops2);
		}
	}

	// Token: 0x0600074C RID: 1868 RVA: 0x00023BC8 File Offset: 0x00021DC8
	private static void AddRequirements(NPCIA npcia, string requirements)
	{
		ApopMap.AddRequirements(npcia.Requirements, requirements, "NPCIA ID " + npcia.ID.ToString());
	}

	// Token: 0x0600074D RID: 1869 RVA: 0x00023BEC File Offset: 0x00021DEC
	public static List<IARequiredCore> ParseRequirements(string requirements, string owner)
	{
		List<IARequiredCore> list = new List<IARequiredCore>();
		if (!string.IsNullOrEmpty(requirements))
		{
			ApopMap.AddRequirements(list, requirements, owner);
		}
		return list;
	}

	// Token: 0x0600074E RID: 1870 RVA: 0x00023C10 File Offset: 0x00021E10
	private static void AddRequirements(List<IARequiredCore> target, string requirements, string owner)
	{
		requirements = Regex.Replace(requirements, "\\s+", "");
		if (string.IsNullOrEmpty(requirements))
		{
			return;
		}
		foreach (string text in requirements.Split('|', StringSplitOptions.None))
		{
			try
			{
				string[] array2 = text.Split('/', StringSplitOptions.None);
				string text2 = array2[0];
				uint num = <PrivateImplementationDetails>.ComputeStringHash(text2);
				if (num <= 2639157379U)
				{
					if (num <= 1048016269U)
					{
						if (num <= 117362506U)
						{
							if (num != 85639793U)
							{
								if (num == 117362506U)
								{
									if (text2 == "IAMapRequired")
									{
										IAMapRequiredCore iamapRequiredCore = new IAMapRequiredCore();
										int.TryParse(array2[1], out iamapRequiredCore.MapID);
										target.Add(iamapRequiredCore);
									}
								}
							}
							else if (text2 == "IAItemRequired")
							{
								IAItemRequiredCore iaitemRequiredCore = new IAItemRequiredCore();
								int.TryParse(array2[1], out iaitemRequiredCore.ItemID);
								int.TryParse(array2[2], out iaitemRequiredCore.Quantity);
								iaitemRequiredCore.Comparison = Util.GetComparison(array2[3]);
								target.Add(iaitemRequiredCore);
							}
						}
						else if (num != 232590528U)
						{
							if (num == 1048016269U)
							{
								if (text2 == "IABitFlagRequired")
								{
									IABitFlagRequiredCore iabitFlagRequiredCore = new IABitFlagRequiredCore();
									iabitFlagRequiredCore.BitFlagName = array2[1];
									byte.TryParse(array2[2], out iabitFlagRequiredCore.BitFlagIndex);
									target.Add(iabitFlagRequiredCore);
								}
							}
						}
						else if (text2 == "IAItemEquippedRequired")
						{
							IAItemEquippedRequiredCore iaitemEquippedRequiredCore = new IAItemEquippedRequiredCore();
							int.TryParse(array2[1], out iaitemEquippedRequiredCore.ItemID);
							bool.TryParse(array2[2], out iaitemEquippedRequiredCore.Not);
							target.Add(iaitemEquippedRequiredCore);
						}
					}
					else if (num <= 1910570213U)
					{
						if (num != 1132177544U)
						{
							if (num == 1910570213U)
							{
								if (text2 == "IASpawnInteractRequired")
								{
									IASpawnInteractRequiredCore iaspawnInteractRequiredCore = new IASpawnInteractRequiredCore();
									int.TryParse(array2[1], out iaspawnInteractRequiredCore.SpawnID);
									bool.TryParse(array2[2], out iaspawnInteractRequiredCore.Not);
									target.Add(iaspawnInteractRequiredCore);
								}
							}
						}
						else if (text2 == "IABitFlagValueRequired")
						{
							IABitFlagValueRequiredCore iabitFlagValueRequiredCore = new IABitFlagValueRequiredCore();
							iabitFlagValueRequiredCore.BitFlagName = array2[1];
							byte.TryParse(array2[2], out iabitFlagValueRequiredCore.BitFlagIndex);
							int num2;
							int.TryParse(array2[3], out num2);
							iabitFlagValueRequiredCore.Value = (num2 != 0);
							target.Add(iabitFlagValueRequiredCore);
						}
					}
					else if (num != 2099546229U)
					{
						if (num != 2241122860U)
						{
							if (num == 2639157379U)
							{
								if (text2 == "IAQuestObjectiveRequired")
								{
									IAQuestObjectiveRequiredCore iaquestObjectiveRequiredCore = new IAQuestObjectiveRequiredCore();
									int.TryParse(array2[1], out iaquestObjectiveRequiredCore.QuestID);
									int.TryParse(array2[2], out iaquestObjectiveRequiredCore.QOID);
									bool.TryParse(array2[3], out iaquestObjectiveRequiredCore.Not);
									target.Add(iaquestObjectiveRequiredCore);
								}
							}
						}
						else if (text2 == "IAMachineStateRequired")
						{
							int id = int.Parse(array2[1]);
							BaseMachine machineByID = BaseMachine.GetMachineByID(id);
							if (machineByID == null)
							{
								Chat.Notify("Error: Machine with ID " + id.ToString() + " was not found in the map - Fix in Admin for " + owner, "[FFB71C]", Chat.FilterType.Notification);
							}
							else
							{
								IAMachineStateRequiredCore iamachineStateRequiredCore = new IAMachineStateRequiredCore();
								iamachineStateRequiredCore.SetMachine(machineByID);
								byte.TryParse(array2[2], out iamachineStateRequiredCore.State);
								target.Add(iamachineStateRequiredCore);
							}
						}
					}
					else if (text2 == "IAClassEquippedRequired")
					{
						IAClassEquippedRequiredCore iaclassEquippedRequiredCore = new IAClassEquippedRequiredCore();
						int.TryParse(array2[1], out iaclassEquippedRequiredCore.ClassID);
						bool.TryParse(array2[2], out iaclassEquippedRequiredCore.Not);
						target.Add(iaclassEquippedRequiredCore);
					}
				}
				else if (num <= 3226850505U)
				{
					if (num <= 2814334373U)
					{
						if (num != 2781027166U)
						{
							if (num == 2814334373U)
							{
								if (text2 == "IAUserRequired")
								{
									IAUserRequiredCore iauserRequiredCore = new IAUserRequiredCore();
									int.TryParse(array2[1], out iauserRequiredCore.UserID);
									target.Add(iauserRequiredCore);
								}
							}
						}
						else if (text2 == "IANPCStateRequired")
						{
							IANPCStateRequiredCore ianpcstateRequiredCore = null;
							NPCSpawn[] array3 = UnityEngine.Object.FindObjectsOfType<NPCSpawn>();
							int num3;
							int.TryParse(array2[1], out num3);
							foreach (NPCSpawn npcspawn in array3)
							{
								if (npcspawn.ID == num3)
								{
									ianpcstateRequiredCore = new IANPCStateRequiredCore();
									ianpcstateRequiredCore.SetSpawn(npcspawn);
									break;
								}
							}
							byte.TryParse(array2[2], out ianpcstateRequiredCore.State);
							target.Add(ianpcstateRequiredCore);
						}
					}
					else if (num != 2953798835U)
					{
						if (num != 3110607759U)
						{
							if (num == 3226850505U)
							{
								if (text2 == "IANPCInteractRequired")
								{
									IANPCInteractRequiredCore ianpcinteractRequiredCore = new IANPCInteractRequiredCore();
									int.TryParse(array2[1], out ianpcinteractRequiredCore.NPCID);
									bool.TryParse(array2[2], out ianpcinteractRequiredCore.Not);
									target.Add(ianpcinteractRequiredCore);
								}
							}
						}
						else if (text2 == "IAQuestObjectiveCompleted")
						{
							IAQuestObjectiveCompletedCore iaquestObjectiveCompletedCore = new IAQuestObjectiveCompletedCore();
							int.TryParse(array2[1], out iaquestObjectiveCompletedCore.QuestID);
							int.TryParse(array2[2], out iaquestObjectiveCompletedCore.QOID);
							bool.TryParse(array2[3], out iaquestObjectiveCompletedCore.Not);
							target.Add(iaquestObjectiveCompletedCore);
						}
					}
					else if (text2 == "IAQuestStringRequired")
					{
						IAQuestStringRequiredCore iaquestStringRequiredCore = new IAQuestStringRequiredCore();
						int.TryParse(array2[1], out iaquestStringRequiredCore.QSIndex);
						int.TryParse(array2[2], out iaquestStringRequiredCore.QSValue);
						iaquestStringRequiredCore.Comparison = Util.GetComparison(array2[3]);
						target.Add(iaquestStringRequiredCore);
					}
				}
				else if (num <= 3520960106U)
				{
					if (num != 3286275343U)
					{
						if (num == 3520960106U)
						{
							if (text2 == "IAQuestRequired")
							{
								IAQuestRequiredCore iaquestRequiredCore = new IAQuestRequiredCore();
								int.TryParse(array2[1], out iaquestRequiredCore.QuestID);
								bool.TryParse(array2[2], out iaquestRequiredCore.Not);
								target.Add(iaquestRequiredCore);
							}
						}
					}
					else if (text2 == "IATradeSkillLevelRequired")
					{
						IATradeSkillLevelRequiredCore iatradeSkillLevelRequiredCore = new IATradeSkillLevelRequiredCore();
						int.TryParse(array2[1], out iatradeSkillLevelRequiredCore.level);
						int tradeSkillType = 0;
						int.TryParse(array2[2], out tradeSkillType);
						iatradeSkillLevelRequiredCore.tradeSkillType = (TradeSkillType)tradeSkillType;
						iatradeSkillLevelRequiredCore.comparison = Util.GetComparison(array2[3]);
						target.Add(iatradeSkillLevelRequiredCore);
					}
				}
				else if (num != 3648439818U)
				{
					if (num != 4048132504U)
					{
						if (num == 4099548541U)
						{
							if (text2 == "IAWarProgressRequired")
							{
								IAWarProgressRequiredCore iawarProgressRequiredCore = new IAWarProgressRequiredCore();
								int.TryParse(array2[1], out iawarProgressRequiredCore.WarID);
								float.TryParse(array2[2], out iawarProgressRequiredCore.WarProgress);
								iawarProgressRequiredCore.Comparison = Util.GetComparison(array2[3]);
								target.Add(iawarProgressRequiredCore);
							}
						}
					}
					else if (text2 == "IAQuestCompleted")
					{
						IAQuestCompletedCore iaquestCompletedCore = new IAQuestCompletedCore();
						int.TryParse(array2[1], out iaquestCompletedCore.QuestID);
						bool.TryParse(array2[2], out iaquestCompletedCore.Not);
						target.Add(iaquestCompletedCore);
					}
				}
				else if (text2 == "IALevelRequired")
				{
					IALevelRequiredCore ialevelRequiredCore = new IALevelRequiredCore();
					int.TryParse(array2[1], out ialevelRequiredCore.Level);
					ialevelRequiredCore.Comparison = Util.GetComparison(array2[2]);
					target.Add(ialevelRequiredCore);
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}
	}

	// Token: 0x0600074F RID: 1871 RVA: 0x00024414 File Offset: 0x00022614
	private static void AddAction(NPCIAAction npcia, string action)
	{
		if (action != null && action.Split('/', StringSplitOptions.None)[0] != "CTAChatCommand")
		{
			action = Regex.Replace(action, "\\s+", "");
		}
		if (string.IsNullOrEmpty(action))
		{
			return;
		}
		string[] array = action.Split('/', StringSplitOptions.None);
		try
		{
			string text = array[0];
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
			if (num <= 1429657240U)
			{
				if (num <= 1253703446U)
				{
					if (num <= 557753267U)
					{
						if (num != 27147044U)
						{
							if (num != 436458101U)
							{
								if (num == 557753267U)
								{
									if (text == "CTALeaveQueue")
									{
										CTALeaveQueueCore ctaleaveQueueCore = new CTALeaveQueueCore();
										npcia.Actions.Add(ctaleaveQueueCore);
										npcia.Action = ctaleaveQueueCore;
									}
								}
							}
							else if (text == "CTALoadClassUI")
							{
								CTALoadClassUICore ctaloadClassUICore = new CTALoadClassUICore();
								int.TryParse(array[1], out ctaloadClassUICore.ClassID);
								npcia.Actions.Add(ctaloadClassUICore);
								npcia.Action = ctaloadClassUICore;
							}
						}
						else if (text == "CTAEnterQueue")
						{
							CTAEnterQueueCore ctaenterQueueCore = new CTAEnterQueueCore();
							int.TryParse(array[1], out ctaenterQueueCore.queueID);
							npcia.Actions.Add(ctaenterQueueCore);
							npcia.Action = ctaenterQueueCore;
						}
					}
					else if (num <= 904245763U)
					{
						if (num != 831154355U)
						{
							if (num == 904245763U)
							{
								if (text == "CTABank")
								{
									CTABankCore ctabankCore = new CTABankCore();
									npcia.Actions.Add(ctabankCore);
									npcia.Action = ctabankCore;
								}
							}
						}
						else if (text == "CTAOpenApop")
						{
							CTAOpenApopCore ctaopenApopCore = new CTAOpenApopCore();
							int.TryParse(array[1], out ctaopenApopCore.ApopID);
							npcia.Actions.Add(ctaopenApopCore);
							npcia.Action = ctaopenApopCore;
						}
					}
					else if (num != 1252607692U)
					{
						if (num == 1253703446U)
						{
							if (text == "CTATriggerDBMachineByID")
							{
								CTATriggerDBMachineByIDCore ctatriggerDBMachineByIDCore = new CTATriggerDBMachineByIDCore();
								int.TryParse(array[1], out ctatriggerDBMachineByIDCore.MachineID);
								npcia.Actions.Add(ctatriggerDBMachineByIDCore);
								npcia.Action = ctatriggerDBMachineByIDCore;
							}
						}
					}
					else if (text == "CTAGender")
					{
						CTAGenderCore ctagenderCore = new CTAGenderCore();
						npcia.Actions.Add(ctagenderCore);
						npcia.Action = ctagenderCore;
					}
				}
				else if (num <= 1370034579U)
				{
					if (num != 1332139293U)
					{
						if (num != 1355955958U)
						{
							if (num == 1370034579U)
							{
								if (text == "CTADailyChest")
								{
									CTADailyChestCore ctadailyChestCore = new CTADailyChestCore();
									npcia.Actions.Add(ctadailyChestCore);
									npcia.Action = ctadailyChestCore;
								}
							}
						}
						else if (text == "CTAInfusion")
						{
							CTAInfusionCore ctainfusionCore = new CTAInfusionCore();
							npcia.Actions.Add(ctainfusionCore);
							npcia.Action = ctainfusionCore;
						}
					}
					else if (text == "CTAQuestLoad")
					{
						CTAQuestLoadCore ctaquestLoadCore = new CTAQuestLoadCore();
						string[] array2 = array[1].Split(',', StringSplitOptions.None);
						for (int i = 0; i < array2.Length; i++)
						{
							int item;
							if (int.TryParse(array2[i], out item))
							{
								ctaquestLoadCore.AcceptQuestIDs.Add(item);
							}
						}
						if (array.Length > 2)
						{
							string[] array3 = array[2].Split(',', StringSplitOptions.None);
							for (int j = 0; j < array3.Length; j++)
							{
								int item2;
								if (int.TryParse(array3[j], out item2))
								{
									ctaquestLoadCore.TurnInQuestIDs.Add(item2);
								}
							}
						}
						npcia.Actions.Add(ctaquestLoadCore);
						npcia.Action = ctaquestLoadCore;
					}
				}
				else if (num <= 1407028436U)
				{
					if (num != 1394645255U)
					{
						if (num == 1407028436U)
						{
							if (text == "CTATransferMap")
							{
								CTATransferMapCore ctatransferMapCore = new CTATransferMapCore();
								int.TryParse(array[1], out ctatransferMapCore.MapID);
								int.TryParse(array[2], out ctatransferMapCore.CellID);
								int.TryParse(array[3], out ctatransferMapCore.SpawnID);
								ctatransferMapCore.UpdateTransferPadMapID();
								npcia.Actions.Add(ctatransferMapCore);
								npcia.Action = ctatransferMapCore;
							}
						}
					}
					else if (text == "CTADialogue")
					{
						CTADialogueCore ctadialogueCore = new CTADialogueCore();
						int.TryParse(array[1], out ctadialogueCore.ID);
						if (array.Length > 2)
						{
							bool.TryParse(array[2], out ctadialogueCore.SkipCompleteAction);
						}
						npcia.Actions.Add(ctadialogueCore);
						npcia.Action = ctadialogueCore;
					}
				}
				else if (num != 1422145684U)
				{
					if (num == 1429657240U)
					{
						if (text == "CTAVideo")
						{
							CTAVideoCore ctavideoCore = new CTAVideoCore();
							ctavideoCore.URL_Youtube = array[1];
							ctavideoCore.URL = array[2];
							npcia.Actions.Add(ctavideoCore);
							npcia.Action = ctavideoCore;
						}
					}
				}
				else if (text == "CTARandomDialogue")
				{
					CTARandomDialogueCore ctarandomDialogueCore = new CTARandomDialogueCore();
					string[] array4 = array[1].Split(',', StringSplitOptions.None);
					for (int k = 0; k < array4.Length; k++)
					{
						int item3;
						int.TryParse(array4[k], out item3);
						ctarandomDialogueCore.IDs.Add(item3);
					}
					bool.TryParse(array[2], out ctarandomDialogueCore.SkipCompleteAction);
					npcia.Actions.Add(ctarandomDialogueCore);
					npcia.Action = ctarandomDialogueCore;
				}
			}
			else if (num <= 3349159612U)
			{
				if (num <= 2299805306U)
				{
					if (num != 1519280036U)
					{
						if (num != 1637634712U)
						{
							if (num == 2299805306U)
							{
								if (text == "CTACinematic")
								{
									CTACinematicCore ctacinematicCore = new CTACinematicCore();
									ctacinematicCore.Name = array[1];
									npcia.Actions.Add(ctacinematicCore);
									npcia.Action = ctacinematicCore;
								}
							}
						}
						else if (text == "CTALeaderboard")
						{
							CTALeaderboardCore ctaleaderboardCore = new CTALeaderboardCore();
							int.TryParse(array[1], out ctaleaderboardCore.leaderboardType);
							npcia.Actions.Add(ctaleaderboardCore);
							npcia.Action = ctaleaderboardCore;
						}
					}
					else if (text == "CTASetBitFlag")
					{
						CTASetBitFlagCore ctasetBitFlagCore = new CTASetBitFlagCore();
						ctasetBitFlagCore.BitFlagName = array[1];
						byte.TryParse(array[2], out ctasetBitFlagCore.BitFlagIndex);
						npcia.Actions.Add(ctasetBitFlagCore);
						npcia.Action = ctasetBitFlagCore;
					}
				}
				else if (num <= 2667871613U)
				{
					if (num != 2345512577U)
					{
						if (num == 2667871613U)
						{
							if (text == "CTADungeonLoad")
							{
								CTADungeonLoadCore ctadungeonLoadCore = new CTADungeonLoadCore();
								string[] array5 = array[1].Split(',', StringSplitOptions.None);
								for (int l = 0; l < array5.Length; l++)
								{
									int item4;
									int.TryParse(array5[l], out item4);
									ctadungeonLoadCore.DungeonIDs.Add(item4);
								}
								npcia.Actions.Add(ctadungeonLoadCore);
								npcia.Action = ctadungeonLoadCore;
							}
						}
					}
					else if (text == "CTACraftShop")
					{
						CTACraftShopCore ctacraftShopCore = new CTACraftShopCore();
						int.TryParse(array[1], out ctacraftShopCore.ID);
						npcia.Actions.Add(ctacraftShopCore);
						npcia.Action = ctacraftShopCore;
					}
				}
				else if (num != 3115262341U)
				{
					if (num == 3349159612U)
					{
						if (text == "CTATriggerMachineByID")
						{
							CTATriggerMachineByIDCore ctatriggerMachineByIDCore = new CTATriggerMachineByIDCore();
							int.TryParse(array[1], out ctatriggerMachineByIDCore.machineID);
							npcia.Actions.Add(ctatriggerMachineByIDCore);
							npcia.Action = ctatriggerMachineByIDCore;
						}
					}
				}
				else if (text == "CTATransferRandom")
				{
					CTATransferRandomCore ctatransferRandomCore = new CTATransferRandomCore();
					string[] array6 = array[1].Split(',', StringSplitOptions.None);
					for (int m = 0; m < array6.Length; m++)
					{
						int item5;
						int.TryParse(array6[m], out item5);
						ctatransferRandomCore.MapIDs.Add(item5);
					}
					npcia.Actions.Add(ctatransferRandomCore);
					npcia.Action = ctatransferRandomCore;
				}
			}
			else if (num <= 3695968670U)
			{
				if (num != 3517982180U)
				{
					if (num != 3544781726U)
					{
						if (num == 3695968670U)
						{
							if (text == "CTAExternalLink")
							{
								CTAExternalLinkCore ctaexternalLinkCore = new CTAExternalLinkCore();
								ctaexternalLinkCore.Url = string.Join("/", array.Skip(1).ToArray<string>());
								npcia.Actions.Add(ctaexternalLinkCore);
								npcia.Action = ctaexternalLinkCore;
							}
						}
					}
					else if (text == "CTAAugmentReroll")
					{
						CTAAugmentRerollCore ctaaugmentRerollCore = new CTAAugmentRerollCore();
						npcia.Actions.Add(ctaaugmentRerollCore);
						npcia.Action = ctaaugmentRerollCore;
					}
				}
				else if (text == "CTAChatCommand")
				{
					CTAChatCommandCore ctachatCommandCore = new CTAChatCommandCore();
					ctachatCommandCore.CommandText = array[1];
					npcia.Actions.Add(ctachatCommandCore);
					npcia.Action = ctachatCommandCore;
				}
			}
			else if (num <= 3721940978U)
			{
				if (num != 3717658847U)
				{
					if (num == 3721940978U)
					{
						if (text == "CTAIAPStore")
						{
							CTAIAPStoreCore ctaiapstoreCore = new CTAIAPStoreCore();
							npcia.Actions.Add(ctaiapstoreCore);
							npcia.Action = ctaiapstoreCore;
						}
					}
				}
				else if (text == "CTAPrivateQueue")
				{
					CTAPrivateQueueCore ctaprivateQueueCore = new CTAPrivateQueueCore();
					int.TryParse(array[1], out ctaprivateQueueCore.queueID);
					npcia.Actions.Add(ctaprivateQueueCore);
					npcia.Action = ctaprivateQueueCore;
				}
			}
			else if (num != 3726205269U)
			{
				if (num == 4133509881U)
				{
					if (text == "CTAPlayTutorial")
					{
						CTAPlayTutorialCore ctaplayTutorialCore = new CTAPlayTutorialCore();
						int.TryParse(array[1], out ctaplayTutorialCore.TutorialID);
						npcia.Actions.Add(ctaplayTutorialCore);
						npcia.Action = ctaplayTutorialCore;
					}
				}
			}
			else if (text == "CTAShop")
			{
				CTAShopCore ctashopCore = new CTAShopCore();
				int.TryParse(array[1], out ctashopCore.ID);
				npcia.Actions.Add(ctashopCore);
				npcia.Action = ctashopCore;
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	// Token: 0x04000625 RID: 1573
	private static Dictionary<int, NPCIA> npcias = new Dictionary<int, NPCIA>();

	// Token: 0x04000626 RID: 1574
	private static Dictionary<int, List<NPCIA>> waitingForParent = new Dictionary<int, List<NPCIA>>();

	// Token: 0x0200092C RID: 2348
	private class EType
	{
		// Token: 0x04003C89 RID: 15497
		public const int NPCIAAction = 1;

		// Token: 0x04003C8A RID: 15498
		public const int NPCIATalk = 2;
	}
}
