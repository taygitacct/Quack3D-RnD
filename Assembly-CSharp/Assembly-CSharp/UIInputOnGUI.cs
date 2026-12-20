using System;
using UnityEngine;

// Token: 0x0200022D RID: 557
[RequireComponent(typeof(UIInput))]
public class UIInputOnGUI : MonoBehaviour
{
	// Token: 0x06000E37 RID: 3639 RVA: 0x00053B79 File Offset: 0x00051D79
	private void Awake()
	{
		this.mInput = base.GetComponent<UIInput>();
	}

	// Token: 0x06000E38 RID: 3640 RVA: 0x00053B87 File Offset: 0x00051D87
	private void OnGUI()
	{
		if (Event.current.rawType == EventType.KeyDown)
		{
			this.mInput.ProcessEvent(Event.current);
		}
	}

	// Token: 0x04000AB7 RID: 2743
	[NonSerialized]
	private UIInput mInput;
}
