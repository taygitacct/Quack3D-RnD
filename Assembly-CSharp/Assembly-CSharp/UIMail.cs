using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000699 RID: 1689
public class UIMail : UIMenuWindow
{
	// Token: 0x170004CE RID: 1230
	// (get) Token: 0x06002EC9 RID: 11977 RVA: 0x0012D5E8 File Offset: 0x0012B7E8
	// (set) Token: 0x06002ECA RID: 11978 RVA: 0x0012D5EF File Offset: 0x0012B7EF
	public static UIMail Instance { get; private set; }

	// Token: 0x06002ECB RID: 11979 RVA: 0x0012D5F7 File Offset: 0x0012B7F7
	public static void Load()
	{
		if (UIMail.Instance == null)
		{
			UIMail.Instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Mail"), UIManager.Instance.transform).GetComponent<UIMail>();
			UIMail.Instance.Init();
		}
	}

	// Token: 0x06002ECC RID: 11980 RVA: 0x0012D633 File Offset: 0x0012B833
	public static void Show()
	{
		if (UIMail.instance == null)
		{
			UIMail.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/UIMail"), UIManager.Instance.transform).GetComponent<UIMail>();
			UIMail.instance.Init();
		}
	}

	// Token: 0x06002ECD RID: 11981 RVA: 0x0012D66F File Offset: 0x0012B86F
	public void OnEnable()
	{
		UIMail.OnResponseMail = (Action)Delegate.Combine(UIMail.OnResponseMail, new Action(this.RefreshMailList));
	}

	// Token: 0x06002ECE RID: 11982 RVA: 0x0012D691 File Offset: 0x0012B891
	public void OnDisable()
	{
		UIMail.OnResponseMail = (Action)Delegate.Remove(UIMail.OnResponseMail, new Action(this.RefreshMailList));
	}

	// Token: 0x06002ECF RID: 11983 RVA: 0x0012D6B3 File Offset: 0x0012B8B3
	protected override void Init()
	{
		base.Init();
		this.Setup();
	}

	// Token: 0x06002ED0 RID: 11984 RVA: 0x0012D6C4 File Offset: 0x0012B8C4
	protected virtual void Setup()
	{
		this.container = this.mailTemplate.transform.parent;
		this.uiMailItems = new List<UIMailItem>();
		this.mailItemPool = new ObjectPool<GameObject>(this.mailTemplate.gameObject, 0);
		this.mailTemplate.gameObject.SetActive(false);
		if (this.lblGold != null)
		{
			this.lblGold.text = Session.MyPlayerData.Gold.ToString("n0");
		}
		if (this.lblMC != null)
		{
			this.lblMC.text = Session.MyPlayerData.MC.ToString("n0");
		}
		AudioManager.PlaySfx("UI_Mail_Open");
		this.RefreshMailList();
	}

	// Token: 0x06002ED1 RID: 11985 RVA: 0x0012D784 File Offset: 0x0012B984
	public void RefreshMailList()
	{
		foreach (UIMailItem uimailItem in this.uiMailItems)
		{
			this.mailItemPool.Release(uimailItem.gameObject);
			uimailItem.Clicked -= this.OnMailClicked;
		}
		this.uiMailItems.Clear();
		foreach (MailMessage mail in Session.MyPlayerData.mailbox)
		{
			GameObject gameObject = this.mailItemPool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIMailItem component = gameObject.GetComponent<UIMailItem>();
			component.Init(mail);
			component.Clicked += this.OnMailClicked;
			this.uiMailItems.Add(component);
		}
		this.grid.Reposition();
		this.scrollView.UpdatePosition();
	}

	// Token: 0x06002ED2 RID: 11986 RVA: 0x0012D8A8 File Offset: 0x0012BAA8
	private void OnMailClicked(UIMailItem selectedItem)
	{
		this.detail.Load(selectedItem.mail);
		this.mainMenu.gameObject.SetActive(false);
		this.detail.gameObject.SetActive(true);
		this.detail.LoadRewardUI();
	}

	// Token: 0x06002ED3 RID: 11987 RVA: 0x0012D8E8 File Offset: 0x0012BAE8
	public override void Back()
	{
		if (this.detail.gameObject.activeSelf)
		{
			this.detail.gameObject.SetActive(false);
			this.mainMenu.gameObject.SetActive(true);
			return;
		}
		if (this.mailSettings.activeSelf)
		{
			this.mailSettings.SetActive(false);
			this.mainMenu.gameObject.SetActive(true);
			return;
		}
		base.Back();
	}

	// Token: 0x06002ED4 RID: 11988 RVA: 0x0012D95B File Offset: 0x0012BB5B
	public void OnComposeClicked()
	{
		this.composeDetail.Show(null);
	}

	// Token: 0x06002ED5 RID: 11989 RVA: 0x0012D969 File Offset: 0x0012BB69
	public void OnMailNoone()
	{
		Game.Instance.SendMailSettingUpdateRequest(Player.MailSettingType.Noone);
	}

	// Token: 0x06002ED6 RID: 11990 RVA: 0x0012D976 File Offset: 0x0012BB76
	public void OnMailFriends()
	{
		Game.Instance.SendMailSettingUpdateRequest(Player.MailSettingType.FriendsGuild);
	}

	// Token: 0x06002ED7 RID: 11991 RVA: 0x0012D983 File Offset: 0x0012BB83
	public void OnMailEveryone()
	{
		Game.Instance.SendMailSettingUpdateRequest(Player.MailSettingType.Everyone);
	}

	// Token: 0x06002ED8 RID: 11992 RVA: 0x0012D990 File Offset: 0x0012BB90
	public void OnSettingsVisClicked()
	{
		this.mainMenu.gameObject.SetActive(false);
		this.mailSettings.SetActive(true);
		this.toggleMailBlocked.value = (Session.MyPlayerData.mailSetting == Player.MailSettingType.Noone);
		this.toggleMailFriends.value = (Session.MyPlayerData.mailSetting == Player.MailSettingType.FriendsGuild);
		this.toggleMailAll.value = (Session.MyPlayerData.mailSetting == Player.MailSettingType.Everyone);
	}

	// Token: 0x04002CD0 RID: 11472
	private static UIMail instance;

	// Token: 0x04002CD1 RID: 11473
	public static Action<ResponseMailSend> OnResponseMailSend;

	// Token: 0x04002CD2 RID: 11474
	public static Action OnResponseMail;

	// Token: 0x04002CD3 RID: 11475
	public UIMailItem mailTemplate;

	// Token: 0x04002CD4 RID: 11476
	private ObjectPool<GameObject> mailItemPool;

	// Token: 0x04002CD5 RID: 11477
	private Transform container;

	// Token: 0x04002CD6 RID: 11478
	private List<UIMailItem> uiMailItems;

	// Token: 0x04002CD7 RID: 11479
	public UIMailDetail detail;

	// Token: 0x04002CD8 RID: 11480
	public GameObject mainMenu;

	// Token: 0x04002CD9 RID: 11481
	public UIMailCompose composeDetail;

	// Token: 0x04002CDA RID: 11482
	public GameObject itemClaimUI;

	// Token: 0x04002CDB RID: 11483
	public UIGrid grid;

	// Token: 0x04002CDC RID: 11484
	public UIScrollView scrollView;

	// Token: 0x04002CDD RID: 11485
	public UIToggle toggleMailBlocked;

	// Token: 0x04002CDE RID: 11486
	public UIToggle toggleMailFriends;

	// Token: 0x04002CDF RID: 11487
	public UIToggle toggleMailAll;

	// Token: 0x04002CE0 RID: 11488
	public GameObject mailSettings;
}
