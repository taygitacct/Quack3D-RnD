using System;
using UnityEngine;

// Token: 0x02000634 RID: 1588
public class UIVoteKick : MonoBehaviour
{
	// Token: 0x060028C8 RID: 10440 RVA: 0x000EEBA0 File Offset: 0x000ECDA0
	public void Awake()
	{
		this.root.SetActive(false);
		UIEventListener uieventListener = UIEventListener.Get(this.voteYes.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClickYes));
		UIEventListener uieventListener2 = UIEventListener.Get(this.voteNo.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnClickNo));
		UIEventListener uieventListener3 = UIEventListener.Get(this.close.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnClickClose));
	}

	// Token: 0x060028C9 RID: 10441 RVA: 0x000EEC4C File Offset: 0x000ECE4C
	public void Update()
	{
		if (this.voteInProgress)
		{
			float num = 1f - this.voteElapsed / 20f;
			this.timeMeter.transform.localScale = new Vector3(num, 1f, 1f);
			if (this.voteKickButton != null)
			{
				this.voteKickButton.timeRadial.fillAmount = num;
			}
			this.voteElapsed += Time.deltaTime;
			if (this.voteElapsed >= 20f)
			{
				this.timeMeter.transform.localScale = new Vector3(0f, 1f, 1f);
				if (this.voteKickButton != null)
				{
					this.voteKickButton.timeRadial.fillAmount = 0f;
				}
				this.VoteNo();
			}
		}
	}

	// Token: 0x060028CA RID: 10442 RVA: 0x000EED24 File Offset: 0x000ECF24
	public void OnDestroy()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.voteYes.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClickYes));
		UIEventListener uieventListener2 = UIEventListener.Get(this.voteNo.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnClickNo));
		UIEventListener uieventListener3 = UIEventListener.Get(this.close.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnClickClose));
	}

	// Token: 0x060028CB RID: 10443 RVA: 0x000EEDC4 File Offset: 0x000ECFC4
	public void Init(string name, UIVoteKickButton voteKickButton = null)
	{
		this.root.SetActive(true);
		this.player.text = name;
		this.voteKickButton = voteKickButton;
		if (voteKickButton != null)
		{
			voteKickButton.playerName = name;
		}
	}

	// Token: 0x060028CC RID: 10444 RVA: 0x000EEDF5 File Offset: 0x000ECFF5
	public void StartVote()
	{
		this.voteInProgress = true;
		this.voteElapsed = 0f;
		this.timeMeter.fillAmount = 1f;
	}

	// Token: 0x060028CD RID: 10445 RVA: 0x000EEE19 File Offset: 0x000ED019
	private void OnClickYes(GameObject go)
	{
		this.VoteYes();
	}

	// Token: 0x060028CE RID: 10446 RVA: 0x000EEE21 File Offset: 0x000ED021
	private void OnClickNo(GameObject go)
	{
		this.VoteNo();
	}

	// Token: 0x060028CF RID: 10447 RVA: 0x000EEE29 File Offset: 0x000ED029
	private void OnClickClose(GameObject go)
	{
		this.root.SetActive(false);
		if (this.voteInProgress)
		{
			if (this.voteKickButton != null)
			{
				this.voteKickButton.ShowButton();
				return;
			}
			AEC.getInstance().sendRequest(new RequestVoteKickChoice(false));
		}
	}

	// Token: 0x060028D0 RID: 10448 RVA: 0x000EEE6C File Offset: 0x000ED06C
	private void VoteYes()
	{
		this.root.SetActive(false);
		if (this.voteKickButton != null)
		{
			this.voteKickButton.HideButton();
		}
		if (this.voteInProgress)
		{
			AEC.getInstance().sendRequest(new RequestVoteKickChoice(true));
			this.voteInProgress = false;
		}
	}

	// Token: 0x060028D1 RID: 10449 RVA: 0x000EEEC0 File Offset: 0x000ED0C0
	private void VoteNo()
	{
		this.root.SetActive(false);
		if (this.voteKickButton != null)
		{
			this.voteKickButton.HideButton();
		}
		if (this.voteInProgress)
		{
			AEC.getInstance().sendRequest(new RequestVoteKickChoice(false));
			this.voteInProgress = false;
		}
	}

	// Token: 0x060028D2 RID: 10450 RVA: 0x000EEF11 File Offset: 0x000ED111
	public void TurnOff()
	{
		this.voteInProgress = false;
		this.root.SetActive(false);
		if (this.voteKickButton != null)
		{
			this.voteKickButton.HideButton();
		}
	}

	// Token: 0x04002698 RID: 9880
	public UILabel player;

	// Token: 0x04002699 RID: 9881
	public UISprite timeMeter;

	// Token: 0x0400269A RID: 9882
	public UIButton voteYes;

	// Token: 0x0400269B RID: 9883
	public UIButton voteNo;

	// Token: 0x0400269C RID: 9884
	public UIButton close;

	// Token: 0x0400269D RID: 9885
	public GameObject root;

	// Token: 0x0400269E RID: 9886
	private bool voteInProgress;

	// Token: 0x0400269F RID: 9887
	private float voteElapsed;

	// Token: 0x040026A0 RID: 9888
	private UIVoteKickButton voteKickButton;
}
