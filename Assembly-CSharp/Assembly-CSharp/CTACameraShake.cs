using System;
using UnityEngine;

// Token: 0x02000095 RID: 149
public class CTACameraShake : ClientTriggerAction
{
	// Token: 0x06000301 RID: 769 RVA: 0x00011D75 File Offset: 0x0000FF75
	protected override void OnExecute()
	{
		Game.Instance.camController.PlayCameraShake(this.style, this.shakeMultiplier, this.duration);
	}

	// Token: 0x04000266 RID: 614
	public SpellCamShake.Style style;

	// Token: 0x04000267 RID: 615
	[Range(0.1f, 10f)]
	public float shakeMultiplier = 0.1f;

	// Token: 0x04000268 RID: 616
	[Range(0.1f, 10f)]
	public float duration = 0.1f;
}
