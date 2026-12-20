using System;

// Token: 0x02000636 RID: 1590
public class UIWarMobile : UIWar
{
	// Token: 0x060028DA RID: 10458 RVA: 0x000EF158 File Offset: 0x000ED358
	protected override void Awake()
	{
		base.Awake();
		UIPortrait targetPortrait = this.TargetPortrait;
		targetPortrait.VisibleUpdated = (Action<bool>)Delegate.Combine(targetPortrait.VisibleUpdated, new Action<bool>(this.PortraitVisibleUpdated));
		UIPortrait mobPortrait = this.MobPortrait;
		mobPortrait.VisibleUpdated = (Action<bool>)Delegate.Combine(mobPortrait.VisibleUpdated, new Action<bool>(this.PortraitVisibleUpdated));
		UIPortrait bossPortrait = this.BossPortrait;
		bossPortrait.VisibleUpdated = (Action<bool>)Delegate.Combine(bossPortrait.VisibleUpdated, new Action<bool>(this.PortraitVisibleUpdated));
		UIPortrait npcportrait = this.NPCPortrait;
		npcportrait.VisibleUpdated = (Action<bool>)Delegate.Combine(npcportrait.VisibleUpdated, new Action<bool>(this.PortraitVisibleUpdated));
		UIPortraitResourceNode targetResourceNode = this.TargetResourceNode;
		targetResourceNode.VisibleUpdated = (Action<bool>)Delegate.Combine(targetResourceNode.VisibleUpdated, new Action<bool>(this.PortraitVisibleUpdated));
	}

	// Token: 0x060028DB RID: 10459 RVA: 0x000EF22E File Offset: 0x000ED42E
	private void PortraitVisibleUpdated(bool visible)
	{
		base.gameObject.SetActive(!visible);
	}

	// Token: 0x060028DC RID: 10460 RVA: 0x000EF240 File Offset: 0x000ED440
	protected override void OnDestroy()
	{
		UIPortrait targetPortrait = this.TargetPortrait;
		targetPortrait.VisibleUpdated = (Action<bool>)Delegate.Remove(targetPortrait.VisibleUpdated, new Action<bool>(this.PortraitVisibleUpdated));
		UIPortrait mobPortrait = this.MobPortrait;
		mobPortrait.VisibleUpdated = (Action<bool>)Delegate.Remove(mobPortrait.VisibleUpdated, new Action<bool>(this.PortraitVisibleUpdated));
		UIPortrait bossPortrait = this.BossPortrait;
		bossPortrait.VisibleUpdated = (Action<bool>)Delegate.Remove(bossPortrait.VisibleUpdated, new Action<bool>(this.PortraitVisibleUpdated));
		UIPortrait npcportrait = this.NPCPortrait;
		npcportrait.VisibleUpdated = (Action<bool>)Delegate.Remove(npcportrait.VisibleUpdated, new Action<bool>(this.PortraitVisibleUpdated));
		UIPortraitResourceNode targetResourceNode = this.TargetResourceNode;
		targetResourceNode.VisibleUpdated = (Action<bool>)Delegate.Remove(targetResourceNode.VisibleUpdated, new Action<bool>(this.PortraitVisibleUpdated));
		base.OnDestroy();
	}

	// Token: 0x040026A5 RID: 9893
	public UIPortrait TargetPortrait;

	// Token: 0x040026A6 RID: 9894
	public UIPortrait MobPortrait;

	// Token: 0x040026A7 RID: 9895
	public UIPortrait NPCPortrait;

	// Token: 0x040026A8 RID: 9896
	public UIPortrait BossPortrait;

	// Token: 0x040026A9 RID: 9897
	public UIPortraitResourceNode TargetResourceNode;
}
