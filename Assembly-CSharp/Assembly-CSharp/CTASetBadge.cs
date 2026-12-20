using System;
using UnityEngine;

// Token: 0x020000B6 RID: 182
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Set Badge")]
public class CTASetBadge : ClientTriggerAction
{
	// Token: 0x0600034D RID: 845 RVA: 0x00012838 File Offset: 0x00010A38
	protected override void OnExecute()
	{
		Badge badge = Badges.Get(this.BadgeID);
		if (badge != null)
		{
			Game.Instance.SendBitFlagUpdateRequest(badge.BitFlagName, (byte)badge.BitFlagIndex, this.Value);
		}
	}

	// Token: 0x040002A2 RID: 674
	public int BadgeID;

	// Token: 0x040002A3 RID: 675
	public bool Value;
}
