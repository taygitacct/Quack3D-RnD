using System;
using UnityEngine;

// Token: 0x0200071C RID: 1820
public class TargetReticleScript : MonoBehaviour
{
	// Token: 0x0600349F RID: 13471 RVA: 0x00171782 File Offset: 0x0016F982
	private void Update()
	{
		base.transform.position = this.targetTransform.position;
	}

	// Token: 0x17000511 RID: 1297
	// (get) Token: 0x060034A0 RID: 13472 RVA: 0x0017179A File Offset: 0x0016F99A
	// (set) Token: 0x060034A1 RID: 13473 RVA: 0x001717A4 File Offset: 0x0016F9A4
	public Entity Target
	{
		get
		{
			return this.target;
		}
		set
		{
			if (value != null && value.IsTargetReticleHidden)
			{
				value = null;
			}
			if (this.target == value)
			{
				return;
			}
			if (this.target != null)
			{
				this.target.Destroyed -= this.Hide;
				Entity entity = this.target;
				entity.ReactUpdated = (Action<Entity>)Delegate.Remove(entity.ReactUpdated, new Action<Entity>(this.UpdateReactionColor));
				this.target.VisualStateChanged -= this.UpdateReactionColor;
			}
			this.target = value;
			if (this.target == null)
			{
				this.targetTransform = null;
				base.gameObject.SetActive(false);
				return;
			}
			if (this.target.wrapper == null)
			{
				return;
			}
			this.target.Destroyed += this.Hide;
			Entity entity2 = this.target;
			entity2.ReactUpdated = (Action<Entity>)Delegate.Combine(entity2.ReactUpdated, new Action<Entity>(this.UpdateReactionColor));
			this.target.VisualStateChanged += this.UpdateReactionColor;
			this.targetTransform = this.target.wrapper.transform;
			this.Projector.orthographicSize = this.target.combatRadius;
			this.Projector.farClipPlane = Mathf.Max(2f, this.target.combatRadius / 3f);
			this.UpdateReactionColor(this.target);
			this.Update();
			base.gameObject.SetActive(true);
		}
	}

	// Token: 0x060034A2 RID: 13474 RVA: 0x00171922 File Offset: 0x0016FB22
	public void Hide()
	{
		this.Target = null;
	}

	// Token: 0x060034A3 RID: 13475 RVA: 0x0017192C File Offset: 0x0016FB2C
	public void InitMaterial()
	{
		if (this.runtimeMaterial == null)
		{
			this.runtimeMaterial = new Material(this.Projector.material);
			this.Projector.material = this.runtimeMaterial;
			this.runtimeMaterial.SetFloat("_Hardness", 1f);
			this.runtimeMaterial.SetFloat("_InnerRadius", 0.9f);
			this.runtimeMaterial.SetFloat("_OuterRadius", 1f);
			this.runtimeMaterial.SetFloat("_ConeAngle", 360f);
			this.runtimeMaterial.SetFloat("_Transparency", 1f);
		}
	}

	// Token: 0x060034A4 RID: 13476 RVA: 0x001719DC File Offset: 0x0016FBDC
	private void UpdateReactionColor(Entity target)
	{
		this.InitMaterial();
		Color value = target.GetReactionColor(Entities.Instance.me);
		this.runtimeMaterial.SetColor("_Color", value);
		this.runtimeMaterial.SetColor("_OutlineColor", value);
	}

	// Token: 0x0400326D RID: 12909
	private const float ProjectionDistance = 5f;

	// Token: 0x0400326E RID: 12910
	private const float FarClipPlane = 10f;

	// Token: 0x0400326F RID: 12911
	public Projector Projector;

	// Token: 0x04003270 RID: 12912
	private Entity target;

	// Token: 0x04003271 RID: 12913
	private Material runtimeMaterial;

	// Token: 0x04003272 RID: 12914
	private Transform targetTransform;
}
