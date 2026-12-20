using System;
using UnityEngine;

// Token: 0x0200061C RID: 1564
public class BusyDialog : MonoBehaviour
{
	// Token: 0x17000483 RID: 1155
	// (get) Token: 0x060027CF RID: 10191 RVA: 0x000EA736 File Offset: 0x000E8936
	public static bool IsVisible
	{
		get
		{
			return BusyDialog.mInstance != null;
		}
	}

	// Token: 0x060027D0 RID: 10192 RVA: 0x000EA743 File Offset: 0x000E8943
	private void Awake()
	{
		BusyDialog.mInstance = this;
	}

	// Token: 0x060027D1 RID: 10193 RVA: 0x000EA74B File Offset: 0x000E894B
	private void OnDestroy()
	{
		BusyDialog.toBeDestroyed = null;
	}

	// Token: 0x140000CD RID: 205
	// (add) Token: 0x060027D2 RID: 10194 RVA: 0x000EA754 File Offset: 0x000E8954
	// (remove) Token: 0x060027D3 RID: 10195 RVA: 0x000EA78C File Offset: 0x000E898C
	public event Action OnClose;

	// Token: 0x060027D4 RID: 10196 RVA: 0x000EA7C4 File Offset: 0x000E89C4
	public static void Close()
	{
		try
		{
			BusyDialog.mInstance.OnClose = null;
			BusyDialog.toBeDestroyed = BusyDialog.mInstance;
			BusyDialog.mInstance = null;
			UnityEngine.Object.Destroy(BusyDialog.toBeDestroyed.gameObject);
		}
		catch (Exception arg)
		{
			Debug.LogWarning(string.Format("Busy Dialog Is Not Open! ({0})", arg));
		}
	}

	// Token: 0x060027D5 RID: 10197 RVA: 0x000EA820 File Offset: 0x000E8A20
	public static void Show(string text, bool closable = false)
	{
		if (BusyDialog.mInstance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(closable ? "BusyDialogClosable" : "BusyDialog"), UIManager.Instance.transform);
			gameObject.name = "BusyDialog";
			BusyDialog.mInstance = gameObject.GetComponent<BusyDialog>();
		}
		BusyDialog.mInstance.Message.text = text.ToUpper();
	}

	// Token: 0x17000484 RID: 1156
	// (get) Token: 0x060027D6 RID: 10198 RVA: 0x000EA887 File Offset: 0x000E8A87
	public static BusyDialog Instance
	{
		get
		{
			if (BusyDialog.mInstance != null)
			{
				return BusyDialog.mInstance;
			}
			return null;
		}
	}

	// Token: 0x060027D7 RID: 10199 RVA: 0x000EA89D File Offset: 0x000E8A9D
	public void ManualClose()
	{
		if (this.OnClose != null)
		{
			this.OnClose();
		}
		BusyDialog.Close();
	}

	// Token: 0x040025B5 RID: 9653
	private static BusyDialog mInstance;

	// Token: 0x040025B6 RID: 9654
	private static BusyDialog toBeDestroyed;

	// Token: 0x040025B7 RID: 9655
	public UILabel Message;
}
