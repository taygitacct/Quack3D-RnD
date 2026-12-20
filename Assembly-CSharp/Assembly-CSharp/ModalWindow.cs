using System;
using UnityEngine;

// Token: 0x02000629 RID: 1577
public class ModalWindow : MonoBehaviour
{
	// Token: 0x0600285D RID: 10333 RVA: 0x000ED06E File Offset: 0x000EB26E
	public static void Clear()
	{
		while (ModalWindow.instance != null)
		{
			ModalWindow.instance.Close();
		}
	}

	// Token: 0x0600285E RID: 10334 RVA: 0x000ED089 File Offset: 0x000EB289
	protected virtual void Init()
	{
		if (ModalWindow.instance != null)
		{
			ModalWindow.instance.gameObject.SetActive(false);
			this.prevInstance = ModalWindow.instance;
		}
		ModalWindow.instance = this;
	}

	// Token: 0x0600285F RID: 10335 RVA: 0x000ED0B9 File Offset: 0x000EB2B9
	protected virtual void Close()
	{
		UnityEngine.Object.Destroy(base.gameObject);
		if (this.prevInstance != null)
		{
			ModalWindow.instance = this.prevInstance;
			ModalWindow.instance.gameObject.SetActive(true);
			return;
		}
		ModalWindow.instance = null;
	}

	// Token: 0x04002638 RID: 9784
	private ModalWindow prevInstance;

	// Token: 0x04002639 RID: 9785
	private static ModalWindow instance;
}
