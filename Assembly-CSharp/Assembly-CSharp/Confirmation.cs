using System;
using UnityEngine;

// Token: 0x0200061D RID: 1565
public class Confirmation : ModalWindow
{
	// Token: 0x17000485 RID: 1157
	// (get) Token: 0x060027D9 RID: 10201 RVA: 0x000EA8BF File Offset: 0x000E8ABF
	public static bool IsOpen
	{
		get
		{
			return Confirmation.mInstance != null;
		}
	}

	// Token: 0x060027DA RID: 10202 RVA: 0x000EA8CC File Offset: 0x000E8ACC
	private void Awake()
	{
		Confirmation.mInstance = this;
	}

	// Token: 0x060027DB RID: 10203 RVA: 0x000EA8D4 File Offset: 0x000E8AD4
	private void OnDestroy()
	{
		Confirmation.mInstance = null;
	}

	// Token: 0x060027DC RID: 10204 RVA: 0x000EA8DC File Offset: 0x000E8ADC
	private void Start()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnYes.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onYesClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnNo.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.onNoClick));
		if (this.BtnClose != null)
		{
			UIEventListener uieventListener3 = UIEventListener.Get(this.BtnClose.gameObject);
			uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.onCloseClick));
		}
	}

	// Token: 0x060027DD RID: 10205 RVA: 0x000EA98C File Offset: 0x000E8B8C
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
		{
			this.callback(true);
			this.Close();
		}
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.X))
		{
			this.Close();
		}
	}

	// Token: 0x060027DE RID: 10206 RVA: 0x000EA9D8 File Offset: 0x000E8BD8
	protected void ShowConfirmation(string title, string message, Action<bool> callback)
	{
		this.Title.text = title;
		this.Message.text = message;
		this.callback = callback;
	}

	// Token: 0x060027DF RID: 10207 RVA: 0x000EA9F9 File Offset: 0x000E8BF9
	protected void onYesClick(GameObject go)
	{
		this.callback(true);
		this.Close();
	}

	// Token: 0x060027E0 RID: 10208 RVA: 0x000EAA0D File Offset: 0x000E8C0D
	protected void onNoClick(GameObject go)
	{
		this.callback(false);
		this.Close();
	}

	// Token: 0x060027E1 RID: 10209 RVA: 0x000EAA21 File Offset: 0x000E8C21
	protected void onCloseClick(GameObject go)
	{
		this.Close();
	}

	// Token: 0x060027E2 RID: 10210 RVA: 0x000EAA29 File Offset: 0x000E8C29
	protected override void Close()
	{
		this.callback = null;
		base.Close();
	}

	// Token: 0x060027E3 RID: 10211 RVA: 0x000EAA38 File Offset: 0x000E8C38
	public static void Show(string title, string message, string yesLabel, string noLabel, Action<bool> callback, bool Closable = false, bool enableCollider = true, bool large = false)
	{
		Confirmation.Show(title, message, callback, Closable, enableCollider, large);
		Confirmation.SetLabels(yesLabel, noLabel);
	}

	// Token: 0x060027E4 RID: 10212 RVA: 0x000EAA50 File Offset: 0x000E8C50
	public static void Show(string title, string message, Action<bool> callback, bool isClosable = false, bool enableCollider = true, bool isLarge = false)
	{
		if (Confirmation.mInstance == null)
		{
			Confirmation.mInstance = Confirmation.CreateInstance(isClosable, enableCollider, isLarge);
		}
		Confirmation.mInstance.ShowConfirmation(title, message, callback);
	}

	// Token: 0x060027E5 RID: 10213 RVA: 0x000EAA7C File Offset: 0x000E8C7C
	private static Confirmation CreateInstance(bool isClosable, bool enableCollider, bool isLarge)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>(isLarge ? "ConfirmationLarge" : "Confirmation"), UIManager.Instance.transform);
		gameObject.name = "Confirmation";
		Confirmation component = gameObject.GetComponent<Confirmation>();
		component.blocker.enabled = enableCollider;
		component.Init();
		if (component.BtnClose != null)
		{
			component.BtnClose.gameObject.SetActive(isClosable);
		}
		return component;
	}

	// Token: 0x060027E6 RID: 10214 RVA: 0x000EAAEF File Offset: 0x000E8CEF
	public static void Dismiss()
	{
		if (Confirmation.mInstance != null)
		{
			Confirmation.mInstance.Close();
		}
	}

	// Token: 0x060027E7 RID: 10215 RVA: 0x000EAB08 File Offset: 0x000E8D08
	public static void SetLabels(string yesLabel, string noLabel)
	{
		if (Confirmation.mInstance == null)
		{
			return;
		}
		UILabel componentInChildren = Confirmation.mInstance.BtnYes.GetComponentInChildren<UILabel>();
		UILabel componentInChildren2 = Confirmation.mInstance.BtnNo.GetComponentInChildren<UILabel>();
		if (componentInChildren != null)
		{
			componentInChildren.text = yesLabel;
		}
		if (componentInChildren2 != null)
		{
			componentInChildren2.text = noLabel;
		}
	}

	// Token: 0x060027E8 RID: 10216 RVA: 0x000EAB64 File Offset: 0x000E8D64
	public static void OpenUrl(string url)
	{
		Confirmation.Show("Open Web Page", "This will open a website in your browser, continue?", delegate(bool b)
		{
			if (b)
			{
				Application.OpenURL(url);
			}
		}, false, true, false);
	}

	// Token: 0x040025B9 RID: 9657
	protected static Confirmation mInstance;

	// Token: 0x040025BA RID: 9658
	protected Action<bool> callback;

	// Token: 0x040025BB RID: 9659
	public BoxCollider2D blocker;

	// Token: 0x040025BC RID: 9660
	public UILabel Title;

	// Token: 0x040025BD RID: 9661
	public UILabel Message;

	// Token: 0x040025BE RID: 9662
	public UIButton BtnYes;

	// Token: 0x040025BF RID: 9663
	public UIButton BtnNo;

	// Token: 0x040025C0 RID: 9664
	public UIButton BtnClose;
}
