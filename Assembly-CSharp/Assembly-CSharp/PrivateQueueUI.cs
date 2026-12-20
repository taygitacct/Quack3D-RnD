using System;
using UnityEngine;

// Token: 0x02000601 RID: 1537
public class PrivateQueueUI : ModalWindow
{
	// Token: 0x060026E2 RID: 9954 RVA: 0x000E5B5A File Offset: 0x000E3D5A
	private void Awake()
	{
		PrivateQueueUI.instance = this;
	}

	// Token: 0x060026E3 RID: 9955 RVA: 0x000E5B64 File Offset: 0x000E3D64
	private void Start()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnCreate.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCreateClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnJoin.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnJoinClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.BtnClose.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
	}

	// Token: 0x060026E4 RID: 9956 RVA: 0x000E5C04 File Offset: 0x000E3E04
	private void OnDestroy()
	{
		PrivateQueueUI.instance = null;
	}

	// Token: 0x060026E5 RID: 9957 RVA: 0x000E5C0C File Offset: 0x000E3E0C
	public static void Show(int queueID)
	{
		if (PrivateQueueUI.instance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIPrivateQueue"), UIManager.Instance.transform);
			gameObject.name = "UIPrivateQueue";
			PrivateQueueUI.instance = gameObject.GetComponent<PrivateQueueUI>();
			PrivateQueueUI.instance.Init();
		}
		PrivateQueueUI.instance.queueID = queueID;
	}

	// Token: 0x060026E6 RID: 9958 RVA: 0x000E5C69 File Offset: 0x000E3E69
	private void OnCreateClick(GameObject go)
	{
		if (!this.ValidatePassword(this.InputPassword.value))
		{
			return;
		}
		AEC.getInstance().sendRequest(new RequestJoinQueue(this.queueID, this.InputPassword.value, true));
		this.Close();
	}

	// Token: 0x060026E7 RID: 9959 RVA: 0x000E5CA6 File Offset: 0x000E3EA6
	private void OnJoinClick(GameObject go)
	{
		if (!this.ValidatePassword(this.InputPassword.value))
		{
			return;
		}
		AEC.getInstance().sendRequest(new RequestJoinQueue(this.queueID, this.InputPassword.value, false));
		this.Close();
	}

	// Token: 0x060026E8 RID: 9960 RVA: 0x000E5CE3 File Offset: 0x000E3EE3
	private void OnCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x060026E9 RID: 9961 RVA: 0x000E5CEB File Offset: 0x000E3EEB
	public void OnPasswordChange()
	{
		this.DefaultText.gameObject.SetActive(string.IsNullOrEmpty(this.InputPassword.value));
	}

	// Token: 0x060026EA RID: 9962 RVA: 0x000E5D0D File Offset: 0x000E3F0D
	private bool ValidatePassword(string password)
	{
		if (string.IsNullOrEmpty(password))
		{
			Notification.ShowWarning("Must provide a password", 3f);
			return false;
		}
		if (password.Length > 20)
		{
			Notification.ShowWarning("Please use a shorter password", 3f);
			return false;
		}
		return true;
	}

	// Token: 0x040024D4 RID: 9428
	private static PrivateQueueUI instance;

	// Token: 0x040024D5 RID: 9429
	public UIButton BtnCreate;

	// Token: 0x040024D6 RID: 9430
	public UIButton BtnJoin;

	// Token: 0x040024D7 RID: 9431
	public UIButton BtnClose;

	// Token: 0x040024D8 RID: 9432
	public UIInput InputPassword;

	// Token: 0x040024D9 RID: 9433
	public UILabel DefaultText;

	// Token: 0x040024DA RID: 9434
	private int queueID;
}
