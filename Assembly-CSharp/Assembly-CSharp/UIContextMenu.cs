using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000743 RID: 1859
public class UIContextMenu : MonoBehaviour
{
	// Token: 0x06003571 RID: 13681 RVA: 0x0017667E File Offset: 0x0017487E
	private void OnEnable()
	{
		UICamera.onClick = (UICamera.VoidDelegate)Delegate.Combine(UICamera.onClick, new UICamera.VoidDelegate(this.cameraClick));
	}

	// Token: 0x06003572 RID: 13682 RVA: 0x001766A0 File Offset: 0x001748A0
	private void OnDisable()
	{
		UICamera.onClick = (UICamera.VoidDelegate)Delegate.Remove(UICamera.onClick, new UICamera.VoidDelegate(this.cameraClick));
	}

	// Token: 0x06003573 RID: 13683 RVA: 0x001766C2 File Offset: 0x001748C2
	private void OnDestroy()
	{
		UIContextMenu.instance = null;
	}

	// Token: 0x06003574 RID: 13684 RVA: 0x001766CA File Offset: 0x001748CA
	public static void Show(IContext p, List<string> opts)
	{
		UIContextMenu.Show(p, null, opts);
	}

	// Token: 0x06003575 RID: 13685 RVA: 0x001766D4 File Offset: 0x001748D4
	public static void Show(IContext p, Transform t, List<string> opts)
	{
		UIContextMenu.Close();
		UIContextMenu.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/ContextMenu"), UIManager.Instance.transform).GetComponent<UIContextMenu>();
		UIContextMenu.instance.uiCamera = UICamera.currentCamera;
		UIContextMenu.instance.Options = opts;
		UIContextMenu.instance.parent = p;
		UIContextMenu.instance.refresh(t);
	}

	// Token: 0x06003576 RID: 13686 RVA: 0x00176739 File Offset: 0x00174939
	public void ContextSelect(int selected)
	{
		if (this.parent != null)
		{
			this.parent.ContextSelect(selected);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x06003577 RID: 13687 RVA: 0x0017675C File Offset: 0x0017495C
	public void refresh(Transform t)
	{
		if (this.grid != null)
		{
			this.itemGOs = new List<UIContextMenuItem>();
			this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
			this.itemGOprefab.SetActive(false);
			foreach (UIContextMenuItem uicontextMenuItem in this.itemGOs)
			{
				uicontextMenuItem.gameObject.transform.SetAsLastSibling();
				this.itemGOpool.Release(uicontextMenuItem.gameObject);
			}
			this.itemGOs.Clear();
			int num = 0;
			foreach (string s in this.Options)
			{
				GameObject gameObject = this.itemGOpool.Get();
				gameObject.transform.SetParent(this.grid.gameObject.transform, false);
				gameObject.SetActive(true);
				UIContextMenuItem component = gameObject.GetComponent<UIContextMenuItem>();
				component.Init(num, s);
				this.itemGOs.Add(component);
				num++;
			}
			int width = Mathf.RoundToInt(this.itemGOs.Max((UIContextMenuItem p) => p.Label.printedSize.x)) + 18;
			foreach (UIContextMenuItem uicontextMenuItem2 in this.itemGOs)
			{
				uicontextMenuItem2.GetComponent<UISprite>().width = width;
			}
			this.grid.Reposition();
		}
		if (t == null)
		{
			this.SetPos(Input.mousePosition);
			return;
		}
		this.SetPos(UIContextMenu.instance.uiCamera.WorldToScreenPoint(t.position));
	}

	// Token: 0x06003578 RID: 13688 RVA: 0x00176950 File Offset: 0x00174B50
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

	// Token: 0x06003579 RID: 13689 RVA: 0x00176A92 File Offset: 0x00174C92
	public static void Close()
	{
		if (UIContextMenu.instance != null)
		{
			UnityEngine.Object.Destroy(UIContextMenu.instance.gameObject);
		}
	}

	// Token: 0x0600357A RID: 13690 RVA: 0x00176AB0 File Offset: 0x00174CB0
	public void cameraClick(GameObject go)
	{
		if (go != null && go.transform.parent != null && go.transform.parent.parent != base.transform)
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x04003344 RID: 13124
	public GameObject itemGOprefab;

	// Token: 0x04003345 RID: 13125
	private List<UIContextMenuItem> itemGOs;

	// Token: 0x04003346 RID: 13126
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x04003347 RID: 13127
	public Camera uiCamera;

	// Token: 0x04003348 RID: 13128
	public UICamera nguiCamera;

	// Token: 0x04003349 RID: 13129
	public UIGrid grid;

	// Token: 0x0400334A RID: 13130
	public List<string> Options;

	// Token: 0x0400334B RID: 13131
	public IContext parent;

	// Token: 0x0400334C RID: 13132
	public static UIContextMenu instance;
}
