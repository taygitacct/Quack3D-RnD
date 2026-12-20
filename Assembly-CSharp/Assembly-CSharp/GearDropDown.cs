using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using StatCurves;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020005D5 RID: 1493
public class GearDropDown : MonoBehaviour
{
	// Token: 0x0600255B RID: 9563 RVA: 0x000DAB44 File Offset: 0x000D8D44
	public void Load(Entity entity)
	{
		this.Clear();
		if (entity.isMe)
		{
			this.BuildList((from x in Session.MyPlayerData.items
			where x.IsEquipped
			select x).ToList<Item>());
			return;
		}
		if (entity is Player)
		{
			List<EquipItem> list = entity.baseAsset.equips.Values.ToList<EquipItem>();
			List<int> list2 = new List<int>();
			foreach (EquipItem equipItem in list)
			{
				list2.Add(equipItem.ID);
			}
			base.StartCoroutine(this.Load(list2));
		}
	}

	// Token: 0x0600255C RID: 9564 RVA: 0x000DAC10 File Offset: 0x000D8E10
	public void OnButtonClick()
	{
		this.isOpen = !this.isOpen;
		foreach (GameObject gameObject in this.Contents)
		{
			gameObject.SetActive(this.isOpen);
		}
		this.UpdateIcons();
		this.Grid.Reposition();
	}

	// Token: 0x0600255D RID: 9565 RVA: 0x000DAC88 File Offset: 0x000D8E88
	public void Clear()
	{
		foreach (GameObject gameObject in this.Contents)
		{
			gameObject.SetActive(false);
			UnityEngine.Object.Destroy(gameObject.gameObject);
		}
		this.Contents.Clear();
		this.Grid.Reposition();
	}

	// Token: 0x0600255E RID: 9566 RVA: 0x000DACFC File Offset: 0x000D8EFC
	private void UpdateIcons()
	{
		this.PlusIcon.gameObject.SetActive(!this.isOpen);
		this.MinusIcon.gameObject.SetActive(this.isOpen);
	}

	// Token: 0x0600255F RID: 9567 RVA: 0x000DAD30 File Offset: 0x000D8F30
	private void BuildList(List<Item> items)
	{
		items.Sort(delegate(Item item, Item item1)
		{
			int sortOrder = ItemTypes.GetSortOrder(item.Type);
			return ItemTypes.GetSortOrder(item1.Type).CompareTo(sortOrder);
		});
		foreach (Item item2 in items)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.GearPrefab, base.gameObject.transform.parent);
			gameObject.SetActive(true);
			gameObject.transform.SetSiblingIndex(base.transform.GetSiblingIndex() + 1);
			gameObject.GetComponent<UIInventoryItem>().Init(item2);
			this.Contents.Add(gameObject);
		}
		this.Grid.Reposition();
	}

	// Token: 0x06002560 RID: 9568 RVA: 0x000DADFC File Offset: 0x000D8FFC
	private IEnumerator Load(List<int> ItemIds)
	{
		if (ItemIds.All((int item) => Items.Get(item) != null))
		{
			List<Item> items = ItemIds.Select(new Func<int, Item>(Items.Get)).ToList<Item>();
			this.BuildList(items);
			yield break;
		}
		WWWForm form = new WWWForm();
		string[] array = new string[ItemIds.Count];
		for (int i = 0; i < ItemIds.Count; i++)
		{
			array[i] = ItemIds[i].ToString();
		}
		string text = string.Join(",", array);
		form.AddField("IDs", text);
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/GetItems", form))
		{
			string errorTitle = "Failed to load Char Item List!";
			string friendlyMsg = "Unable to communicate with the server.";
			string customContext = "ItemIds: " + text;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			Debug.Log("WWW Ok!: " + www.downloadHandler.text);
			try
			{
				List<Item> list = JsonConvert.DeserializeObject<List<Item>>(www.downloadHandler.text);
				foreach (Item item2 in list)
				{
					Items.Add(item2);
				}
				this.BuildList(list);
			}
			catch (Exception ex)
			{
				customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
				friendlyMsg = "Unable to process response from the server.";
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, form, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x04002355 RID: 9045
	public UIGrid Grid;

	// Token: 0x04002356 RID: 9046
	public List<GameObject> Contents = new List<GameObject>();

	// Token: 0x04002357 RID: 9047
	public bool isOpen = true;

	// Token: 0x04002358 RID: 9048
	public GameObject PlusIcon;

	// Token: 0x04002359 RID: 9049
	public GameObject MinusIcon;

	// Token: 0x0400235A RID: 9050
	public GameObject GearPrefab;
}
