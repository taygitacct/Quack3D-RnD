using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200075F RID: 1887
public class UIMultiButton : MonoBehaviour
{
	// Token: 0x1700051B RID: 1307
	// (get) Token: 0x060036A4 RID: 13988 RVA: 0x0017F269 File Offset: 0x0017D469
	// (set) Token: 0x060036A5 RID: 13989 RVA: 0x0017F271 File Offset: 0x0017D471
	public int CurrrentOption { get; private set; }

	// Token: 0x060036A6 RID: 13990 RVA: 0x0017F27A File Offset: 0x0017D47A
	private void Start()
	{
	}

	// Token: 0x060036A7 RID: 13991 RVA: 0x0017F27C File Offset: 0x0017D47C
	public void Init(int currentOption)
	{
		this.CurrrentOption = currentOption;
		if (this.dotTemplate != null)
		{
			this.dotParent = this.dotTemplate.transform.parent;
			for (int i = 0; i < this.buttonOptions.Count - 1; i++)
			{
				UnityEngine.Object.Instantiate<GameObject>(this.dotTemplate, this.dotParent);
			}
		}
		this.dotTemplate = null;
		this.refresh();
	}

	// Token: 0x060036A8 RID: 13992 RVA: 0x0017F2EB File Offset: 0x0017D4EB
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnNext.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClick));
	}

	// Token: 0x060036A9 RID: 13993 RVA: 0x0017F31E File Offset: 0x0017D51E
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnNext.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClick));
	}

	// Token: 0x060036AA RID: 13994 RVA: 0x0017F354 File Offset: 0x0017D554
	private void OnClick(GameObject go)
	{
		int currrentOption = this.CurrrentOption + 1;
		this.CurrrentOption = currrentOption;
		if (this.CurrrentOption >= this.buttonOptions.Count)
		{
			this.CurrrentOption = 0;
		}
		this.refresh();
		Action action = this.onClick;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x060036AB RID: 13995 RVA: 0x0017F3A4 File Offset: 0x0017D5A4
	private void refresh()
	{
		this.iconTex.mainTexture = this.buttonOptions[this.CurrrentOption];
		int count = this.buttonOptions.Count;
		for (int i = 0; i < count; i++)
		{
			UITexture component = this.dotParent.GetChild(i).GetComponent<UITexture>();
			if (i == this.CurrrentOption)
			{
				component.color = Color.white;
			}
			else
			{
				component.color = Color.gray;
			}
		}
	}

	// Token: 0x060036AC RID: 13996 RVA: 0x0017F418 File Offset: 0x0017D618
	private void Update()
	{
	}

	// Token: 0x0400348B RID: 13451
	public List<Texture2D> buttonOptions = new List<Texture2D>();

	// Token: 0x0400348C RID: 13452
	public UIButton btnNext;

	// Token: 0x0400348D RID: 13453
	public UITexture iconTex;

	// Token: 0x0400348E RID: 13454
	public GameObject dotTemplate;

	// Token: 0x0400348F RID: 13455
	public List<GameObject> dotList;

	// Token: 0x04003490 RID: 13456
	public Action onClick;

	// Token: 0x04003492 RID: 13458
	private Transform dotParent;
}
