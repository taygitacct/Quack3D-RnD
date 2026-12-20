using System;
using System.Linq;
using UnityEngine;

// Token: 0x020002B4 RID: 692
public class ProjectileFX : MonoBehaviour
{
	// Token: 0x06001523 RID: 5411 RVA: 0x00080341 File Offset: 0x0007E541
	public void InitWithTarget(Entity target, Transform endSpot, KeyframeSpellData spellData, Spellfx spellFX, float statDeltaPercent = 1f)
	{
		this.followTarget = true;
		this.target = target;
		this.statDeltaPercent = statDeltaPercent;
		this.endSpot = endSpot;
		this.Init(endSpot.position, spellData, spellFX, spellData.spellAction.projStayTime);
	}

	// Token: 0x06001524 RID: 5412 RVA: 0x0008037C File Offset: 0x0007E57C
	public void Init(Vector3 endPosition, KeyframeSpellData spellData, Spellfx spellFX, float stayTime)
	{
		this.spellData = spellData;
		this.spellFX = spellFX;
		this.stayTime = stayTime;
		this.endPosition = endPosition;
		this.startTime = Time.time;
		this.startPosition = base.transform.position;
		this.impactDelay = spellData.spellAction.projImpactDelay;
		spellFX.LiveForever = true;
		this.wasInit = true;
		this.hasHit = false;
		this.initialTravelTime = spellData.spellAction.GetProjectileImpactDelay(this.startPosition, endPosition);
		base.transform.LookAt(endPosition);
		this.isReverseProj = (spellData.spellAction.projType == CombatSolver.ProjectileType.Reverse);
		if (this.isReverseProj)
		{
			this.ImpactTarget();
		}
	}

	// Token: 0x06001525 RID: 5413 RVA: 0x00080430 File Offset: 0x0007E630
	private void Update()
	{
		if (!this.wasInit)
		{
			return;
		}
		if (this.followTarget && this.endSpot != null)
		{
			this.endPosition = this.endSpot.position;
		}
		if (this.hasHit)
		{
			this.spellFX.transform.position = this.endPosition;
			base.transform.position = this.endPosition;
			return;
		}
		if (!this.followTarget || (this.target != null && this.endSpot != null))
		{
			float num = this.initialTravelTime - this.spellData.spellAction.GetProjectileImpactDelay(this.startPosition, this.endPosition);
			float num2 = Time.time - this.startTime;
			base.transform.position = Vector3.Lerp(this.startPosition, this.endPosition, num2 / (this.initialTravelTime + num));
			base.transform.LookAt(this.endPosition);
			if ((double)(this.endPosition - base.transform.position).sqrMagnitude < 0.01 || num2 >= 5f)
			{
				this.hasHit = true;
				if (this.stayTime > 0f && this.endSpot != null)
				{
					this.spellFX.transform.parent = this.endSpot.transform;
				}
				if (this.isReverseProj)
				{
					base.Invoke("ImpactCaster", this.impactDelay);
				}
				else
				{
					base.Invoke("ImpactTarget", this.impactDelay);
				}
				base.Invoke("DestroyFX", this.stayTime);
			}
			return;
		}
		if (this.wasInit && this.followTarget && (this.target == null || this.endSpot == null))
		{
			this.ImpactTarget();
			this.DestroyFX();
			return;
		}
		if (this.wasInit && Time.time - this.startTime > 15f)
		{
			if (!this.isReverseProj)
			{
				this.ImpactTarget();
			}
			this.DestroyFX();
		}
	}

	// Token: 0x06001526 RID: 5414 RVA: 0x00080638 File Offset: 0x0007E838
	private void ImpactTarget()
	{
		if (this.impacted)
		{
			return;
		}
		this.impacted = true;
		if (this.followTarget)
		{
			((this.target != null) ? this.target : this.spellData.caster).HandleProjectileImpact(this.spellData, this.statDeltaPercent);
			return;
		}
		this.spellData.currentImpact++;
		this.spellData.totalFxImpacts = this.spellData.totalImpacts;
		AudioManager.PlaySfx(new AudioClipSettings(this.spellData.spellAction.impactSFX, AudioClipSettings.CombatSfxType(this.spellData.caster.isMe), 0f, null, base.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
		SpellFXContainer.mInstance.CreateFXAtPosition(this.spellData.spellAction.impactFX, base.transform.position, base.transform.rotation, this.spellData.spellAction);
	}

	// Token: 0x06001527 RID: 5415 RVA: 0x00080744 File Offset: 0x0007E944
	private void ImpactCaster()
	{
		SpellFXContainer.mInstance.HandleImpactFX(this.spellData.caster, this.spellData.spellAction.projImpactCasterFX, this.spellData.targets.Any((Entity t) => t.isMe), this.spellData);
	}

	// Token: 0x06001528 RID: 5416 RVA: 0x000807AB File Offset: 0x0007E9AB
	private void DestroyFX()
	{
		this.ImpactTarget();
		Util.SafeDestroy(this.spellFX.gameObject);
	}

	// Token: 0x04000F64 RID: 3940
	private const float Max_Lifetime = 5f;

	// Token: 0x04000F65 RID: 3941
	private Entity target;

	// Token: 0x04000F66 RID: 3942
	private float startTime;

	// Token: 0x04000F67 RID: 3943
	private Vector3 startPosition;

	// Token: 0x04000F68 RID: 3944
	private KeyframeSpellData spellData;

	// Token: 0x04000F69 RID: 3945
	private Spellfx spellFX;

	// Token: 0x04000F6A RID: 3946
	private bool wasInit;

	// Token: 0x04000F6B RID: 3947
	private bool hasHit;

	// Token: 0x04000F6C RID: 3948
	private bool followTarget;

	// Token: 0x04000F6D RID: 3949
	private bool impacted;

	// Token: 0x04000F6E RID: 3950
	private float stayTime;

	// Token: 0x04000F6F RID: 3951
	private float impactDelay;

	// Token: 0x04000F70 RID: 3952
	private float initialTravelTime;

	// Token: 0x04000F71 RID: 3953
	private float statDeltaPercent;

	// Token: 0x04000F72 RID: 3954
	private Transform endSpot;

	// Token: 0x04000F73 RID: 3955
	private Vector3 endPosition;

	// Token: 0x04000F74 RID: 3956
	private bool isReverseProj;
}
