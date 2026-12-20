using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.UI;
using UnityEngine;

// Token: 0x02000764 RID: 1892
public class UIPvPMainMenu : UIMenuWindow
{
	// Token: 0x060036EA RID: 14058 RVA: 0x001806D0 File Offset: 0x0017E8D0
	public static void Toggle()
	{
		if (UIPvPMainMenu.instance == null)
		{
			UIPvPMainMenu.Show(Session.MyPlayerData.charClasses.FirstOrDefault((CharClass x) => x.bEquip));
			return;
		}
		UIPvPMainMenu.instance.Close();
	}

	// Token: 0x060036EB RID: 14059 RVA: 0x00180728 File Offset: 0x0017E928
	public static void Show(CharClass target)
	{
		if (!UIPvPMainMenu.CheckAccess())
		{
			return;
		}
		if (UIPvPMainMenu.instance == null)
		{
			UIPvPMainMenu.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/UIPvPMenu"), UIManager.Instance.transform).GetComponent<UIPvPMainMenu>();
		}
		UIPvPMainMenu.instance.queueCount.text = "In Queue...";
		UIPvPMainMenu.instance.UpdateQueueDisplay();
		UIPvPMainMenu.instance.xcharClass = target;
		UIPvPMainMenu.instance.Init();
	}

	// Token: 0x060036EC RID: 14060 RVA: 0x001807A0 File Offset: 0x0017E9A0
	private static bool CheckAccess()
	{
		if (Entities.Instance.me.Level < 5)
		{
			Notification.ShowWarning("Reach Level " + 5.ToString() + " to access PvP", 3f);
			return false;
		}
		return true;
	}

	// Token: 0x060036ED RID: 14061 RVA: 0x001807E4 File Offset: 0x0017E9E4
	protected override void Init()
	{
		base.Init();
		this.container = this.inventoryGloryTemplate.transform.parent;
		this.classList = new List<UIClassGloryItem>();
		this.inventoryClassPool = new ObjectPool<GameObject>(this.inventoryGloryTemplate, 0);
		this.inventoryGloryTemplate.SetActive(false);
		foreach (UIClassGloryItem uiclassGloryItem in this.classList)
		{
			this.inventoryClassPool.Release(uiclassGloryItem.gameObject);
		}
		this.classList.Clear();
		int num = Session.MyPlayerData.combatClassList.Max((CombatClass c) => c.ClassTier);
		int tier;
		int tier2;
		for (tier = 0; tier <= num; tier = tier2 + 1)
		{
			List<CombatClass> list = (from c in Session.MyPlayerData.combatClassList
			where c.ClassTier == tier
			orderby Session.MyPlayerData.OwnsClass(c.ID) descending, c.SortOrder
			select c).ToList<CombatClass>();
			if (list.Count != 0)
			{
				foreach (CombatClass combatClass in list)
				{
					if (combatClass.ID != 0 && this.IsVisibleInStore(combatClass))
					{
						GameObject gameObject = this.inventoryClassPool.Get();
						gameObject.transform.SetParent(this.container, false);
						gameObject.SetActive(true);
						UIClassGloryItem component = gameObject.GetComponent<UIClassGloryItem>();
						component.Init(combatClass);
						if (combatClass.ToCharClass().ClassID == this.xcharClass.ClassID)
						{
							this.selectedItem = component;
						}
						this.classList.Add(component);
					}
				}
			}
			tier2 = tier;
		}
		this.updateClass();
	}

	// Token: 0x060036EE RID: 14062 RVA: 0x00180A20 File Offset: 0x0017EC20
	private void OnEnable()
	{
		this.UpdatePvPRecords();
	}

	// Token: 0x060036EF RID: 14063 RVA: 0x00180A28 File Offset: 0x0017EC28
	private void OnDisable()
	{
	}

	// Token: 0x060036F0 RID: 14064 RVA: 0x00180A2C File Offset: 0x0017EC2C
	private void UpdatePvPRecords()
	{
		this.GloryLevel.text = Session.MyPlayerData.GloryLevel.ToString();
		this.Wins.text = Session.MyPlayerData.pvpPlayerRecords.WinsTotal.ToString();
		this.Losses.text = Session.MyPlayerData.pvpPlayerRecords.LossesTotal.ToString();
		this.Kills.text = Session.MyPlayerData.pvpPlayerRecords.KillsTotal.ToString();
		this.Deaths.text = Session.MyPlayerData.pvpPlayerRecords.DeathsTotal.ToString();
		this.Assists.text = Session.MyPlayerData.pvpPlayerRecords.AssistsTotal.ToString();
		this.ObjTaken.text = Session.MyPlayerData.pvpPlayerRecords.ObjectivesTakenTotal.ToString();
		this.ObjDef.text = Session.MyPlayerData.pvpPlayerRecords.ObjectivesDefendedTotal.ToString();
	}

	// Token: 0x060036F1 RID: 14065 RVA: 0x00180B2F File Offset: 0x0017ED2F
	public void JoinQueue()
	{
		if (Session.MyPlayerData.showNotification && Session.MyPlayerData.isPvp)
		{
			AEC.getInstance().sendRequest(new RequestLeaveQueue());
			return;
		}
		AEC.getInstance().sendRequest(new RequestJoinQueue(1, "", false));
	}

	// Token: 0x060036F2 RID: 14066 RVA: 0x00180B70 File Offset: 0x0017ED70
	public void UpdateQueueDisplay()
	{
		if (Session.MyPlayerData.showNotification && Session.MyPlayerData.isPvp)
		{
			this.queueLabel.text = "Leave Queue";
			this.queueCount.gameObject.SetActive(true);
			return;
		}
		this.queueLabel.text = "Join Queue";
		this.queueCount.gameObject.SetActive(false);
	}

	// Token: 0x060036F3 RID: 14067 RVA: 0x00180BD8 File Offset: 0x0017EDD8
	public void GoToLobby()
	{
		Game.Instance.SendAreaJoinRequest(566, false, false);
		this.Close();
	}

	// Token: 0x060036F4 RID: 14068 RVA: 0x00180BF4 File Offset: 0x0017EDF4
	private void updateClass()
	{
		foreach (UIClassGloryItem uiclassGloryItem in this.classList)
		{
			uiclassGloryItem.Refresh();
		}
	}

	// Token: 0x060036F5 RID: 14069 RVA: 0x00180C44 File Offset: 0x0017EE44
	public bool IsVisibleInStore(CombatClass c)
	{
		return Session.MyPlayerData.IsClassAvailable(c) || !c.HideUnavailable;
	}

	// Token: 0x040034BD RID: 13501
	private const int Min_PvP_Level = 5;

	// Token: 0x040034BE RID: 13502
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x040034BF RID: 13503
	public UIGrid grid;

	// Token: 0x040034C0 RID: 13504
	public UILabel Wins;

	// Token: 0x040034C1 RID: 13505
	public UILabel Losses;

	// Token: 0x040034C2 RID: 13506
	public UILabel Kills;

	// Token: 0x040034C3 RID: 13507
	public UILabel Deaths;

	// Token: 0x040034C4 RID: 13508
	public UILabel Assists;

	// Token: 0x040034C5 RID: 13509
	public UILabel ObjTaken;

	// Token: 0x040034C6 RID: 13510
	public UILabel ObjDef;

	// Token: 0x040034C7 RID: 13511
	public UILabel queueCount;

	// Token: 0x040034C8 RID: 13512
	public UILabel queueLabel;

	// Token: 0x040034C9 RID: 13513
	public UILabel GloryLevel;

	// Token: 0x040034CA RID: 13514
	public List<UIClassGloryItem> classList;

	// Token: 0x040034CB RID: 13515
	public static UIPvPMainMenu instance;

	// Token: 0x040034CC RID: 13516
	private Transform container;

	// Token: 0x040034CD RID: 13517
	private UIClassGloryItem selectedItem;

	// Token: 0x040034CE RID: 13518
	private ObjectPool<GameObject> inventoryClassPool;

	// Token: 0x040034CF RID: 13519
	private CharClass xcharClass;

	// Token: 0x040034D0 RID: 13520
	public GameObject inventoryGloryTemplate;
}
