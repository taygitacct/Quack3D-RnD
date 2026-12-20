using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x020001B7 RID: 439
public abstract class NPCIA
{
	// Token: 0x1400000E RID: 14
	// (add) Token: 0x06000751 RID: 1873 RVA: 0x00024EE4 File Offset: 0x000230E4
	// (remove) Token: 0x06000752 RID: 1874 RVA: 0x00024F1C File Offset: 0x0002311C
	public event Action RequirementUpdated;

	// Token: 0x1400000F RID: 15
	// (add) Token: 0x06000753 RID: 1875 RVA: 0x00024F54 File Offset: 0x00023154
	// (remove) Token: 0x06000754 RID: 1876 RVA: 0x00024F88 File Offset: 0x00023188
	public static event Action<NPCIA> OnInitialize;

	// Token: 0x06000755 RID: 1877 RVA: 0x00024FBB File Offset: 0x000231BB
	public static int GetNextInstanceID()
	{
		return ++NPCIA.CurrentInstanceID;
	}

	// Token: 0x06000756 RID: 1878 RVA: 0x00024FCA File Offset: 0x000231CA
	public NPCIA()
	{
		this.tempInstanceID = NPCIA.GetNextInstanceID();
	}

	// Token: 0x06000757 RID: 1879 RVA: 0x00025008 File Offset: 0x00023208
	protected virtual void Init()
	{
		if (this.initialized)
		{
			return;
		}
		if (this.IsAutoTrigger)
		{
			IASessionDataRequiredCore iasessionDataRequiredCore = new IASessionDataRequiredCore();
			iasessionDataRequiredCore.Key = this.GetSessionDataID();
			iasessionDataRequiredCore.Value = false;
			this.Requirements.Add(iasessionDataRequiredCore);
		}
		foreach (IARequiredCore iarequiredCore in this.Requirements)
		{
			iarequiredCore.Updated += this.OnRequirementUpdated;
		}
		this.initialized = true;
	}

	// Token: 0x06000758 RID: 1880 RVA: 0x000250A4 File Offset: 0x000232A4
	private void OnRequirementUpdated()
	{
		if (this.RequirementUpdated != null)
		{
			this.RequirementUpdated();
		}
	}

	// Token: 0x17000058 RID: 88
	// (get) Token: 0x06000759 RID: 1881
	public abstract string Icon { get; }

	// Token: 0x17000059 RID: 89
	// (get) Token: 0x0600075A RID: 1882 RVA: 0x000250B9 File Offset: 0x000232B9
	public virtual string CurrentLabel
	{
		get
		{
			return this.Label;
		}
	}

	// Token: 0x1700005A RID: 90
	// (get) Token: 0x0600075B RID: 1883 RVA: 0x000250C1 File Offset: 0x000232C1
	public virtual ApopState ApopState
	{
		get
		{
			return ApopState.Talk;
		}
	}

	// Token: 0x1700005B RID: 91
	// (get) Token: 0x0600075C RID: 1884 RVA: 0x000250C4 File Offset: 0x000232C4
	public virtual Quest TurnInQuest
	{
		get
		{
			return null;
		}
	}

	// Token: 0x1700005C RID: 92
	// (get) Token: 0x0600075D RID: 1885 RVA: 0x000250C7 File Offset: 0x000232C7
	public int QuestEndDialogID
	{
		get
		{
			if (this.TurnInQuest != null && this.TurnInQuest.EndDialogID > 0)
			{
				return this.TurnInQuest.EndDialogID;
			}
			return 0;
		}
	}

	// Token: 0x0600075E RID: 1886 RVA: 0x000250EC File Offset: 0x000232EC
	public bool IsRequirementMet()
	{
		using (List<IARequiredCore>.Enumerator enumerator = this.Requirements.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.IsRequirementMet(Session.MyPlayerData))
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x0002514C File Offset: 0x0002334C
	public bool StaffAccessCheck()
	{
		return !this.bStaff || (this.bStaff && Session.MyPlayerData.AccessLevel >= 100 && Main.Environment == global::Environment.Content);
	}

	// Token: 0x06000760 RID: 1888 RVA: 0x00025178 File Offset: 0x00023378
	public bool IsTriggerAvailable()
	{
		return this.IsAutoTrigger && this.IsRequirementMet() && this.StaffAccessCheck();
	}

	// Token: 0x06000761 RID: 1889 RVA: 0x00025192 File Offset: 0x00023392
	public virtual bool IsAvailable()
	{
		return !this.IsAutoTrigger && this.IsRequirementMet() && this.StaffAccessCheck();
	}

	// Token: 0x06000762 RID: 1890 RVA: 0x000251AC File Offset: 0x000233AC
	public string GetSessionDataID()
	{
		int num = (this.ID == -1) ? this.tempInstanceID : this.ID;
		return string.Concat(new string[]
		{
			"Area:",
			Game.CurrentAreaID.ToString(),
			"Cell:",
			Game.CurrentCellID.ToString(),
			"Apop:",
			num.ToString()
		});
	}

	// Token: 0x06000763 RID: 1891 RVA: 0x00025220 File Offset: 0x00023420
	private void getSelfAndChildren(NPCIA apop, List<NPCIA> selfAndChildren)
	{
		selfAndChildren.Add(apop);
		if (this.children == null)
		{
			return;
		}
		foreach (NPCIA apop2 in apop.children)
		{
			this.getSelfAndChildren(apop2, selfAndChildren);
		}
	}

	// Token: 0x06000764 RID: 1892 RVA: 0x00025284 File Offset: 0x00023484
	public List<NPCIA> GetSelfAndRelated()
	{
		List<NPCIA> list = new List<NPCIA>();
		this.getSelfAndChildren(this, list);
		return list;
	}

	// Token: 0x06000765 RID: 1893 RVA: 0x000252A0 File Offset: 0x000234A0
	public T FindChildRecursive<T>(int ID) where T : NPCIA
	{
		if (this.ID == ID && this is T)
		{
			return (T)((object)this);
		}
		if (this.children == null || this.children.Count == 0)
		{
			return default(T);
		}
		T t = (T)((object)this.children.Find((NPCIA x) => x is T && x.ID == ID));
		if (t != null)
		{
			return t;
		}
		foreach (NPCIA npcia in this.children)
		{
			t = npcia.FindChildRecursive<T>(ID);
			if (t != null)
			{
				return t;
			}
		}
		return default(T);
	}

	// Token: 0x06000766 RID: 1894 RVA: 0x00025380 File Offset: 0x00023580
	public bool ContainsChild(int ID)
	{
		if (this.children == null || this.children.Count == 0)
		{
			return false;
		}
		if (this.children.Find((NPCIA x) => x.ID == ID) != null)
		{
			return true;
		}
		using (List<NPCIA>.Enumerator enumerator = this.children.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.ContainsChild(ID))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x06000767 RID: 1895 RVA: 0x00025420 File Offset: 0x00023620
	public void InitializeSelfAndChildren()
	{
		this.Init();
		if (this.children == null || this.children.Count == 0)
		{
			return;
		}
		foreach (NPCIA npcia in this.children)
		{
			npcia.parent = this;
			npcia.InitializeSelfAndChildren();
		}
	}

	// Token: 0x04000630 RID: 1584
	public int ID = -1;

	// Token: 0x04000631 RID: 1585
	public string Label;

	// Token: 0x04000632 RID: 1586
	[HideInInspector]
	public string Title;

	// Token: 0x04000633 RID: 1587
	[HideInInspector]
	public string Subtitle;

	// Token: 0x04000634 RID: 1588
	[FormerlySerializedAs("IsSingleUse")]
	public bool IsAutoTrigger;

	// Token: 0x04000635 RID: 1589
	public string ImageUrl;

	// Token: 0x04000636 RID: 1590
	[HideInInspector]
	public bool DontHideWhenLocked;

	// Token: 0x04000637 RID: 1591
	public string RequirementsText;

	// Token: 0x04000638 RID: 1592
	public NPCIA parent;

	// Token: 0x04000639 RID: 1593
	public List<NPCIA> children = new List<NPCIA>();

	// Token: 0x0400063A RID: 1594
	public List<ClientTriggerActionCore> Actions = new List<ClientTriggerActionCore>();

	// Token: 0x0400063B RID: 1595
	public List<IARequiredCore> Requirements = new List<IARequiredCore>();

	// Token: 0x0400063C RID: 1596
	public int SortingOrder;

	// Token: 0x0400063E RID: 1598
	public int sagaID;

	// Token: 0x0400063F RID: 1599
	public string ImageTitle;

	// Token: 0x04000640 RID: 1600
	public string ImageDesc;

	// Token: 0x04000641 RID: 1601
	public bool bStaff;

	// Token: 0x04000642 RID: 1602
	public DateTime DateStart;

	// Token: 0x04000643 RID: 1603
	public DateTime DateEnd;

	// Token: 0x04000644 RID: 1604
	public string StrMeta;

	// Token: 0x04000645 RID: 1605
	public int tempInstanceID;

	// Token: 0x04000646 RID: 1606
	private bool initialized;

	// Token: 0x04000648 RID: 1608
	private static int CurrentInstanceID;
}
