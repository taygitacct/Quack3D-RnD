using System;
using UnityEngine;

// Token: 0x0200010A RID: 266
[AddComponentMenu("Interactivity/Requirements/IA NPC Health Percent Required")]
public class IANPCHealthPercentRequired : InteractionRequirement
{
	// Token: 0x06000469 RID: 1129 RVA: 0x00015C84 File Offset: 0x00013E84
	public void Awake()
	{
		if (this.spawn != null)
		{
			this.spawn.StateUpdated += this.Machine_StateUpdated;
		}
	}

	// Token: 0x0600046A RID: 1130 RVA: 0x00015CAB File Offset: 0x00013EAB
	public void OnDestroy()
	{
		if (this.spawn != null)
		{
			this.spawn.StateUpdated -= this.Machine_StateUpdated;
		}
	}

	// Token: 0x0600046B RID: 1131 RVA: 0x00015CD2 File Offset: 0x00013ED2
	private void Machine_StateUpdated(byte obj)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x0600046C RID: 1132 RVA: 0x00015CDC File Offset: 0x00013EDC
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		if (this.spawn == null)
		{
			return false;
		}
		NPC npcBySpawnId = Entities.Instance.GetNpcBySpawnId(this.spawn.ID);
		if (npcBySpawnId != null)
		{
			switch (this.ComparisonType)
			{
			case ComparisonType.GreaterThanOrEqual:
				return npcBySpawnId.HealthPercent >= this.percent;
			case ComparisonType.GreaterThan:
				return npcBySpawnId.HealthPercent > this.percent;
			case ComparisonType.Equal:
				return Mathf.Approximately(npcBySpawnId.HealthPercent, this.percent);
			case ComparisonType.LessThan:
				return npcBySpawnId.HealthPercent < this.percent;
			case ComparisonType.LessThanOrEqual:
				return npcBySpawnId.HealthPercent <= this.percent;
			case ComparisonType.NotEqual:
				return !Mathf.Approximately(npcBySpawnId.HealthPercent, this.percent);
			}
		}
		return false;
	}

	// Token: 0x0400036B RID: 875
	public NPCSpawn spawn;

	// Token: 0x0400036C RID: 876
	public int NPCSpawnID;

	// Token: 0x0400036D RID: 877
	public ComparisonType ComparisonType;

	// Token: 0x0400036E RID: 878
	public float percent;
}
