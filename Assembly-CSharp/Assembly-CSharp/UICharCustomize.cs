using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Assets.Scripts.Game;
using StatCurves;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

// Token: 0x0200064E RID: 1614
public class UICharCustomize : UIStackingWindow
{
	// Token: 0x060029D9 RID: 10713 RVA: 0x000F4454 File Offset: 0x000F2654
	public void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.ColorPickerButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnColorPickerButtonClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.SkinHighlightButton.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnSkinHighlightButtonClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.SkinShadowButton.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnSkinShadowButtonClicked));
		UIEventListener uieventListener4 = UIEventListener.Get(this.HelmetButton.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnHelmetButtonClicked));
		UIEventListener uieventListener5 = UIEventListener.Get(this.PurchaseButton.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnPurchaseButtonClicked));
		UIEventListener uieventListener6 = UIEventListener.Get(this.StyleLeftButton.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.OnStyleLeftButtonClicked));
		UIEventListener uieventListener7 = UIEventListener.Get(this.StyleRightButton.gameObject);
		uieventListener7.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener7.onClick, new UIEventListener.VoidDelegate(this.OnStyleRightButtonClicked));
		UIEventListener uieventListener8 = UIEventListener.Get(this.StyleResetButton.gameObject);
		uieventListener8.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener8.onClick, new UIEventListener.VoidDelegate(this.OnStyleResetButtonClicked));
		UIEventListener uieventListener9 = UIEventListener.Get(this.RandomizeButton.gameObject);
		uieventListener9.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener9.onClick, new UIEventListener.VoidDelegate(this.OnRandomizeButtonClicked));
		UIEventListener uieventListener10 = UIEventListener.Get(this.MatchButton.gameObject);
		uieventListener10.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener10.onClick, new UIEventListener.VoidDelegate(this.OnMatchHairButtonClicked));
		EventDelegate.Add(this.HexInput.onChange, new EventDelegate.Callback(this.OnHexInputChanged));
		EventDelegate.Add(this.ColorPicker.onChange, new EventDelegate.Callback(this.OnColorChanged));
	}

	// Token: 0x060029DA RID: 10714 RVA: 0x000F4688 File Offset: 0x000F2888
	public void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.ColorPickerButton.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnColorPickerButtonClicked));
		UIEventListener uieventListener2 = UIEventListener.Get(this.SkinHighlightButton.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnSkinHighlightButtonClicked));
		UIEventListener uieventListener3 = UIEventListener.Get(this.SkinShadowButton.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.OnSkinShadowButtonClicked));
		UIEventListener uieventListener4 = UIEventListener.Get(this.HelmetButton.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.OnHelmetButtonClicked));
		UIEventListener uieventListener5 = UIEventListener.Get(this.PurchaseButton.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnPurchaseButtonClicked));
		UIEventListener uieventListener6 = UIEventListener.Get(this.StyleLeftButton.gameObject);
		uieventListener6.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener6.onClick, new UIEventListener.VoidDelegate(this.OnStyleLeftButtonClicked));
		UIEventListener uieventListener7 = UIEventListener.Get(this.StyleRightButton.gameObject);
		uieventListener7.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener7.onClick, new UIEventListener.VoidDelegate(this.OnStyleRightButtonClicked));
		UIEventListener uieventListener8 = UIEventListener.Get(this.StyleResetButton.gameObject);
		uieventListener8.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener8.onClick, new UIEventListener.VoidDelegate(this.OnStyleResetButtonClicked));
		UIEventListener uieventListener9 = UIEventListener.Get(this.RandomizeButton.gameObject);
		uieventListener9.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener9.onClick, new UIEventListener.VoidDelegate(this.OnRandomizeButtonClicked));
		UIEventListener uieventListener10 = UIEventListener.Get(this.MatchButton.gameObject);
		uieventListener10.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener10.onClick, new UIEventListener.VoidDelegate(this.OnMatchHairButtonClicked));
		EventDelegate.Remove(this.HexInput.onChange, new EventDelegate.Callback(this.OnHexInputChanged));
		EventDelegate.Remove(this.ColorPicker.onChange, new EventDelegate.Callback(this.OnColorChanged));
	}

	// Token: 0x060029DB RID: 10715 RVA: 0x000F48BC File Offset: 0x000F2ABC
	public void OnHexInputChanged()
	{
		string text = this.HexInput.value.ToUpper();
		if (!Regex.IsMatch(text, "^[0-9A-F]{6}$"))
		{
			this.HexInput.label.color = Color.red;
			return;
		}
		if (CharCreate.Instance != null)
		{
			if (this.category == BarberCategory.Skin)
			{
				CharCreate.Instance.ZoomCamera(false);
			}
			else
			{
				CharCreate.Instance.ZoomCamera(true);
			}
		}
		this.HexInput.label.color = this.hexTextColor;
		Color c = StylesUtil.ParseColor(text);
		this.ColorPicker.Select(c, true);
	}

	// Token: 0x060029DC RID: 10716 RVA: 0x000F4958 File Offset: 0x000F2B58
	public static void Show()
	{
		if (UICharCustomize.Instance == null)
		{
			UIWindow.ClearWindows();
			UICharCustomize.Instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/BarberShop/Prefabs/BarberUI"), UIManager.Instance.transform).GetComponent<UICharCustomize>();
			UICharCustomize.Instance.Init();
		}
	}

	// Token: 0x060029DD RID: 10717 RVA: 0x000F49A4 File Offset: 0x000F2BA4
	private ComColor.ColorType GetSwatchColorType()
	{
		switch (this.category)
		{
		case BarberCategory.Hair:
		case BarberCategory.Braid:
		case BarberCategory.Mustache:
		case BarberCategory.Beard:
		case BarberCategory.Brows:
			return ComColor.ColorType.Hair;
		case BarberCategory.Skin:
			return ComColor.ColorType.Skin;
		case BarberCategory.Eyes:
			return ComColor.ColorType.Eye;
		case BarberCategory.Lips:
			return ComColor.ColorType.Lip;
		default:
			throw new NotImplementedException();
		}
	}

	// Token: 0x060029DE RID: 10718 RVA: 0x000F49F0 File Offset: 0x000F2BF0
	private void RefreshSwatches()
	{
		ValueTuple<Color, Color> currentColor = this.GetCurrentColor();
		string a = ColorUtility.ToHtmlStringRGB(currentColor.Item1);
		string a2 = ColorUtility.ToHtmlStringRGB(currentColor.Item2);
		ComColor.ColorType colorType = this.GetSwatchColorType();
		ComColor[] array = (from x in Colors.Map.Values
		where x.ColorTypeID == colorType
		select x).ToArray<ComColor>();
		if (this.GetSwatchColorType() == ComColor.ColorType.Hair)
		{
			array = (from x in Colors.Map.Values
			where x.ColorTypeID == colorType && x.ColorIndex == -1
			select x).ToArray<ComColor>();
		}
		else
		{
			array = (from x in Colors.Map.Values
			where x.ColorTypeID == colorType
			select x).ToArray<ComColor>();
		}
		int num = array.Count<ComColor>();
		for (int i = 0; i < this.SwatchPool.Count; i++)
		{
			UIBarberSwatch uibarberSwatch = this.SwatchPool[i];
			if (i < num)
			{
				ComColor comColor = array[i];
				uibarberSwatch.Init(array[i]);
				if (this.category == BarberCategory.Skin && a == comColor.HexValue1 && a2 == comColor.HexValue2)
				{
					uibarberSwatch.Select();
				}
				else if (a == comColor.HexValue1)
				{
					uibarberSwatch.Select();
				}
				uibarberSwatch.gameObject.SetActive(true);
			}
			else
			{
				uibarberSwatch.gameObject.SetActive(false);
			}
		}
	}

	// Token: 0x060029DF RID: 10719 RVA: 0x000F4B4C File Offset: 0x000F2D4C
	private void RefreshColorPickerPage(Color color)
	{
		this.TargetReticle.color = color;
		string text = ColorUtility.ToHtmlStringRGB(color).ToUpper();
		this.ColorHexLabel.text = text;
		this.HexInput.Set(text, false);
		this.HexInput.defaultText = text;
	}

	// Token: 0x060029E0 RID: 10720 RVA: 0x000F4B98 File Offset: 0x000F2D98
	private void RefreshColorPicker()
	{
		ValueTuple<Color, Color> currentColor = this.GetCurrentColor();
		Color color = (this.category == BarberCategory.Skin && this.isEditingSkinB) ? currentColor.Item2 : currentColor.Item1;
		this.RefreshColorPickerPage(color);
		this.ColorPicker.Select(color, false);
		this.SkinButtons.SetActive(this.category == BarberCategory.Skin);
		if (this.isEditingSkinB)
		{
			this.SkinButtonHighlight.SetAnchor(this.SkinShadowButton.gameObject);
			return;
		}
		this.SkinButtonHighlight.SetAnchor(this.SkinHighlightButton.gameObject);
	}

	// Token: 0x060029E1 RID: 10721 RVA: 0x000F4C2C File Offset: 0x000F2E2C
	private void OnColorPickerButtonClicked(GameObject go)
	{
		this.isShowingColorPicker = !this.isShowingColorPicker;
		this.ColorPickerPage.SetActive(this.isShowingColorPicker);
		this.SetCategory(this.category);
		this.SwatchesPage.SetActive(!this.isShowingColorPicker);
	}

	// Token: 0x060029E2 RID: 10722 RVA: 0x000F4C79 File Offset: 0x000F2E79
	public void SetCategory(BarberCategory category)
	{
		this.category = category;
		this.Refresh();
	}

	// Token: 0x060029E3 RID: 10723 RVA: 0x000F4C88 File Offset: 0x000F2E88
	private UIBarberButton GetBarberButton(BarberCategory category)
	{
		return this.CategoryButtons.Single((UIBarberButton x) => x.Category == category);
	}

	// Token: 0x060029E4 RID: 10724 RVA: 0x000F4CBC File Offset: 0x000F2EBC
	public void SetColor(Color color, Color? colorB = null)
	{
		if (!this.assetController.IsAssetLoadComplete)
		{
			return;
		}
		string text = ColorUtility.ToHtmlStringRGB(color);
		string text2 = "00FFFFFF";
		if (colorB != null)
		{
			text2 = ColorUtility.ToHtmlStringRGB(colorB.Value);
		}
		if (this.category == BarberCategory.Brows && text != this.curAsset.ColorHair)
		{
			this.isBrowsMatchingHair = false;
			this.MatchButtonCheckSprite.gameObject.SetActive(false);
		}
		if (this.category == BarberCategory.Lips && text != this.curAsset.ColorSkinB)
		{
			this.isLipsMatchingSkin = false;
			this.MatchButtonCheckSprite.gameObject.SetActive(false);
		}
		switch (this.category)
		{
		case BarberCategory.Hair:
		case BarberCategory.Braid:
		case BarberCategory.Mustache:
		case BarberCategory.Beard:
			this.curAsset.ColorHair = text;
			this.assetController.UpdateHairColor();
			if (this.isBrowsMatchingHair)
			{
				this.curAsset.ColorBrow = text;
				this.assetController.UpdateBrowColor();
			}
			break;
		case BarberCategory.Skin:
			this.curAsset.ColorSkinA = text;
			this.curAsset.ColorSkinB = text2;
			this.assetController.UpdateSkinColor();
			if (this.isLipsMatchingSkin)
			{
				this.curAsset.ColorLip = text2;
				this.assetController.UpdateLipColor();
			}
			break;
		case BarberCategory.Eyes:
			this.curAsset.ColorEye = text;
			this.assetController.UpdateEyeColor();
			break;
		case BarberCategory.Lips:
			this.curAsset.ColorLip = text;
			this.assetController.UpdateLipColor();
			break;
		case BarberCategory.Brows:
			this.curAsset.ColorBrow = text;
			this.assetController.UpdateBrowColor();
			break;
		}
		if (this.category == BarberCategory.Skin && this.isEditingSkinB)
		{
			this.RefreshColorPickerPage(colorB.Value);
		}
		else
		{
			this.RefreshColorPickerPage(color);
		}
		this.RefreshButtonColors();
	}

	// Token: 0x060029E5 RID: 10725 RVA: 0x000F4E8C File Offset: 0x000F308C
	public void OnColorChanged()
	{
		Color value = this.ColorPicker.value;
		this.SetColorForCategory(value);
		if (CharCreate.Instance != null)
		{
			if (this.category == BarberCategory.Skin)
			{
				CharCreate.Instance.ZoomCamera(false);
				return;
			}
			CharCreate.Instance.ZoomCamera(true);
		}
	}

	// Token: 0x060029E6 RID: 10726 RVA: 0x000F4EDC File Offset: 0x000F30DC
	private void SetColorForCategory(Color color)
	{
		if (this.category != BarberCategory.Skin)
		{
			this.SetColor(color, null);
			return;
		}
		if (this.isEditingSkinB)
		{
			this.SetColor(StylesUtil.ParseColor(this.curAsset.ColorSkinA), new Color?(color));
			return;
		}
		this.SetColor(color, new Color?(StylesUtil.ParseColor(this.curAsset.ColorSkinB)));
	}

	// Token: 0x060029E7 RID: 10727 RVA: 0x000F4F44 File Offset: 0x000F3144
	private void BuildSwatchPool()
	{
		int num = (from x in Colors.Map
		group x by x.Value.ColorTypeID into x
		orderby x.Count<KeyValuePair<int, ComColor>>() descending
		select x).First<IGrouping<ComColor.ColorType, KeyValuePair<int, ComColor>>>().Count<KeyValuePair<int, ComColor>>();
		this.SwatchPool.Add(this.SwatchTemplate);
		for (int i = 0; i < num - 1; i++)
		{
			UIBarberSwatch component = UnityEngine.Object.Instantiate<GameObject>(this.SwatchTemplate.gameObject, this.SwatchTemplate.transform.parent).GetComponent<UIBarberSwatch>();
			this.SwatchPool.Add(component);
		}
		this.SwatchesGrid.Reposition();
	}

	// Token: 0x060029E8 RID: 10728 RVA: 0x000F5008 File Offset: 0x000F3208
	public void ShowCharCustomize(GameObject playerGO, PlayerCustomizeAssetController controller, EntityAsset curAsset)
	{
		UICharCustomize.Instance = this;
		this.isCharCreate = true;
		this.playerGO = playerGO;
		this.assetController = controller;
		this.curAsset = curAsset;
		ComColor comColor = (from x in Colors.Map.Values
		where x.ColorTypeID == ComColor.ColorType.Skin
		select x).First<ComColor>();
		ComColor comColor2 = (from x in Colors.Map.Values
		where x.ColorTypeID == ComColor.ColorType.Hair
		select x).First<ComColor>();
		ComColor comColor3 = (from x in Colors.Map.Values
		where x.ColorTypeID == ComColor.ColorType.Eye
		select x).First<ComColor>();
		this.curAsset.ColorSkinA = comColor.HexValue1;
		this.curAsset.ColorSkinB = comColor.HexValue2;
		this.curAsset.ColorHair = comColor2.HexValue1;
		this.curAsset.ColorEye = comColor3.HexValue1;
		this.curAsset.ColorLip = comColor.HexValue2;
		this.curAsset.ColorBrow = comColor2.HexValue1;
		this.Init();
	}

	// Token: 0x060029E9 RID: 10729 RVA: 0x000F5140 File Offset: 0x000F3340
	protected override void Init()
	{
		base.Init();
		this.hexTextColor = this.HexInput.label.color;
		this.BuildSwatchPool();
		Player player = null;
		if (this.curAsset == null)
		{
			player = Entities.Instance.me;
			this.curAsset = new EntityAsset(player.baseAsset);
		}
		this.curAsset.equips.Remove(EquipItemSlot.Helm);
		if (this.playerGO == null)
		{
			this.playerGO = new GameObject("playerCustomize");
			this.playerGO.layer = Layers.CUTSCENE;
			this.playerGO.transform.parent = base.transform;
			this.playerGO.transform.SetPositionAndRotation(player.wrapper.transform.position, player.wrapper.transform.rotation);
			this.assetController = this.playerGO.AddComponent<PlayerCustomizeAssetController>();
			this.assetController.Init(this.curAsset, null);
			this.assetController.Load();
			this.assetController.AssetUpdated += this.AssetReady;
			Game.Instance.camController.ResetToFront();
			this.camMain = Camera.main;
			this.cameraGO.transform.SetPositionAndRotation(this.camMain.transform.position, this.camMain.transform.rotation);
			Bloom bloom = this.cameraGO.AddComponent<Bloom>();
			Bloom component = Game.Instance.cam.GetComponent<Bloom>();
			bloom.blurAndFlaresShader = component.blurAndFlaresShader;
			bloom.screenBlendShader = component.screenBlendShader;
			bloom.brightPassFilterShader = component.brightPassFilterShader;
			bloom.lensFlareShader = component.lensFlareShader;
			bloom.quality = component.quality;
			bloom.tweakMode = component.tweakMode;
			bloom.screenBlendMode = component.screenBlendMode;
			bloom.hdr = component.hdr;
			bloom.bloomIntensity = component.bloomIntensity;
			bloom.bloomBlurIterations = component.bloomBlurIterations;
			bloom.bloomThreshold = component.bloomThreshold;
			bloom.sepBlurSpread = component.sepBlurSpread;
			bloom.enabled = true;
			this.camMain.enabled = false;
			UIGame.Instance.Visible = false;
			Game.Instance.DisableControls();
			this.playerGO.AddComponent<DragRotateSlowDown>();
		}
		this.isBrowsMatchingHair = (this.curAsset.ColorHair == this.curAsset.ColorBrow);
		this.isLipsMatchingSkin = (this.curAsset.ColorLip == this.curAsset.ColorSkinB);
		this.SetCategory(BarberCategory.Skin);
	}

	// Token: 0x060029EA RID: 10730 RVA: 0x000F53D8 File Offset: 0x000F35D8
	private void RefreshButtonColors()
	{
		Color color = StylesUtil.ParseColor(this.curAsset.ColorHair);
		this.GetBarberButton(BarberCategory.Hair).SetButtonColor(color, null);
		Color color2 = StylesUtil.ParseColor(this.curAsset.ColorSkinA);
		Color value = StylesUtil.ParseColor(this.curAsset.ColorSkinB);
		this.GetBarberButton(BarberCategory.Skin).SetButtonColor(color2, new Color?(value));
		Color color3 = StylesUtil.ParseColor(this.curAsset.ColorEye);
		this.GetBarberButton(BarberCategory.Eyes).SetButtonColor(color3, null);
		Color color4 = StylesUtil.ParseColor(this.curAsset.ColorLip);
		this.GetBarberButton(BarberCategory.Lips).SetButtonColor(color4, null);
		Color color5 = StylesUtil.ParseColor(this.curAsset.ColorBrow);
		this.GetBarberButton(BarberCategory.Brows).SetButtonColor(color5, null);
	}

	// Token: 0x060029EB RID: 10731 RVA: 0x000F54C0 File Offset: 0x000F36C0
	private void AssetReady(GameObject go)
	{
		EntityAssetData component = go.GetComponent<EntityAssetData>();
		iTween.MoveTo(this.cameraGO, iTween.Hash(new object[]
		{
			"position",
			component.CameraSpot.position,
			"easetype",
			iTween.EaseType.easeOutSine,
			"time",
			1f
		}));
		iTween.RotateTo(this.cameraGO, iTween.Hash(new object[]
		{
			"rotation",
			component.CameraSpot.rotation.eulerAngles,
			"easetype",
			iTween.EaseType.easeOutSine,
			"time",
			1f
		}));
	}

	// Token: 0x060029EC RID: 10732 RVA: 0x000F558C File Offset: 0x000F378C
	private BaseStyle[] GetStyles(BarberCategory category)
	{
		IEnumerable<BaseStyle> values;
		switch (category)
		{
		case BarberCategory.Hair:
			values = StylesUtil.HairStyles.Values;
			goto IL_5C;
		case BarberCategory.Braid:
			values = StylesUtil.BraidStyles.Values;
			goto IL_5C;
		case BarberCategory.Mustache:
			values = StylesUtil.StacheStyles.Values;
			goto IL_5C;
		case BarberCategory.Beard:
			values = StylesUtil.BeardStyles.Values;
			goto IL_5C;
		}
		return null;
		IL_5C:
		if (this.isCharCreate)
		{
			return (from style in values
			where !style.HasRequirement()
			select style).ToArray<BaseStyle>();
		}
		return (from style in values
		where Session.MyPlayerData.IsStyleAvailable(style)
		select style).ToArray<BaseStyle>();
	}

	// Token: 0x060029ED RID: 10733 RVA: 0x000F5654 File Offset: 0x000F3854
	private BaseStyle _adjustStyleIndex(ref int styleID, int adjustment, bool isRefresh)
	{
		int currentStyleID = styleID;
		BaseStyle[] styles = this.GetStyles(this.category);
		BaseStyle baseStyle;
		if (isRefresh)
		{
			baseStyle = (from x in styles
			where x.ID == currentStyleID
			select x).Single<BaseStyle>();
		}
		else if (adjustment == 0)
		{
			int defaultStyleID = (this.category == BarberCategory.Hair) ? 14 : 0;
			baseStyle = (from x in styles
			where x.ID == defaultStyleID
			select x).Single<BaseStyle>();
		}
		else
		{
			BaseStyle value = (from x in styles
			where x.ID == currentStyleID
			select x).Single<BaseStyle>();
			int num = Array.IndexOf<BaseStyle>(styles, value);
			int num2 = styles.Length;
			int num3 = (num + num2 + adjustment) % num2;
			baseStyle = styles[num3];
		}
		styleID = baseStyle.ID;
		return baseStyle;
	}

	// Token: 0x060029EE RID: 10734 RVA: 0x000F5714 File Offset: 0x000F3914
	private void AdjustStyle(int adjustment, bool isRefresh = false)
	{
		BaseStyle style = null;
		switch (this.category)
		{
		case BarberCategory.Hair:
			style = this._adjustStyleIndex(ref this.curAsset.Hair, adjustment, isRefresh);
			if (!isRefresh)
			{
				this.assetController.UpdateHair();
			}
			break;
		case BarberCategory.Braid:
			style = this._adjustStyleIndex(ref this.curAsset.Braid, adjustment, isRefresh);
			if (!isRefresh)
			{
				this.assetController.UpdateBraid();
			}
			break;
		case BarberCategory.Mustache:
			style = this._adjustStyleIndex(ref this.curAsset.Stache, adjustment, isRefresh);
			if (!isRefresh)
			{
				this.assetController.UpdateStache();
			}
			break;
		case BarberCategory.Beard:
			style = this._adjustStyleIndex(ref this.curAsset.Beard, adjustment, isRefresh);
			if (!isRefresh)
			{
				this.assetController.UpdateBeard();
			}
			break;
		}
		this.RefreshStyle(style);
	}

	// Token: 0x060029EF RID: 10735 RVA: 0x000F57E8 File Offset: 0x000F39E8
	private ValueTuple<Color, Color> GetCurrentColor()
	{
		ValueTuple<Color, Color> result;
		switch (this.category)
		{
		case BarberCategory.Hair:
		case BarberCategory.Braid:
		case BarberCategory.Mustache:
		case BarberCategory.Beard:
			result = new ValueTuple<Color, Color>(StylesUtil.ParseColor(this.curAsset.ColorHair), Color.cyan);
			break;
		case BarberCategory.Skin:
			result = new ValueTuple<Color, Color>(StylesUtil.ParseColor(this.curAsset.ColorSkinA), StylesUtil.ParseColor(this.curAsset.ColorSkinB));
			break;
		case BarberCategory.Eyes:
			result = new ValueTuple<Color, Color>(StylesUtil.ParseColor(this.curAsset.ColorEye), Color.cyan);
			break;
		case BarberCategory.Lips:
			result = new ValueTuple<Color, Color>(StylesUtil.ParseColor(this.curAsset.ColorLip), Color.cyan);
			break;
		case BarberCategory.Brows:
			result = new ValueTuple<Color, Color>(StylesUtil.ParseColor(this.curAsset.ColorBrow), Color.cyan);
			break;
		default:
			throw new NotImplementedException();
		}
		return result;
	}

	// Token: 0x060029F0 RID: 10736 RVA: 0x000F58CD File Offset: 0x000F3ACD
	public void Refresh()
	{
		this.RefreshMatchButton();
		this.RefreshButtonColors();
		this.RefreshColorPicker();
		this.RefreshSwatches();
		this.AdjustStyle(0, true);
	}

	// Token: 0x060029F1 RID: 10737 RVA: 0x000F58F0 File Offset: 0x000F3AF0
	public void RefreshStyle(BaseStyle style)
	{
		this.CategoryLabel.text = this.category.ToString();
		bool flag = false;
		if (style != null)
		{
			if (!this.isCharCreate && !Session.MyPlayerData.IsStyleAvailable(style))
			{
				this.LockIcon.SetActive(true);
				flag = true;
				this.TitleLabel.text = string.Format("{0} Locked", style);
				this.RequirementsLabel.text = style.RequirementText;
			}
			else
			{
				this.LockIcon.SetActive(false);
			}
			this.StyleGroup.SetActive(true);
		}
		else
		{
			this.StyleGroup.SetActive(false);
		}
		HairStyle hairStyle = style as HairStyle;
		if (hairStyle != null)
		{
			if (this.curAsset.gender == "F")
			{
				this.StyleNumberLabel.text = hairStyle.FemaleHairDisplayName;
			}
			else
			{
				this.StyleNumberLabel.text = hairStyle.MaleHairDisplayName;
			}
		}
		else
		{
			BeardStyle beardStyle = style as BeardStyle;
			if (beardStyle != null)
			{
				this.StyleNumberLabel.text = beardStyle.BeardDisplayName;
			}
			else
			{
				StacheStyle stacheStyle = style as StacheStyle;
				if (stacheStyle != null)
				{
					this.StyleNumberLabel.text = stacheStyle.StacheDisplayName;
				}
				else
				{
					BraidStyle braidStyle = style as BraidStyle;
					if (braidStyle != null)
					{
						this.StyleNumberLabel.text = braidStyle.BraidDisplayName;
					}
				}
			}
		}
		Entities instance = Entities.Instance;
		bool flag2;
		if (instance == null)
		{
			flag2 = false;
		}
		else
		{
			Player me = instance.me;
			int? num = (me != null) ? new int?(me.AccessLevel) : null;
			int num2 = 100;
			flag2 = (num.GetValueOrDefault() >= num2 & num != null);
		}
		if (flag2 && style != null)
		{
			UILabel styleNumberLabel = this.StyleNumberLabel;
			styleNumberLabel.text += string.Format(" {0}", style.ID);
		}
		this.LockedPanel.SetActive(flag);
		this.CreateButton.isEnabled = !flag;
		foreach (UIBarberButton uibarberButton in this.CategoryButtons)
		{
			uibarberButton.Highlight.gameObject.SetActive(uibarberButton.Category == this.category);
		}
	}

	// Token: 0x060029F2 RID: 10738 RVA: 0x000F5B24 File Offset: 0x000F3D24
	protected override void Destroy()
	{
		this.assetController.AssetUpdated -= this.AssetReady;
		if (UIGame.Instance != null)
		{
			UIGame.Instance.Visible = true;
		}
		Game instance = Game.Instance;
		if (instance != null)
		{
			instance.EnableControls();
		}
		if (this.camMain != null)
		{
			this.camMain.enabled = true;
		}
		base.Destroy();
	}

	// Token: 0x060029F3 RID: 10739 RVA: 0x000F5B90 File Offset: 0x000F3D90
	public void OnStyleLeftButtonClicked(GameObject go)
	{
		if (!this.assetController.IsAssetLoadComplete)
		{
			return;
		}
		if (CharCreate.Instance != null)
		{
			CharCreate.Instance.ZoomCamera(true);
		}
		this.AdjustStyle(-1, false);
	}

	// Token: 0x060029F4 RID: 10740 RVA: 0x000F5BC0 File Offset: 0x000F3DC0
	public void OnStyleRightButtonClicked(GameObject go)
	{
		if (!this.assetController.IsAssetLoadComplete)
		{
			return;
		}
		if (CharCreate.Instance != null)
		{
			CharCreate.Instance.ZoomCamera(true);
		}
		this.AdjustStyle(1, false);
	}

	// Token: 0x060029F5 RID: 10741 RVA: 0x000F5BF0 File Offset: 0x000F3DF0
	public void OnStyleResetButtonClicked(GameObject go)
	{
		if (CharCreate.Instance != null)
		{
			CharCreate.Instance.ZoomCamera(true);
		}
		this.AdjustStyle(0, false);
	}

	// Token: 0x060029F6 RID: 10742 RVA: 0x000F5C14 File Offset: 0x000F3E14
	public void OnPurchaseButtonClicked(GameObject go)
	{
		if (Session.MyPlayerData.Gold < 500)
		{
			Notification.ShowText("Insufficient gold", 3f);
			return;
		}
		RequestCustomize requestCustomize = new RequestCustomize();
		requestCustomize.HairColor = this.curAsset.ColorHair;
		requestCustomize.SkinColorA = this.curAsset.ColorSkinA;
		requestCustomize.SkinColorB = this.curAsset.ColorSkinB;
		requestCustomize.EyeColor = this.curAsset.ColorEye;
		requestCustomize.LipColor = this.curAsset.ColorLip;
		requestCustomize.BrowColor = this.curAsset.ColorBrow;
		requestCustomize.hair = this.curAsset.Hair;
		requestCustomize.braid = this.curAsset.Braid;
		requestCustomize.stache = this.curAsset.Stache;
		requestCustomize.beard = this.curAsset.Beard;
		Game.Instance.aec.sendRequest(requestCustomize);
		this.Destroy();
	}

	// Token: 0x060029F7 RID: 10743 RVA: 0x000F5D08 File Offset: 0x000F3F08
	public void OnHelmetButtonClicked(GameObject go)
	{
		if (!this.assetController.IsAssetLoadComplete)
		{
			return;
		}
		this.ShowHelmet = !this.ShowHelmet;
		EntityAsset entityAsset = new EntityAsset(Entities.Instance.me.baseAsset);
		entityAsset.ColorHair = this.curAsset.ColorHair;
		entityAsset.ColorSkinA = this.curAsset.ColorSkinA;
		entityAsset.ColorSkinB = this.curAsset.ColorSkinB;
		entityAsset.ColorEye = this.curAsset.ColorEye;
		entityAsset.ColorLip = this.curAsset.ColorLip;
		entityAsset.ColorBrow = this.curAsset.ColorBrow;
		entityAsset.Braid = this.curAsset.Braid;
		entityAsset.Hair = this.curAsset.Hair;
		entityAsset.Stache = this.curAsset.Stache;
		entityAsset.Beard = this.curAsset.Beard;
		if (!this.ShowHelmet)
		{
			entityAsset.equips.Remove(EquipItemSlot.Helm);
		}
		this.curAsset = entityAsset;
		this.assetController.Init(this.curAsset, null);
		this.assetController.Load();
	}

	// Token: 0x060029F8 RID: 10744 RVA: 0x000F5E2B File Offset: 0x000F402B
	public void OnSkinHighlightButtonClicked(GameObject go)
	{
		this.isEditingSkinB = false;
		this.RefreshColorPicker();
	}

	// Token: 0x060029F9 RID: 10745 RVA: 0x000F5E3A File Offset: 0x000F403A
	public void OnSkinShadowButtonClicked(GameObject go)
	{
		this.isEditingSkinB = true;
		this.RefreshColorPicker();
	}

	// Token: 0x060029FA RID: 10746 RVA: 0x000F5E4C File Offset: 0x000F404C
	private EntityAsset randomizeAsset(EntityAsset asset)
	{
		BaseStyle[] styles = this.GetStyles(BarberCategory.Hair);
		BaseStyle[] styles2 = this.GetStyles(BarberCategory.Beard);
		BaseStyle[] styles3 = this.GetStyles(BarberCategory.Mustache);
		BaseStyle[] styles4 = this.GetStyles(BarberCategory.Braid);
		if (asset.gender == "M")
		{
			asset.Beard = styles2[(UnityEngine.Random.Range(0f, 3f) > 2f) ? UnityEngine.Random.Range(0, styles2.Length - 1) : 0].ID;
			asset.Stache = styles3[(UnityEngine.Random.Range(0f, 3f) > 2f) ? UnityEngine.Random.Range(0, styles3.Length - 1) : 0].ID;
			asset.Braid = 0;
		}
		else
		{
			asset.Braid = styles4[(UnityEngine.Random.Range(0f, 3f) > 2f) ? UnityEngine.Random.Range(0, styles4.Length - 1) : 0].ID;
			asset.Beard = 0;
			asset.Stache = 0;
		}
		asset.Hair = styles[UnityEngine.Random.Range(0, styles.Length - 1)].ID;
		ComColor[] array = (from x in Colors.Map.Values
		where x.ColorTypeID == ComColor.ColorType.Skin
		select x).ToArray<ComColor>();
		ComColor[] array2 = (from x in Colors.Map.Values
		where x.ColorTypeID == ComColor.ColorType.Hair
		select x).ToArray<ComColor>();
		ComColor[] array3 = (from x in Colors.Map.Values
		where x.ColorTypeID == ComColor.ColorType.Eye
		select x).ToArray<ComColor>();
		ComColor[] array4 = (from x in Colors.Map.Values
		where x.ColorTypeID == ComColor.ColorType.Lip
		select x).ToArray<ComColor>();
		ComColor comColor = array[UnityEngine.Random.Range(0, array.Length - 1)];
		this.curAsset.ColorSkinA = comColor.HexValue1;
		this.curAsset.ColorSkinB = comColor.HexValue2;
		this.curAsset.ColorHair = array2[UnityEngine.Random.Range(0, array2.Length - 1)].HexValue1;
		if (this.curAsset.gender == "F")
		{
			this.curAsset.ColorLip = array4[UnityEngine.Random.Range(0, array4.Length - 1)].HexValue1;
		}
		else
		{
			this.curAsset.ColorLip = this.curAsset.ColorSkinB;
		}
		this.curAsset.ColorEye = array3[UnityEngine.Random.Range(0, array3.Length - 1)].HexValue1;
		this.curAsset.ColorBrow = this.curAsset.ColorHair;
		this.isBrowsMatchingHair = true;
		return asset;
	}

	// Token: 0x060029FB RID: 10747 RVA: 0x000F6100 File Offset: 0x000F4300
	public void OnRandomizeButtonClicked(GameObject go)
	{
		if (!this.assetController.IsAssetLoadComplete)
		{
			return;
		}
		this.curAsset = this.randomizeAsset(this.curAsset);
		this.Refresh();
		this.assetController.UpdateAll();
	}

	// Token: 0x060029FC RID: 10748 RVA: 0x000F6134 File Offset: 0x000F4334
	private void RefreshMatchButton()
	{
		this.MatchButton.gameObject.SetActive(this.category == BarberCategory.Brows || this.category == BarberCategory.Lips);
		if (this.category == BarberCategory.Brows)
		{
			this.MatchButtonCheckSprite.gameObject.SetActive(this.isBrowsMatchingHair);
			this.MatchButtonLabel.text = "Match Hair";
			return;
		}
		if (this.category == BarberCategory.Lips)
		{
			this.MatchButtonCheckSprite.gameObject.SetActive(this.isLipsMatchingSkin);
			this.MatchButtonLabel.text = "Match Skin";
		}
	}

	// Token: 0x060029FD RID: 10749 RVA: 0x000F61C8 File Offset: 0x000F43C8
	public void OnMatchHairButtonClicked(GameObject go)
	{
		if (!this.assetController.IsAssetLoadComplete)
		{
			return;
		}
		if (this.category == BarberCategory.Brows)
		{
			if (this.isBrowsMatchingHair)
			{
				this.isBrowsMatchingHair = false;
			}
			else
			{
				this.isBrowsMatchingHair = true;
				this.SetColor(StylesUtil.ParseColor(this.curAsset.ColorHair), null);
			}
		}
		else if (this.category == BarberCategory.Lips)
		{
			if (this.isLipsMatchingSkin)
			{
				this.isLipsMatchingSkin = false;
			}
			else
			{
				this.isLipsMatchingSkin = true;
				this.SetColor(StylesUtil.ParseColor(this.curAsset.ColorSkinB), null);
			}
		}
		this.Refresh();
	}

	// Token: 0x0400277D RID: 10109
	public List<UIBarberButton> CategoryButtons = new List<UIBarberButton>();

	// Token: 0x0400277E RID: 10110
	public UIButton CreateButton;

	// Token: 0x0400277F RID: 10111
	public GameObject LockedPanel;

	// Token: 0x04002780 RID: 10112
	public UILabel TitleLabel;

	// Token: 0x04002781 RID: 10113
	public UILabel RequirementsLabel;

	// Token: 0x04002782 RID: 10114
	public UILabel CategoryLabel;

	// Token: 0x04002783 RID: 10115
	public UILabel StyleNumberLabel;

	// Token: 0x04002784 RID: 10116
	public UIColorPickerHSV ColorPicker;

	// Token: 0x04002785 RID: 10117
	public UILabel ColorHexLabel;

	// Token: 0x04002786 RID: 10118
	public UISprite TargetReticle;

	// Token: 0x04002787 RID: 10119
	public UIBarberSwatch SwatchTemplate;

	// Token: 0x04002788 RID: 10120
	public List<UIBarberSwatch> SwatchPool;

	// Token: 0x04002789 RID: 10121
	public GameObject LockIcon;

	// Token: 0x0400278A RID: 10122
	public PlayerCustomizeAssetController assetController;

	// Token: 0x0400278B RID: 10123
	private EntityAsset curAsset;

	// Token: 0x0400278C RID: 10124
	private GameObject playerGO;

	// Token: 0x0400278D RID: 10125
	public static UICharCustomize Instance;

	// Token: 0x0400278E RID: 10126
	public GameObject cameraGO;

	// Token: 0x0400278F RID: 10127
	public Camera camMain;

	// Token: 0x04002790 RID: 10128
	public GameObject ColorPickerPage;

	// Token: 0x04002791 RID: 10129
	public GameObject SwatchesPage;

	// Token: 0x04002792 RID: 10130
	public GameObject SkinButtons;

	// Token: 0x04002793 RID: 10131
	public UITexture SkinButtonHighlight;

	// Token: 0x04002794 RID: 10132
	public GameObject StyleGroup;

	// Token: 0x04002795 RID: 10133
	public UIButton SkinHighlightButton;

	// Token: 0x04002796 RID: 10134
	public UIButton SkinShadowButton;

	// Token: 0x04002797 RID: 10135
	public UIButton ColorPickerButton;

	// Token: 0x04002798 RID: 10136
	public UIButton HelmetButton;

	// Token: 0x04002799 RID: 10137
	public UIButton PurchaseButton;

	// Token: 0x0400279A RID: 10138
	public UIButton StyleLeftButton;

	// Token: 0x0400279B RID: 10139
	public UIButton StyleRightButton;

	// Token: 0x0400279C RID: 10140
	public UIButton StyleResetButton;

	// Token: 0x0400279D RID: 10141
	public UIButton RandomizeButton;

	// Token: 0x0400279E RID: 10142
	public UIGrid SwatchesGrid;

	// Token: 0x0400279F RID: 10143
	public UIInput HexInput;

	// Token: 0x040027A0 RID: 10144
	public UIButton MatchButton;

	// Token: 0x040027A1 RID: 10145
	public UISprite MatchButtonCheckSprite;

	// Token: 0x040027A2 RID: 10146
	public UILabel MatchButtonLabel;

	// Token: 0x040027A3 RID: 10147
	private bool ShowHelmet;

	// Token: 0x040027A4 RID: 10148
	private BarberCategory category;

	// Token: 0x040027A5 RID: 10149
	private bool ignoreColorPickerValueChange;

	// Token: 0x040027A6 RID: 10150
	private bool isEditingSkinB;

	// Token: 0x040027A7 RID: 10151
	private bool isShowingColorPicker;

	// Token: 0x040027A8 RID: 10152
	private bool isCharCreate;

	// Token: 0x040027A9 RID: 10153
	private bool isBrowsMatchingHair;

	// Token: 0x040027AA RID: 10154
	private bool isLipsMatchingSkin;

	// Token: 0x040027AB RID: 10155
	private Color hexTextColor;

	// Token: 0x040027AC RID: 10156
	private bool isAssetReady;
}
