using System;

namespace Assets.Scripts.Game
{
	// Token: 0x02000807 RID: 2055
	public class SpellRequirement
	{
		// Token: 0x060038D9 RID: 14553 RVA: 0x00186798 File Offset: 0x00184998
		public bool IsMet(Entity caster, Entity target, Entity prevTarget)
		{
			Entity entity = null;
			switch (this.targetType)
			{
			case SpellRequirement.TargetType.Caster:
				entity = caster;
				break;
			case SpellRequirement.TargetType.Target:
				entity = target;
				break;
			case SpellRequirement.TargetType.PrevTarget:
				entity = prevTarget;
				break;
			}
			return entity != null && (this.MeetsHealthCheck(entity) && this.MeetsResourceCheck(entity) && this.MeetsMaxLevelCheck(entity) && this.MeetsMaxRankCheck(entity)) && this.MeetsElementCheck(entity);
		}

		// Token: 0x060038DA RID: 14554 RVA: 0x001867FE File Offset: 0x001849FE
		private bool MeetsHealthCheck(Entity reqTarget)
		{
			return reqTarget != null && reqTarget.HealthPercent <= this.maxHp && reqTarget.HealthPercent >= this.minHp;
		}

		// Token: 0x060038DB RID: 14555 RVA: 0x00186828 File Offset: 0x00184A28
		public bool MeetsResourceCheck(Entity reqTarget)
		{
			return reqTarget != null && (this.maxResource == 1f || reqTarget.ResourcePercent <= this.maxResource) && (this.minResource == 0f || reqTarget.ResourcePercent >= this.minResource);
		}

		// Token: 0x060038DC RID: 14556 RVA: 0x00186877 File Offset: 0x00184A77
		private bool MeetsMaxLevelCheck(Entity reqTarget)
		{
			return reqTarget != null && (!this.notMaxLevel || reqTarget.Level < Session.MyPlayerData.LevelCap);
		}

		// Token: 0x060038DD RID: 14557 RVA: 0x0018689A File Offset: 0x00184A9A
		private bool MeetsMaxRankCheck(Entity reqTarget)
		{
			return reqTarget != null && (!this.notMaxRank || reqTarget.EquippedClassRank < 100);
		}

		// Token: 0x060038DE RID: 14558 RVA: 0x001868B5 File Offset: 0x00184AB5
		private bool MeetsElementCheck(Entity reqTarget)
		{
			return reqTarget != null && (this.element == CombatSolver.Element.None || reqTarget.elements.Contains(this.element));
		}

		// Token: 0x04003770 RID: 14192
		public SpellRequirement.TargetType targetType = SpellRequirement.TargetType.Target;

		// Token: 0x04003771 RID: 14193
		public float minHp = -1f;

		// Token: 0x04003772 RID: 14194
		public float maxHp = 1f;

		// Token: 0x04003773 RID: 14195
		public float minResource;

		// Token: 0x04003774 RID: 14196
		public float maxResource = 1f;

		// Token: 0x04003775 RID: 14197
		public bool notMaxLevel;

		// Token: 0x04003776 RID: 14198
		public bool notMaxRank;

		// Token: 0x04003777 RID: 14199
		public CombatSolver.Element element;

		// Token: 0x02000E40 RID: 3648
		public enum TargetType
		{
			// Token: 0x040053F2 RID: 21490
			Caster,
			// Token: 0x040053F3 RID: 21491
			Target,
			// Token: 0x040053F4 RID: 21492
			PrevTarget
		}
	}
}
