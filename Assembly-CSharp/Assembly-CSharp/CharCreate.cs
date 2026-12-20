using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using StatCurves;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000584 RID: 1412
public class CharCreate : State
{
	// Token: 0x06002275 RID: 8821 RVA: 0x000CD0D0 File Offset: 0x000CB2D0
	public override void Init()
	{
		CharCreate.Instance = this;
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_StartedOk);
		base.Init();
		this.playerGO = new GameObject("Player");
		this.playerGO.transform.localPosition = new Vector3(-0.75f, -1.05f, -6.75f);
		this.playerGO.transform.localRotation = Quaternion.Euler(0f, 150f, 0f);
		this.playerGO.transform.SetParent(base.transform, false);
		this.playerGO.AddComponent<DragRotateSlowDown>();
		this.playerGO.layer = Layers.PLAYER_ME;
		this.curAsset = new EntityAsset();
		this.curAsset.gender = "M";
		this.RefreshGenderButtons();
		this.assetController = this.playerGO.AddComponent<PlayerCustomizeAssetController>();
		this.CharCustomize.ShowCharCustomize(this.playerGO, this.assetController, this.curAsset);
		UIEventListener uieventListener = UIEventListener.Get(this.MaleGenderButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnMaleGenderClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.FemaleGenderButton.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnFemaleGenderClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnCreate.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnCreateClick));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnRandomName.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnRandomNameClick));
		UIEventListener uieventListener5 = UIEventListener.Get(this.ContinueButton.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.ToggleCharacterName));
		UIEventListener uieventListener6 = UIEventListener.Get(this.CloseCharacterNameButton.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.ToggleCharacterName));
		this.txtCharname.onValidate = new UIInput.OnValidate(this.InputCharNameValidate);
		this.classIndex = 0;
		this.classNames = new List<string>
		{
			"Warrior",
			"Mage",
			"Rogue",
			"Healer"
		};
		this.endPosition = new Vector3(-0.61f, this.startPosition.y + 0.7f, this.startPosition.z + 2.5f);
		base.StartCoroutine(this.Load());
		this.SendRequestGetFantasyNames(false);
		Camera.main.transform.position = new Vector3(-0.35f, 0f, -20f);
		this.camRoutine = base.StartCoroutine(this.MoveCam(this.startPosition, 1.1f));
	}

	// Token: 0x06002276 RID: 8822 RVA: 0x000CD3D0 File Offset: 0x000CB5D0
	private void RefreshGenderButtons()
	{
		if (this.curAsset.gender == "M")
		{
			this.GenderHighlight.transform.SetParent(this.MaleGenderButton.transform, false);
			return;
		}
		this.GenderHighlight.transform.SetParent(this.FemaleGenderButton.transform, false);
	}

	// Token: 0x06002277 RID: 8823 RVA: 0x000CD42D File Offset: 0x000CB62D
	private void ToggleCharacterName(GameObject go)
	{
		this.NameCharacter.SetActive(!this.NameCharacter.activeSelf);
		this.CharCustomize.gameObject.SetActive(!this.NameCharacter.activeSelf);
	}

	// Token: 0x06002278 RID: 8824 RVA: 0x000CD466 File Offset: 0x000CB666
	private IEnumerator Load()
	{
		Loader.show("Loading creator...", 1f);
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
		AssetBundleLoader charactersBundle = AssetBundleManager.LoadAssetBundle(Session.Account.bundles["Characters"], null);
		yield return charactersBundle;
		this.warriorParticle = charactersBundle.Asset.LoadAsset<GameObject>("GroundPoundRocks");
		this.mageParticle = charactersBundle.Asset.LoadAsset<GameObject>("LightningBoltSplash");
		this.rogueParticle = charactersBundle.Asset.LoadAsset<GameObject>("DoubleAOESlash");
		this.healerParticle = charactersBundle.Asset.LoadAsset<GameObject>("HealerUltCast_Fx");
		this.canMakeParticle = true;
		charactersBundle.Dispose();
		Loader.close();
		WWWForm form = new WWWForm();
		string text = "2, 25, 48, 3, 50, 51, 52, 7503";
		form.AddField("IDs", text);
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/GetItems", form))
		{
			string errorTitle = "Loading Error";
			string friendlyMsg = "Failed to load character creation item list.";
			string customContext = "ItemList: " + text;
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
					List<Item> source = JsonConvert.DeserializeObject<List<Item>>(www.downloadHandler.text);
					this.baseItems = source.ToDictionary((Item p) => p.ID, (Item p) => p);
					UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_BaseItemsOk);
					int num = ArtixRandom.Range(0, this.classNames.Count - 1);
					this.SetClass(num);
					this.MoveGlow(this.ClassButtons[num]);
					this.assetController.AssetUpdated += this.AssetReady;
					this.assetController.Init(this.curAsset, null);
					this.assetController.Load();
					UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_InitComplete);
				}
				catch (Exception ex)
				{
					customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, form, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
				}
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06002279 RID: 8825 RVA: 0x000CD475 File Offset: 0x000CB675
	private void AssetReady(GameObject go)
	{
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_CharLoadedOk);
		this.animator = this.assetController.currentAsset.GetComponent<Animator>();
		if (this.animateClass)
		{
			this.DoClassAnimation();
		}
	}

	// Token: 0x0600227A RID: 8826 RVA: 0x000CD4A8 File Offset: 0x000CB6A8
	private void DoClassAnimation()
	{
		if (this.animator == null)
		{
			return;
		}
		this.animateClass = false;
		this.DoCombatIdle();
		switch (this.classID)
		{
		case 0:
			this.animator.Play("GroundPound");
			base.StartCoroutine(this.CreateClassParticle(this.warriorParticle, 0.55f, -1.5f));
			return;
		case 1:
			this.animator.Play("2H_CastUp");
			base.StartCoroutine(this.CreateClassParticle(this.mageParticle, 0.25f, -1.5f));
			return;
		case 2:
			this.animator.Play("CrossSlash");
			base.StartCoroutine(this.CreateClassParticle(this.rogueParticle, 0.5f, 0f));
			return;
		case 3:
			this.animator.Play("CastSelf");
			base.StartCoroutine(this.CreateClassParticle(this.healerParticle, 0.25f, -0.5f));
			return;
		default:
			return;
		}
	}

	// Token: 0x0600227B RID: 8827 RVA: 0x000CD5A6 File Offset: 0x000CB7A6
	private IEnumerator CreateClassParticle(GameObject particlePrefab, float delay, float yOffset)
	{
		if (!this.canMakeParticle)
		{
			yield break;
		}
		this.canMakeParticle = false;
		yield return new WaitForSeconds(delay);
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(particlePrefab, this.playerGO.transform);
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, yOffset, gameObject.transform.position.z);
		yield return new WaitForSeconds(1.25f);
		this.canMakeParticle = true;
		yield break;
	}

	// Token: 0x0600227C RID: 8828 RVA: 0x000CD5CA File Offset: 0x000CB7CA
	private void DoCombatIdle()
	{
		this.stopIdleBlend = true;
		Animator animator = this.animator;
		if (animator == null)
		{
			return;
		}
		animator.SetFloat("IdleBlend", 0.5f);
	}

	// Token: 0x0600227D RID: 8829 RVA: 0x000CD5ED File Offset: 0x000CB7ED
	private void ReturnToStanding()
	{
		this.stopIdleBlend = false;
		base.StartCoroutine(this.IdleBlendRoutine());
	}

	// Token: 0x0600227E RID: 8830 RVA: 0x000CD603 File Offset: 0x000CB803
	private IEnumerator IdleBlendRoutine()
	{
		while (this.animator != null && this.animator.GetFloat("IdleBlend") > 0f && !this.stopIdleBlend)
		{
			this.animator.SetFloat("IdleBlend", 0f, 0.2f, Time.deltaTime);
			yield return null;
		}
		yield break;
	}

	// Token: 0x0600227F RID: 8831 RVA: 0x000CD614 File Offset: 0x000CB814
	private void SetClass(int index)
	{
		this.animateClass = true;
		this.classID = index;
		this.classIndex = index;
		this.curAsset.equips.Clear();
		switch (index)
		{
		case 0:
			this.curAsset.equips.Add(EquipItemSlot.Class, this.baseItems[2]);
			this.curAsset.equips.Add(EquipItemSlot.Boots, this.baseItems[3]);
			this.curAsset.equips.Add(EquipItemSlot.Weapon, this.baseItems[50]);
			this.curAsset.DualWield = false;
			this.lblClassDesc.text = "Build Fury to deliver devastating blows!";
			return;
		case 1:
			this.curAsset.equips.Add(EquipItemSlot.Class, this.baseItems[25]);
			this.curAsset.equips.Add(EquipItemSlot.Boots, this.baseItems[3]);
			this.curAsset.equips.Add(EquipItemSlot.Weapon, this.baseItems[52]);
			this.curAsset.DualWield = false;
			this.lblClassDesc.text = "Wield magic to control the battlefield!";
			return;
		case 2:
			this.curAsset.equips.Add(EquipItemSlot.Class, this.baseItems[48]);
			this.curAsset.equips.Add(EquipItemSlot.Boots, this.baseItems[3]);
			this.curAsset.equips.Add(EquipItemSlot.Weapon, this.baseItems[51]);
			this.curAsset.DualWield = true;
			this.lblClassDesc.text = "Strike down your enemies with Deadly Poison!";
			return;
		case 3:
			this.curAsset.equips.Add(EquipItemSlot.Class, this.baseItems[7503]);
			this.curAsset.equips.Add(EquipItemSlot.Boots, this.baseItems[3]);
			this.curAsset.equips.Add(EquipItemSlot.Weapon, this.baseItems[52]);
			this.curAsset.DualWield = false;
			this.lblClassDesc.text = "Heal and Empower your allies!";
			return;
		default:
			return;
		}
	}

	// Token: 0x06002280 RID: 8832 RVA: 0x000CD83C File Offset: 0x000CBA3C
	private void OnMaleGenderClick(GameObject go)
	{
		if (this.curAsset.gender != "M")
		{
			this.animateClass = true;
			this.curAsset.gender = "M";
			this.assetController.Load();
			this.RefreshGenderButtons();
			this.ZoomCamera(false);
		}
	}

	// Token: 0x06002281 RID: 8833 RVA: 0x000CD890 File Offset: 0x000CBA90
	private void OnFemaleGenderClick(GameObject go)
	{
		if (this.curAsset.gender != "F")
		{
			this.animateClass = true;
			this.curAsset.gender = "F";
			this.assetController.Load();
			this.RefreshGenderButtons();
			this.ZoomCamera(false);
		}
	}

	// Token: 0x06002282 RID: 8834 RVA: 0x000CD8E3 File Offset: 0x000CBAE3
	public void OnClassLeft()
	{
		this.SetClass((this.classIndex - 1) % this.classNames.Count);
		this.assetController.Load();
		this.ZoomCamera(false);
	}

	// Token: 0x06002283 RID: 8835 RVA: 0x000CD911 File Offset: 0x000CBB11
	public void OnClassRight()
	{
		this.SetClass((this.classIndex + 1) % this.classNames.Count);
		this.assetController.Load();
		this.ZoomCamera(false);
	}

	// Token: 0x06002284 RID: 8836 RVA: 0x000CD93F File Offset: 0x000CBB3F
	public void SelectClass(int classIndex)
	{
		this.ZoomCamera(false);
		if (this.classIndex == classIndex)
		{
			this.DoClassAnimation();
			return;
		}
		this.SetClass(classIndex);
		this.assetController.Load();
	}

	// Token: 0x06002285 RID: 8837 RVA: 0x000CD96A File Offset: 0x000CBB6A
	public void MoveGlow(Transform pos)
	{
		this.Glow.transform.localPosition = new Vector3(pos.localPosition.x, -3f, 0f);
	}

	// Token: 0x06002286 RID: 8838 RVA: 0x000CD998 File Offset: 0x000CBB98
	private void OnRandomNameClick(GameObject go)
	{
		if (this.fantasyNames.Count == 0)
		{
			this.SendRequestGetFantasyNames(true);
			return;
		}
		if (this.fantasyNames.Count < 10)
		{
			this.SendRequestGetFantasyNames(false);
		}
		this.txtCharname.value = this.fantasyNames.Dequeue();
	}

	// Token: 0x06002287 RID: 8839 RVA: 0x000CD9E6 File Offset: 0x000CBBE6
	private void SendRequestGetFantasyNames(bool populateInputField)
	{
		if (this.isGettingFantasyNames)
		{
			return;
		}
		base.StartCoroutine(this.WaitForRequestGetFantasyNames(populateInputField));
	}

	// Token: 0x06002288 RID: 8840 RVA: 0x000CD9FF File Offset: 0x000CBBFF
	private IEnumerator WaitForRequestGetFantasyNames(bool populateInputField)
	{
		this.isGettingFantasyNames = true;
		using (UnityWebRequest www = UnityWebRequest.Get(Main.WebServiceURL + "/Game/GetFantasyNames"))
		{
			string errorTitle = "Name Error";
			string friendlyMsg = "Failed to obtain a new character name.";
			string customContext = "URL: " + www.url;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				try
				{
					foreach (string item in JsonConvert.DeserializeObject<string[]>(www.downloadHandler.text))
					{
						this.fantasyNames.Enqueue(item);
					}
					if (populateInputField)
					{
						this.txtCharname.value = this.fantasyNames.Dequeue();
					}
				}
				catch (Exception ex)
				{
					errorTitle = "Loading Error";
					friendlyMsg = "Unable to process name list received from the server.";
					customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
				}
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		this.isGettingFantasyNames = false;
		yield break;
		yield break;
	}

	// Token: 0x06002289 RID: 8841 RVA: 0x000CDA18 File Offset: 0x000CBC18
	private void OnCreateClick(GameObject go)
	{
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_CreateClicked);
		this.txtCharname.value = this.txtCharname.value.TrimEnd();
		if (new ChatFilter().ProfanityCheck(this.txtCharname.value, false).code > 0)
		{
			MessageBox.Show("Invalid Input", "Character name is offensive!", null);
			UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_ClientError_NameOffensive);
			return;
		}
		if (this.txtCharname.value.Length < 3)
		{
			MessageBox.Show("Invalid Input", "Character name is too short!", null);
			UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_ClientError_NameLength);
			return;
		}
		if (this.txtCharname.value.Length > 30)
		{
			MessageBox.Show("Invalid Input", "Character name is too long! (30 characters or less)", null);
			UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_ClientError_NameLength);
			return;
		}
		this.CharNew(this.txtCharname.value);
	}

	// Token: 0x0600228A RID: 8842 RVA: 0x000CDAF8 File Offset: 0x000CBCF8
	private void CharNew(string name)
	{
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_CallWebApi);
		BusyDialog.Show("Connecting to server...", false);
		WWWForm wwwform = new WWWForm();
		wwwform.AddField("uid", Session.Account.UserID);
		wwwform.AddField("strToken", Session.Account.strToken);
		wwwform.AddField("strCharName", name);
		wwwform.AddField("strGender", this.curAsset.gender);
		wwwform.AddField("strHairColor", this.curAsset.ColorHair);
		wwwform.AddField("strSkinColor_A", this.curAsset.ColorSkinA);
		wwwform.AddField("strSkinColor_B", this.curAsset.ColorSkinB);
		wwwform.AddField("strEyeColor", this.curAsset.ColorEye);
		wwwform.AddField("strLipColor", this.curAsset.ColorLip);
		wwwform.AddField("strBrowColor", this.curAsset.ColorBrow);
		wwwform.AddField("iHair", this.curAsset.Hair);
		wwwform.AddField("iStache", this.curAsset.Stache);
		wwwform.AddField("iBeard", this.curAsset.Beard);
		wwwform.AddField("iBraid", this.curAsset.Braid);
		wwwform.AddField("iClass", this.classIndex);
		Debug.Log(Encoding.Default.GetString(wwwform.data));
		base.StartCoroutine(this.WaitForRequestCharNew(wwwform));
	}

	// Token: 0x0600228B RID: 8843 RVA: 0x000CDC80 File Offset: 0x000CBE80
	public void ZoomCamera(bool zoomIn)
	{
		UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_ZoomedIn);
		if (this.camRoutine != null)
		{
			base.StopCoroutine(this.camRoutine);
		}
		Vector3 moveToPosition;
		if (zoomIn)
		{
			this.ReturnToStanding();
			moveToPosition = this.endPosition;
		}
		else
		{
			moveToPosition = this.startPosition;
		}
		this.camRoutine = base.StartCoroutine(this.MoveCam(moveToPosition, 2f));
	}

	// Token: 0x0600228C RID: 8844 RVA: 0x000CDCDE File Offset: 0x000CBEDE
	private IEnumerator MoveCam(Vector3 moveToPosition, float moveSpeed)
	{
		while (Camera.main != null && Vector3.Distance(Camera.main.transform.localPosition, moveToPosition) > 0.1f)
		{
			Camera.main.transform.localPosition = Vector3.Lerp(Camera.main.transform.localPosition, moveToPosition, moveSpeed * Time.deltaTime);
			yield return null;
		}
		yield break;
	}

	// Token: 0x0600228D RID: 8845 RVA: 0x000CDCF4 File Offset: 0x000CBEF4
	private IEnumerator WaitForRequestCharNew(WWWForm form)
	{
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/CharCreate", form))
		{
			string errorTitle = "Failed to Create Character";
			string friendlyMsg = "Unable to communicate with the server. Please try again or contact support at " + Main.SupportURL;
			string customContext = "URL: " + www.url;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			BusyDialog.Close();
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
			UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_CreateOk);
			try
			{
				APIResponse apiresponse = JsonConvert.DeserializeObject<APIResponse>(www.downloadHandler.text);
				UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_DeserializeOk);
				if (apiresponse.Account != null)
				{
					UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_AttemptLoadCharSelect);
					Session.Account = apiresponse.Account;
					Session.AutoConnectServer = true;
					StateManager.Instance.LoadState("scene.charselect");
				}
				else
				{
					if (apiresponse.Error != null)
					{
						try
						{
							int num;
							if (int.TryParse(apiresponse.Error.Message.Split(' ', StringSplitOptions.None).Last<string>(), out num))
							{
								switch (num)
								{
								case 2:
									UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_ServerError_CouldNotValidateUserAccount);
									MessageBox.Show("Error!", "Could not validate User account.", null);
									break;
								case 3:
									UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_ServerError_AlreadyHaveCharacterOnAccount);
									MessageBox.Show("Error!", "You cannot have any more characters. Limit reached.", null);
									break;
								case 4:
									UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_ServerError_ContainsBadWord);
									MessageBox.Show("Error!", "Character name contains a bad word.", null);
									break;
								case 5:
								case 6:
									UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_ServerError_NameIsTaken);
									MessageBox.Show("Error!", "Character name is already taken.", null);
									break;
								default:
									UserTracking.Instance.RecordUserEvent(UserTracking.UserEvent.CharCreate_ServerError_Other);
									MessageBox.Show("Error!", "An error occurred while creating character.", null);
									break;
								}
							}
							goto IL_351;
						}
						catch (Exception ex)
						{
							ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
							goto IL_351;
						}
					}
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, "response.Error is null", null, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				}
				IL_351:;
			}
			catch (Exception ex2)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex2.Message, null, customContext, ex2, true, null, MessageBoxWithDetails.Type.Status);
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x0600228E RID: 8846 RVA: 0x000CDD03 File Offset: 0x000CBF03
	private void CharNewCallBack(string data)
	{
	}

	// Token: 0x0600228F RID: 8847 RVA: 0x000CDD05 File Offset: 0x000CBF05
	private char InputCharNameValidate(string text, int charIndex, char addedChar)
	{
		if (Regex.IsMatch(text + addedChar.ToString(), "^([A-Za-z0-9]+[ _-]?)+$"))
		{
			return addedChar;
		}
		return '\0';
	}

	// Token: 0x06002290 RID: 8848 RVA: 0x000CDD23 File Offset: 0x000CBF23
	public void OnBackClick()
	{
		StateManager.Instance.LoadState("scene.login");
	}

	// Token: 0x04001FBD RID: 8125
	public static CharCreate Instance;

	// Token: 0x04001FBE RID: 8126
	public UIInput txtCharname;

	// Token: 0x04001FBF RID: 8127
	public UIButton MaleGenderButton;

	// Token: 0x04001FC0 RID: 8128
	public UIButton FemaleGenderButton;

	// Token: 0x04001FC1 RID: 8129
	public UIButton btnCreate;

	// Token: 0x04001FC2 RID: 8130
	public UIButton btnRandomName;

	// Token: 0x04001FC3 RID: 8131
	public UIButton ContinueButton;

	// Token: 0x04001FC4 RID: 8132
	public GameObject NameCharacter;

	// Token: 0x04001FC5 RID: 8133
	public UIButton CloseCharacterNameButton;

	// Token: 0x04001FC6 RID: 8134
	public UILabel lblClassDesc;

	// Token: 0x04001FC7 RID: 8135
	public GameObject Glow;

	// Token: 0x04001FC8 RID: 8136
	public Transform[] ClassButtons;

	// Token: 0x04001FC9 RID: 8137
	public UICharCustomize CharCustomize;

	// Token: 0x04001FCA RID: 8138
	public UISprite GenderHighlight;

	// Token: 0x04001FCB RID: 8139
	private readonly Vector3 startPosition = new Vector3(0f, 0f, -9.9f);

	// Token: 0x04001FCC RID: 8140
	private Vector3 endPosition;

	// Token: 0x04001FCD RID: 8141
	private Coroutine camRoutine;

	// Token: 0x04001FCE RID: 8142
	private EntityAsset curAsset;

	// Token: 0x04001FCF RID: 8143
	private PlayerCustomizeAssetController assetController;

	// Token: 0x04001FD0 RID: 8144
	private int classIndex;

	// Token: 0x04001FD1 RID: 8145
	public List<string> classNames;

	// Token: 0x04001FD2 RID: 8146
	private Dictionary<int, EquipItem> baseItems;

	// Token: 0x04001FD3 RID: 8147
	private readonly Queue<string> fantasyNames = new Queue<string>();

	// Token: 0x04001FD4 RID: 8148
	private bool isGettingFantasyNames;

	// Token: 0x04001FD5 RID: 8149
	private int classID;

	// Token: 0x04001FD6 RID: 8150
	private bool animateClass = true;

	// Token: 0x04001FD7 RID: 8151
	private bool stopIdleBlend;

	// Token: 0x04001FD8 RID: 8152
	private GameObject playerGO;

	// Token: 0x04001FD9 RID: 8153
	private GameObject warriorParticle;

	// Token: 0x04001FDA RID: 8154
	private GameObject mageParticle;

	// Token: 0x04001FDB RID: 8155
	private GameObject rogueParticle;

	// Token: 0x04001FDC RID: 8156
	private GameObject healerParticle;

	// Token: 0x04001FDD RID: 8157
	private bool canMakeParticle;

	// Token: 0x04001FDE RID: 8158
	private Animator animator;
}
