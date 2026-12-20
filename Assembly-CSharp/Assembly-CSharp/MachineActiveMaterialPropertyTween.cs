using System;
using UnityEngine;

// Token: 0x02000167 RID: 359
[AddComponentMenu("Interactivity/Machine Listeners/Machine Active Material Property Tween")]
public class MachineActiveMaterialPropertyTween : MachineActive
{
	// Token: 0x0600054C RID: 1356 RVA: 0x00017D32 File Offset: 0x00015F32
	private void Start()
	{
		this.materials = base.TargetTransform.GetComponent<Renderer>().materials;
		this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdate;
		this.OnMachineInitialized(this.InteractiveObject.IsActive);
	}

	// Token: 0x0600054D RID: 1357 RVA: 0x00017D74 File Offset: 0x00015F74
	private void OnMachineActiveUpdate(bool active)
	{
		if (active)
		{
			iTween.ValueTo(base.TargetTransform.gameObject, iTween.Hash(new object[]
			{
				"from",
				this.fromValue,
				"to",
				this.toValue,
				"time",
				this.time,
				"onUpdate",
				"UpdateMaterials"
			}));
			return;
		}
		iTween.ValueTo(base.TargetTransform.gameObject, iTween.Hash(new object[]
		{
			"from",
			this.toValue,
			"to",
			this.fromValue,
			"time",
			this.time,
			"onUpdate",
			"UpdateMaterials"
		}));
	}

	// Token: 0x0600054E RID: 1358 RVA: 0x00017E60 File Offset: 0x00016060
	private void UpdateMaterials(float value)
	{
		Material[] array = this.materials;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetFloat(this.propertyName, value);
		}
	}

	// Token: 0x0600054F RID: 1359 RVA: 0x00017E91 File Offset: 0x00016091
	private void OnMachineInitialized(bool active)
	{
		if (active)
		{
			this.UpdateMaterials(this.toValue);
			return;
		}
		this.UpdateMaterials(this.fromValue);
	}

	// Token: 0x06000550 RID: 1360 RVA: 0x00017EAF File Offset: 0x000160AF
	private void OnDestroy()
	{
		this.InteractiveObject.ActiveUpdated -= this.OnMachineActiveUpdate;
	}

	// Token: 0x0400047C RID: 1148
	public string propertyName;

	// Token: 0x0400047D RID: 1149
	public float time;

	// Token: 0x0400047E RID: 1150
	public float fromValue;

	// Token: 0x0400047F RID: 1151
	public float toValue;

	// Token: 0x04000480 RID: 1152
	private Material[] materials;
}
