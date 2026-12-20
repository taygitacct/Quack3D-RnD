using System;
using UnityEngine;

// Token: 0x0200001C RID: 28
public class CharSelectListEntry : MonoBehaviour
{
	// Token: 0x060000AF RID: 175 RVA: 0x00007B94 File Offset: 0x00005D94
	public void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.SelectButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSelectEntry));
		UIEventListener uieventListener2 = UIEventListener.Get(this.LockButton.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnLockPressed));
		UIEventListener uieventListener3 = UIEventListener.Get(this.CreateNewButton.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnCreateNewPressed));
	}

	// Token: 0x060000B0 RID: 176 RVA: 0x00007C34 File Offset: 0x00005E34
	public void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.SelectButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnSelectEntry));
		UIEventListener uieventListener2 = UIEventListener.Get(this.LockButton.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnLockPressed));
		UIEventListener uieventListener3 = UIEventListener.Get(this.CreateNewButton.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnCreateNewPressed));
	}

	// Token: 0x060000B1 RID: 177 RVA: 0x00007CD4 File Offset: 0x00005ED4
	public void OnSelectEntry(GameObject go)
	{
		this.Select();
	}

	// Token: 0x060000B2 RID: 178 RVA: 0x00007CDC File Offset: 0x00005EDC
	public void OnLockPressed(GameObject go)
	{
		CharSelectList.Instance.Hide();
		UIIAPStore.Show(false);
	}

	// Token: 0x060000B3 RID: 179 RVA: 0x00007CEE File Offset: 0x00005EEE
	public void OnCreateNewPressed(GameObject go)
	{
		StateManager.Instance.LoadState("scene.charcreate");
	}

	// Token: 0x060000B4 RID: 180 RVA: 0x00007CFF File Offset: 0x00005EFF
	private void HighlightEntry()
	{
		if (CharSelectListEntry.CurrentHighlight != null)
		{
			CharSelectListEntry.CurrentHighlight.SetActive(false);
		}
		CharSelectListEntry.CurrentHighlight = this.Highlight;
		CharSelectListEntry.CurrentHighlight.SetActive(true);
	}

	// Token: 0x060000B5 RID: 181 RVA: 0x00007D2F File Offset: 0x00005F2F
	private void Select()
	{
		Session.Account.SelectedCharID = this.CharID;
		this.HighlightEntry();
		CharSelect.Instance.InitPlayer();
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00007D54 File Offset: 0x00005F54
	public void Init(Player player, bool isLocked)
	{
		this.CharName.enabled = false;
		this.CharLevel.enabled = false;
		this.GuardianBadge.gameObject.SetActive(false);
		this.GuardianBadge.enabled = false;
		if (isLocked)
		{
			this.LockButton.gameObject.SetActive(true);
			return;
		}
		if (player == null)
		{
			this.CreateNewButton.gameObject.SetActive(true);
			return;
		}
		this.CharName.enabled = true;
		this.CharLevel.enabled = true;
		this.CharID = player.ID;
		this.CharName.text = player.name;
		this.CharName.color = InterfaceColors.Names.GetColor(Session.Account.AccessLevel);
		this.CharLevel.text = string.Format("Level {0} {1}", player.Level, player.ClassName);
		this.GuardianBadge.gameObject.SetActive(player.IsGuardian);
		this.GuardianBadge.enabled = player.IsGuardian;
		if (player.ID == Session.Account.SelectedCharacter.ID)
		{
			this.HighlightEntry();
		}
	}

	// Token: 0x040000BC RID: 188
	public UILabel CharName;

	// Token: 0x040000BD RID: 189
	public UILabel CharLevel;

	// Token: 0x040000BE RID: 190
	public GameObject Highlight;

	// Token: 0x040000BF RID: 191
	public static GameObject CurrentHighlight;

	// Token: 0x040000C0 RID: 192
	public UIButton SelectButton;

	// Token: 0x040000C1 RID: 193
	public UIButton LockButton;

	// Token: 0x040000C2 RID: 194
	public UIButton CreateNewButton;

	// Token: 0x040000C3 RID: 195
	public UISprite GuardianBadge;

	// Token: 0x040000C4 RID: 196
	private int CharID;
}
