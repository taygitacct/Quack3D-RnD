using System;
using UnityEngine;

// Token: 0x02000756 RID: 1878
public class UIInventoryDungeon : MonoBehaviour
{
	// Token: 0x140000EB RID: 235
	// (add) Token: 0x06003665 RID: 13925 RVA: 0x0017E4E8 File Offset: 0x0017C6E8
	// (remove) Token: 0x06003666 RID: 13926 RVA: 0x0017E520 File Offset: 0x0017C720
	public event Action<UIInventoryDungeon> Clicked;

	// Token: 0x06003667 RID: 13927 RVA: 0x0017E558 File Offset: 0x0017C758
	public void Init(DungeonData d)
	{
		this.dungeon = d;
		this.lblName.text = d.map.DisplayName;
		this.DungeonIcon.spriteName = (d.map.IsChallenge ? this.ChallengeIcon.name : this.NormalIcon.name);
	}

	// Token: 0x06003668 RID: 13928 RVA: 0x0017E5B2 File Offset: 0x0017C7B2
	public void OnClick()
	{
		Action<UIInventoryDungeon> clicked = this.Clicked;
		if (clicked == null)
		{
			return;
		}
		clicked(this);
	}

	// Token: 0x06003669 RID: 13929 RVA: 0x0017E5C5 File Offset: 0x0017C7C5
	public void questIconOn(DungeonData d)
	{
		this.icon_quest.SetActive(Session.MyPlayerData.CurrentlyTrackedQuest != null && Session.MyPlayerData.CurrentlyTrackedQuest.TargetMapId == d.map.ID);
	}

	// Token: 0x17000517 RID: 1303
	// (get) Token: 0x0600366A RID: 13930 RVA: 0x0017E5FD File Offset: 0x0017C7FD
	// (set) Token: 0x0600366B RID: 13931 RVA: 0x0017E605 File Offset: 0x0017C805
	public bool Selected
	{
		get
		{
			return this.isSelected;
		}
		set
		{
			if (value != this.isSelected)
			{
				this.isSelected = value;
				if (this.isSelected)
				{
					this.Background.spriteName = "Highlight";
					return;
				}
				this.Background.spriteName = "TransparentSprite";
			}
		}
	}

	// Token: 0x04003458 RID: 13400
	public DungeonData dungeon;

	// Token: 0x04003459 RID: 13401
	public UILabel lblName;

	// Token: 0x0400345A RID: 13402
	public UISprite Background;

	// Token: 0x0400345B RID: 13403
	public UISprite DungeonIcon;

	// Token: 0x0400345C RID: 13404
	public Texture2D NormalIcon;

	// Token: 0x0400345D RID: 13405
	public Texture2D ChallengeIcon;

	// Token: 0x0400345E RID: 13406
	public GameObject icon_quest;

	// Token: 0x04003460 RID: 13408
	public bool isSelected;
}
