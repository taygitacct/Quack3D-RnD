using System;
using UnityEngine;

// Token: 0x0200017F RID: 383
[AddComponentMenu("Interactivity/Machine Listeners/Machine State Material Property Tween")]
public class MachineStateMaterialPropertyTween : MachineState
{
	// Token: 0x060005F0 RID: 1520 RVA: 0x0001B622 File Offset: 0x00019822
	private void Start()
	{
		this.materials = base.TargetTransform.GetComponent<Renderer>().materials;
		this.InteractiveObject.StateUpdated += this.OnMachineStateUpdate;
		this.OnMachineInitialized(this.InteractiveObject.State);
	}

	// Token: 0x060005F1 RID: 1521 RVA: 0x0001B662 File Offset: 0x00019862
	private void OnDestroy()
	{
		this.InteractiveObject.StateUpdated -= this.OnMachineStateUpdate;
	}

	// Token: 0x060005F2 RID: 1522 RVA: 0x0001B67B File Offset: 0x0001987B
	private void OnMachineInitialized(byte state)
	{
		if (state == this.State)
		{
			this.UpdateMaterials(this.toValue);
			return;
		}
		this.UpdateMaterials(this.fromValue);
	}

	// Token: 0x060005F3 RID: 1523 RVA: 0x0001B6A0 File Offset: 0x000198A0
	private void OnMachineStateUpdate(byte state)
	{
		if (state == this.State)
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

	// Token: 0x060005F4 RID: 1524 RVA: 0x0001B794 File Offset: 0x00019994
	private void UpdateMaterials(float value)
	{
		Material[] array = this.materials;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].SetFloat(this.propertyName, value);
		}
	}

	// Token: 0x040004ED RID: 1261
	private Material[] materials;

	// Token: 0x040004EE RID: 1262
	public string propertyName;

	// Token: 0x040004EF RID: 1263
	public float time;

	// Token: 0x040004F0 RID: 1264
	public float fromValue;

	// Token: 0x040004F1 RID: 1265
	public float toValue;
}
