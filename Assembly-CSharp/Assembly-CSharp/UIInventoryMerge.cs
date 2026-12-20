using System;
using System.Linq;

// Token: 0x02000689 RID: 1673
public class UIInventoryMerge : UIInventoryItem
{
	// Token: 0x06002DD6 RID: 11734 RVA: 0x00124049 File Offset: 0x00122249
	private void OnEnable()
	{
		Session.MyPlayerData.MergeAdded += this.PlayerItemAdded;
		Session.MyPlayerData.MergeRemoved += this.PlayerItemAdded;
	}

	// Token: 0x06002DD7 RID: 11735 RVA: 0x00124077 File Offset: 0x00122277
	private void OnDisable()
	{
		if (Session.MyPlayerData != null)
		{
			Session.MyPlayerData.MergeAdded -= this.PlayerItemAdded;
			Session.MyPlayerData.MergeRemoved -= this.PlayerItemAdded;
		}
	}

	// Token: 0x06002DD8 RID: 11736 RVA: 0x001240AC File Offset: 0x001222AC
	public void Init(Merge merge)
	{
		base.Init(merge);
		this.merge = merge;
		this.ShowTimer(false);
		this.IconLock.gameObject.SetActive(!merge.IsAvailable());
		this.FindPlayerItem();
	}

	// Token: 0x06002DD9 RID: 11737 RVA: 0x001240E4 File Offset: 0x001222E4
	private void FindPlayerItem()
	{
		Merge merge = Session.MyPlayerData.merges.FirstOrDefault((Merge x) => x.MergeID == this.merge.MergeID);
		if (merge == null)
		{
			this.ShowTimer(false);
			return;
		}
		this.ShowTimer(true);
		this.timer.Init(merge);
	}

	// Token: 0x06002DDA RID: 11738 RVA: 0x0012412B File Offset: 0x0012232B
	public void PlayerItemAdded(Merge updatedMerge)
	{
		if (this.merge != null && this.merge.MergeID == updatedMerge.MergeID)
		{
			this.FindPlayerItem();
		}
	}

	// Token: 0x06002DDB RID: 11739 RVA: 0x0012414E File Offset: 0x0012234E
	private void ShowTimer(bool isOn)
	{
		this.timer.gameObject.SetActive(isOn);
		this.InfoLabel.enabled = !isOn;
	}

	// Token: 0x04002BC4 RID: 11204
	public Merge merge;

	// Token: 0x04002BC5 RID: 11205
	public UIMergeTimer timer;

	// Token: 0x04002BC6 RID: 11206
	public UISprite IconLock;
}
