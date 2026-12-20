using System;
using UnityEngine;

// Token: 0x020000E7 RID: 231
[AddComponentMenu("Interactivity/Client Trigger Actions/SpawnEditorSpawner")]
public class SpawnEditorSpawner : ClientTriggerAction
{
	// Token: 0x060003C5 RID: 965 RVA: 0x00013FCF File Offset: 0x000121CF
	protected override void OnExecute()
	{
		if (UINPCEditor.Instance != null)
		{
			UINPCEditor.Instance.OpenSpawnID(this.SpawnID);
		}
	}

	// Token: 0x0400031C RID: 796
	public int SpawnID;
}
