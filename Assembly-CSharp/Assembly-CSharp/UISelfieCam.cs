using System;
using UnityEngine;

// Token: 0x020006CF RID: 1743
public class UISelfieCam : UIWindow
{
	// Token: 0x060032AE RID: 12974 RVA: 0x00165205 File Offset: 0x00163405
	public static void Load()
	{
		if (UISelfieCam.instance == null)
		{
			UISelfieCam.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/SelfieCam"), UIManager.Instance.transform).GetComponent<UISelfieCam>();
			UISelfieCam.instance.Init();
		}
	}

	// Token: 0x060032AF RID: 12975 RVA: 0x00165241 File Offset: 0x00163441
	protected override void Init()
	{
		base.Init();
		UIGame.Instance.gameObject.SetActive(false);
	}

	// Token: 0x060032B0 RID: 12976 RVA: 0x00165259 File Offset: 0x00163459
	protected override void Destroy()
	{
		BusyDialog.Close();
		UIGame.Instance.gameObject.SetActive(true);
		base.Destroy();
	}

	// Token: 0x060032B1 RID: 12977 RVA: 0x00165276 File Offset: 0x00163476
	public void ClickLogo()
	{
		this.Close();
	}

	// Token: 0x060032B2 RID: 12978 RVA: 0x0016527E File Offset: 0x0016347E
	public override void Close()
	{
		base.Close();
	}

	// Token: 0x040030A2 RID: 12450
	private static UISelfieCam instance;
}
