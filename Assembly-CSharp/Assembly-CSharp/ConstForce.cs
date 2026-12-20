using System;
using PigeonCoopToolkit.Effects.Trails;
using UnityEngine;

// Token: 0x02000240 RID: 576
public class ConstForce : MonoBehaviour
{
	// Token: 0x06000FC9 RID: 4041 RVA: 0x0005CD94 File Offset: 0x0005AF94
	private void Start()
	{
	}

	// Token: 0x06000FCA RID: 4042 RVA: 0x0005CD98 File Offset: 0x0005AF98
	private void Update()
	{
		SmokePlume[] components = base.GetComponents<SmokePlume>();
		for (int i = 0; i < components.Length; i++)
		{
			components[i].ConstantForce = base.transform.forward * this.speed;
		}
	}

	// Token: 0x04000B8E RID: 2958
	public float speed;
}
