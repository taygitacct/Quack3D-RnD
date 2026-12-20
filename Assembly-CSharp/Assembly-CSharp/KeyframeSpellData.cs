using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Game;

// Token: 0x02000312 RID: 786
public class KeyframeSpellData
{
	// Token: 0x060019F3 RID: 6643 RVA: 0x000A4E2C File Offset: 0x000A302C
	public KeyframeSpellData(List<ComEntityUpdate> entityUpdates, Entity caster, SpellTemplate spellT, List<Entity> targets, List<AoeLocation> aoeLocations, bool isProc = false)
	{
		this.ID = KeyframeSpellData.GlobalID++;
		this.entityUpdates = (entityUpdates ?? new List<ComEntityUpdate>());
		this.caster = caster;
		this.spellT = spellT;
		this.targets = (targets ?? new List<Entity>());
		this.isProc = isProc;
		this.multihitPopups = new Dictionary<Entity, CombatPopup>();
		this.hpDeltaSoFar = new Dictionary<ComEntityUpdate, float>();
		this.spellAction = this.FirstSpellAction();
		using (List<ComEntityUpdate>.Enumerator enumerator = entityUpdates.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ComEntityUpdate entUpdate = enumerator.Current;
				if (entUpdate.SpellID > 0)
				{
					entUpdate.SpellT = SpellTemplates.Get(entUpdate.SpellID, caster);
				}
				else
				{
					entUpdate.SpellT = spellT;
				}
				entUpdate.SpellAction = (from x in entUpdate.SpellT.spellActions
				where x.ID == entUpdate.spellActionId
				select x).FirstOrDefault<SpellAction>();
				if (entUpdate.SpellAction == null)
				{
					entUpdate.SpellAction = this.spellAction;
				}
				this.hpDeltaSoFar[entUpdate] = 0f;
			}
		}
		this.aoeLocations = (aoeLocations ?? new List<AoeLocation>());
	}

	// Token: 0x060019F4 RID: 6644 RVA: 0x000A4FC8 File Offset: 0x000A31C8
	public KeyframeSpellData(KeyframeSpellData s)
	{
		this.ID = s.ID;
		this.entityUpdates = s.entityUpdates;
		this.targets = s.targets;
		this.caster = s.caster;
		this.spellT = s.spellT;
		this.spellAction = s.spellAction;
		this.isProc = s.isProc;
		this.hasProjectileLaunched = s.hasProjectileLaunched;
		this.hasCastFxPlayed = s.hasCastFxPlayed;
		this.currentImpact = s.currentImpact;
		this.totalImpacts = s.totalImpacts;
		this.fxImpacts = s.fxImpacts;
		this.totalFxImpacts = s.totalFxImpacts;
		this.hpDeltaSoFar = s.hpDeltaSoFar;
		this.multihitLeftover = s.multihitLeftover;
		this.multihitPopups = s.multihitPopups;
		this.wasInterrupted = s.wasInterrupted;
		this.isChannelTick = s.isChannelTick;
	}

	// Token: 0x060019F5 RID: 6645 RVA: 0x000A50D4 File Offset: 0x000A32D4
	public bool AreImpactsDone()
	{
		bool flag = this.currentImpact >= this.totalImpacts && !this.spellAction.usesFXImpacts;
		bool flag2 = this.fxImpacts >= this.totalFxImpacts && this.spellAction.usesFXImpacts;
		bool flag3 = this.entityUpdates.Count <= 0;
		return flag || flag2 || flag3;
	}

	// Token: 0x060019F6 RID: 6646 RVA: 0x000A5134 File Offset: 0x000A3334
	public float SolveMultihitDelta(ComEntityUpdate entityUpdate, float statDeltaPercent)
	{
		float num = 0f;
		if (entityUpdate.statDeltas.ContainsKey(0))
		{
			num = entityUpdate.rawHpDelta;
			if (this.IsLastImpact())
			{
				num -= this.hpDeltaSoFar[entityUpdate];
			}
			else
			{
				num *= statDeltaPercent;
				num += this.multihitLeftover;
			}
		}
		this.multihitLeftover = num - num;
		Dictionary<ComEntityUpdate, float> dictionary = this.hpDeltaSoFar;
		dictionary[entityUpdate] += num;
		return num;
	}

	// Token: 0x060019F7 RID: 6647 RVA: 0x000A51A5 File Offset: 0x000A33A5
	public SpellAction FirstSpellAction()
	{
		return this.spellT.GetFirstAction(this.caster, this.entityUpdates);
	}

	// Token: 0x060019F8 RID: 6648 RVA: 0x000A51BE File Offset: 0x000A33BE
	public bool IsFirstSpellAction()
	{
		return this.spellAction == this.FirstSpellAction();
	}

	// Token: 0x060019F9 RID: 6649 RVA: 0x000A51CE File Offset: 0x000A33CE
	public bool BelongsToAction(ComEntityUpdate update, SpellAction action)
	{
		if (!this.isProc)
		{
			return update.BelongsToSpellAction(action.ID);
		}
		return update.BelongsToProcSpellAction(this.spellT.ID, action.ID);
	}

	// Token: 0x060019FA RID: 6650 RVA: 0x000A51FC File Offset: 0x000A33FC
	public List<ComEntityUpdate> GetActionUpdates()
	{
		List<ComEntityUpdate> list = (from update in this.entityUpdates
		where this.BelongsToAction(update, this.spellAction)
		select update).ToList<ComEntityUpdate>();
		if (!this.isProc && this.spellAction == this.FirstSpellAction())
		{
			list.AddRange((from update in this.entityUpdates
			where update.spellActionId == 0
			select update).ToList<ComEntityUpdate>());
		}
		return list;
	}

	// Token: 0x060019FB RID: 6651 RVA: 0x000A5272 File Offset: 0x000A3472
	public List<Entity> GetCurrentActionTargets()
	{
		return this.GetActionTargets(this.spellAction);
	}

	// Token: 0x060019FC RID: 6652 RVA: 0x000A5280 File Offset: 0x000A3480
	public List<Entity> GetActionTargets(SpellAction action)
	{
		return (from entityUpdate in this.entityUpdates
		where this.BelongsToAction(entityUpdate, action)
		select Entities.Instance.GetEntity(entityUpdate.entityType, entityUpdate.entityID)).ToList<Entity>();
	}

	// Token: 0x060019FD RID: 6653 RVA: 0x000A52E1 File Offset: 0x000A34E1
	public bool IsFirstImpact()
	{
		return (this.currentImpact == 1 && !this.spellAction.usesFXImpacts) || (this.fxImpacts == 1 && this.spellAction.usesFXImpacts);
	}

	// Token: 0x060019FE RID: 6654 RVA: 0x000A5311 File Offset: 0x000A3511
	public bool IsLastImpact()
	{
		return (this.currentImpact == this.totalImpacts && !this.spellAction.usesFXImpacts) || (this.fxImpacts == this.totalFxImpacts && this.spellAction.usesFXImpacts);
	}

	// Token: 0x04001371 RID: 4977
	private static int GlobalID;

	// Token: 0x04001372 RID: 4978
	public int ID;

	// Token: 0x04001373 RID: 4979
	public readonly List<Entity> targets;

	// Token: 0x04001374 RID: 4980
	public readonly Entity caster;

	// Token: 0x04001375 RID: 4981
	public readonly SpellTemplate spellT;

	// Token: 0x04001376 RID: 4982
	public readonly List<AoeLocation> aoeLocations = new List<AoeLocation>();

	// Token: 0x04001377 RID: 4983
	public SpellAction spellAction;

	// Token: 0x04001378 RID: 4984
	public bool hasProjectileLaunched;

	// Token: 0x04001379 RID: 4985
	public bool hasCastFxPlayed;

	// Token: 0x0400137A RID: 4986
	public int currentImpact;

	// Token: 0x0400137B RID: 4987
	public int totalImpacts = int.MaxValue;

	// Token: 0x0400137C RID: 4988
	public int fxImpacts;

	// Token: 0x0400137D RID: 4989
	public int totalFxImpacts = int.MaxValue;

	// Token: 0x0400137E RID: 4990
	public Dictionary<ComEntityUpdate, float> hpDeltaSoFar;

	// Token: 0x0400137F RID: 4991
	public float multihitLeftover;

	// Token: 0x04001380 RID: 4992
	public bool wasInterrupted;

	// Token: 0x04001381 RID: 4993
	public Dictionary<Entity, CombatPopup> multihitPopups;

	// Token: 0x04001382 RID: 4994
	public bool isChannelTick;

	// Token: 0x04001383 RID: 4995
	public readonly List<ComEntityUpdate> entityUpdates;

	// Token: 0x04001384 RID: 4996
	public readonly bool isProc;
}
