using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;

namespace Assets.Scripts.Game
{
	// Token: 0x02000804 RID: 2052
	public class SpellAction
	{
		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x060038BF RID: 14527 RVA: 0x00186224 File Offset: 0x00184424
		// (set) Token: 0x060038C0 RID: 14528 RVA: 0x0018627D File Offset: 0x0018447D
		[JsonIgnore]
		public List<SpellCamShake> camShakes
		{
			get
			{
				if (this._camShakes == null || this._camShakes.Count == 0)
				{
					return new List<SpellCamShake>
					{
						new SpellCamShake
						{
							target = SpellCamShake.Target.Caster,
							trigger = SpellCamShake.Trigger.Impact,
							multiplier = 1f,
							style = SpellCamShake.Style.Random
						}
					};
				}
				return this._camShakes;
			}
			set
			{
				this._camShakes = value;
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x060038C1 RID: 14529 RVA: 0x00186286 File Offset: 0x00184486
		[JsonIgnore]
		public bool isHarmful
		{
			get
			{
				return this.targetType == CombatSolver.TargetType.Hostile;
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x060038C2 RID: 14530 RVA: 0x00186291 File Offset: 0x00184491
		[JsonIgnore]
		public bool isAoe
		{
			get
			{
				return this.aoes.Count > 0;
			}
		}

		// Token: 0x17000540 RID: 1344
		// (get) Token: 0x060038C3 RID: 14531 RVA: 0x001862A1 File Offset: 0x001844A1
		[JsonIgnore]
		public bool makesAura
		{
			get
			{
				return this.aura != null;
			}
		}

		// Token: 0x060038C4 RID: 14532 RVA: 0x001862AC File Offset: 0x001844AC
		public AoeShape GetAoeById(int aoeID, bool isAura)
		{
			if (!isAura)
			{
				return this.aoes.FirstOrDefault((AoeShape aoe) => aoe.ID == aoeID);
			}
			return this.aura.aoes.FirstOrDefault((AoeShape aoe) => aoe.ID == aoeID);
		}

		// Token: 0x17000541 RID: 1345
		// (get) Token: 0x060038C5 RID: 14533 RVA: 0x001862FD File Offset: 0x001844FD
		[JsonIgnore]
		public bool isProjectile
		{
			get
			{
				return this.projType > CombatSolver.ProjectileType.None;
			}
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x00186308 File Offset: 0x00184508
		public string GetCastSpotFX()
		{
			if (!CombatSolver.DoesProjTypeCreateCastSpotFX(this.projType))
			{
				return "";
			}
			if (!string.IsNullOrEmpty(this.castSpotFX))
			{
				return this.castSpotFX;
			}
			if (!string.IsNullOrEmpty(this.projFX))
			{
				return this.projFX;
			}
			return "";
		}

		// Token: 0x17000542 RID: 1346
		// (get) Token: 0x060038C7 RID: 14535 RVA: 0x00186355 File Offset: 0x00184555
		public bool ShouldReuseChargeProjectile
		{
			get
			{
				return this.GetCastSpotFX() == this.projFX;
			}
		}

		// Token: 0x060038C8 RID: 14536 RVA: 0x00186368 File Offset: 0x00184568
		public Vector3 GetProjectileStartPosition(Vector3 casterPosition, Vector3 targetPosition)
		{
			Vector3 result = default(Vector3);
			switch (this.projType)
			{
			default:
				result = casterPosition;
				break;
			case CombatSolver.ProjectileType.Meteor:
				result = targetPosition + new Vector3(ArtixRandom.Range(-4f, 4f), 8f, 0f);
				break;
			case CombatSolver.ProjectileType.Reverse:
				result = targetPosition;
				break;
			}
			return result;
		}

		// Token: 0x060038C9 RID: 14537 RVA: 0x001863C8 File Offset: 0x001845C8
		public float GetProjectileImpactDelay(Vector3 castPosition, Vector3 targetPosition)
		{
			return (targetPosition - castPosition).magnitude / this.projSpeed;
		}

		// Token: 0x060038CA RID: 14538 RVA: 0x001863EB File Offset: 0x001845EB
		public bool IsCastable(Entity caster)
		{
			return this.CheckCasterEffectReqs(caster) && this.MeetsSpellReqs(SpellRequirement.TargetType.Caster, caster);
		}

		// Token: 0x060038CB RID: 14539 RVA: 0x00186400 File Offset: 0x00184600
		public bool CheckCasterEffectReqs(Entity caster)
		{
			if (this.effectReq == null || !this.effectReq.isOnSelf)
			{
				return true;
			}
			Effect effect = caster.effects.FirstOrDefault((Effect e) => e.template.ID == this.effectReq.effectID);
			if (this.effectReq.mustNotHave)
			{
				return effect == null || (this.effectReq.needMaxStacks && effect.stacks < effect.template.maxStack);
			}
			return effect != null && (!this.effectReq.needMaxStacks || effect.stacks == effect.template.maxStack);
		}

		// Token: 0x060038CC RID: 14540 RVA: 0x00186498 File Offset: 0x00184698
		public bool CheckRequirements(Entity caster, Entity target)
		{
			return (target.serverState != Entity.State.Dead || !this.isAoe) && this.CheckTargetEffectReqs(caster, target) && this.MeetsSpellReqs(SpellRequirement.TargetType.Target, target);
		}

		// Token: 0x060038CD RID: 14541 RVA: 0x001864C0 File Offset: 0x001846C0
		public bool CheckTargetEffectReqs(Entity caster, Entity target)
		{
			if (this.effectReq == null || this.effectReq.isOnSelf)
			{
				return true;
			}
			Effect effect;
			if (this.effectReq.reqMyEffect)
			{
				effect = target.effects.FirstOrDefault((Effect e) => e.template.ID == this.effectReq.effectID && e.casterID == caster.ID && e.casterType == caster.type);
			}
			else
			{
				effect = target.effects.FirstOrDefault((Effect e) => e.template.ID == this.effectReq.effectID);
			}
			if (this.effectReq.mustNotHave)
			{
				return effect == null || (this.effectReq.needMaxStacks && effect.stacks < effect.template.maxStack);
			}
			return effect != null && (!this.effectReq.needMaxStacks || effect.stacks == effect.template.maxStack);
		}

		// Token: 0x060038CE RID: 14542 RVA: 0x00186594 File Offset: 0x00184794
		private bool MeetsSpellReqs(SpellRequirement.TargetType targetType, Entity entity)
		{
			Entity caster = null;
			Entity target = null;
			Entity prevTarget = null;
			switch (targetType)
			{
			case SpellRequirement.TargetType.Caster:
				caster = entity;
				break;
			case SpellRequirement.TargetType.Target:
				target = entity;
				break;
			case SpellRequirement.TargetType.PrevTarget:
				prevTarget = entity;
				break;
			}
			return (from r in this.requirements
			where r.targetType == targetType
			select r).All((SpellRequirement r) => r.IsMet(caster, target, prevTarget));
		}

		// Token: 0x060038CF RID: 14543 RVA: 0x00186620 File Offset: 0x00184820
		public List<AoeShape> GetAllAoes()
		{
			List<AoeShape> list = new List<AoeShape>();
			list.AddRange(this.aoes);
			if (this.aura != null)
			{
				list.AddRange(this.aura.aoes);
			}
			return list;
		}

		// Token: 0x04003746 RID: 14150
		public int ID = 1;

		// Token: 0x04003747 RID: 14151
		public int[] chainedActionIDs = new int[0];

		// Token: 0x04003748 RID: 14152
		public float delay;

		// Token: 0x04003749 RID: 14153
		public string[] chargeAnimsOverride = new string[0];

		// Token: 0x0400374A RID: 14154
		public string[] animsOverride = new string[0];

		// Token: 0x0400374B RID: 14155
		public string impactFX;

		// Token: 0x0400374C RID: 14156
		public string castSpotFX;

		// Token: 0x0400374D RID: 14157
		public bool useWeaponCastPrefab;

		// Token: 0x0400374E RID: 14158
		public bool usesFXImpacts;

		// Token: 0x0400374F RID: 14159
		public bool onlyShowLastImpactFX;

		// Token: 0x04003750 RID: 14160
		[JsonProperty("camShakes")]
		private List<SpellCamShake> _camShakes = new List<SpellCamShake>();

		// Token: 0x04003751 RID: 14161
		public string impactSFX;

		// Token: 0x04003752 RID: 14162
		public string critSFX;

		// Token: 0x04003753 RID: 14163
		public CombatSolver.ProjectileType projType;

		// Token: 0x04003754 RID: 14164
		public string projFX;

		// Token: 0x04003755 RID: 14165
		public string projSFX;

		// Token: 0x04003756 RID: 14166
		public string projImpactCasterFX;

		// Token: 0x04003757 RID: 14167
		public float projSpeed = 30f;

		// Token: 0x04003758 RID: 14168
		public float projStayTime;

		// Token: 0x04003759 RID: 14169
		public float projImpactDelay;

		// Token: 0x0400375A RID: 14170
		public CombatSolver.TargetType targetType;

		// Token: 0x0400375B RID: 14171
		public CombatSolver.AreaTarget areaTarget;

		// Token: 0x0400375C RID: 14172
		public AuraTemplate aura;

		// Token: 0x0400375D RID: 14173
		public SpellChannel channel;

		// Token: 0x0400375E RID: 14174
		public float range = 4f;

		// Token: 0x0400375F RID: 14175
		public List<AoeShape> aoes = new List<AoeShape>();

		// Token: 0x04003760 RID: 14176
		public bool casterAlwaysAoeSource;

		// Token: 0x04003761 RID: 14177
		public int maxTargets = int.MaxValue;

		// Token: 0x04003762 RID: 14178
		public int maxTimesChained = int.MaxValue;

		// Token: 0x04003763 RID: 14179
		public bool hideTelegraphs;

		// Token: 0x04003764 RID: 14180
		public CombatSolver.DamageModel damageModel;

		// Token: 0x04003765 RID: 14181
		public float damageMult;

		// Token: 0x04003766 RID: 14182
		public List<SpellEffect> spellEffects = new List<SpellEffect>();

		// Token: 0x04003767 RID: 14183
		public bool removeCC;

		// Token: 0x04003768 RID: 14184
		public List<SpellRequirement> requirements = new List<SpellRequirement>();

		// Token: 0x04003769 RID: 14185
		public EffectReq effectReq;

		// Token: 0x0400376A RID: 14186
		public bool stopIfReqsMet;
	}
}
