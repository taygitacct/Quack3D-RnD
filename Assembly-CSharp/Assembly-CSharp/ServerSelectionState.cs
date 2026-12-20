using System;
using System.Collections;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000590 RID: 1424
public class ServerSelectionState : State
{
	// Token: 0x06002324 RID: 8996 RVA: 0x000D07CE File Offset: 0x000CE9CE
	public override void Init()
	{
		this.container = this.itemGOprefab.transform.parent;
		this.itemGOs = new List<UIItemServerInfo>();
		this.itemGOprefab.SetActive(false);
		this.LoadServerList();
	}

	// Token: 0x06002325 RID: 8997 RVA: 0x000D0803 File Offset: 0x000CEA03
	private void LoadServerList()
	{
		Debug.Log("LoadServerList");
		BusyDialog.Show("Retrieving Server Information...", false);
		base.StartCoroutine(this.WaitForWebRequest());
	}

	// Token: 0x06002326 RID: 8998 RVA: 0x000D0827 File Offset: 0x000CEA27
	private IEnumerator WaitForWebRequest()
	{
		using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Game/GetServerList"))
		{
			string errorTitle = "Server Login Failed";
			string friendlyMsg = "Remote server could not be reached!";
			string customContext = www.url;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			BusyDialog.Close();
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			try
			{
				Debug.Log("WWW Ok!: " + www.downloadHandler.text);
				WebApiResponseServerList webApiResponseServerList = JsonConvert.DeserializeObject<WebApiResponseServerList>(www.downloadHandler.text);
				if (webApiResponseServerList.Success)
				{
					this.InitServerList(webApiResponseServerList.Servers);
				}
			}
			catch (Exception ex)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06002327 RID: 8999 RVA: 0x000D0838 File Offset: 0x000CEA38
	private void InitServerList(List<ServerInfo> servers)
	{
		foreach (UIItemServerInfo uiitemServerInfo in this.itemGOs)
		{
			uiitemServerInfo.gameObject.SetActive(false);
			UnityEngine.Object.Destroy(uiitemServerInfo.gameObject);
		}
		this.itemGOs.Clear();
		foreach (ServerInfo serverInfo in servers)
		{
			if (serverInfo.AccessLevel <= Session.Account.AccessLevel)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.itemGOprefab);
				gameObject.transform.SetParent(this.container, false);
				gameObject.SetActive(true);
				UIItemServerInfo component = gameObject.GetComponent<UIItemServerInfo>();
				component.Init(serverInfo);
				component.Clicked += this.OnItemClicked;
				this.itemGOs.Add(component);
			}
		}
		this.container.GetComponent<UIGrid>().Reposition();
		this.container.parent.GetComponent<UIScrollView>().ResetPosition();
	}

	// Token: 0x06002328 RID: 9000 RVA: 0x000D0960 File Offset: 0x000CEB60
	private void OnItemClicked(UIItemServerInfo si)
	{
		if (Main.EditorAutoLogin.ServerID > 0)
		{
			Main.EditorAutoLogin.ServerID = si.server.ID;
		}
		si.server.Save();
		this.OnBackClick();
	}

	// Token: 0x06002329 RID: 9001 RVA: 0x000D0995 File Offset: 0x000CEB95
	public void OnBackClick()
	{
		StateManager.Instance.LoadState("scene.charselect");
	}

	// Token: 0x0400206F RID: 8303
	public GameObject itemGOprefab;

	// Token: 0x04002070 RID: 8304
	public UIInput input;

	// Token: 0x04002071 RID: 8305
	private Transform container;

	// Token: 0x04002072 RID: 8306
	private List<UIItemServerInfo> itemGOs;
}
