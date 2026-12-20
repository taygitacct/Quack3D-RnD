using System;
using UnityEngine;

// Token: 0x020000BC RID: 188
[AddComponentMenu("Interactivity/Client Trigger Actions/CTA Spawn Interact")]
public class CTASpawnInteract : ClientTriggerAction
{
	// Token: 0x0600035D RID: 861 RVA: 0x000129E0 File Offset: 0x00010BE0
	protected override void OnExecute()
	{
		NPC npcBySpawnId = Entities.Instance.GetNpcBySpawnId(this.NPCSpawn.ID);
		if (npcBySpawnId != null)
		{
			npcBySpawnId.NPCInteract();
		}
	}

	// Token: 0x040002BE RID: 702
	public string Title;

	// Token: 0x040002BF RID: 703
	public NPCSpawn NPCSpawn;
}
