using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000654 RID: 1620
public class UIChatCommands : UIWindow
{
	// Token: 0x06002A2E RID: 10798 RVA: 0x000F760C File Offset: 0x000F580C
	public static void Show()
	{
		if (UIChatCommands.instance == null)
		{
			UIWindow.ClearWindows();
			UIChatCommands.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/ChatCommands"), UIManager.Instance.transform).GetComponent<UIChatCommands>();
			UIChatCommands.instance.Init();
		}
		UIChatCommands.instance.Refresh();
	}

	// Token: 0x06002A2F RID: 10799 RVA: 0x000F7662 File Offset: 0x000F5862
	public static void Toggle()
	{
		if (UIChatCommands.instance == null)
		{
			UIChatCommands.Show();
			return;
		}
		UIChatCommands.instance.Close();
	}

	// Token: 0x06002A30 RID: 10800 RVA: 0x000F7684 File Offset: 0x000F5884
	protected override void Init()
	{
		base.Init();
		this.listItems = new List<UIChatCommandItem>();
		this.listItemPool = new ObjectPool<GameObject>(this.listItemPrefab, 0);
		this.listItemPrefab.SetActive(false);
		base.gameObject.SetActive(false);
		this.container = this.listItemPrefab.transform.parent;
		this.Refresh();
	}

	// Token: 0x06002A31 RID: 10801 RVA: 0x000F76E8 File Offset: 0x000F58E8
	public static void OnCommandsLoaded()
	{
		UIChatCommands uichatCommands = UIChatCommands.instance;
		if (uichatCommands == null)
		{
			return;
		}
		uichatCommands.Refresh();
	}

	// Token: 0x06002A32 RID: 10802 RVA: 0x000F76FC File Offset: 0x000F58FC
	private void Refresh()
	{
		if (!ChatCommands.AreAllCommandsLoaded)
		{
			ChatCommands.LoadServerCommands();
			return;
		}
		this.EmptyList();
		this.AddCommands();
		this.container.GetComponent<UIGrid>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
		base.gameObject.SetActive(true);
	}

	// Token: 0x06002A33 RID: 10803 RVA: 0x000F7754 File Offset: 0x000F5954
	private void EmptyList()
	{
		foreach (UIChatCommandItem uichatCommandItem in this.listItems)
		{
			this.listItemPool.Release(uichatCommandItem.gameObject);
		}
		this.listItems.Clear();
	}

	// Token: 0x06002A34 RID: 10804 RVA: 0x000F77BC File Offset: 0x000F59BC
	private void AddCommands()
	{
		List<ChatCommand> list = ChatCommands.GetAllCommands();
		if (!string.IsNullOrEmpty(this.searchText))
		{
			list = (from command in list
			where this.DoesCommandContainText(command, this.searchText)
			select command).ToList<ChatCommand>();
		}
		foreach (ChatCommand chatCommand in list)
		{
			GameObject gameObject = this.listItemPool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIChatCommandItem component = gameObject.GetComponent<UIChatCommandItem>();
			component.Load(chatCommand);
			this.listItems.Add(component);
		}
	}

	// Token: 0x06002A35 RID: 10805 RVA: 0x000F786C File Offset: 0x000F5A6C
	private bool DoesCommandContainText(ChatCommand command, string text)
	{
		bool flag = command.command.ToLower().Contains(text);
		bool flag2 = command.description.ToLower().Contains(text);
		bool flag3 = command.aliases.Any((string alias) => alias.ToLower().Contains(text));
		ChatCommands.Role role;
		bool flag4 = Enum.TryParse<ChatCommands.Role>(text, true, out role) && (command.permission & role) > ChatCommands.Role.None;
		return flag || flag2 || flag3 || flag4;
	}

	// Token: 0x06002A36 RID: 10806 RVA: 0x000F78F1 File Offset: 0x000F5AF1
	public void UpdateSearch()
	{
		this.searchText = this.SearchInput.value.ToLower();
		this.Refresh();
	}

	// Token: 0x06002A37 RID: 10807 RVA: 0x000F790F File Offset: 0x000F5B0F
	public void ClearSearch()
	{
		this.searchText = "";
		this.SearchInput.value = "";
		this.Refresh();
	}

	// Token: 0x040027F1 RID: 10225
	public GameObject listItemPrefab;

	// Token: 0x040027F2 RID: 10226
	public UIInput SearchInput;

	// Token: 0x040027F3 RID: 10227
	private static UIChatCommands instance;

	// Token: 0x040027F4 RID: 10228
	private Transform container;

	// Token: 0x040027F5 RID: 10229
	private List<UIChatCommandItem> listItems;

	// Token: 0x040027F6 RID: 10230
	private ObjectPool<GameObject> listItemPool;

	// Token: 0x040027F7 RID: 10231
	private string searchText;
}
