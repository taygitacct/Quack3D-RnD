using System;
using UnityEngine;

// Token: 0x0200069A RID: 1690
public class UIMailCompose : MonoBehaviour
{
	// Token: 0x06002EDA RID: 11994 RVA: 0x0012DA0A File Offset: 0x0012BC0A
	public void OnEnable()
	{
		UIMail.OnResponseMailSend = (Action<ResponseMailSend>)Delegate.Combine(UIMail.OnResponseMailSend, new Action<ResponseMailSend>(this.OnResponMailSend));
	}

	// Token: 0x06002EDB RID: 11995 RVA: 0x0012DA2C File Offset: 0x0012BC2C
	public void OnDisable()
	{
		UIMail.OnResponseMailSend = (Action<ResponseMailSend>)Delegate.Remove(UIMail.OnResponseMailSend, new Action<ResponseMailSend>(this.OnResponMailSend));
	}

	// Token: 0x06002EDC RID: 11996 RVA: 0x0012DA50 File Offset: 0x0012BC50
	private void OnResponMailSend(ResponseMailSend send)
	{
		if (send.Success)
		{
			Chat.Notify("Mail delivered successfully.", "[FFB71C]", Chat.FilterType.Notification);
			this.Clear();
			base.gameObject.SetActive(false);
			return;
		}
		Chat.Notify(send.Message, InterfaceColors.Chat.Red.ToBBCode(), Chat.FilterType.ServerMessage);
	}

	// Token: 0x06002EDD RID: 11997 RVA: 0x0012DA9E File Offset: 0x0012BC9E
	private void Clear()
	{
		this.lblRecepient.value = "";
		this.lblSubject.value = "";
		this.lblMessage.value = "";
	}

	// Token: 0x06002EDE RID: 11998 RVA: 0x0012DAD0 File Offset: 0x0012BCD0
	public void OnBackBtnClicked()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x06002EDF RID: 11999 RVA: 0x0012DADE File Offset: 0x0012BCDE
	public void OnSendMailClicked()
	{
		Game.Instance.SendSendMailRequest(this.lblRecepient.value, this.lblSubject.value, this.lblMessage.value);
	}

	// Token: 0x06002EE0 RID: 12000 RVA: 0x0012DB0B File Offset: 0x0012BD0B
	public void Show(string recepient = null)
	{
		if (Entities.Instance.me.Level < 7)
		{
			Notification.ShowWarning("Requires Level 7 to send mail.", 3f);
			return;
		}
		base.gameObject.SetActive(true);
		if (recepient != null)
		{
			this.lblRecepient.value = recepient;
		}
	}

	// Token: 0x04002CE2 RID: 11490
	public UIInput lblRecepient;

	// Token: 0x04002CE3 RID: 11491
	public UIInput lblSubject;

	// Token: 0x04002CE4 RID: 11492
	public UIInput lblMessage;
}
