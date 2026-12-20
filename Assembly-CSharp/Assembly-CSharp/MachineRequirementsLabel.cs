using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x020005EF RID: 1519
public class MachineRequirementsLabel : MonoBehaviour
{
	// Token: 0x06002627 RID: 9767 RVA: 0x000DFB44 File Offset: 0x000DDD44
	public static void Attach(InteractiveObject machine, GameObject machineGameObject)
	{
		TextMesh textMesh = new GameObject("Requirements Label").AddComponent<TextMesh>();
		textMesh.transform.SetParent(machineGameObject.transform);
		textMesh.text = "";
		textMesh.transform.localPosition = new Vector3(0f, 1.25f, 0f);
		textMesh.characterSize = 0.08f;
		textMesh.anchor = TextAnchor.LowerCenter;
		textMesh.alignment = TextAlignment.Center;
		textMesh.fontStyle = FontStyle.Bold;
		textMesh.fontSize = 28;
		textMesh.richText = true;
		textMesh.gameObject.AddComponent<simpleBillboard>().Flip = true;
		textMesh.gameObject.layer = 10;
		MachineRequirementsLabel machineRequirementsLabel = textMesh.gameObject.AddComponent<MachineRequirementsLabel>();
		machineRequirementsLabel.target = machine;
		machineRequirementsLabel.textMesh = textMesh;
		machineRequirementsLabel.textRenderer = textMesh.GetComponent<Renderer>();
	}

	// Token: 0x06002628 RID: 9768 RVA: 0x000DFC10 File Offset: 0x000DDE10
	private void Update()
	{
		if (Time.unscaledTime < this.nextRefresh)
		{
			return;
		}
		this.nextRefresh = Time.unscaledTime + 0.5f;
		if (this.target == null || this.textMesh == null)
		{
			return;
		}
		if (!MachineRequirementsLabel.ShowLabels || Game.Instance == null || !Game.Instance.TesterMode || Session.MyPlayerData == null)
		{
			this.SetVisible(false);
			return;
		}
		string text = this.BuildText();
		if (text.Length == 0)
		{
			this.SetVisible(false);
			return;
		}
		this.SetVisible(true);
		if (text != this.lastText)
		{
			this.lastText = text;
			this.textMesh.text = text;
		}
	}

	// Token: 0x06002629 RID: 9769 RVA: 0x000DFCC7 File Offset: 0x000DDEC7
	private void SetVisible(bool visible)
	{
		if (this.textRenderer != null && this.textRenderer.enabled != visible)
		{
			this.textRenderer.enabled = visible;
		}
	}

	// Token: 0x0600262A RID: 9770 RVA: 0x000DFCF4 File Offset: 0x000DDEF4
	private string BuildText()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (this.target.State != 1)
		{
			MachineRequirementsLabel.AppendLine(stringBuilder, MachineRequirementsLabel.Colored("#FF6060", "✗ State: Off"));
		}
		if (this.target.IsSingleUse && Game.Instance.UsedMachines.Contains(this.target.ID))
		{
			MachineRequirementsLabel.AppendLine(stringBuilder, MachineRequirementsLabel.Colored("#FF6060", "✗ Single-use: already used"));
		}
		MyPlayerData myPlayerData = Session.MyPlayerData;
		foreach (InteractionRequirement interactionRequirement in this.target.Requirements)
		{
			if (!(interactionRequirement == null))
			{
				MachineRequirementsLabel.AppendLine(stringBuilder, MachineRequirementsLabel.DescribeLine(interactionRequirement, myPlayerData));
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600262B RID: 9771 RVA: 0x000DFDD0 File Offset: 0x000DDFD0
	private static void AppendLine(StringBuilder sb, string line)
	{
		if (sb.Length > 0)
		{
			sb.Append('\n');
		}
		sb.Append(line);
	}

	// Token: 0x0600262C RID: 9772 RVA: 0x000DFDEC File Offset: 0x000DDFEC
	private static string DescribeLine(InteractionRequirement req, MyPlayerData myPlayerData)
	{
		bool? flag = MachineRequirementsLabel.SafeIsMet(req, myPlayerData);
		string color = (flag == null) ? "#B8B8B8" : (flag.Value ? "#70E070" : "#FF6060");
		string str = (flag == null) ? "?" : (flag.Value ? "✓" : "✗");
		return MachineRequirementsLabel.Colored(color, str + " " + MachineRequirementsLabel.Describe(req, myPlayerData, 0));
	}

	// Token: 0x0600262D RID: 9773 RVA: 0x000DFE64 File Offset: 0x000DE064
	private static bool? SafeIsMet(InteractionRequirement req, MyPlayerData myPlayerData)
	{
		bool? result;
		try
		{
			result = new bool?(req.IsRequirementMet(myPlayerData));
		}
		catch (Exception)
		{
			result = null;
		}
		return result;
	}

	// Token: 0x0600262E RID: 9774 RVA: 0x000DFEA0 File Offset: 0x000DE0A0
	private static string Colored(string color, string text)
	{
		return string.Concat(new string[]
		{
			"<color=",
			color,
			">",
			text,
			"</color>"
		});
	}

	// Token: 0x0600262F RID: 9775 RVA: 0x000DFECD File Offset: 0x000DE0CD
	private static string NotPrefix(bool not)
	{
		if (!not)
		{
			return "";
		}
		return "NOT ";
	}

	// Token: 0x06002630 RID: 9776 RVA: 0x000DFEE0 File Offset: 0x000DE0E0
	private static string Op(ComparisonType c)
	{
		switch (c)
		{
		case ComparisonType.GreaterThanOrEqual:
			return ">=";
		case ComparisonType.GreaterThan:
			return ">";
		case ComparisonType.Equal:
			return "=";
		case ComparisonType.LessThan:
			return "<";
		case ComparisonType.LessThanOrEqual:
			return "<=";
		case ComparisonType.NotEqual:
			return "!=";
		default:
			return "?";
		}
	}

	// Token: 0x06002631 RID: 9777 RVA: 0x000DFF38 File Offset: 0x000DE138
	private static string DescribeComposite(string label, List<InteractionRequirement> children, MyPlayerData myPlayerData, int depth)
	{
		if (depth >= 3)
		{
			return label + "(...)";
		}
		StringBuilder stringBuilder = new StringBuilder(label);
		stringBuilder.Append('(');
		bool flag = true;
		foreach (InteractionRequirement interactionRequirement in children)
		{
			if (!(interactionRequirement == null))
			{
				if (!flag)
				{
					stringBuilder.Append(", ");
				}
				flag = false;
				bool? flag2 = MachineRequirementsLabel.SafeIsMet(interactionRequirement, myPlayerData);
				string color = (flag2 == null) ? "#B8B8B8" : (flag2.Value ? "#70E070" : "#FF6060");
				stringBuilder.Append(MachineRequirementsLabel.Colored(color, MachineRequirementsLabel.Describe(interactionRequirement, myPlayerData, depth + 1)));
			}
		}
		stringBuilder.Append(')');
		return stringBuilder.ToString();
	}

	// Token: 0x06002632 RID: 9778 RVA: 0x000E0014 File Offset: 0x000DE214
	private static string MachineRef(BaseMachine machine, int uniqueId)
	{
		if (machine != null && machine.MachineID >= 0)
		{
			return machine.MachineID.ToString();
		}
		return MachineRefField.ToDisplay((machine != null) ? machine.ID : uniqueId);
	}

	// Token: 0x06002633 RID: 9779 RVA: 0x000E004C File Offset: 0x000DE24C
	private static string Describe(InteractionRequirement req, MyPlayerData myPlayerData, int depth)
	{
		IAAnd iaand = req as IAAnd;
		if (iaand != null)
		{
			return MachineRequirementsLabel.DescribeComposite(MachineRequirementsLabel.NotPrefix(iaand.Not) + "AND", iaand.Requirements, myPlayerData, depth);
		}
		IAOr iaor = req as IAOr;
		if (iaor != null)
		{
			return MachineRequirementsLabel.DescribeComposite(MachineRequirementsLabel.NotPrefix(iaor.Not) + "OR", iaor.Requirements, myPlayerData, depth);
		}
		IANot ianot = req as IANot;
		if (ianot != null)
		{
			return MachineRequirementsLabel.DescribeComposite("NOT", ianot.Requirements, myPlayerData, depth);
		}
		IAQuestRequired iaquestRequired = req as IAQuestRequired;
		if (iaquestRequired != null)
		{
			return MachineRequirementsLabel.NotPrefix(iaquestRequired.Not) + "Quest " + iaquestRequired.QuestID.ToString() + " required";
		}
		IAQuestCompleted iaquestCompleted = req as IAQuestCompleted;
		if (iaquestCompleted != null)
		{
			return MachineRequirementsLabel.NotPrefix(iaquestCompleted.Not) + "Quest " + iaquestCompleted.QuestID.ToString() + " completed";
		}
		IAQuestObjectiveRequired iaquestObjectiveRequired = req as IAQuestObjectiveRequired;
		if (iaquestObjectiveRequired != null)
		{
			return string.Concat(new string[]
			{
				MachineRequirementsLabel.NotPrefix(iaquestObjectiveRequired.Not),
				"Quest ",
				iaquestObjectiveRequired.QuestID.ToString(),
				" obj ",
				iaquestObjectiveRequired.QOID.ToString(),
				" required"
			});
		}
		IAQuestObjectiveCompleted iaquestObjectiveCompleted = req as IAQuestObjectiveCompleted;
		if (iaquestObjectiveCompleted != null)
		{
			return string.Concat(new string[]
			{
				MachineRequirementsLabel.NotPrefix(iaquestObjectiveCompleted.Not),
				"Quest ",
				iaquestObjectiveCompleted.QuestID.ToString(),
				" obj ",
				iaquestObjectiveCompleted.QOID.ToString(),
				" completed"
			});
		}
		IAQuestStringRequired iaquestStringRequired = req as IAQuestStringRequired;
		if (iaquestStringRequired != null)
		{
			return string.Concat(new string[]
			{
				"QS[",
				iaquestStringRequired.QSIndex.ToString(),
				"] ",
				MachineRequirementsLabel.Op(iaquestStringRequired.Comparison),
				" ",
				iaquestStringRequired.QSValue.ToString()
			});
		}
		IAItemRequired iaitemRequired = req as IAItemRequired;
		if (iaitemRequired != null)
		{
			return string.Concat(new string[]
			{
				"Item ",
				iaitemRequired.ItemID.ToString(),
				" ",
				MachineRequirementsLabel.Op(iaitemRequired.Comparison),
				" ",
				iaitemRequired.Quantity.ToString()
			});
		}
		IAItemEquippedRequired iaitemEquippedRequired = req as IAItemEquippedRequired;
		if (iaitemEquippedRequired != null)
		{
			return MachineRequirementsLabel.NotPrefix(iaitemEquippedRequired.Not) + "Item " + iaitemEquippedRequired.ItemID.ToString() + " equipped";
		}
		IAClassEquippedRequired iaclassEquippedRequired = req as IAClassEquippedRequired;
		if (iaclassEquippedRequired != null)
		{
			return MachineRequirementsLabel.NotPrefix(iaclassEquippedRequired.Not) + "Class " + iaclassEquippedRequired.ClassID.ToString() + " equipped";
		}
		IABagSlotRequired iabagSlotRequired = req as IABagSlotRequired;
		if (iabagSlotRequired != null)
		{
			return "Bag slots " + MachineRequirementsLabel.Op(iabagSlotRequired.Comparison) + " " + iabagSlotRequired.Quantity.ToString();
		}
		IALevelRequired ialevelRequired = req as IALevelRequired;
		if (ialevelRequired != null)
		{
			return "Level " + MachineRequirementsLabel.Op(ialevelRequired.Comparison) + " " + ialevelRequired.Level.ToString();
		}
		IATradeSkillLevelRequired iatradeSkillLevelRequired = req as IATradeSkillLevelRequired;
		if (iatradeSkillLevelRequired != null)
		{
			return string.Concat(new string[]
			{
				iatradeSkillLevelRequired.tradeSkillType.ToString(),
				" ",
				MachineRequirementsLabel.Op(iatradeSkillLevelRequired.comparison),
				" ",
				iatradeSkillLevelRequired.level.ToString()
			});
		}
		IAMachineStateRequired iamachineStateRequired = req as IAMachineStateRequired;
		if (iamachineStateRequired != null)
		{
			return string.Concat(new string[]
			{
				MachineRequirementsLabel.NotPrefix(iamachineStateRequired.Not),
				"Machine ",
				MachineRequirementsLabel.MachineRef(iamachineStateRequired.Machine, iamachineStateRequired.MachineID),
				" state=",
				iamachineStateRequired.State.ToString()
			});
		}
		IAMachineActiveRequired iamachineActiveRequired = req as IAMachineActiveRequired;
		if (iamachineActiveRequired != null)
		{
			return "Machine " + ((iamachineActiveRequired.Machine != null) ? iamachineActiveRequired.Machine.MachineID.ToString() : "?") + " active=" + iamachineActiveRequired.Active.ToString();
		}
		IABitFlagValueRequired iabitFlagValueRequired = req as IABitFlagValueRequired;
		if (iabitFlagValueRequired != null)
		{
			return string.Concat(new string[]
			{
				"BitFlag ",
				iabitFlagValueRequired.BitFlagName,
				"[",
				iabitFlagValueRequired.BitFlagIndex.ToString(),
				"]=",
				iabitFlagValueRequired.Value.ToString()
			});
		}
		IABitFlagRequired iabitFlagRequired = req as IABitFlagRequired;
		if (iabitFlagRequired != null)
		{
			return string.Concat(new string[]
			{
				"BitFlag ",
				iabitFlagRequired.BitFlagName,
				"[",
				iabitFlagRequired.BitFlagIndex.ToString(),
				"]"
			});
		}
		IAAreaFlagRequired iaareaFlagRequired = req as IAAreaFlagRequired;
		if (iaareaFlagRequired != null)
		{
			return "AreaFlag " + iaareaFlagRequired.key + "=" + iaareaFlagRequired.value;
		}
		IASessionDataRequired iasessionDataRequired = req as IASessionDataRequired;
		if (iasessionDataRequired != null)
		{
			return "Session " + iasessionDataRequired.Key + "=" + iasessionDataRequired.Value.ToString();
		}
		IANPCStateRequired ianpcstateRequired = req as IANPCStateRequired;
		if (ianpcstateRequired != null)
		{
			return string.Concat(new string[]
			{
				MachineRequirementsLabel.NotPrefix(ianpcstateRequired.Not),
				"NPC ",
				ianpcstateRequired.NPCSpawnID.ToString(),
				" state=",
				ianpcstateRequired.State.ToString()
			});
		}
		IAStateOnMultipleNPCsRequired iastateOnMultipleNPCsRequired = req as IAStateOnMultipleNPCsRequired;
		if (iastateOnMultipleNPCsRequired != null)
		{
			return string.Concat(new string[]
			{
				MachineRequirementsLabel.NotPrefix(iastateOnMultipleNPCsRequired.Not),
				"NPCs [",
				(iastateOnMultipleNPCsRequired.NPCSpawnIDs != null) ? string.Join<int>(",", iastateOnMultipleNPCsRequired.NPCSpawnIDs) : "",
				"] state=",
				iastateOnMultipleNPCsRequired.State.ToString()
			});
		}
		IANPCAggroRequired ianpcaggroRequired = req as IANPCAggroRequired;
		if (ianpcaggroRequired != null)
		{
			return "NPC " + ianpcaggroRequired.NPCSpawnID.ToString() + " aggro=" + ianpcaggroRequired.HasAggro.ToString();
		}
		IANPCBaitRequired ianpcbaitRequired = req as IANPCBaitRequired;
		if (ianpcbaitRequired != null)
		{
			return "NPC " + ((ianpcbaitRequired.spawn != null) ? ianpcbaitRequired.spawn.ID.ToString() : "?") + " baited=" + ianpcbaitRequired.baitState.ToString();
		}
		IANPCEffectRequired ianpceffectRequired = req as IANPCEffectRequired;
		if (ianpceffectRequired != null)
		{
			return string.Concat(new string[]
			{
				"NPC ",
				ianpceffectRequired.NPCSpawnID.ToString(),
				" effect ",
				ianpceffectRequired.effectID.ToString(),
				"=",
				ianpceffectRequired.hasEffect.ToString()
			});
		}
		IANPCHealthPercentRequired ianpchealthPercentRequired = req as IANPCHealthPercentRequired;
		if (ianpchealthPercentRequired != null)
		{
			return string.Concat(new string[]
			{
				"NPC ",
				ianpchealthPercentRequired.NPCSpawnID.ToString(),
				" HP ",
				MachineRequirementsLabel.Op(ianpchealthPercentRequired.ComparisonType),
				" ",
				ianpchealthPercentRequired.percent.ToString(),
				"%"
			});
		}
		IANPCHealthComparison ianpchealthComparison = req as IANPCHealthComparison;
		if (ianpchealthComparison != null)
		{
			return string.Concat(new string[]
			{
				"NPC HP ",
				(ianpchealthComparison.first != null) ? ianpchealthComparison.first.ID.ToString() : "?",
				" ",
				MachineRequirementsLabel.Op(ianpchealthComparison.comparisonType),
				" ",
				(ianpchealthComparison.second != null) ? ianpchealthComparison.second.ID.ToString() : "?"
			});
		}
		IANPCInteractRequired ianpcinteractRequired = req as IANPCInteractRequired;
		if (ianpcinteractRequired != null)
		{
			return MachineRequirementsLabel.NotPrefix(ianpcinteractRequired.Not) + "NPC " + ianpcinteractRequired.NPCID.ToString() + " interacted";
		}
		IANPCReactionRequired ianpcreactionRequired = req as IANPCReactionRequired;
		if (ianpcreactionRequired != null)
		{
			return "NPC " + ianpcreactionRequired.NPCSpawnID.ToString() + " reaction=" + ianpcreactionRequired.reaction.ToString();
		}
		IASpawnInteractRequired iaspawnInteractRequired = req as IASpawnInteractRequired;
		if (iaspawnInteractRequired != null)
		{
			return MachineRequirementsLabel.NotPrefix(iaspawnInteractRequired.Not) + "Spawn " + iaspawnInteractRequired.SpawnID.ToString() + " interacted";
		}
		IATransformRequired iatransformRequired = req as IATransformRequired;
		if (iatransformRequired != null)
		{
			return MachineRequirementsLabel.NotPrefix(iatransformRequired.Not) + "Transformed into [" + ((iatransformRequired.NPCIDs != null) ? string.Join<int>(",", iatransformRequired.NPCIDs) : "") + "]";
		}
		IAEffectRequired iaeffectRequired = req as IAEffectRequired;
		if (iaeffectRequired != null)
		{
			return MachineRequirementsLabel.NotPrefix(iaeffectRequired.Not) + "Effect [" + ((iaeffectRequired.EffectIDs != null) ? string.Join<int>(",", iaeffectRequired.EffectIDs) : "") + "]";
		}
		IAEntityStateRequired iaentityStateRequired = req as IAEntityStateRequired;
		if (iaentityStateRequired != null)
		{
			return MachineRequirementsLabel.NotPrefix(iaentityStateRequired.not) + "Player " + iaentityStateRequired.EntityState.ToString();
		}
		IAPlayerStateRequired iaplayerStateRequired = req as IAPlayerStateRequired;
		if (iaplayerStateRequired != null)
		{
			return "Player state=" + iaplayerStateRequired.State.ToString();
		}
		IAPlayerCountRequired iaplayerCountRequired = req as IAPlayerCountRequired;
		if (iaplayerCountRequired != null)
		{
			return "Players " + MachineRequirementsLabel.Op(iaplayerCountRequired.Comparison) + " " + iaplayerCountRequired.TargetCount.ToString();
		}
		IAPlayerTeamIDRequired iaplayerTeamIDRequired = req as IAPlayerTeamIDRequired;
		if (iaplayerTeamIDRequired != null)
		{
			return "Team " + iaplayerTeamIDRequired.teamID.ToString();
		}
		IATargetScoreRequired iatargetScoreRequired = req as IATargetScoreRequired;
		if (iatargetScoreRequired != null)
		{
			return "Team " + iatargetScoreRequired.teamID.ToString() + " score " + iatargetScoreRequired.targetScore.ToString();
		}
		IAUserRequired iauserRequired = req as IAUserRequired;
		if (iauserRequired != null)
		{
			return MachineRequirementsLabel.NotPrefix(iauserRequired.Not) + "User " + iauserRequired.UserID.ToString();
		}
		IADistanceRequired iadistanceRequired = req as IADistanceRequired;
		if (iadistanceRequired != null)
		{
			return "Within " + iadistanceRequired.Distance.ToString() + "m";
		}
		IAMapRequired iamapRequired = req as IAMapRequired;
		if (iamapRequired != null)
		{
			return MachineRequirementsLabel.NotPrefix(iamapRequired.Not) + "Map " + iamapRequired.MapID.ToString();
		}
		IAMatchStateRequired iamatchStateRequired = req as IAMatchStateRequired;
		if (iamatchStateRequired != null)
		{
			return "Match " + MachineRequirementsLabel.Op(iamatchStateRequired.Comparison) + " " + iamatchStateRequired.MatchState.ToString();
		}
		IAWarProgressRequired iawarProgressRequired = req as IAWarProgressRequired;
		if (iawarProgressRequired != null)
		{
			return string.Concat(new string[]
			{
				"War ",
				iawarProgressRequired.WarID.ToString(),
				" ",
				MachineRequirementsLabel.Op(iawarProgressRequired.Comparison),
				" ",
				iawarProgressRequired.WarProgress.ToString()
			});
		}
		if (req is IAAllMonstersCleared)
		{
			return "All monsters cleared";
		}
		if (req is IAOwnershipRequired)
		{
			return "Owns machine";
		}
		IAClientTriggerActiveRequired iaclientTriggerActiveRequired = req as IAClientTriggerActiveRequired;
		if (iaclientTriggerActiveRequired != null)
		{
			return "CT " + ((iaclientTriggerActiveRequired.ClientTrigger != null) ? iaclientTriggerActiveRequired.ClientTrigger.name : "?") + " active=" + iaclientTriggerActiveRequired.Active.ToString();
		}
		IAClientTriggerStateRequired iaclientTriggerStateRequired = req as IAClientTriggerStateRequired;
		if (iaclientTriggerStateRequired == null)
		{
			string text = req.GetType().Name;
			if (text.StartsWith("IA"))
			{
				text = text.Substring(2);
			}
			if (text.EndsWith("Required"))
			{
				text = text.Substring(0, text.Length - "Required".Length);
			}
			return text;
		}
		return "CT " + ((iaclientTriggerStateRequired.ClientTrigger != null) ? iaclientTriggerStateRequired.ClientTrigger.name : "?") + " state=" + iaclientTriggerStateRequired.State.ToString();
	}

	// Token: 0x0400240F RID: 9231
	public static bool ShowLabels = true;

	// Token: 0x04002410 RID: 9232
	private const float RefreshInterval = 0.5f;

	// Token: 0x04002411 RID: 9233
	private const string ColorMet = "#70E070";

	// Token: 0x04002412 RID: 9234
	private const string ColorUnmet = "#FF6060";

	// Token: 0x04002413 RID: 9235
	private const string ColorUnknown = "#B8B8B8";

	// Token: 0x04002414 RID: 9236
	private const int MaxCompositeDepth = 3;

	// Token: 0x04002415 RID: 9237
	private InteractiveObject target;

	// Token: 0x04002416 RID: 9238
	private TextMesh textMesh;

	// Token: 0x04002417 RID: 9239
	private Renderer textRenderer;

	// Token: 0x04002418 RID: 9240
	private float nextRefresh;

	// Token: 0x04002419 RID: 9241
	private string lastText = "";
}
