using System;
using UnityEngine;

// Token: 0x02000633 RID: 1587
public class UITimePanel : MonoBehaviour
{
	// Token: 0x060028BC RID: 10428 RVA: 0x000EE848 File Offset: 0x000ECA48
	public void Awake()
	{
		this.root.SetActive(false);
		UIEventListener uieventListener = UIEventListener.Get(this.yes.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClickYes));
		UIEventListener uieventListener2 = UIEventListener.Get(this.no.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnClickNo));
		UIEventListener uieventListener3 = UIEventListener.Get(this.close.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnClickClose));
	}

	// Token: 0x060028BD RID: 10429 RVA: 0x000EE8F4 File Offset: 0x000ECAF4
	public void Update()
	{
		if (!this.inProgress)
		{
			return;
		}
		float num = 1f - this.elapsed / this.duration;
		this.timeMeter.transform.localScale = new Vector3(num, 1f, 1f);
		this.timeButton.timeRadial.fillAmount = num;
		this.elapsed += Time.deltaTime;
		if (this.elapsed >= this.duration)
		{
			this.timeMeter.transform.localScale = new Vector3(0f, 1f, 1f);
			this.timeButton.timeRadial.fillAmount = 0f;
			this.RespondNo();
		}
	}

	// Token: 0x060028BE RID: 10430 RVA: 0x000EE9B0 File Offset: 0x000ECBB0
	public void OnDestroy()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.yes.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClickYes));
		UIEventListener uieventListener2 = UIEventListener.Get(this.no.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnClickNo));
		UIEventListener uieventListener3 = UIEventListener.Get(this.close.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnClickClose));
	}

	// Token: 0x060028BF RID: 10431 RVA: 0x000EEA50 File Offset: 0x000ECC50
	public void Init(string title, string description, float duration)
	{
		this.inProgress = true;
		this.elapsed = 0f;
		this.timeMeter.fillAmount = 1f;
		this.root.SetActive(true);
		this.title.text = "[583d1b]" + title + "[-]";
		this.description.text = "[583d1b]" + description + "[-]";
		this.duration = duration;
	}

	// Token: 0x060028C0 RID: 10432 RVA: 0x000EEAC8 File Offset: 0x000ECCC8
	private void OnClickYes(GameObject go)
	{
		this.RespondYes();
	}

	// Token: 0x060028C1 RID: 10433 RVA: 0x000EEAD0 File Offset: 0x000ECCD0
	private void OnClickNo(GameObject go)
	{
		this.RespondNo();
	}

	// Token: 0x060028C2 RID: 10434 RVA: 0x000EEAD8 File Offset: 0x000ECCD8
	private void OnClickClose(GameObject go)
	{
		this.root.SetActive(false);
		if (this.inProgress)
		{
			this.timeButton.ShowButton();
		}
	}

	// Token: 0x060028C3 RID: 10435 RVA: 0x000EEAF9 File Offset: 0x000ECCF9
	private void RespondYes()
	{
		this.root.SetActive(false);
		this.timeButton.HideButton();
		if (this.inProgress)
		{
			AEC.getInstance().sendRequest(new RequestTimedChoice(true));
			this.inProgress = false;
		}
	}

	// Token: 0x060028C4 RID: 10436 RVA: 0x000EEB31 File Offset: 0x000ECD31
	private void RespondNo()
	{
		this.root.SetActive(false);
		this.timeButton.HideButton();
		if (this.inProgress)
		{
			AEC.getInstance().sendRequest(new RequestTimedChoice(false));
			this.inProgress = false;
		}
	}

	// Token: 0x060028C5 RID: 10437 RVA: 0x000EEB69 File Offset: 0x000ECD69
	public void TurnOff()
	{
		this.inProgress = false;
		this.root.SetActive(false);
		this.timeButton.HideButton();
	}

	// Token: 0x060028C6 RID: 10438 RVA: 0x000EEB89 File Offset: 0x000ECD89
	public void TurnOn()
	{
		this.root.SetActive(true);
	}

	// Token: 0x0400268D RID: 9869
	public GameObject root;

	// Token: 0x0400268E RID: 9870
	public UILabel title;

	// Token: 0x0400268F RID: 9871
	public UILabel description;

	// Token: 0x04002690 RID: 9872
	public UISprite timeMeter;

	// Token: 0x04002691 RID: 9873
	public UIButton yes;

	// Token: 0x04002692 RID: 9874
	public UIButton no;

	// Token: 0x04002693 RID: 9875
	public UIButton close;

	// Token: 0x04002694 RID: 9876
	public UITimeButton timeButton;

	// Token: 0x04002695 RID: 9877
	private bool inProgress;

	// Token: 0x04002696 RID: 9878
	private float elapsed;

	// Token: 0x04002697 RID: 9879
	private float duration;
}
