using System;
using System.Collections;
using UnityEngine;

// Token: 0x020003BA RID: 954
public class LookAtEntityTarget : MonoBehaviour
{
	// Token: 0x06001F38 RID: 7992 RVA: 0x000C03F8 File Offset: 0x000BE5F8
	private void Awake()
	{
		this.actualUpAngle = 360f - this.maxUpAngle;
		this.entityController = base.GetComponentInParent<EntityController>();
		if (this.entityController != null)
		{
			this.entityController.Entity.TargetUpdateEvent += this.UpdateTarget;
			if (!this.resetOnDeath)
			{
				this.entityController.Entity.DeathEvent += this.StopRotationOnDeath;
			}
		}
		if (!this.pivot)
		{
			this.pivot = base.transform;
		}
		this.rotateStart = this.pivot.rotation;
	}

	// Token: 0x06001F39 RID: 7993 RVA: 0x000C049C File Offset: 0x000BE69C
	private void OnDestroy()
	{
		if (this.entityController)
		{
			this.entityController.Entity.TargetUpdateEvent -= this.UpdateTarget;
			this.entityController.Entity.DeathEvent -= this.StopRotationOnDeath;
		}
	}

	// Token: 0x06001F3A RID: 7994 RVA: 0x000C04F0 File Offset: 0x000BE6F0
	private void LateUpdate()
	{
		if (this.entityController == null)
		{
			this.entityController = base.GetComponentInParent<EntityController>();
			if (this.entityController != null)
			{
				this.entityController.Entity.TargetUpdateEvent += this.UpdateTarget;
				if (!this.resetOnDeath)
				{
					this.entityController.Entity.DeathEvent += this.StopRotationOnDeath;
				}
			}
		}
		if (this.lookAtTarget)
		{
			Quaternion to = Quaternion.LookRotation(this.lookAtTarget.position + this.targetOffset - this.pivot.position);
			Quaternion quaternion = Quaternion.RotateTowards(this.pivot.rotation, to, this.degreesPerSecond * Time.deltaTime);
			if (this.limitRotation)
			{
				quaternion = this.ClampRotation(quaternion);
			}
			this.pivot.rotation = quaternion;
		}
	}

	// Token: 0x06001F3B RID: 7995 RVA: 0x000C05D8 File Offset: 0x000BE7D8
	private IEnumerator Reset()
	{
		if (this.pivot)
		{
			while (this.pivot.rotation != this.rotateStart && !this.died)
			{
				this.pivot.rotation = Quaternion.RotateTowards(this.pivot.rotation, this.rotateStart, this.degreesPerSecond * Time.deltaTime);
				yield return null;
			}
		}
		yield break;
	}

	// Token: 0x06001F3C RID: 7996 RVA: 0x000C05E7 File Offset: 0x000BE7E7
	private void StopRotationOnDeath(Entity e)
	{
		this.died = true;
	}

	// Token: 0x06001F3D RID: 7997 RVA: 0x000C05F0 File Offset: 0x000BE7F0
	private void UpdateTarget(Entity e)
	{
		if (e == null || !(e.wrapperTransform != null))
		{
			this.lookAtTarget = null;
			if (base.gameObject.activeInHierarchy && this.resetOnTargetChange)
			{
				base.StartCoroutine(this.Reset());
			}
			return;
		}
		base.StopAllCoroutines();
		EntityAssetData componentInChildren = e.wrapperTransform.GetComponentInChildren<EntityAssetData>();
		if (!componentInChildren)
		{
			this.lookAtTarget = e.wrapperTransform;
			return;
		}
		if (this.targetType == LookAtEntityTarget.TargetType.CastSpot && componentInChildren.CastSpot)
		{
			this.lookAtTarget = componentInChildren.CastSpot;
			return;
		}
		if (this.targetType == LookAtEntityTarget.TargetType.HitSpot && componentInChildren.HitSpot)
		{
			this.lookAtTarget = componentInChildren.HitSpot;
			return;
		}
		if (this.targetType == LookAtEntityTarget.TargetType.HeadSpot && componentInChildren.HeadSpot)
		{
			this.lookAtTarget = componentInChildren.HeadSpot;
			return;
		}
		this.lookAtTarget = e.wrapperTransform;
	}

	// Token: 0x06001F3E RID: 7998 RVA: 0x000C06DC File Offset: 0x000BE8DC
	private Quaternion ClampRotation(Quaternion targetRotation)
	{
		Vector3 eulerAngles = targetRotation.eulerAngles;
		if (eulerAngles.x < 180f)
		{
			eulerAngles.x = Mathf.Clamp(eulerAngles.x, 0f, this.maxDownAngle);
		}
		else
		{
			eulerAngles.x = Mathf.Clamp(eulerAngles.x, this.actualUpAngle, 360f);
		}
		eulerAngles.z = 0f;
		return Quaternion.Euler(eulerAngles);
	}

	// Token: 0x04001858 RID: 6232
	public Transform pivot;

	// Token: 0x04001859 RID: 6233
	public float degreesPerSecond = 24f;

	// Token: 0x0400185A RID: 6234
	public bool limitRotation;

	// Token: 0x0400185B RID: 6235
	public float maxUpAngle;

	// Token: 0x0400185C RID: 6236
	public float maxDownAngle;

	// Token: 0x0400185D RID: 6237
	public LookAtEntityTarget.TargetType targetType = LookAtEntityTarget.TargetType.HeadSpot;

	// Token: 0x0400185E RID: 6238
	public Vector3 targetOffset;

	// Token: 0x0400185F RID: 6239
	public bool resetOnTargetChange;

	// Token: 0x04001860 RID: 6240
	public bool resetOnDeath;

	// Token: 0x04001861 RID: 6241
	private float actualUpAngle;

	// Token: 0x04001862 RID: 6242
	private Quaternion rotateStart;

	// Token: 0x04001863 RID: 6243
	private EntityController entityController;

	// Token: 0x04001864 RID: 6244
	private Transform lookAtTarget;

	// Token: 0x04001865 RID: 6245
	private bool died;

	// Token: 0x02000B45 RID: 2885
	public enum TargetType
	{
		// Token: 0x04004521 RID: 17697
		Root,
		// Token: 0x04004522 RID: 17698
		HitSpot,
		// Token: 0x04004523 RID: 17699
		CastSpot,
		// Token: 0x04004524 RID: 17700
		HeadSpot
	}
}
