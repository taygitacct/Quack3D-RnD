using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000108 RID: 264
[AddComponentMenu("Interactivity/Requirements/IA NPC Effect Required")]
public class IANPCEffectRequired : InteractionRequirement
{
	// Token: 0x06000463 RID: 1123 RVA: 0x00015B86 File Offset: 0x00013D86
	public void Awake()
	{
		if (this.spawn != null)
		{
			this.spawn.StateUpdated += this.Machine_StateUpdated;
		}
	}

	// Token: 0x06000464 RID: 1124 RVA: 0x00015BAD File Offset: 0x00013DAD
	public void OnDestroy()
	{
		if (this.spawn != null)
		{
			this.spawn.StateUpdated -= this.Machine_StateUpdated;
		}
	}

	// Token: 0x06000465 RID: 1125 RVA: 0x00015BD4 File Offset: 0x00013DD4
	private void Machine_StateUpdated(byte obj)
	{
		base.OnRequirementUpdate();
	}

	// Token: 0x06000466 RID: 1126 RVA: 0x00015BDC File Offset: 0x00013DDC
	public override bool IsRequirementMet(MyPlayerData myPlayerData)
	{
		if (this.spawn == null)
		{
			return false;
		}
		NPC npcBySpawnId = Entities.Instance.GetNpcBySpawnId(this.spawn.ID);
		if (npcBySpawnId != null)
		{
			using (List<Effect>.Enumerator enumerator = npcBySpawnId.effects.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.ID == this.effectID)
					{
						return this.hasEffect;
					}
				}
			}
			return !this.hasEffect;
		}
		return false;
	}

	// Token: 0x04000364 RID: 868
	public NPCSpawn spawn;

	// Token: 0x04000365 RID: 869
	public int NPCSpawnID;

	// Token: 0x04000366 RID: 870
	public int effectID;

	// Token: 0x04000367 RID: 871
	public bool hasEffect;
}
