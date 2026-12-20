using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000665 RID: 1637
public class UIDungeons : UIMenuWindow
{
	// Token: 0x06002BEB RID: 11243 RVA: 0x001173EC File Offset: 0x001155EC
	public static void Load(List<int> dids)
	{
		if (UIDungeons.instance == null)
		{
			UIDungeons.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/DungeonUI"), UIManager.Instance.transform).GetComponent<UIDungeons>();
			UIDungeons.instance.Init();
		}
		UIDungeons.instance.LoadDungeons(dids);
	}

	// Token: 0x06002BEC RID: 11244 RVA: 0x00117440 File Offset: 0x00115640
	private void LoadDungeons(List<int> dids)
	{
		this.DungeonIDs = dids;
		List<int> list = (from p in this.DungeonIDs
		where Dungeons.Get(p) == null
		select p).ToList<int>();
		if (list.Count > 0)
		{
			base.StartCoroutine(this.LoadList(list));
			return;
		}
		this.refresh();
	}

	// Token: 0x06002BED RID: 11245 RVA: 0x001174A4 File Offset: 0x001156A4
	protected override void Init()
	{
		base.Init();
		this.container = this.itemGOprefab.transform.parent;
		this.itemGOs = new List<UIInventoryDungeon>();
		this.itemGOpool = new ObjectPool<GameObject>(this.itemGOprefab, 0);
		this.itemGOprefab.SetActive(false);
		this.detail.Hide();
	}

	// Token: 0x06002BEE RID: 11246 RVA: 0x00117501 File Offset: 0x00115701
	private IEnumerator LoadList(List<int> list)
	{
		string text = "";
		foreach (int num in list)
		{
			text = text + num.ToString() + ",";
		}
		text = text.Substring(0, text.Length - 1);
		WWWForm form = new WWWForm();
		form.AddField("IDs", text);
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/GetDungeons", form))
		{
			string errorTitle = "Failed to load Dungeon List!";
			string friendlyMsg = "Unable to communicate with the server.";
			string customContext = "IDs: " + text;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				Debug.Log("WWW Ok!: " + www.downloadHandler.text);
				try
				{
					foreach (DungeonData dd in JsonConvert.DeserializeObject<Dictionary<int, DungeonData>>(www.downloadHandler.text).Values)
					{
						Dungeons.Add(dd);
					}
				}
				catch (Exception ex)
				{
					friendlyMsg = "Unable to process response from the server.";
					customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, form, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
				}
			}
			this.refresh();
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06002BEF RID: 11247 RVA: 0x00117518 File Offset: 0x00115718
	public void refresh()
	{
		foreach (UIInventoryDungeon uiinventoryDungeon in this.itemGOs)
		{
			this.itemGOpool.Release(uiinventoryDungeon.gameObject);
			uiinventoryDungeon.Clicked -= this.OnItemClicked;
		}
		this.itemGOs.Clear();
		foreach (DungeonData d in (from p in this.DungeonIDs
		select Dungeons.Get(p) into p
		where p != null
		select p).ToList<DungeonData>())
		{
			GameObject gameObject = this.itemGOpool.Get();
			gameObject.transform.SetParent(this.container, false);
			gameObject.SetActive(true);
			UIInventoryDungeon component = gameObject.GetComponent<UIInventoryDungeon>();
			component.Init(d);
			component.Clicked += this.OnItemClicked;
			component.questIconOn(d);
			this.itemGOs.Add(component);
		}
		this.grid.repositionNow = true;
		if (this.itemGOs.Count > 0)
		{
			this.OnItemClicked(this.itemGOs[0]);
		}
	}

	// Token: 0x06002BF0 RID: 11248 RVA: 0x001176A4 File Offset: 0x001158A4
	private void RefreshDetail()
	{
		this.detail.Init(this.selectedItem.dungeon);
	}

	// Token: 0x06002BF1 RID: 11249 RVA: 0x001176BC File Offset: 0x001158BC
	private void OnItemClicked(UIInventoryDungeon dungeon)
	{
		if (this.selectedItem != null)
		{
			this.selectedItem.Selected = false;
		}
		this.selectedItem = dungeon;
		this.selectedItem.Selected = true;
		this.RefreshDetail();
	}

	// Token: 0x040029C4 RID: 10692
	public GameObject itemGOprefab;

	// Token: 0x040029C5 RID: 10693
	public UIDungeonDetail detail;

	// Token: 0x040029C6 RID: 10694
	private static UIDungeons instance;

	// Token: 0x040029C7 RID: 10695
	private Transform container;

	// Token: 0x040029C8 RID: 10696
	private List<UIInventoryDungeon> itemGOs;

	// Token: 0x040029C9 RID: 10697
	private UIInventoryDungeon selectedItem;

	// Token: 0x040029CA RID: 10698
	private ObjectPool<GameObject> itemGOpool;

	// Token: 0x040029CB RID: 10699
	public UIGrid grid;

	// Token: 0x040029CC RID: 10700
	private List<int> DungeonIDs;
}
