using System;
using UnityEngine;

// Token: 0x020003C8 RID: 968
public class GateColliderZCheck : MonoBehaviour
{
	// Token: 0x06001F71 RID: 8049 RVA: 0x000C136E File Offset: 0x000BF56E
	private void Start()
	{
		this.player = Entities.Instance.me;
		this.collide = base.GetComponent<Collider>();
	}

	// Token: 0x06001F72 RID: 8050 RVA: 0x000C138C File Offset: 0x000BF58C
	private void Update()
	{
		if (this.player.position.z > base.transform.position.z)
		{
			this.collide.isTrigger = false;
			return;
		}
		this.collide.isTrigger = true;
	}

	// Token: 0x040018AE RID: 6318
	private Player player;

	// Token: 0x040018AF RID: 6319
	private Collider collide;
}
