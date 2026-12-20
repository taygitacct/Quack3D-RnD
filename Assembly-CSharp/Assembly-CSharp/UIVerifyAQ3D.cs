using System;
using UnityEngine;

// Token: 0x020006DD RID: 1757
public class UIVerifyAQ3D : UIWindow
{
	// Token: 0x06003333 RID: 13107 RVA: 0x00168B7F File Offset: 0x00166D7F
	public static void Load()
	{
		if (UIVerifyAQ3D.instance == null)
		{
			UIVerifyAQ3D.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/VerifyAQ3D"), UIManager.Instance.transform).GetComponent<UIVerifyAQ3D>();
			UIVerifyAQ3D.instance.Init();
		}
	}

	// Token: 0x06003334 RID: 13108 RVA: 0x00168BBC File Offset: 0x00166DBC
	protected override void Init()
	{
		base.Init();
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnVerifyAQ3D.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnVerifyAQ3DClick));
		this.TitleLabel.text = "Verify Login";
		this.SubtitleLabel.text = "Verify AQ3D login to link Facebook";
	}

	// Token: 0x06003335 RID: 13109 RVA: 0x00168C54 File Offset: 0x00166E54
	private void OnDestroy()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnVerifyAQ3D.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnVerifyAQ3DClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
	}

	// Token: 0x06003336 RID: 13110 RVA: 0x00168CC3 File Offset: 0x00166EC3
	private void OnCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x06003337 RID: 13111 RVA: 0x00168CCC File Offset: 0x00166ECC
	private void OnVerifyAQ3DClick(GameObject go)
	{
		string value = this.LoginUsername.value;
		string value2 = this.LoginPassword.value;
		if (value == "Username" || value == "" || value2 == "")
		{
			return;
		}
		FBManager.AQ3DIntention = 2;
		FBManager.VerifiedAQ3DEmail = value;
		FBManager.VerifiedAQ3DPassword = value2;
		LoginManager.LoginFacebook();
	}

	// Token: 0x0400311A RID: 12570
	[Header("Shared UI")]
	public UILabel TitleLabel;

	// Token: 0x0400311B RID: 12571
	public UILabel SubtitleLabel;

	// Token: 0x0400311C RID: 12572
	public UIButtonColor btnClose;

	// Token: 0x0400311D RID: 12573
	[Header("Verify AQ3D")]
	public UIInput LoginUsername;

	// Token: 0x0400311E RID: 12574
	public UIInput LoginPassword;

	// Token: 0x0400311F RID: 12575
	public UIButtonColor btnVerifyAQ3D;

	// Token: 0x04003120 RID: 12576
	[Header("States")]
	public GameObject StateVerify;

	// Token: 0x04003121 RID: 12577
	public static Action ConvertGuestSuccess;

	// Token: 0x04003122 RID: 12578
	private static UIVerifyAQ3D instance;
}
