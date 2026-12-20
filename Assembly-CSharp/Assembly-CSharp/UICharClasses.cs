using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200064C RID: 1612
public class UICharClasses : UIMenuWindow
{
	// Token: 0x060029C6 RID: 10694 RVA: 0x000F3A00 File Offset: 0x000F1C00
	public static void Toggle()
	{
		if (UICharClasses.instance == null)
		{
			UICharClasses.Load(Session.MyPlayerData.charClasses.FirstOrDefault((CharClass x) => x.bEquip));
			return;
		}
		UICharClasses.instance.Close();
	}

	// Token: 0x060029C7 RID: 10695 RVA: 0x000F3A58 File Offset: 0x000F1C58
	public static void LoadByID(int id)
	{
		UICharClasses.Load(Session.MyPlayerData.combatClassList.First((CombatClass x) => x.ToCharClass().ClassID == id).ToCharClass());
	}

	// Token: 0x060029C8 RID: 10696 RVA: 0x000F3A98 File Offset: 0x000F1C98
	public static void Load(CharClass target)
	{
		if (UICharClasses.instance == null)
		{
			UICharClasses.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/ClassUI"), UIManager.Instance.transform).GetComponent<UICharClasses>();
			UICharClasses.instance.charClass = target;
			UICharClasses.instance.Init();
			return;
		}
		UICharClasses.instance.charClass = target;
		UICharClasses.instance.Refresh();
	}

	// Token: 0x060029C9 RID: 10697 RVA: 0x000F3B00 File Offset: 0x000F1D00
	private void OnEnable()
	{
		Session.MyPlayerData.ClassEquipped += this.OnClassEquipped;
		Session.MyPlayerData.ClassAdded += this.OnClassAdded;
		Session.MyPlayerData.ClassXPUpdated += this.OnClassXPUpdated;
		Session.MyPlayerData.ClassRankUpdated += this.OnClassRankUpdated;
	}

	// Token: 0x060029CA RID: 10698 RVA: 0x000F3B68 File Offset: 0x000F1D68
	private void OnDisable()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.ClassEquipped -= this.OnClassEquipped;
			Session.MyPlayerData.ClassAdded -= this.OnClassAdded;
			Session.MyPlayerData.ClassXPUpdated -= this.OnClassXPUpdated;
			Session.MyPlayerData.ClassRankUpdated -= this.OnClassRankUpdated;
		}
	}

	// Token: 0x060029CB RID: 10699 RVA: 0x000F3BD4 File Offset: 0x000F1DD4
	public void Refresh()
	{
		this.UpdateRankIcon();
		this.ClassName.text = this.charClass.ToCombatClass().Name;
		this.ClassTitleIcon.spriteName = this.charClass.ToCombatClass().Icon;
		this.ClassTitleTable.Reposition();
		this.ClassSummaryTab.Refresh(this.charClass);
		this.ClassSpellsTab.Refresh(this.charClass);
		this.ClassRanksTab.Refresh(this.charClass);
		foreach (UIInventoryClass uiinventoryClass in this.inventoryClasses)
		{
			uiinventoryClass.Refresh();
		}
	}

	// Token: 0x060029CC RID: 10700 RVA: 0x000F3CA0 File Offset: 0x000F1EA0
	public void OnClassEquipped(int classID)
	{
		if (UICharClasses.instance != null)
		{
			UICharClasses.instance.Close();
		}
		UICharClasses.LoadByID(classID);
	}

	// Token: 0x060029CD RID: 10701 RVA: 0x000F3CBF File Offset: 0x000F1EBF
	public void OnClassAdded(int classID)
	{
		UICharClasses.LoadByID(classID);
	}

	// Token: 0x060029CE RID: 10702 RVA: 0x000F3CC7 File Offset: 0x000F1EC7
	private void OnClassRankUpdated(int classID, int rank)
	{
		UICharClasses.LoadByID(classID);
	}

	// Token: 0x060029CF RID: 10703 RVA: 0x000F3CCF File Offset: 0x000F1ECF
	private void OnClassXPUpdated(int classID, int classXP)
	{
		UICharClasses.LoadByID(classID);
	}

	// Token: 0x060029D0 RID: 10704 RVA: 0x000F3CD7 File Offset: 0x000F1ED7
	public bool IsVisibleInStore(CombatClass c)
	{
		return Session.MyPlayerData.IsClassAvailable(c) || !c.HideUnavailable;
	}

	// Token: 0x060029D1 RID: 10705 RVA: 0x000F3CF4 File Offset: 0x000F1EF4
	protected override void Init()
	{
		base.Init();
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		this.container = this.inventoryClassTemplate.transform.parent;
		this.inventoryClasses = new List<UIInventoryClass>();
		this.inventoryClassPool = new ObjectPool<GameObject>(this.inventoryClassTemplate, 0);
		this.inventoryClassTemplate.SetActive(false);
		foreach (UIInventoryClass uiinventoryClass in this.inventoryClasses)
		{
			this.inventoryClassPool.Release(uiinventoryClass.gameObject);
			uiinventoryClass.Clicked -= this.OnItemClicked;
		}
		this.inventoryClasses.Clear();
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
				this.MakeNewTierButton(tier);
				foreach (CombatClass combatClass in list)
				{
					if (combatClass.ID != 0 && this.IsVisibleInStore(combatClass))
					{
						GameObject gameObject = this.inventoryClassPool.Get();
						gameObject.transform.SetParent(this.container, false);
						gameObject.SetActive(true);
						UIInventoryClass component = gameObject.GetComponent<UIInventoryClass>();
						component.Init(combatClass);
						if (combatClass.ToCharClass().ClassID == this.charClass.ClassID)
						{
							this.selectedItem = component;
						}
						component.Clicked += this.OnItemClicked;
						this.inventoryClasses.Add(component);
						this.GridDropDown.Contents.Add(gameObject);
					}
				}
			}
			tier2 = tier;
		}
		this.Refresh();
	}

	// Token: 0x060029D2 RID: 10706 RVA: 0x000F3FB4 File Offset: 0x000F21B4
	private void MakeNewTierButton(int tier)
	{
		this.TierButtonObject = UnityEngine.Object.Instantiate<GameObject>(this.TierButton);
		this.TierButtonObject.transform.SetParent(this.container, false);
		this.GridDropDown = this.TierButtonObject.GetComponent<ClassDropDown>();
		this.GridDropDown.Label.text = this.GetTierLabel(tier);
		this.GridDropDown.Tier = tier;
		this.TierButtonObject.SetActive(true);
	}

	// Token: 0x060029D3 RID: 10707 RVA: 0x000F4029 File Offset: 0x000F2229
	private string GetTierLabel(int tier)
	{
		switch (tier)
		{
		case 0:
			return "Starter";
		case 1:
			return "Tier I";
		case 2:
			return "Tier II";
		case 3:
			return "Tier III";
		default:
			return "Incorrect Tier";
		}
	}

	// Token: 0x060029D4 RID: 10708 RVA: 0x000F4060 File Offset: 0x000F2260
	private void OnItemClicked(UIItem uiItem)
	{
		if (this.selectedItem == uiItem as UIInventoryClass)
		{
			return;
		}
		this.selectedItem = (uiItem as UIInventoryClass);
		UICharClasses.Load(this.selectedItem.combatClass.ToCharClass());
	}

	// Token: 0x060029D5 RID: 10709 RVA: 0x000F4098 File Offset: 0x000F2298
	public void UpdateRankIcon()
	{
		if (Session.MyPlayerData.TotalClassRank % 100 == 0)
		{
			this.TotalRank.text = "100";
		}
		else
		{
			this.TotalRank.text = (Session.MyPlayerData.TotalClassRank % 100).ToString();
		}
		int num = Session.MyPlayerData.TotalClassRank / 500;
		if (Session.MyPlayerData.TotalClassRank % 500 < 101)
		{
			num--;
		}
		if (num >= this.totalRankColors.Length)
		{
			num = this.totalRankColors.Length - 1;
		}
		int num2 = (Session.MyPlayerData.TotalClassRank - 100) / 100 % 5 + 1;
		if ((Session.MyPlayerData.TotalClassRank - 100) / 100 % 5 == 0 && (Session.MyPlayerData.TotalClassRank - 100) % 500 == 0)
		{
			num2 = 5;
		}
		if (Session.MyPlayerData.TotalClassRank <= 100)
		{
			num2 = 0;
		}
		switch (num2)
		{
		case 1:
			this.levelStars[0].SetActive(true);
			this.levelStars[1].SetActive(false);
			this.levelStars[2].SetActive(false);
			this.levelStars[3].SetActive(false);
			this.levelStars[4].SetActive(false);
			break;
		case 2:
			this.levelStars[0].SetActive(false);
			this.levelStars[1].SetActive(true);
			this.levelStars[2].SetActive(true);
			this.levelStars[3].SetActive(false);
			this.levelStars[4].SetActive(false);
			break;
		case 3:
			this.levelStars[0].SetActive(true);
			this.levelStars[1].SetActive(true);
			this.levelStars[2].SetActive(true);
			this.levelStars[3].SetActive(false);
			this.levelStars[4].SetActive(false);
			break;
		case 4:
			this.levelStars[0].SetActive(false);
			this.levelStars[1].SetActive(true);
			this.levelStars[2].SetActive(true);
			this.levelStars[3].SetActive(true);
			this.levelStars[4].SetActive(true);
			break;
		case 5:
			this.levelStars[0].SetActive(true);
			this.levelStars[1].SetActive(true);
			this.levelStars[2].SetActive(true);
			this.levelStars[3].SetActive(true);
			this.levelStars[4].SetActive(true);
			break;
		default:
			this.levelStars[0].SetActive(false);
			this.levelStars[1].SetActive(false);
			this.levelStars[2].SetActive(false);
			this.levelStars[3].SetActive(false);
			this.levelStars[4].SetActive(false);
			break;
		}
		for (int i = 0; i < 5; i++)
		{
			if (this.levelStars[i].activeSelf)
			{
				this.levelStars[i].GetComponent<UISprite>().color = this.totalRankColors[num];
			}
		}
	}

	// Token: 0x04002765 RID: 10085
	public static UICharClasses instance;

	// Token: 0x04002766 RID: 10086
	public UILabel ClassName;

	// Token: 0x04002767 RID: 10087
	public UITable ClassTitleTable;

	// Token: 0x04002768 RID: 10088
	public UISprite ClassTitleIcon;

	// Token: 0x04002769 RID: 10089
	public GameObject inventoryClassTemplate;

	// Token: 0x0400276A RID: 10090
	public GameObject TierButton;

	// Token: 0x0400276B RID: 10091
	public UIClassSummaryTab ClassSummaryTab;

	// Token: 0x0400276C RID: 10092
	public UIClassSpellsTab ClassSpellsTab;

	// Token: 0x0400276D RID: 10093
	public UIClassRanksTab ClassRanksTab;

	// Token: 0x0400276E RID: 10094
	public UILabel TotalRank;

	// Token: 0x0400276F RID: 10095
	private List<UIInventoryClass> inventoryClasses;

	// Token: 0x04002770 RID: 10096
	private Transform container;

	// Token: 0x04002771 RID: 10097
	private UIInventoryClass selectedItem;

	// Token: 0x04002772 RID: 10098
	private ObjectPool<GameObject> inventoryClassPool;

	// Token: 0x04002773 RID: 10099
	private CharClass charClass;

	// Token: 0x04002774 RID: 10100
	private GameObject TierButtonObject;

	// Token: 0x04002775 RID: 10101
	private ClassDropDown GridDropDown;

	// Token: 0x04002776 RID: 10102
	public GameObject[] levelStars;

	// Token: 0x04002777 RID: 10103
	public Color[] totalRankColors;
}
