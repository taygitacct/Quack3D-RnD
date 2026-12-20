using System;
using UnityEngine;

// Token: 0x02000623 RID: 1571
public class ConfirmationTextField : ModalWindow
{
	// Token: 0x06002826 RID: 10278 RVA: 0x000EC59A File Offset: 0x000EA79A
	private void Awake()
	{
		ConfirmationTextField.m2Instance = this;
	}

	// Token: 0x06002827 RID: 10279 RVA: 0x000EC5A2 File Offset: 0x000EA7A2
	private void OnDestroy()
	{
		ConfirmationTextField.m2Instance = null;
	}

	// Token: 0x06002828 RID: 10280 RVA: 0x000EC5AC File Offset: 0x000EA7AC
	private void Start()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.BtnYes.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.onYesClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.BtnNo.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.onNoClick));
	}

	// Token: 0x06002829 RID: 10281 RVA: 0x000EC61B File Offset: 0x000EA81B
	protected void ShowConfirmation(string title, string message, Action<bool> callback)
	{
		this.Title.text = title;
		this.Message.text = message;
		this.callback = callback;
	}

	// Token: 0x0600282A RID: 10282 RVA: 0x000EC63C File Offset: 0x000EA83C
	protected void onYesClick(GameObject go)
	{
		if (this.TextInput.value == this.confirmationText)
		{
			this.TextInput.value = null;
			this.callback(true);
			this.Close();
		}
	}

	// Token: 0x0600282B RID: 10283 RVA: 0x000EC674 File Offset: 0x000EA874
	public void SubmitText()
	{
		Debug.Log("TEXT VALUE =  " + UIInput.current.value);
		if (UIInput.current.value == this.confirmationText)
		{
			UIInput.current.value = null;
			this.callback(true);
			this.Close();
		}
	}

	// Token: 0x0600282C RID: 10284 RVA: 0x000EC6CE File Offset: 0x000EA8CE
	protected void onNoClick(GameObject go)
	{
		this.callback(false);
		this.Close();
	}

	// Token: 0x0600282D RID: 10285 RVA: 0x000EC6E2 File Offset: 0x000EA8E2
	protected override void Close()
	{
		this.callback = null;
		base.Close();
	}

	// Token: 0x0600282E RID: 10286 RVA: 0x000EC6F4 File Offset: 0x000EA8F4
	public static void Show(string title, string message, Action<bool> callback, string textFieldConfirmation)
	{
		if (ConfirmationTextField.m2Instance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("ConfirmationTextField"), UIManager.Instance.transform);
			gameObject.name = "ConfirmationTextField";
			ConfirmationTextField.m2Instance = gameObject.GetComponent<ConfirmationTextField>();
			ConfirmationTextField.m2Instance.Init();
		}
		ConfirmationTextField.m2Instance.confirmationText = textFieldConfirmation;
		ConfirmationTextField.m2Instance.ShowConfirmation(title, message, callback);
	}

	// Token: 0x0600282F RID: 10287 RVA: 0x000EC760 File Offset: 0x000EA960
	public static void SetLabels(string yes, string no)
	{
		if (ConfirmationTextField.m2Instance != null)
		{
			UILabel componentInChildren = ConfirmationTextField.m2Instance.BtnYes.GetComponentInChildren<UILabel>();
			UILabel componentInChildren2 = ConfirmationTextField.m2Instance.BtnNo.GetComponentInChildren<UILabel>();
			if (componentInChildren != null)
			{
				Debug.Log("Setting yes to " + yes);
				componentInChildren.text = yes;
			}
			if (componentInChildren2 != null)
			{
				Debug.Log("Setting no to " + no);
				componentInChildren2.text = no;
			}
		}
	}

	// Token: 0x06002830 RID: 10288 RVA: 0x000EC7DC File Offset: 0x000EA9DC
	public static void Show(string title, string message, Action<bool> callback, string textFieldConfirmation, string prompt, bool password, int charLimit)
	{
		if (ConfirmationTextField.m2Instance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("ConfirmationTextField"), UIManager.Instance.transform);
			gameObject.name = "ConfirmationTextField";
			ConfirmationTextField.m2Instance = gameObject.GetComponent<ConfirmationTextField>();
			ConfirmationTextField.m2Instance.Init();
		}
		ConfirmationTextField.m2Instance.confirmationText = textFieldConfirmation;
		if (password)
		{
			ConfirmationTextField.m2Instance.TextInput.inputType = UIInput.InputType.Password;
		}
		ConfirmationTextField.m2Instance.TextInput.characterLimit = charLimit;
		ConfirmationTextField.m2Instance.Prompt.text = prompt;
		ConfirmationTextField.m2Instance.ShowConfirmation(title, message, callback);
	}

	// Token: 0x0400260B RID: 9739
	protected static ConfirmationTextField m2Instance;

	// Token: 0x0400260C RID: 9740
	protected Action<bool> callback;

	// Token: 0x0400260D RID: 9741
	public UILabel Title;

	// Token: 0x0400260E RID: 9742
	public UILabel Message;

	// Token: 0x0400260F RID: 9743
	public UILabel Prompt;

	// Token: 0x04002610 RID: 9744
	public UIButton BtnYes;

	// Token: 0x04002611 RID: 9745
	public UIButton BtnNo;

	// Token: 0x04002612 RID: 9746
	public UIInput TextInput;

	// Token: 0x04002613 RID: 9747
	private string confirmationText = "";
}
