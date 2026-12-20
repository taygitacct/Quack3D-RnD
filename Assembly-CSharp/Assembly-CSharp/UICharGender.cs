using System;
using StatCurves;
using UnityEngine;

// Token: 0x0200064F RID: 1615
public class UICharGender : UIStackingWindow
{
	// Token: 0x060029FF RID: 10751 RVA: 0x000F6280 File Offset: 0x000F4480
	public static void Show()
	{
		if (UICharGender.instance == null)
		{
			UIWindow.ClearWindows();
			UICharGender.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/GenderCharUI"), UIManager.Instance.transform).GetComponent<UICharGender>();
			UICharGender.instance.Init();
		}
	}

	// Token: 0x06002A00 RID: 10752 RVA: 0x000F62CC File Offset: 0x000F44CC
	protected override void Init()
	{
		base.Init();
		Player me = Entities.Instance.me;
		this.curAsset = new EntityAsset(me.baseAsset);
		this.currentGender = this.curAsset.gender;
		this.UpdateGenderLabel();
		this.playerGO = new GameObject("playerGender");
		this.playerGO.layer = Layers.CUTSCENE;
		this.playerGO.transform.parent = base.transform;
		this.playerGO.transform.SetPositionAndRotation(me.wrapper.transform.position, me.wrapper.transform.rotation);
		this.assetController = this.playerGO.AddComponent<PlayerCustomizeAssetController>();
		this.assetController.Init(this.curAsset, null);
		this.assetController.Load();
		this.assetController.AssetUpdated += this.AssetReady;
		Game.Instance.camController.ResetToFront();
		this.camMain = Camera.main;
		this.cameraGO.transform.SetPositionAndRotation(this.camMain.transform.position, this.camMain.transform.rotation);
		this.camMain.enabled = false;
		UIGame.Instance.Visible = false;
		Game.Instance.DisableControls();
		this.playerGO.AddComponent<DragRotateSlowDown>();
		this.UpdateGenderAsset();
	}

	// Token: 0x06002A01 RID: 10753 RVA: 0x000F643A File Offset: 0x000F463A
	protected override void Destroy()
	{
		this.assetController.AssetUpdated -= this.AssetReady;
		UIGame.Instance.Visible = true;
		Game.Instance.EnableControls();
		this.camMain.enabled = true;
		base.Destroy();
	}

	// Token: 0x06002A02 RID: 10754 RVA: 0x000F647C File Offset: 0x000F467C
	public void OnCreateClick()
	{
		if (Entities.Instance.me.baseAsset.gender == this.currentGender)
		{
			Notification.ShowText("You are already this gender", 3f);
			return;
		}
		if (Session.MyPlayerData.MC < 500)
		{
			Notification.ShowText("Insufficient Dragon Crystals", 3f);
			return;
		}
		RequestEntityGender requestEntityGender = new RequestEntityGender();
		requestEntityGender.gender = this.currentGender;
		Game.Instance.aec.sendRequest(requestEntityGender);
		this.Destroy();
	}

	// Token: 0x06002A03 RID: 10755 RVA: 0x000F6503 File Offset: 0x000F4703
	public void OnGenderRight()
	{
		if (this.currentGender == "M")
		{
			this.currentGender = "F";
		}
		else
		{
			this.currentGender = "M";
		}
		this.UpdateGenderLabel();
		this.UpdateGenderAsset();
	}

	// Token: 0x06002A04 RID: 10756 RVA: 0x000F653B File Offset: 0x000F473B
	public void OnGenderLeft()
	{
		if (this.currentGender == "M")
		{
			this.currentGender = "F";
		}
		else
		{
			this.currentGender = "M";
		}
		this.UpdateGenderLabel();
		this.UpdateGenderAsset();
	}

	// Token: 0x06002A05 RID: 10757 RVA: 0x000F6573 File Offset: 0x000F4773
	public void ShowHelmetToggle()
	{
		this.ShowHelmet = !this.ShowHelmet;
		this.UpdateGenderAsset();
	}

	// Token: 0x06002A06 RID: 10758 RVA: 0x000F658C File Offset: 0x000F478C
	private void AssetReady(GameObject go)
	{
		if (!this.hasCameraData)
		{
			EntityAssetData component = go.GetComponent<EntityAssetData>();
			this.cameraPosition = component.CameraSpot.TransformPoint(new Vector3(0f, 0.65f, -2.25f));
			this.cameraEuler = component.CameraSpot.rotation.eulerAngles + new Vector3(20f, 0f, 0f);
			this.hasCameraData = true;
		}
		iTween.MoveTo(this.cameraGO, iTween.Hash(new object[]
		{
			"position",
			this.cameraPosition,
			"easetype",
			iTween.EaseType.easeOutSine,
			"time",
			1f
		}));
		iTween.RotateTo(this.cameraGO, iTween.Hash(new object[]
		{
			"rotation",
			this.cameraEuler,
			"easetype",
			iTween.EaseType.easeOutSine,
			"time",
			1f
		}));
	}

	// Token: 0x06002A07 RID: 10759 RVA: 0x000F66AC File Offset: 0x000F48AC
	private void UpdateGenderAsset()
	{
		EntityAsset entityAsset = new EntityAsset(Entities.Instance.me.baseAsset);
		entityAsset.gender = this.currentGender;
		if (!this.ShowHelmet)
		{
			entityAsset.equips.Remove(EquipItemSlot.Helm);
		}
		this.curAsset = entityAsset;
		this.assetController.Init(this.curAsset, null);
		this.assetController.Load();
	}

	// Token: 0x06002A08 RID: 10760 RVA: 0x000F6714 File Offset: 0x000F4914
	private void UpdateGenderLabel()
	{
		if (this.currentGender == "M")
		{
			this.GenderLabel.text = "Male";
			this.iconMale.SetActive(true);
			this.iconFemale.SetActive(false);
			return;
		}
		this.GenderLabel.text = "Female";
		this.iconFemale.SetActive(true);
		this.iconMale.SetActive(false);
	}

	// Token: 0x040027AD RID: 10157
	private static UICharGender instance;

	// Token: 0x040027AE RID: 10158
	public UIButton CreateButton;

	// Token: 0x040027AF RID: 10159
	public UILabel GenderLabel;

	// Token: 0x040027B0 RID: 10160
	public GameObject iconMale;

	// Token: 0x040027B1 RID: 10161
	public GameObject iconFemale;

	// Token: 0x040027B2 RID: 10162
	public GameObject cameraGO;

	// Token: 0x040027B3 RID: 10163
	public Camera camMain;

	// Token: 0x040027B4 RID: 10164
	private PlayerCustomizeAssetController assetController;

	// Token: 0x040027B5 RID: 10165
	private EntityAsset curAsset;

	// Token: 0x040027B6 RID: 10166
	private GameObject playerGO;

	// Token: 0x040027B7 RID: 10167
	private Vector3 cameraPosition;

	// Token: 0x040027B8 RID: 10168
	private Vector3 cameraEuler;

	// Token: 0x040027B9 RID: 10169
	private bool hasCameraData;

	// Token: 0x040027BA RID: 10170
	private bool ShowHelmet;

	// Token: 0x040027BB RID: 10171
	private string currentGender;
}
