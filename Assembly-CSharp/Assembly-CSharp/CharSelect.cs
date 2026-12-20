using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000585 RID: 1413
public class CharSelect : State
{
	// Token: 0x06002292 RID: 8850 RVA: 0x000CDD68 File Offset: 0x000CBF68
	public override void Init()
	{
		CharSelect.Instance = this;
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharSelect_StartedOk);
		this.player = Session.Account.SelectedCharacter;
		if (Session.IsGuest)
		{
			PlayerPrefs.SetString("GuestGuidCharName", this.player.name);
		}
		base.Init();
		base.StartCoroutine(this.Load());
	}

	// Token: 0x06002293 RID: 8851 RVA: 0x000CDDC8 File Offset: 0x000CBFC8
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.backClick.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnBackClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.settings.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnSettingsClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.playBtn.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnPlayClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.charOptions.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnCharPageClick));
		UIEventListener uieventListener5 = UIEventListener.Get(this.visitWebsite.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnVisitWebsiteClick));
		UIEventListener uieventListener6 = UIEventListener.Get(this.closeCharMenu.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.OnCloseCharMenu));
		UIEventListener uieventListener7 = UIEventListener.Get(this.serverSelect.gameObject);
		uieventListener7.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener7.onClick, new UIEventListener.VoidDelegate(this.OnServerSelect));
		UIEventListener uieventListener8 = UIEventListener.Get(this.deleteBtn.gameObject);
		uieventListener8.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener8.onClick, new UIEventListener.VoidDelegate(this.OnDeleteClick));
		UIEventListener uieventListener9 = UIEventListener.Get(this.permaDeleteBtn.gameObject);
		uieventListener9.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener9.onClick, new UIEventListener.VoidDelegate(this.OnPermaDeleteClick));
		UIEventListener uieventListener10 = UIEventListener.Get(this.goToFriend.gameObject);
		uieventListener10.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener10.onClick, new UIEventListener.VoidDelegate(this.OnGoToFriend));
		UIEventListener uieventListener11 = UIEventListener.Get(this.becomeGuardian.gameObject);
		uieventListener11.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener11.onClick, new UIEventListener.VoidDelegate(this.OnBecomeGuardianClick));
		UIEventListener uieventListener12 = UIEventListener.Get(this.reconnectYes.gameObject);
		uieventListener12.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener12.onClick, new UIEventListener.VoidDelegate(this.OnReconnectYes));
		UIEventListener uieventListener13 = UIEventListener.Get(this.reconnectNo.gameObject);
		uieventListener13.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener13.onClick, new UIEventListener.VoidDelegate(this.OnReconnectNo));
		UIEventListener uieventListener14 = UIEventListener.Get(this.news.gameObject);
		uieventListener14.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener14.onClick, new UIEventListener.VoidDelegate(this.OnNewsletterClick));
		this.aec = AEC.getInstance();
		this.aec.OnConnect += this.OnConnect;
	}

	// Token: 0x06002294 RID: 8852 RVA: 0x000CE0A8 File Offset: 0x000CC2A8
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.backClick.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnBackClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.settings.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnSettingsClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.playBtn.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnPlayClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.charOptions.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnCharPageClick));
		UIEventListener uieventListener5 = UIEventListener.Get(this.visitWebsite.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnVisitWebsiteClick));
		UIEventListener uieventListener6 = UIEventListener.Get(this.closeCharMenu.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.OnCloseCharMenu));
		UIEventListener uieventListener7 = UIEventListener.Get(this.serverSelect.gameObject);
		uieventListener7.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener7.onClick, new UIEventListener.VoidDelegate(this.OnServerSelect));
		UIEventListener uieventListener8 = UIEventListener.Get(this.deleteBtn.gameObject);
		uieventListener8.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener8.onClick, new UIEventListener.VoidDelegate(this.OnDeleteClick));
		UIEventListener uieventListener9 = UIEventListener.Get(this.permaDeleteBtn.gameObject);
		uieventListener9.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener9.onClick, new UIEventListener.VoidDelegate(this.OnPermaDeleteClick));
		UIEventListener uieventListener10 = UIEventListener.Get(this.goToFriend.gameObject);
		uieventListener10.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener10.onClick, new UIEventListener.VoidDelegate(this.OnGoToFriend));
		UIEventListener uieventListener11 = UIEventListener.Get(this.becomeGuardian.gameObject);
		uieventListener11.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener11.onClick, new UIEventListener.VoidDelegate(this.OnBecomeGuardianClick));
		UIEventListener uieventListener12 = UIEventListener.Get(this.reconnectYes.gameObject);
		uieventListener12.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener12.onClick, new UIEventListener.VoidDelegate(this.OnReconnectYes));
		UIEventListener uieventListener13 = UIEventListener.Get(this.reconnectNo.gameObject);
		uieventListener13.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener13.onClick, new UIEventListener.VoidDelegate(this.OnReconnectNo));
		UIEventListener uieventListener14 = UIEventListener.Get(this.news.gameObject);
		uieventListener14.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener14.onClick, new UIEventListener.VoidDelegate(this.OnNewsletterClick));
		if (this.aec != null)
		{
			this.aec.OnConnect -= this.OnConnect;
		}
	}

	// Token: 0x06002295 RID: 8853 RVA: 0x000CE388 File Offset: 0x000CC588
	private IEnumerator Load()
	{
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharSelect_LoadServerListStarted);
		Loader.show("Retrieving Server Information...", 0f);
		using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Game/GetServerList"))
		{
			string errorTitle = "Loading Error";
			string friendlyMsg = "Failed to load server list.";
			string customContext = "URL : " + www.url;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharSelect_Error_FailedToLoadedServerList);
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.isNetworkError)
			{
				UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharSelect_Error_FailedToLoadedServerList);
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.error != null)
			{
				UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharSelect_Error_FailedToLoadedServerList);
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			try
			{
				UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharSelect_LoadServerListCompleted);
				WebApiResponseServerList webApiResponseServerList = JsonConvert.DeserializeObject<WebApiResponseServerList>(www.downloadHandler.text);
				if (webApiResponseServerList.Success)
				{
					this.InitServerList(webApiResponseServerList.Servers);
				}
				UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharSelect_InitServerListOk);
				if ((Session.IsGuest || Session.AutoConnectServer) && this.selectedServer != null && this.selectedServer.State && !this.selectedServer.IsLocalhost)
				{
					this.OnPlayClick(null);
					yield break;
				}
			}
			catch (Exception ex)
			{
				customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
			}
			Loader.show("Loading scene...", 1f);
			AssetBundleLoader requestBundle = AssetBundleManager.LoadAssetBundle(Session.Account.CharSelectData.BundleInfo, null);
			yield return requestBundle;
			GameObject gameObject = requestBundle.Asset.LoadAsset<GameObject>(Session.Account.CharSelectData.EnvPrefab);
			if (gameObject != null)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(gameObject, base.transform);
				gameObject2.transform.localPosition = new Vector3(-0.75f, -1.05f, -6.75f);
				gameObject2.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
				gameObject2.AddComponent<GrassToggle>();
			}
			requestBundle.Dispose();
			ServerInfo serverInfo = (from p in ServerInfo.Servers
			where p.ID == Session.Account.SelectedCharacter.LastServerID
			select p).FirstOrDefault<ServerInfo>();
			if (serverInfo != null && serverInfo.State && Session.IsReconnectable && GameTime.ServerTime < Session.Account.SelectedCharacter.DisconnectTS)
			{
				this.ShowReconnectPanel();
			}
			Loader.close();
			this.InitPlayer();
			this.HandleAutoLogin();
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
			requestBundle = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06002296 RID: 8854 RVA: 0x000CE398 File Offset: 0x000CC598
	public void InitPlayer()
	{
		this.player = Session.Account.SelectedCharacter;
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharSelect_PlayerObjectFound);
		this.lblName.text = this.player.name;
		this.CharacterLevel.text = this.player.Level.ToString();
		this.UpdateRankIcon();
		if (this.player.TotalClassRank % 100 == 0)
		{
			this.TotalClassRankNumber.text = 100.ToString();
		}
		else
		{
			this.TotalClassRankNumber.text = (this.player.TotalClassRank % 100).ToString();
		}
		this.CharacterLevelSprite.spriteName = ((this.player.Level < Session.Account.LevelCap) ? "Icon-CircleGray" : "Icon-CircleGold");
		GameObject gameObject = new GameObject("Player");
		gameObject.transform.localPosition = new Vector3(-0.75f, -1.05f, -6.75f);
		gameObject.transform.localRotation = Quaternion.Euler(0f, 150f, 0f);
		gameObject.transform.SetParent(base.transform, false);
		gameObject.AddComponent<DragRotateSlowDown>();
		gameObject.layer = Layers.PLAYER_ME;
		if (this.assetController != null)
		{
			UnityEngine.Object.Destroy(this.assetController);
		}
		this.assetController = gameObject.AddComponent<PlayerAssetController>();
		this.assetController.Init(this.player.baseAsset, null);
		this.assetController.Load();
		this.assetController.AssetUpdated += this.AssetReady;
		gameObject.transform.Find("orbGO/FlameParticle").GetComponent<Renderer>().material.renderQueue++;
		this.characterMenu.CharOptions.SetActive(false);
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharSelect_PlayerAssetControllerLoadStarted);
	}

	// Token: 0x06002297 RID: 8855 RVA: 0x000CE580 File Offset: 0x000CC780
	private void AssetReady(GameObject _)
	{
	}

	// Token: 0x06002298 RID: 8856 RVA: 0x000CE584 File Offset: 0x000CC784
	private void InitServerList(List<ServerInfo> servers)
	{
		ServerInfo.Servers = servers;
		int serverID = (Main.EditorAutoLogin.ServerID > 0) ? Main.EditorAutoLogin.ServerID : PlayerPrefs.GetInt("CurrentServerID");
		this.selectedServer = servers.FirstOrDefault((ServerInfo p) => p.ID == serverID);
		if (this.selectedServer == null || !this.selectedServer.State || this.selectedServer.UserCount >= this.selectedServer.MaxUsers || this.selectedServer.AccessLevel > Session.Account.AccessLevel)
		{
			PlayerPrefs.SetInt("CurrentServerID", 0);
			this.selectedServer = null;
			List<ServerInfo> list = (from p in servers
			where p.State && p.UserCount < p.MaxUsers && p.AccessLevel <= Session.Account.AccessLevel
			select p).ToList<ServerInfo>();
			this.selectedServer = list.Except(from p in list
			where p.IsLocalhost
			select p).FirstOrDefault((ServerInfo p) => p.Region == Session.Account.strRegion);
			if (this.selectedServer == null)
			{
				this.selectedServer = list.FirstOrDefault<ServerInfo>();
			}
		}
		if (this.selectedServer != null)
		{
			this.serverSelectLabel.text = this.selectedServer.DisplayName;
		}
		if (Session.pendingGoto != null)
		{
			Loader.show("Joining Friend's Server", 100f);
			this.GoSummon(Session.pendingGoto.Code);
		}
		if (Session.pendingServer != null)
		{
			this.GoServer(Session.pendingServer);
			Session.pendingServer = null;
		}
	}

	// Token: 0x06002299 RID: 8857 RVA: 0x000CE727 File Offset: 0x000CC927
	private void OnPlayClick(GameObject go)
	{
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharSelect_PlayClicked);
		if (this.selectedServer == null)
		{
			StateManager.Instance.LoadState("scene.serverselect");
			return;
		}
		this.Connect(this.selectedServer);
	}

	// Token: 0x0600229A RID: 8858 RVA: 0x000CE75C File Offset: 0x000CC95C
	private void OnReconnectYes(GameObject go)
	{
		this.reconnectPanel.SetActive(false);
		AudioManager.PlaySfx("SFX_UI_Play");
		this.Connect(ServerInfo.Servers.FirstOrDefault((ServerInfo p) => p.ID == Session.Account.SelectedCharacter.LastServerID));
	}

	// Token: 0x0600229B RID: 8859 RVA: 0x000CE7AE File Offset: 0x000CC9AE
	private void OnReconnectNo(GameObject go)
	{
		base.StopCoroutine(this.HideReconnectPanel());
		this.reconnectPanel.SetActive(false);
		Session.IsReconnectable = false;
		base.StartCoroutine(this.StopReconnect());
	}

	// Token: 0x0600229C RID: 8860 RVA: 0x000CE7DC File Offset: 0x000CC9DC
	public void Connect(ServerInfo targetServer)
	{
		Loader.show("Connecting to server...", 0f);
		this.selectedServer = targetServer;
		this.selectedServer.Save();
		this.hostNameIndex = 0;
		this.hostNames = this.selectedServer.HostName.Split(',', StringSplitOptions.None);
		this.ConnectToNextHost("Invalid HostName. Please try again later!");
	}

	// Token: 0x0600229D RID: 8861 RVA: 0x000CE838 File Offset: 0x000CCA38
	private void ConnectToNextHost(string message)
	{
		if (this.hostNameIndex < this.hostNames.Length)
		{
			AEC aec = this.aec;
			string[] array = this.hostNames;
			int num = this.hostNameIndex;
			this.hostNameIndex = num + 1;
			aec.connect(array[num], this.selectedServer.Port, this.selectedServer.WsUrl, this.selectedServer.WsPort, this.selectedServer.ID);
			return;
		}
		Loader.close();
		MessageBox.Show("Connection Failed!", message, null);
		Session.pendingGoto = null;
		Main.EditorAutoLogin.ServerID = 0;
	}

	// Token: 0x0600229E RID: 8862 RVA: 0x000CE8C7 File Offset: 0x000CCAC7
	public void OnConnect(string message)
	{
		if (message == "Success")
		{
			Loader.close();
			UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharSelect_ConnectOkAttemptLoadSceneGame);
			StateManager.Instance.LoadState("scene.game");
			return;
		}
		this.ConnectToNextHost(message);
	}

	// Token: 0x0600229F RID: 8863 RVA: 0x000CE8FE File Offset: 0x000CCAFE
	private void OnBecomeGuardianClick(GameObject go)
	{
		UIIAPStore.Show(false);
	}

	// Token: 0x060022A0 RID: 8864 RVA: 0x000CE906 File Offset: 0x000CCB06
	private void OnCharPageClick(GameObject go)
	{
		this.characterMenu.Init();
		this.characterMenu.gameObject.SetActive(true);
	}

	// Token: 0x060022A1 RID: 8865 RVA: 0x000CE924 File Offset: 0x000CCB24
	private void OnVisitWebsiteClick(GameObject go)
	{
		Confirmation.OpenUrl(Main.WebAccountURL + "/Character?id=" + this.player.name);
	}

	// Token: 0x060022A2 RID: 8866 RVA: 0x000CE945 File Offset: 0x000CCB45
	private void OnCloseCharMenu(GameObject go)
	{
		this.characterMenu.OnClose();
		this.characterMenu.gameObject.SetActive(false);
	}

	// Token: 0x060022A3 RID: 8867 RVA: 0x000CE963 File Offset: 0x000CCB63
	private void OnServerSelect(GameObject go)
	{
		StateManager.Instance.LoadState("scene.serverselect");
	}

	// Token: 0x060022A4 RID: 8868 RVA: 0x000CE974 File Offset: 0x000CCB74
	private void OnGoToFriend(GameObject go)
	{
		UIFriendJoin.Show(new Action<string>(this.GoSummon));
	}

	// Token: 0x060022A5 RID: 8869 RVA: 0x000CE987 File Offset: 0x000CCB87
	private void OnDeleteClick(GameObject go)
	{
		this.DeleteCharacter();
	}

	// Token: 0x060022A6 RID: 8870 RVA: 0x000CE98F File Offset: 0x000CCB8F
	private void OnPermaDeleteClick(GameObject go)
	{
		this.PermaDeleteCharacter();
	}

	// Token: 0x060022A7 RID: 8871 RVA: 0x000CE998 File Offset: 0x000CCB98
	private void PermaDeleteCharacter()
	{
		string name = Session.Account.SelectedCharacter.name;
		ConfirmationTextField.Show("Delete Character Permanently", "Permanently deleting this character will make it unrecoverable and the character name will be unavailable for 30 days. Are you sure you want to permanently delete the character \"" + name + "\"?\n\nType DELETE below.", new Action<bool>(this.onPermaDeleteConfirmed), "DELETE");
	}

	// Token: 0x060022A8 RID: 8872 RVA: 0x000CE9E0 File Offset: 0x000CCBE0
	private void DeleteCharacter()
	{
		string name = Session.Account.SelectedCharacter.name;
		bool bPlayerRecoverable = Session.Account.SelectedCharacter.bPlayerRecoverable;
		if ((from x in Session.Account.chars.Values
		where x.bDeleted
		select x).Count<Player>() >= Session.Account.DeletedCharacterLimit)
		{
			MessageBox.Show("Deleted Character Limit", string.Format("You cannot have more than {0} deleted characters. You can make room by permanently deleting one of the characters in the deleted characters list.", Session.Account.DeletedCharacterLimit), null);
			return;
		}
		if (bPlayerRecoverable)
		{
			Confirmation.Show("Delete Character", "Are you sure you want to delete the character \"" + name + "\"? This character will be recoverable for 30 days. After that, deletion is permanent and the character name will be available again.", "Delete", "Keep", new Action<bool>(this.onDeleteConfirmed), false, true, false);
			return;
		}
		ConfirmationTextField.Show("Delete Character Permanently", "This character has already been recovered once and cannot be recovered again. Deleting it now will be permanent, and the character name will be unavailable for 30 days. Are you sure you want to permanently delete the character \"" + name + "\"?\n\nType DELETE below.", new Action<bool>(this.onPermaDeleteConfirmed), "DELETE");
	}

	// Token: 0x060022A9 RID: 8873 RVA: 0x000CEAD8 File Offset: 0x000CCCD8
	private void onDeleteConfirmed(bool b)
	{
		if (b)
		{
			Loader.show("Connecting to server...", 0f);
			base.StartCoroutine(this.DeleteCharacterCoroutine(false));
		}
	}

	// Token: 0x060022AA RID: 8874 RVA: 0x000CEAFA File Offset: 0x000CCCFA
	private void onPermaDeleteConfirmed(bool b)
	{
		if (b)
		{
			Loader.show("Connecting to server...", 0f);
			base.StartCoroutine(this.DeleteCharacterCoroutine(true));
		}
	}

	// Token: 0x060022AB RID: 8875 RVA: 0x000CEB1C File Offset: 0x000CCD1C
	private IEnumerator DeleteCharacterCoroutine(bool isPermanent)
	{
		WWWForm form = new WWWForm();
		form.AddField("charid", Session.Account.SelectedCharacter.ID);
		form.AddField("strToken", Session.Account.strToken);
		form.AddField("isPermanent", isPermanent.ToString());
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/CharDelete", form))
		{
			string errorTitle = "Failed to Delete Character";
			string friendlyMsg = "Unable to communicate with the server. Please try again or contact support at " + Main.SupportURL;
			string customContext = "URL:" + www.url;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			Loader.close();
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
			friendlyMsg = "Unable to process response from the server. Please try again or contact support at " + Main.SupportURL;
			try
			{
				APIResponse apiresponse = JsonConvert.DeserializeObject<APIResponse>(www.downloadHandler.text);
				if (apiresponse.Error == null)
				{
					int num;
					if (int.TryParse(apiresponse.Message, out num))
					{
						if (num == -1)
						{
							Session.Account.chars.Remove(Session.Account.SelectedCharID);
							Session.Account.SelectedCharID = -1;
						}
						else
						{
							foreach (Player player in Session.Account.chars.Values)
							{
								if (player.ID == num)
								{
									if (Session.Account.chars[player.ID].bPlayerRecoverable)
									{
										Session.Account.chars[player.ID].bDeleted = true;
									}
									else
									{
										Session.Account.chars.Remove(player.ID);
									}
									Session.Account.SelectedCharID = -1;
									break;
								}
							}
						}
						if (Session.Account.SelectedCharacter != null)
						{
							StateManager.Instance.LoadState("scene.charselect");
						}
						else
						{
							StateManager.Instance.LoadState("scene.charcreate");
						}
					}
				}
				else if (apiresponse.Error.Code == 1)
				{
					ErrorReporting.Instance.ReportError(errorTitle, apiresponse.Error.Message, apiresponse.Error.Message, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				}
				else
				{
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, apiresponse.Error.Message, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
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

	// Token: 0x060022AC RID: 8876 RVA: 0x000CEB2B File Offset: 0x000CCD2B
	private void OnBackClick(GameObject go)
	{
		StateManager.Instance.LoadState("scene.login");
	}

	// Token: 0x060022AD RID: 8877 RVA: 0x000CEB3C File Offset: 0x000CCD3C
	private void OnSettingsClick(GameObject go)
	{
		UISettings.Show(UISettings.Tab.General, 0.8f);
	}

	// Token: 0x060022AE RID: 8878 RVA: 0x000CEB49 File Offset: 0x000CCD49
	private void GoSummon(string word)
	{
		if (string.IsNullOrEmpty(word))
		{
			return;
		}
		base.StartCoroutine(this.GoFriend(word));
	}

	// Token: 0x060022AF RID: 8879 RVA: 0x000CEB62 File Offset: 0x000CCD62
	private IEnumerator GoFriend(string word)
	{
		Loader.show("Connecting to Friend's server", 0f);
		WWWForm form = new WWWForm();
		form.AddField("q", word);
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/FindSummon", form))
		{
			string errorTitle = "Failed to go to Friend";
			string friendlyMsg = "Your friend may be offline. Please try again later.";
			string customContext = "Word: " + word;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			Loader.close();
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
			try
			{
				customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
				APIResponse apiresponse = JsonConvert.DeserializeObject<APIResponse>(www.downloadHandler.text);
				if (apiresponse.Error == null)
				{
					string[] array = apiresponse.Message.Split(',', StringSplitOptions.None);
					if (array.Length > 1)
					{
						int charID;
						int.TryParse(array[0], out charID);
						int serverID;
						int.TryParse(array[1], out serverID);
						ServerInfo serverInfo = ServerInfo.Servers.FirstOrDefault((ServerInfo x) => x.ID == serverID || (serverID == -1 && x.IsLocalhost));
						if (serverInfo != null)
						{
							Session.pendingGoto = new GotoInfo(word);
							Session.pendingGoto.CharID = charID;
							this.Connect(serverInfo);
							AudioManager.PlaySfx("SFX_UI_GoToFriend");
						}
						else
						{
							ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, "Invalid ServerID - " + serverID.ToString(), form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
						}
					}
					else
					{
						ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, "Invalid Server Response", form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
					}
				}
			}
			catch (Exception ex)
			{
				customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x060022B0 RID: 8880 RVA: 0x000CEB78 File Offset: 0x000CCD78
	private void GoServer(ServerInfo si)
	{
		if (si == null)
		{
			return;
		}
		this.Connect(si);
	}

	// Token: 0x060022B1 RID: 8881 RVA: 0x000CEB88 File Offset: 0x000CCD88
	public void UpdateRankIcon()
	{
		int num = this.player.TotalClassRank / 500;
		if (this.player.TotalClassRank % 500 < 101)
		{
			num--;
		}
		if (num >= this.totalRankColors.Length)
		{
			num = this.totalRankColors.Length - 1;
		}
		int num2 = (this.player.TotalClassRank - 100) / 100 % 5 + 1;
		if ((this.player.TotalClassRank - 100) / 100 % 5 == 0 && (this.player.TotalClassRank - 100) % 500 == 0)
		{
			num2 = 5;
		}
		if (this.player.TotalClassRank <= 100)
		{
			num2 = 0;
		}
		switch (num2)
		{
		case 1:
			this.levelStars[0].SetActive(true);
			this.levelStars[1].SetActive(false);
			this.levelStars[2].SetActive(false);
			this.levelStars[3].SetActive(false);
			this.levelStars[4].SetActive(false);
			break;
		case 2:
			this.levelStars[0].SetActive(false);
			this.levelStars[1].SetActive(true);
			this.levelStars[2].SetActive(true);
			this.levelStars[3].SetActive(false);
			this.levelStars[4].SetActive(false);
			break;
		case 3:
			this.levelStars[0].SetActive(true);
			this.levelStars[1].SetActive(true);
			this.levelStars[2].SetActive(true);
			this.levelStars[3].SetActive(false);
			this.levelStars[4].SetActive(false);
			break;
		case 4:
			this.levelStars[0].SetActive(false);
			this.levelStars[1].SetActive(true);
			this.levelStars[2].SetActive(true);
			this.levelStars[3].SetActive(true);
			this.levelStars[4].SetActive(true);
			break;
		case 5:
			this.levelStars[0].SetActive(true);
			this.levelStars[1].SetActive(true);
			this.levelStars[2].SetActive(true);
			this.levelStars[3].SetActive(true);
			this.levelStars[4].SetActive(true);
			break;
		default:
			this.levelStars[0].SetActive(false);
			this.levelStars[1].SetActive(false);
			this.levelStars[2].SetActive(false);
			this.levelStars[3].SetActive(false);
			this.levelStars[4].SetActive(false);
			break;
		}
		for (int i = 0; i < 5; i++)
		{
			if (this.levelStars[i].activeSelf)
			{
				this.levelStars[i].GetComponent<UISprite>().color = this.totalRankColors[num];
			}
		}
	}

	// Token: 0x060022B2 RID: 8882 RVA: 0x000CEE3E File Offset: 0x000CD03E
	private void ShowReconnectPanel()
	{
		this.reconnectPanel.SetActive(true);
		base.StartCoroutine(this.HideReconnectPanel());
	}

	// Token: 0x060022B3 RID: 8883 RVA: 0x000CEE59 File Offset: 0x000CD059
	private IEnumerator HideReconnectPanel()
	{
		while (!(GameTime.ServerTime > Session.Account.SelectedCharacter.DisconnectTS))
		{
			yield return null;
		}
		this.OnReconnectNo(null);
		yield break;
	}

	// Token: 0x060022B4 RID: 8884 RVA: 0x000CEE68 File Offset: 0x000CD068
	private IEnumerator StopReconnect()
	{
		WebApiRequestStopReconnect request = new WebApiRequestStopReconnect(Session.Account.SelectedCharacter.ID, Session.Account.strToken);
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/StopReconnect", request.GetWWWForm()))
		{
			string errorTitle = "Failed to stop reconnect";
			string friendlyMsg = "Remote server could not be reached!";
			string customContext = "User ID: " + Session.Account.UserID.ToString();
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, request.GetWWWForm(), customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			Debug.Log("WWW Ok!: " + www.downloadHandler.text);
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x060022B5 RID: 8885 RVA: 0x000CEE70 File Offset: 0x000CD070
	private void HandleAutoLogin()
	{
		if (this.reconnectPanel.activeSelf)
		{
			if (Main.EditorAutoLogin.AutoReconnect)
			{
				this.OnReconnectYes(null);
				return;
			}
			if (Main.EditorAutoLogin.SelectChar)
			{
				this.OnReconnectNo(null);
				this.OnPlayClick(null);
				return;
			}
		}
		else if (Main.EditorAutoLogin.SelectChar)
		{
			this.OnPlayClick(null);
		}
	}

	// Token: 0x060022B6 RID: 8886 RVA: 0x000CEECC File Offset: 0x000CD0CC
	private void OnNewsletterClick(GameObject go)
	{
		WebView.OpenURL("https://aq3d.com/news/");
	}

	// Token: 0x060022B7 RID: 8887 RVA: 0x000CEED8 File Offset: 0x000CD0D8
	public void SetPlayButtonActive(bool isActive)
	{
		this.playBtn.isEnabled = isActive;
	}

	// Token: 0x04001FDF RID: 8159
	public static CharSelect Instance;

	// Token: 0x04001FE0 RID: 8160
	public UILabel lblName;

	// Token: 0x04001FE1 RID: 8161
	public UILabel CharacterLevel;

	// Token: 0x04001FE2 RID: 8162
	public UILabel gold;

	// Token: 0x04001FE3 RID: 8163
	public UILabel TotalClassRankNumber;

	// Token: 0x04001FE4 RID: 8164
	public UISprite CharacterLevelSprite;

	// Token: 0x04001FE5 RID: 8165
	public UIButton playBtn;

	// Token: 0x04001FE6 RID: 8166
	public UIButton settings;

	// Token: 0x04001FE7 RID: 8167
	public UIButton mc;

	// Token: 0x04001FE8 RID: 8168
	public UIButton becomeGuardian;

	// Token: 0x04001FE9 RID: 8169
	public UIButton charOptions;

	// Token: 0x04001FEA RID: 8170
	public UIButton serverSelect;

	// Token: 0x04001FEB RID: 8171
	public UIButton goToFriend;

	// Token: 0x04001FEC RID: 8172
	public UIButton deleteBtn;

	// Token: 0x04001FED RID: 8173
	public UIButton backClick;

	// Token: 0x04001FEE RID: 8174
	public UIButton visitWebsite;

	// Token: 0x04001FEF RID: 8175
	public UIButton closeCharMenu;

	// Token: 0x04001FF0 RID: 8176
	public UIButton reconnectYes;

	// Token: 0x04001FF1 RID: 8177
	public UIButton reconnectNo;

	// Token: 0x04001FF2 RID: 8178
	public UIButton news;

	// Token: 0x04001FF3 RID: 8179
	public UIButton permaDeleteBtn;

	// Token: 0x04001FF4 RID: 8180
	private Player player;

	// Token: 0x04001FF5 RID: 8181
	private PlayerAssetController assetController;

	// Token: 0x04001FF6 RID: 8182
	public CharSelectList characterMenu;

	// Token: 0x04001FF7 RID: 8183
	public GameObject reconnectPanel;

	// Token: 0x04001FF8 RID: 8184
	public UILabel becomeGuardianLabel;

	// Token: 0x04001FF9 RID: 8185
	public UILabel serverSelectLabel;

	// Token: 0x04001FFA RID: 8186
	public GameObject[] levelStars;

	// Token: 0x04001FFB RID: 8187
	public Color[] totalRankColors;

	// Token: 0x04001FFC RID: 8188
	private AEC aec;

	// Token: 0x04001FFD RID: 8189
	private ServerInfo selectedServer;

	// Token: 0x04001FFE RID: 8190
	private int hostNameIndex;

	// Token: 0x04001FFF RID: 8191
	private string[] hostNames;
}
