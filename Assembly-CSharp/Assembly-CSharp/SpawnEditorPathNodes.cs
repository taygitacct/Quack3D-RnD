using System;
using UnityEngine;

// Token: 0x020000E6 RID: 230
[AddComponentMenu("Interactivity/Client Trigger Actions/SpawnEditorPathNodes")]
public class SpawnEditorPathNodes : ClientTriggerAction
{
	// Token: 0x060003C3 RID: 963 RVA: 0x00013FA8 File Offset: 0x000121A8
	protected override void OnExecute()
	{
		if (UINPCEditor.Instance != null)
		{
			UINPCEditor.Instance.OpenPath(this.SpawnID);
		}
	}

	// Token: 0x0400031B RID: 795
	public int SpawnID;
}
