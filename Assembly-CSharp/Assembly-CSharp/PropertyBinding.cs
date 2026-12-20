using System;
using UnityEngine;

// Token: 0x02000203 RID: 515
[ExecuteInEditMode]
[AddComponentMenu("NGUI/Internal/Property Binding")]
public class PropertyBinding : MonoBehaviour
{
	// Token: 0x06000B0B RID: 2827 RVA: 0x0003F662 File Offset: 0x0003D862
	private void Start()
	{
		this.UpdateTarget();
		if (this.update == PropertyBinding.UpdateCondition.OnStart)
		{
			base.enabled = false;
		}
	}

	// Token: 0x06000B0C RID: 2828 RVA: 0x0003F679 File Offset: 0x0003D879
	private void Update()
	{
		if (this.update == PropertyBinding.UpdateCondition.OnUpdate)
		{
			this.UpdateTarget();
		}
	}

	// Token: 0x06000B0D RID: 2829 RVA: 0x0003F68A File Offset: 0x0003D88A
	private void LateUpdate()
	{
		if (this.update == PropertyBinding.UpdateCondition.OnLateUpdate)
		{
			this.UpdateTarget();
		}
	}

	// Token: 0x06000B0E RID: 2830 RVA: 0x0003F69B File Offset: 0x0003D89B
	private void FixedUpdate()
	{
		if (this.update == PropertyBinding.UpdateCondition.OnFixedUpdate)
		{
			this.UpdateTarget();
		}
	}

	// Token: 0x06000B0F RID: 2831 RVA: 0x0003F6AC File Offset: 0x0003D8AC
	private void OnValidate()
	{
		if (this.source != null)
		{
			this.source.Reset();
		}
		if (this.target != null)
		{
			this.target.Reset();
		}
	}

	// Token: 0x06000B10 RID: 2832 RVA: 0x0003F6D4 File Offset: 0x0003D8D4
	[ContextMenu("Update Now")]
	public void UpdateTarget()
	{
		if (this.source != null && this.target != null && this.source.isValid && this.target.isValid)
		{
			if (this.direction == PropertyBinding.Direction.SourceUpdatesTarget)
			{
				this.target.Set(this.source.Get());
				return;
			}
			if (this.direction == PropertyBinding.Direction.TargetUpdatesSource)
			{
				this.source.Set(this.target.Get());
				return;
			}
			if (this.source.GetPropertyType() == this.target.GetPropertyType())
			{
				object obj = this.source.Get();
				if (this.mLastValue == null || !this.mLastValue.Equals(obj))
				{
					this.mLastValue = obj;
					this.target.Set(obj);
					return;
				}
				obj = this.target.Get();
				if (!this.mLastValue.Equals(obj))
				{
					this.mLastValue = obj;
					this.source.Set(obj);
				}
			}
		}
	}

	// Token: 0x040008BB RID: 2235
	public PropertyReference source;

	// Token: 0x040008BC RID: 2236
	public PropertyReference target;

	// Token: 0x040008BD RID: 2237
	public PropertyBinding.Direction direction;

	// Token: 0x040008BE RID: 2238
	public PropertyBinding.UpdateCondition update = PropertyBinding.UpdateCondition.OnUpdate;

	// Token: 0x040008BF RID: 2239
	public bool editMode = true;

	// Token: 0x040008C0 RID: 2240
	private object mLastValue;

	// Token: 0x0200095E RID: 2398
	[DoNotObfuscateNGUI]
	public enum UpdateCondition
	{
		// Token: 0x04003D27 RID: 15655
		OnStart,
		// Token: 0x04003D28 RID: 15656
		OnUpdate,
		// Token: 0x04003D29 RID: 15657
		OnLateUpdate,
		// Token: 0x04003D2A RID: 15658
		OnFixedUpdate
	}

	// Token: 0x0200095F RID: 2399
	[DoNotObfuscateNGUI]
	public enum Direction
	{
		// Token: 0x04003D2C RID: 15660
		SourceUpdatesTarget,
		// Token: 0x04003D2D RID: 15661
		TargetUpdatesSource,
		// Token: 0x04003D2E RID: 15662
		BiDirectional
	}
}
