using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000683 RID: 1667
public class UIInventoryClass : UIItem
{
	// Token: 0x06002DA3 RID: 11683 RVA: 0x001225A1 File Offset: 0x001207A1
	private void OnEnable()
	{
		Session.MyPlayerData.ClassEquipped += this.OnEquipped;
		Session.MyPlayerData.ClassAdded += this.OnClassAdded;
	}

	// Token: 0x06002DA4 RID: 11684 RVA: 0x001225CF File Offset: 0x001207CF
	private void OnDisable()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.ClassEquipped -= this.OnEquipped;
			Session.MyPlayerData.ClassAdded -= this.OnClassAdded;
		}
	}

	// Token: 0x06002DA5 RID: 11685 RVA: 0x00122604 File Offset: 0x00120804
	public void Init(CombatClass combatClass)
	{
		this.combatClass = combatClass;
		this.Refresh();
	}

	// Token: 0x06002DA6 RID: 11686 RVA: 0x00122614 File Offset: 0x00120814
	public void Refresh()
	{
		this.CheckIcon.gameObject.SetActive(this.combatClass.Equipped);
		this.Icon.gameObject.SetActive(!this.combatClass.Equipped);
		this.SkinLabel.gameObject.SetActive(this.combatClass.IsSkin);
		if (this.combatClass.IsSkin)
		{
			CombatClass classByID = CombatClass.GetClassByID(this.combatClass.SkinClassID);
			this.SkinLabel.text = classByID.Name + " Skin";
			Vector3 localPosition = this.NameLabel.transform.localPosition;
			localPosition.y = -19f;
			this.NameLabel.transform.localPosition = localPosition;
			this.InfoLabel.text = "-";
		}
		else
		{
			this.InfoLabel.text = Session.MyPlayerData.GetClassRank(this.combatClass.ID).ToString();
		}
		this.NameLabel.text = this.combatClass.Name;
		this.Icon.spriteName = this.combatClass.Icon;
		bool flag = Session.MyPlayerData.OwnsClass(this.combatClass.ID);
		if (flag)
		{
			this.NameLabel.color = this.ColorOwned;
			this.SkinLabel.color = this.ColorOwned;
			this.Icon.color = this.ColorOwned;
			this.InfoLabel.color = ((this.combatClass.IsSkin || this.combatClass.ToCharClass().ClassRank == 100) ? this.ColorMaxRank : Color.white);
			this.ClassXPIcon.color = ((this.combatClass.IsSkin || this.combatClass.ToCharClass().ClassRank == 100) ? this.ColorMaxRank : Color.white);
		}
		else
		{
			this.NameLabel.color = Color.gray;
			this.SkinLabel.color = Color.gray;
			this.Icon.color = Color.gray;
			this.InfoLabel.color = Color.gray;
			this.ClassXPIcon.color = Color.gray;
		}
		this.LockIcon.gameObject.SetActive(!flag && !Session.MyPlayerData.IsClassAvailable(this.combatClass));
	}

	// Token: 0x06002DA7 RID: 11687 RVA: 0x001228A1 File Offset: 0x00120AA1
	public void OnEquipped(int id)
	{
		this.CheckIcon.gameObject.SetActive(this.combatClass.Equipped);
	}

	// Token: 0x06002DA8 RID: 11688 RVA: 0x001228BE File Offset: 0x00120ABE
	private void OnClassAdded(int ClassID)
	{
		this.Refresh();
	}

	// Token: 0x04002B83 RID: 11139
	public Color32 ColorOwned;

	// Token: 0x04002B84 RID: 11140
	public UILabel SkinLabel;

	// Token: 0x04002B85 RID: 11141
	[FormerlySerializedAs("Check")]
	[FormerlySerializedAs("combatClass")]
	public CombatClass combatClass;

	// Token: 0x04002B86 RID: 11142
	[FormerlySerializedAs("Lock")]
	public UISprite LockIcon;

	// Token: 0x04002B87 RID: 11143
	public UISprite ClassXPIcon;

	// Token: 0x04002B88 RID: 11144
	private Color32 ColorMaxRank = new Color32(byte.MaxValue, 201, 78, byte.MaxValue);
}
