using System;
using UnityEngine;

// Token: 0x020006B9 RID: 1721
public abstract class UINotificationIcon : MonoBehaviour
{
	// Token: 0x0600319B RID: 12699
	public abstract bool ShouldIBeOn();

	// Token: 0x04002F93 RID: 12179
	public GameObject notifIcon;

	// Token: 0x04002F94 RID: 12180
	public bool requiresOn;
}
