using System;
using System.Linq;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x0200001B RID: 27
public class CharSelectList : MonoBehaviour
{
	// Token: 0x060000A0 RID: 160 RVA: 0x000074D0 File Offset: 0x000056D0
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.CreateNewCharacterBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.CharCreatePressed));
		UIEventListener uieventListener2 = UIEventListener.Get(this.CharOptionsButton.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.CharOptionsPressed));
		UIEventListener uieventListener3 = UIEventListener.Get(this.CharOptionsCloseButton.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.CharOptionsClosePressed));
		UIEventListener uieventListener4 = UIEventListener.Get(this.ViewRecentlyDeleted.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.ViewRecentlyDeletedPressed));
		UIEventListener uieventListener5 = UIEventListener.Get(this.CharOptionsReinstate.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.ReinstatePressed));
	}

	// Token: 0x060000A1 RID: 161 RVA: 0x000075D4 File Offset: 0x000057D4
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.CreateNewCharacterBtn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.CharCreatePressed));
		UIEventListener uieventListener2 = UIEventListener.Get(this.CharOptionsButton.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.CharOptionsPressed));
		UIEventListener uieventListener3 = UIEventListener.Get(this.CharOptionsCloseButton.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.CharOptionsClosePressed));
		UIEventListener uieventListener4 = UIEventListener.Get(this.ViewRecentlyDeleted.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.ViewRecentlyDeletedPressed));
		UIEventListener uieventListener5 = UIEventListener.Get(this.CharOptionsReinstate.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.ReinstatePressed));
	}

	// Token: 0x060000A2 RID: 162 RVA: 0x000076D6 File Offset: 0x000058D6
	public void Hide()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x060000A3 RID: 163 RVA: 0x000076E4 File Offset: 0x000058E4
	public void OnClose()
	{
		CharSelect.Instance.SetPlayButtonActive(true);
		if (this.isViewingDeleted && Session.Account.SelectedCharacter.bDeleted)
		{
			Session.Account.SelectedCharID = this.curCharID;
			CharSelect.Instance.InitPlayer();
		}
	}

	// Token: 0x060000A4 RID: 164 RVA: 0x00007724 File Offset: 0x00005924
	public void ViewRecentlyDeletedPressed(GameObject go)
	{
		this.isViewingDeleted = !this.isViewingDeleted;
		if (this.isViewingDeleted)
		{
			this.curCharID = Session.Account.SelectedCharacter.ID;
			this.RefreshCharList(true);
			return;
		}
		Session.Account.SelectedCharID = this.curCharID;
		this.RefreshCharList(false);
		CharSelect.Instance.InitPlayer();
	}

	// Token: 0x060000A5 RID: 165 RVA: 0x00007788 File Offset: 0x00005988
	private void RequestCharacterRecovery()
	{
		WWWForm wwwform = new WWWForm();
		wwwform.AddField("charid", Session.Account.SelectedCharacter.ID);
		wwwform.AddField("strToken", Session.Account.strToken);
		base.StartCoroutine(WebAPI.Post<APIResponse>("/Game/CharReinstate", "Failed to recover character", wwwform, delegate(APIResponse APIResponse)
		{
			if (APIResponse.Error == null)
			{
				this.isViewingDeleted = false;
				Session.Account.SelectedCharacter.bDeleted = false;
				Session.Account.SelectedCharacter.bPlayerRecoverable = false;
				this.RefreshCharList(false);
			}
		}, null));
	}

	// Token: 0x060000A6 RID: 166 RVA: 0x000077EE File Offset: 0x000059EE
	public void ReinstatePressed(GameObject go)
	{
		this.CharOptions.SetActive(false);
		if (this.availableCharSlots <= 0)
		{
			MessageBox.Show("No Slot Available", "You need at least one available character slot to recover this character.", null);
			return;
		}
		this.RequestCharacterRecovery();
	}

	// Token: 0x060000A7 RID: 167 RVA: 0x0000781C File Offset: 0x00005A1C
	public void CharCreatePressed(GameObject go)
	{
		StateManager.Instance.LoadState("scene.charcreate");
	}

	// Token: 0x060000A8 RID: 168 RVA: 0x0000782D File Offset: 0x00005A2D
	public void CharOptionsClosePressed(GameObject go)
	{
		this.CharOptions.SetActive(false);
	}

	// Token: 0x060000A9 RID: 169 RVA: 0x0000783C File Offset: 0x00005A3C
	public void CharOptionsPressed(GameObject go)
	{
		bool bDeleted = Session.Account.SelectedCharacter.bDeleted;
		this.CharOptionsReinstate.gameObject.SetActive(bDeleted);
		this.CharOptionsPermaDelete.gameObject.SetActive(bDeleted);
		this.CharOptionsWebsite.gameObject.SetActive(!bDeleted);
		this.CharOptionsDelete.gameObject.SetActive(!bDeleted);
		this.CharOptionsCharName.text = Session.Account.SelectedCharacter.name;
		this.CharOptions.SetActive(true);
	}

	// Token: 0x060000AA RID: 170 RVA: 0x000078CC File Offset: 0x00005ACC
	private void InstantiateSlot(Player player, bool isLocked = false)
	{
		CharSelectListEntry component = UnityEngine.Object.Instantiate<GameObject>(this.CharListEntryTemplate).GetComponent<CharSelectListEntry>();
		component.transform.SetParent(this.CharGrid.transform, false);
		component.transform.localScale = Vector3.one;
		component.Init(player, isLocked);
		component.gameObject.SetActive(true);
	}

	// Token: 0x060000AB RID: 171 RVA: 0x00007924 File Offset: 0x00005B24
	public void RefreshCharList(bool viewingDeleted = false)
	{
		CharSelect.Instance.SetPlayButtonActive(!viewingDeleted);
		foreach (Transform transform in this.CharGrid.GetChildList())
		{
			if (transform.gameObject.activeSelf)
			{
				NGUITools.Destroy(transform.gameObject);
			}
		}
		if (viewingDeleted)
		{
			foreach (Player player in from x in Session.Account.chars.Values
			where x.bDeleted
			select x)
			{
				this.InstantiateSlot(player, false);
			}
			this.ViewRecentlyDeletedLabel.text = "View Characters";
		}
		else
		{
			int num = 0;
			bool flag = Util.BitGet(Session.Account.iu0, 6);
			foreach (Player player2 in from x in Session.Account.chars.Values
			where !x.bDeleted
			select x)
			{
				this.InstantiateSlot(player2, false);
				num++;
			}
			int num2;
			int num3;
			if (flag)
			{
				num2 = 6 - num;
				num3 = 0;
			}
			else
			{
				num2 = 2 - num;
				if (num2 < 0)
				{
					num3 = 4 + num2;
				}
				else
				{
					num3 = 4;
				}
			}
			this.availableCharSlots = num2;
			for (int i = 0; i < num2; i++)
			{
				this.InstantiateSlot(null, false);
			}
			for (int j = 0; j < num3; j++)
			{
				this.InstantiateSlot(null, true);
			}
			this.ViewRecentlyDeletedLabel.text = "View Recently Deleted";
		}
		this.CharScrollView.InvalidateBounds();
		this.CharGrid.Reposition();
		this.CharScrollView.ResetPosition();
	}

	// Token: 0x060000AC RID: 172 RVA: 0x00007B34 File Offset: 0x00005D34
	public void Init()
	{
		CharSelectList.Instance = this;
		this.isViewingDeleted = false;
		this.curCharID = -1;
		this.RefreshCharList(false);
	}

	// Token: 0x040000A8 RID: 168
	public static CharSelectList Instance;

	// Token: 0x040000A9 RID: 169
	public GameObject CharListEntryTemplate;

	// Token: 0x040000AA RID: 170
	public UIGrid CharGrid;

	// Token: 0x040000AB RID: 171
	public UIButton CreateNewCharacterBtn;

	// Token: 0x040000AC RID: 172
	public UIButton CharOptionsButton;

	// Token: 0x040000AD RID: 173
	public UIButton CharOptionsCloseButton;

	// Token: 0x040000AE RID: 174
	public GameObject CharOptions;

	// Token: 0x040000AF RID: 175
	public UILabel CharOptionsCharName;

	// Token: 0x040000B0 RID: 176
	public UIButton ViewRecentlyDeleted;

	// Token: 0x040000B1 RID: 177
	public UILabel ViewRecentlyDeletedLabel;

	// Token: 0x040000B2 RID: 178
	public UIScrollView CharScrollView;

	// Token: 0x040000B3 RID: 179
	public UIButton CharOptionsWebsite;

	// Token: 0x040000B4 RID: 180
	public UIButton CharOptionsDelete;

	// Token: 0x040000B5 RID: 181
	public UIButton CharOptionsReinstate;

	// Token: 0x040000B6 RID: 182
	public UIButton CharOptionsPermaDelete;

	// Token: 0x040000B7 RID: 183
	private const int NUM_FREE_SLOTS = 2;

	// Token: 0x040000B8 RID: 184
	private const int NUM_GUARDIAN_SLOTS = 4;

	// Token: 0x040000B9 RID: 185
	private bool isViewingDeleted;

	// Token: 0x040000BA RID: 186
	private int curCharID;

	// Token: 0x040000BB RID: 187
	private int availableCharSlots;
}
