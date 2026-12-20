using System;
using UnityEngine;

// Token: 0x02000593 RID: 1427
public class Keybind
{
	// Token: 0x06002334 RID: 9012 RVA: 0x000D0ACB File Offset: 0x000CECCB
	public Keybind()
	{
	}

	// Token: 0x06002335 RID: 9013 RVA: 0x000D0AD3 File Offset: 0x000CECD3
	public Keybind(Keybind keybind)
	{
		this.name = keybind.name;
		this.key = keybind.key;
		this.action = keybind.action;
	}

	// Token: 0x04002083 RID: 8323
	public string name;

	// Token: 0x04002084 RID: 8324
	public KeyCode key;

	// Token: 0x04002085 RID: 8325
	public InputAction action;
}
