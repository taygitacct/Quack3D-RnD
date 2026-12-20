using System;
using UnityEngine;

// Token: 0x02000627 RID: 1575
public class MessageBox : ModalWindow
{
	// Token: 0x1700048A RID: 1162
	// (get) Token: 0x0600284C RID: 10316 RVA: 0x000ECC5D File Offset: 0x000EAE5D
	// (set) Token: 0x0600284D RID: 10317 RVA: 0x000ECC64 File Offset: 0x000EAE64
	public static MessageBox Instance { get; protected set; }

	// Token: 0x0600284E RID: 10318 RVA: 0x000ECC6C File Offset: 0x000EAE6C
	protected virtual void Awake()
	{
		MessageBox.Instance = this;
	}

	// Token: 0x0600284F RID: 10319 RVA: 0x000ECC74 File Offset: 0x000EAE74
	protected virtual void OnDestroy()
	{
		MessageBox.Instance = null;
	}

	// Token: 0x06002850 RID: 10320 RVA: 0x000ECC7C File Offset: 0x000EAE7C
	protected virtual void Start()
	{
		if (this.ButtonClose != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.ButtonClose.gameObject);
			uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onCloseClick));
		}
	}

	// Token: 0x06002851 RID: 10321 RVA: 0x000ECCC8 File Offset: 0x000EAEC8
	protected void onCloseClick(GameObject go)
	{
		if (this.callback != null)
		{
			this.callback();
		}
		this.Close();
	}

	// Token: 0x06002852 RID: 10322 RVA: 0x000ECCE3 File Offset: 0x000EAEE3
	protected override void Close()
	{
		this.callback = null;
		base.Close();
	}

	// Token: 0x06002853 RID: 10323 RVA: 0x000ECCF4 File Offset: 0x000EAEF4
	public static void Show(string title, string message, string buttonText, Action callback = null)
	{
		if (MessageBox.Instance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("MessageBox"), UIManager.Instance.transform);
			gameObject.name = "MessageBox";
			MessageBox.Instance = gameObject.GetComponent<MessageBox>();
			MessageBox.Instance.Init();
		}
		MessageBox.Instance.callback = callback;
		MessageBox.Instance.Title.text = title;
		MessageBox.Instance.Message.text = message;
		MessageBox.Instance.ButtonText.text = buttonText;
	}

	// Token: 0x06002854 RID: 10324 RVA: 0x000ECD81 File Offset: 0x000EAF81
	public static void Show(string title, string message, Action callback = null)
	{
		MessageBox.Show(title, message, "OK", callback);
	}

	// Token: 0x04002625 RID: 9765
	protected Action callback;

	// Token: 0x04002626 RID: 9766
	[Header("Normal Box")]
	public UILabel Title;

	// Token: 0x04002627 RID: 9767
	public UILabel Message;

	// Token: 0x04002628 RID: 9768
	public UILabel ButtonText;

	// Token: 0x04002629 RID: 9769
	public UIButton ButtonClose;
}
