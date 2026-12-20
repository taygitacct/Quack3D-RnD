using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000741 RID: 1857
public class UIContextIconsMenu : MonoBehaviour
{
	// Token: 0x06003563 RID: 13667 RVA: 0x00176083 File Offset: 0x00174283
	private void OnEnable()
	{
		UICamera.onClick = (UICamera.VoidDelegate)Delegate.Combine(UICamera.onClick, new UICamera.VoidDelegate(this.cameraClick));
	}

	// Token: 0x06003564 RID: 13668 RVA: 0x001760A5 File Offset: 0x001742A5
	private void OnDisable()
	{
		UICamera.onClick = (UICamera.VoidDelegate)Delegate.Remove(UICamera.onClick, new UICamera.VoidDelegate(this.cameraClick));
	}

	// Token: 0x06003565 RID: 13669 RVA: 0x001760C7 File Offset: 0x001742C7
	private void OnDestroy()
	{
		UIContextIconsMenu.instance = null;
	}

	// Token: 0x06003566 RID: 13670 RVA: 0x001760CF File Offset: 0x001742CF
	public static void Show(IiconsContext p, List<string> opts, List<UIContextIconsMenu.IconImg> imgIcons)
	{
		UIContextIconsMenu.Show(p, null, opts, imgIcons);
	}

	// Token: 0x06003567 RID: 13671 RVA: 0x001760DC File Offset: 0x001742DC
	public static void Show(IiconsContext p, Transform t, List<string> opts, List<UIContextIconsMenu.IconImg> imgIcons)
	{
		UIContextIconsMenu.Close();
		UIContextIconsMenu.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/ContextIconsMenu"), UIManager.Instance.transform).GetComponent<UIContextIconsMenu>();
		UIContextIconsMenu.instance.uiCamera = UICamera.currentCamera;
		int num = 0;
		foreach (UIContextIconsMenu.IconImg index in imgIcons)
		{
			UIContextIconsMenu.instance.usedIconImgs.Add(UIContextIconsMenu.instance.allIconImgs.ElementAt((int)index));
			num++;
		}
		UIContextIconsMenu.instance.Options = opts;
		UIContextIconsMenu.instance.parent = p;
		UIContextIconsMenu.instance.refresh(t);
	}

	// Token: 0x06003568 RID: 13672 RVA: 0x001761A0 File Offset: 0x001743A0
	public void ContextSelect(int selected)
	{
		if (this.parent != null)
		{
			this.parent.ContextSelect(selected);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06003569 RID: 13673 RVA: 0x001761C4 File Offset: 0x001743C4
	public void refresh(Transform t)
	{
		if (this.grid != null)
		{
			this.itemGOs = new List<UIContextIconsMenuItem>();
			this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
			this.itemGOprefab.SetActive(false);
			foreach (UIContextIconsMenuItem uicontextIconsMenuItem in this.itemGOs)
			{
				uicontextIconsMenuItem.gameObject.transform.SetAsLastSibling();
				this.itemGOpool.Release(uicontextIconsMenuItem.gameObject);
			}
			this.itemGOs.Clear();
			int num = 0;
			foreach (string s in this.Options)
			{
				GameObject gameObject = this.itemGOpool.Get();
				gameObject.transform.SetParent(this.grid.gameObject.transform, false);
				gameObject.SetActive(true);
				UIContextIconsMenuItem component = gameObject.GetComponent<UIContextIconsMenuItem>();
				component.Init(num, s, UIContextIconsMenu.instance.usedIconImgs.ElementAt(num));
				this.itemGOs.Add(component);
				num++;
			}
			int width = Mathf.RoundToInt(this.itemGOs.Max((UIContextIconsMenuItem p) => p.Label.printedSize.x)) + 56;
			foreach (UIContextIconsMenuItem uicontextIconsMenuItem2 in this.itemGOs)
			{
				uicontextIconsMenuItem2.GetComponent<UISprite>().width = width;
			}
			this.grid.Reposition();
		}
		if (t == null)
		{
			this.SetPos(Input.mousePosition);
			return;
		}
		this.SetPos(UIContextIconsMenu.instance.uiCamera.WorldToScreenPoint(t.position));
	}

	// Token: 0x0600356A RID: 13674 RVA: 0x001763C8 File Offset: 0x001745C8
	public void SetPos(Vector3 pos)
	{
		Vector3 vector = pos;
		Vector3 vector2 = new Vector3(this.grid.cellWidth / (float)Screen.width, this.grid.cellHeight * (float)(this.Options.Count + 1) / (float)Screen.height, 0f);
		if (this.uiCamera != null)
		{
			vector.x = Mathf.Clamp01(vector.x / (float)Screen.width);
			vector.y = Mathf.Clamp01(vector.y / (float)Screen.height);
			float num = this.uiCamera.orthographicSize / base.transform.parent.lossyScale.y;
			float num2 = (float)Screen.height * 0.5f / num;
			Vector2 vector3 = new Vector2(num2 * vector2.x, num2 * vector2.y);
			vector.x = Mathf.Min(vector.x, 1f - vector2.x);
			vector.y = Mathf.Max(vector.y, vector3.y);
			base.transform.position = this.uiCamera.ViewportToWorldPoint(vector);
			base.transform.localPosition = base.transform.localPosition.Round();
		}
	}

	// Token: 0x0600356B RID: 13675 RVA: 0x0017650A File Offset: 0x0017470A
	public static void Close()
	{
		if (UIContextIconsMenu.instance != null)
		{
			UnityEngine.Object.Destroy(UIContextIconsMenu.instance.gameObject);
		}
	}

	// Token: 0x0600356C RID: 13676 RVA: 0x00176528 File Offset: 0x00174728
	public void cameraClick(GameObject go)
	{
		if (go != null && go.transform.parent != null && go.transform.parent.parent != base.transform)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04003335 RID: 13109
	public GameObject itemGOprefab;

	// Token: 0x04003336 RID: 13110
	private List<UIContextIconsMenuItem> itemGOs;

	// Token: 0x04003337 RID: 13111
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04003338 RID: 13112
	public Camera uiCamera;

	// Token: 0x04003339 RID: 13113
	public UICamera nguiCamera;

	// Token: 0x0400333A RID: 13114
	public UIGrid grid;

	// Token: 0x0400333B RID: 13115
	public List<string> Options;

	// Token: 0x0400333C RID: 13116
	public IiconsContext parent;

	// Token: 0x0400333D RID: 13117
	public static UIContextIconsMenu instance;

	// Token: 0x0400333E RID: 13118
	private List<string> allIconImgs = new List<string>
	{
		"Icon-FriendInspect",
		"Icon-FriendGoto",
		"Icon-FriendPartyCancel",
		"Icon-FriendLeader",
		"Icon-FriendRemove",
		"Icon-FriendParty",
		"icon_guildadd",
		"Icon-FriendAdd",
		"Icon-FriendDuel",
		"Icon-FriendBlock",
		"Icon-FriendReport",
		"Icon-FriendChat",
		"Icon-VoteKick"
	};

	// Token: 0x0400333F RID: 13119
	public List<string> usedIconImgs = new List<string>();

	// Token: 0x02000DEF RID: 3567
	public enum IconImg
	{
		// Token: 0x040052E9 RID: 21225
		Inspect,
		// Token: 0x040052EA RID: 21226
		Goto,
		// Token: 0x040052EB RID: 21227
		LeaveParty,
		// Token: 0x040052EC RID: 21228
		PromoteToLeader,
		// Token: 0x040052ED RID: 21229
		RemoveFromParty,
		// Token: 0x040052EE RID: 21230
		InviteParty,
		// Token: 0x040052EF RID: 21231
		InviteGuild,
		// Token: 0x040052F0 RID: 21232
		AddFriend,
		// Token: 0x040052F1 RID: 21233
		Duel,
		// Token: 0x040052F2 RID: 21234
		Ignore,
		// Token: 0x040052F3 RID: 21235
		Report,
		// Token: 0x040052F4 RID: 21236
		Whisper,
		// Token: 0x040052F5 RID: 21237
		VoteKick
	}
}
