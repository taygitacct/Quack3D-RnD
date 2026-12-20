using System;
using UnityEngine;

// Token: 0x020002A6 RID: 678
public class AE_SpellFXData : MonoBehaviour
{
	// Token: 0x04000EFA RID: 3834
	public AE_SpellFXData.Type type;

	// Token: 0x04000EFB RID: 3835
	public Vector3 offset;

	// Token: 0x04000EFC RID: 3836
	public bool isSticky;

	// Token: 0x02000A6D RID: 2669
	public enum Type
	{
		// Token: 0x040041C4 RID: 16836
		Undefined,
		// Token: 0x040041C5 RID: 16837
		Projectile,
		// Token: 0x040041C6 RID: 16838
		Impact,
		// Token: 0x040041C7 RID: 16839
		Aura
	}
}
