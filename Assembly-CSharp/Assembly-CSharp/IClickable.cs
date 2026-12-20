using System;
using UnityEngine;

// Token: 0x020000EE RID: 238
public interface IClickable : IInteractable
{
	// Token: 0x060003ED RID: 1005
	void OnClick(Vector3 hitpoint);

	// Token: 0x060003EE RID: 1006
	void OnDoubleClick();
}
