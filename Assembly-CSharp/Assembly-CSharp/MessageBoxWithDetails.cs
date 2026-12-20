using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000628 RID: 1576
public class MessageBoxWithDetails : MessageBox
{
	// Token: 0x06002856 RID: 10326 RVA: 0x000ECD98 File Offset: 0x000EAF98
	protected override void Start()
	{
		base.Start();
		if (this.ButtonCloseFriendly != null)
		{
			UIEventListener uieventListener = UIEventListener.Get(this.ButtonCloseFriendly.gameObject);
			uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(base.onCloseClick));
		}
		if (this.ButtonCloseDetails != null)
		{
			UIEventListener uieventListener2 = UIEventListener.Get(this.ButtonCloseDetails.gameObject);
			uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(base.onCloseClick));
		}
		if (this.ButtonDetails != null)
		{
			UIEventListener uieventListener3 = UIEventListener.Get(this.ButtonDetails.gameObject);
			uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.onDetailsClick));
		}
		if (this.ActionButton != null)
		{
			UIEventListener uieventListener4 = UIEventListener.Get(this.ActionButton.gameObject);
			uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.onActionClick));
		}
	}

	// Token: 0x06002857 RID: 10327 RVA: 0x000ECEA8 File Offset: 0x000EB0A8
	private void onActionClick(GameObject go)
	{
		MessageBoxWithDetails.Type type = this.type;
		if (type == MessageBoxWithDetails.Type.Support || type != MessageBoxWithDetails.Type.Status)
		{
			Confirmation.OpenUrl(Main.ContactSupportURL);
			return;
		}
		Confirmation.OpenUrl(Main.StatusTwitterURL);
	}

	// Token: 0x06002858 RID: 10328 RVA: 0x000ECED8 File Offset: 0x000EB0D8
	private void onDetailsClick(GameObject go)
	{
		((MessageBoxWithDetails)MessageBox.Instance).friendlyBox.SetActive(false);
		((MessageBoxWithDetails)MessageBox.Instance).detailsBox.SetActive(true);
	}

	// Token: 0x06002859 RID: 10329 RVA: 0x000ECF04 File Offset: 0x000EB104
	public static void Show(string title, string friendlyMessage, string buttonText, string fullMessage, MessageBoxWithDetails.Type type, Action callback = null)
	{
		if (MessageBox.Instance == null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("MessageBoxWithDetails"), UIManager.Instance.transform);
			gameObject.name = "MessageBox";
			MessageBox.Instance = gameObject.GetComponent<MessageBoxWithDetails>();
			((MessageBoxWithDetails)MessageBox.Instance).Init();
			((MessageBoxWithDetails)MessageBox.Instance).detailsBox.SetActive(false);
			((MessageBoxWithDetails)MessageBox.Instance).friendlyBox.SetActive(true);
		}
		((MessageBoxWithDetails)MessageBox.Instance).type = type;
		((MessageBoxWithDetails)MessageBox.Instance).callback = callback;
		((MessageBoxWithDetails)MessageBox.Instance).TitleFriendly.text = title;
		((MessageBoxWithDetails)MessageBox.Instance).MessageFriendly.text = friendlyMessage;
		((MessageBoxWithDetails)MessageBox.Instance).ButtonTextFriendly.text = buttonText;
		((MessageBoxWithDetails)MessageBox.Instance).TitleDetails.text = title;
		((MessageBoxWithDetails)MessageBox.Instance).MessageDetails.text = fullMessage;
		((MessageBoxWithDetails)MessageBox.Instance).ButtonTextDetails.text = buttonText;
		((MessageBoxWithDetails)MessageBox.Instance).ButtonActionLabel.text = MessageBoxWithDetails.GetActionTextByType(type);
	}

	// Token: 0x0600285A RID: 10330 RVA: 0x000ED040 File Offset: 0x000EB240
	public static void Show(string title, string friendlyMessage, MessageBoxWithDetails.Type type, string fullMessage = "", Action callback = null)
	{
		MessageBoxWithDetails.Show(title, friendlyMessage, "OK", fullMessage, type, callback);
	}

	// Token: 0x0600285B RID: 10331 RVA: 0x000ED052 File Offset: 0x000EB252
	public static string GetActionTextByType(MessageBoxWithDetails.Type type)
	{
		if (type == MessageBoxWithDetails.Type.Support || type != MessageBoxWithDetails.Type.Status)
		{
			return "CONTACT SUPPORT";
		}
		return "CHECK SERVER STATUS";
	}

	// Token: 0x0400262A RID: 9770
	[Header("Friendly Box")]
	public GameObject friendlyBox;

	// Token: 0x0400262B RID: 9771
	public UILabel TitleFriendly;

	// Token: 0x0400262C RID: 9772
	public UILabel MessageFriendly;

	// Token: 0x0400262D RID: 9773
	public UILabel ButtonTextFriendly;

	// Token: 0x0400262E RID: 9774
	public UIButton ButtonCloseFriendly;

	// Token: 0x0400262F RID: 9775
	public UIButton ButtonDetails;

	// Token: 0x04002630 RID: 9776
	[Header("Details Box")]
	public GameObject detailsBox;

	// Token: 0x04002631 RID: 9777
	public UILabel TitleDetails;

	// Token: 0x04002632 RID: 9778
	public UILabel MessageDetails;

	// Token: 0x04002633 RID: 9779
	public UILabel ButtonTextDetails;

	// Token: 0x04002634 RID: 9780
	public UILabel ButtonActionLabel;

	// Token: 0x04002635 RID: 9781
	public UIButton ButtonCloseDetails;

	// Token: 0x04002636 RID: 9782
	[FormerlySerializedAs("ButtonContactSupport")]
	public UIButton ActionButton;

	// Token: 0x04002637 RID: 9783
	private MessageBoxWithDetails.Type type;

	// Token: 0x02000C01 RID: 3073
	public enum Type
	{
		// Token: 0x040049E0 RID: 18912
		Support,
		// Token: 0x040049E1 RID: 18913
		Status
	}
}
