using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x02000679 RID: 1657
public class UIHouseItemList : UIMenuWindow
{
	// Token: 0x170004B3 RID: 1203
	// (get) Token: 0x06002CBC RID: 11452 RVA: 0x0011BEB5 File Offset: 0x0011A0B5
	public static bool IsOpenAndDisabled
	{
		get
		{
			return UIHouseItemList.instance != null && !UIHouseItemList.instance.gameObject.activeSelf;
		}
	}

	// Token: 0x06002CBD RID: 11453 RVA: 0x0011BED8 File Offset: 0x0011A0D8
	private void enable()
	{
		base.gameObject.SetActive(true);
		base.StartCoroutine(this.CullObjects());
	}

	// Token: 0x06002CBE RID: 11454 RVA: 0x0011BEF3 File Offset: 0x0011A0F3
	public static void Enable()
	{
		if (UIHouseItemList.instance != null)
		{
			UIHouseItemList.instance.enable();
		}
	}

	// Token: 0x06002CBF RID: 11455 RVA: 0x0011BF0C File Offset: 0x0011A10C
	public static void Show(List<InventoryItem> buildInventory, bool isHouseInventory)
	{
		if (UIHouseItemList.instance == null)
		{
			UIHouseItemList.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/Housing/HouseItemListUI"), UIManager.Instance.transform).GetComponent<UIHouseItemList>();
			UIHouseItemList.instance.buildInventory = buildInventory;
			UIHouseItemList.instance.isHouseInventory = isHouseInventory;
			UIHouseItemList.instance.Init();
		}
	}

	// Token: 0x06002CC0 RID: 11456 RVA: 0x0011BF69 File Offset: 0x0011A169
	public bool IsHouseInventory()
	{
		return this.isHouseInventory;
	}

	// Token: 0x06002CC1 RID: 11457 RVA: 0x0011BF71 File Offset: 0x0011A171
	public void LateUpdate()
	{
		this.Update3DObjectCameraPosition();
	}

	// Token: 0x06002CC2 RID: 11458 RVA: 0x0011BF7C File Offset: 0x0011A17C
	public void Update3DObjectCameraPosition()
	{
		Vector3 a = -((this.scrollTopLeft.position - this.topLeft.position) * this.ObjectScale) + this.UIStage.position;
		this.ObjectCamera.position = a + this.cameraOffset;
	}

	// Token: 0x06002CC3 RID: 11459 RVA: 0x0011BFDC File Offset: 0x0011A1DC
	private Vector3 calculatedObjectPosition(int wrapperIndex)
	{
		return this.UIStage.transform.position + ((float)(wrapperIndex / 2) * Vector3.down + Vector3.right * (float)(wrapperIndex % 2)) * this.panelHeight;
	}

	// Token: 0x06002CC4 RID: 11460 RVA: 0x0011C02C File Offset: 0x0011A22C
	private Vector3 calculatedUIPosition(int wrapperIndex)
	{
		return this.UIStage.transform.position + ((float)(wrapperIndex / 2) * Vector3.down + Vector3.right * (float)(wrapperIndex % 2)) * this.panelHeight / this.ObjectScale;
	}

	// Token: 0x06002CC5 RID: 11461 RVA: 0x0011C085 File Offset: 0x0011A285
	private void Update()
	{
	}

	// Token: 0x06002CC6 RID: 11462 RVA: 0x0011C088 File Offset: 0x0011A288
	private int GetIndex()
	{
		Vector3 vector = UICamera.lastWorldPosition - this.scrollTopLeft.position;
		int num = -(int)(vector.y * this.ObjectScale / this.panelHeight);
		int num2 = (int)(vector.x * this.ObjectScale / this.panelHeight);
		return num * 2 + num2;
	}

	// Token: 0x06002CC7 RID: 11463 RVA: 0x0011C0DC File Offset: 0x0011A2DC
	private void OnClick(GameObject go)
	{
		int index = this.GetIndex();
		if (index < 0 || index >= this.wrappers.Count)
		{
			return;
		}
		float yOffset = 0f;
		this.detail.Show(this.wrappers[index].uiHouseItem, yOffset, this);
	}

	// Token: 0x06002CC8 RID: 11464 RVA: 0x0011C127 File Offset: 0x0011A327
	private void OnPress(GameObject go, bool isPressed)
	{
		this.scrollView.Press(isPressed);
		if (!isPressed)
		{
			this.isScrolling = false;
			this.isDragging = false;
		}
	}

	// Token: 0x06002CC9 RID: 11465 RVA: 0x0011C146 File Offset: 0x0011A346
	private void OnScroll(GameObject go, float scrollAmount)
	{
		this.scrollView.Scroll(scrollAmount);
	}

	// Token: 0x06002CCA RID: 11466 RVA: 0x0011C154 File Offset: 0x0011A354
	private void OnDrag(GameObject go, Vector2 delta)
	{
		if (this.isDragging)
		{
			if (this.isScrolling)
			{
				this.scrollView.Drag();
				return;
			}
		}
		else
		{
			if (HousingManager.Instance.houseInstance == null)
			{
				return;
			}
			if (Vector3.Angle(Vector3.left, delta.normalized) < 45f && this.isHouseInventory)
			{
				this.isScrolling = false;
				int index = this.GetIndex();
				if (index < 0 || index >= this.wrappers.Count)
				{
					return;
				}
				InventoryItem iItem = this.wrappers[index].iItem;
				int num;
				if (HousingManager.Instance.houseInstance != null && HousingManager.Instance.houseInstance.BuildData.HouseItemCounts.TryGetValue(iItem.ID, out num) && num >= iItem.Qty)
				{
					this.isDragging = true;
					return;
				}
				if (!HousingManager.Instance.houseInstance.IsEditing)
				{
					HousingManager.Instance.HandleEditModeChanged(true);
				}
				if (iItem != null)
				{
					HousingManager.Instance.houseInstance.RequestStopPlacing();
					HousingManager.Instance.houseInstance.RequestAddStartPlacing(iItem.ID, true);
				}
			}
			else
			{
				this.isScrolling = true;
			}
			this.isDragging = true;
		}
	}

	// Token: 0x06002CCB RID: 11467 RVA: 0x0011C28B File Offset: 0x0011A48B
	private void OnDragStart(GameObject go)
	{
	}

	// Token: 0x06002CCC RID: 11468 RVA: 0x0011C28D File Offset: 0x0011A48D
	private void OnDragEnd(GameObject go)
	{
		this.isDragging = false;
		this.isScrolling = false;
	}

	// Token: 0x06002CCD RID: 11469 RVA: 0x0011C29D File Offset: 0x0011A49D
	private IEnumerator CullObjects()
	{
		for (;;)
		{
			for (int i = 0; i < this.wrappers.Count; i++)
			{
				if (this.InstantiationBounds.bounds.Contains(this.calculatedObjectPosition(i)))
				{
					if (!this.wrappers[i].isInitialized)
					{
						this.wrappers[i].Show(this.calculatedObjectPosition(i));
					}
					this.wrappers[i].Enable();
				}
				else
				{
					this.wrappers[i].Disable();
				}
			}
			base.gameObject.SetActive(true);
			yield return null;
		}
		yield break;
	}

	// Token: 0x06002CCE RID: 11470 RVA: 0x0011C2AC File Offset: 0x0011A4AC
	public void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnMain.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnMain.gameObject);
		uieventListener2.onDragStart = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onDragStart, new UIEventListener.VoidDelegate(this.OnDragStart));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnMain.gameObject);
		uieventListener3.onDrag = (UIEventListener.VectorDelegate)Delegate.Combine(uieventListener3.onDrag, new UIEventListener.VectorDelegate(this.OnDrag));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnMain.gameObject);
		uieventListener4.onDragEnd = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onDragEnd, new UIEventListener.VoidDelegate(this.OnDragEnd));
		UIEventListener uieventListener5 = UIEventListener.Get(this.btnMain.gameObject);
		uieventListener5.onPress = (UIEventListener.BoolDelegate)Delegate.Combine(uieventListener5.onPress, new UIEventListener.BoolDelegate(this.OnPress));
		UIEventListener uieventListener6 = UIEventListener.Get(this.btnMain.gameObject);
		uieventListener6.onScroll = (UIEventListener.FloatDelegate)Delegate.Combine(uieventListener6.onScroll, new UIEventListener.FloatDelegate(this.OnScroll));
		UIEventListener uieventListener7 = UIEventListener.Get(this.SearchClear.gameObject);
		uieventListener7.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener7.onClick, new UIEventListener.VoidDelegate(this.OnSearchClearClicked));
		EventDelegate.Add(this.SearchInput.onChange, new EventDelegate.Callback(this.OnSearchChanged));
		UIInventoryTabs uiinventoryTabs = this.tabs;
		uiinventoryTabs.onFilterButtonClicked = (Action<UIInventory.FilterType, UIInventory.SortType, UIInventory.FilterType>)Delegate.Combine(uiinventoryTabs.onFilterButtonClicked, new Action<UIInventory.FilterType, UIInventory.SortType, UIInventory.FilterType>(this.OnFilterButtonClicked));
		UIInventoryTabs uiinventoryTabs2 = this.tabs;
		uiinventoryTabs2.onSortButtonClicked = (Action<UIInventory.SortType>)Delegate.Combine(uiinventoryTabs2.onSortButtonClicked, new Action<UIInventory.SortType>(this.OnSortButtonClicked));
		HousingManager.Instance.OnHouseInventoryItemAdd += this.onHouseInventoryItemAdd;
		HousingManager.Instance.OnHouseInventoryItemUpdate += this.onHouseInventoryItemUpdate;
		HousingManager.Instance.OnHouseInventoryItemRemove += this.onHouseInventoryItemRemove;
	}

	// Token: 0x06002CCF RID: 11471 RVA: 0x0011C4BD File Offset: 0x0011A6BD
	private void onHouseInventoryItemAdd(int houseID, InventoryItem iItem)
	{
		this.refresh();
	}

	// Token: 0x06002CD0 RID: 11472 RVA: 0x0011C4C5 File Offset: 0x0011A6C5
	private void onHouseInventoryItemUpdate(int houseID, long charItemID, int quantity)
	{
		this.refresh();
	}

	// Token: 0x06002CD1 RID: 11473 RVA: 0x0011C4CD File Offset: 0x0011A6CD
	private void onHouseInventoryItemRemove(int houseID, long charItemID)
	{
		this.refresh();
	}

	// Token: 0x06002CD2 RID: 11474 RVA: 0x0011C4D8 File Offset: 0x0011A6D8
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnMain.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnMain.gameObject);
		uieventListener2.onDragStart = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onDragStart, new UIEventListener.VoidDelegate(this.OnDragStart));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnMain.gameObject);
		uieventListener3.onDrag = (UIEventListener.VectorDelegate)Delegate.Remove(uieventListener3.onDrag, new UIEventListener.VectorDelegate(this.OnDrag));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnMain.gameObject);
		uieventListener4.onDragEnd = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onDragEnd, new UIEventListener.VoidDelegate(this.OnDragEnd));
		UIEventListener uieventListener5 = UIEventListener.Get(this.btnMain.gameObject);
		uieventListener5.onPress = (UIEventListener.BoolDelegate)Delegate.Remove(uieventListener5.onPress, new UIEventListener.BoolDelegate(this.OnPress));
		UIEventListener uieventListener6 = UIEventListener.Get(this.btnMain.gameObject);
		uieventListener6.onScroll = (UIEventListener.FloatDelegate)Delegate.Remove(uieventListener6.onScroll, new UIEventListener.FloatDelegate(this.OnScroll));
		UIEventListener uieventListener7 = UIEventListener.Get(this.SearchClear.gameObject);
		uieventListener7.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener7.onClick, new UIEventListener.VoidDelegate(this.OnSearchClearClicked));
		EventDelegate.Remove(this.SearchInput.onChange, new EventDelegate.Callback(this.OnSearchChanged));
		UIInventoryTabs uiinventoryTabs = this.tabs;
		uiinventoryTabs.onFilterButtonClicked = (Action<UIInventory.FilterType, UIInventory.SortType, UIInventory.FilterType>)Delegate.Remove(uiinventoryTabs.onFilterButtonClicked, new Action<UIInventory.FilterType, UIInventory.SortType, UIInventory.FilterType>(this.OnFilterButtonClicked));
		UIInventoryTabs uiinventoryTabs2 = this.tabs;
		uiinventoryTabs2.onSortButtonClicked = (Action<UIInventory.SortType>)Delegate.Remove(uiinventoryTabs2.onSortButtonClicked, new Action<UIInventory.SortType>(this.OnSortButtonClicked));
		HousingManager.Instance.OnHouseInventoryItemAdd -= this.onHouseInventoryItemAdd;
		HousingManager.Instance.OnHouseInventoryItemUpdate -= this.onHouseInventoryItemUpdate;
		HousingManager.Instance.OnHouseInventoryItemRemove -= this.onHouseInventoryItemRemove;
	}

	// Token: 0x06002CD3 RID: 11475 RVA: 0x0011C6E9 File Offset: 0x0011A8E9
	private void OnSearchClearClicked(GameObject go)
	{
		this.search = null;
		this.SearchInput.value = "";
		this.refresh();
	}

	// Token: 0x06002CD4 RID: 11476 RVA: 0x0011C708 File Offset: 0x0011A908
	private void OnSearchChanged()
	{
		this.search = this.SearchInput.value.ToLower();
		this.refresh();
	}

	// Token: 0x06002CD5 RID: 11477 RVA: 0x0011C726 File Offset: 0x0011A926
	private void addTagsToCategory(string displayName, UIInventory.FilterType category, IEnumerable<string> tags)
	{
		this.CategoryTagMap.Add(category, tags.ToList<string>());
		this.filterLabels.Add(category, displayName);
	}

	// Token: 0x06002CD6 RID: 11478 RVA: 0x0011C748 File Offset: 0x0011A948
	private bool IsInSearch(InventoryItem item)
	{
		if (this.search == null)
		{
			return true;
		}
		this.search = this.search.Trim();
		return this.search == string.Empty || item.Name.ToLower().Contains(this.search);
	}

	// Token: 0x06002CD7 RID: 11479 RVA: 0x0011C79C File Offset: 0x0011A99C
	protected override void Init()
	{
		base.Init();
		this.filterLabels = new Dictionary<UIInventory.FilterType, string>();
		this.CategoryTagMap = new Dictionary<UIInventory.FilterType, List<string>>();
		this.filterLabels.Add(UIInventory.FilterType.All, "House Items");
		this.addTagsToCategory("Furniture", UIInventory.FilterType.Furniture, new List<string>
		{
			"furniture",
			"chair",
			"bed",
			"table"
		});
		this.addTagsToCategory("Structural", UIInventory.FilterType.Structure, new List<string>
		{
			"structure",
			"structural",
			"column",
			"wall"
		});
		this.addTagsToCategory("Wall Decor", UIInventory.FilterType.WallDecor, new List<string>
		{
			"walldecor",
			"poster",
			"painting"
		});
		this.addTagsToCategory("Lighting", UIInventory.FilterType.Lighting, new List<string>
		{
			"lighting",
			"candle",
			"fire"
		});
		this.addTagsToCategory("FLoor Decor", UIInventory.FilterType.FloorDecor, new List<string>
		{
			"floordecor",
			"rug",
			"carpet"
		});
		this.addTagsToCategory("Statues", UIInventory.FilterType.Statue, new List<string>
		{
			"statue"
		});
		this.addTagsToCategory("Plants", UIInventory.FilterType.Plants, new List<string>
		{
			"plants",
			"outdoordecour"
		});
		this.addTagsToCategory("Miscellaneous", UIInventory.FilterType.Miscellaneous, new List<string>
		{
			"misc",
			"miscellaneous"
		});
		this.cameraOffset = (this.bottomRight.position - this.topLeft.position) * this.ObjectScale / 2f;
		this.Viewport.sourceCamera = UIManager.Instance.uiCamera;
		this.HouseItemTemplate.gameObject.SetActive(false);
		this.panelHeight = NGUIMath.CalculateAbsoluteWidgetBounds(UnityEngine.Object.Instantiate<UIHouseItem>(this.HouseItemTemplate, this.UIStage.transform).transform).extents.y * 2f;
		this.assetLoader = new AssetLoader<GameObject>();
		this.refresh();
		this.enable();
	}

	// Token: 0x06002CD8 RID: 11480 RVA: 0x0011CA04 File Offset: 0x0011AC04
	private void OnFilterButtonClicked(UIInventory.FilterType filterType, UIInventory.SortType sortType, UIInventory.FilterType prevFilterType)
	{
		this.currentFilterType = filterType;
		this.refresh();
	}

	// Token: 0x06002CD9 RID: 11481 RVA: 0x0011CA13 File Offset: 0x0011AC13
	private void OnSortButtonClicked(UIInventory.SortType sortType)
	{
		this.currentSortType = sortType;
		this.refresh();
	}

	// Token: 0x06002CDA RID: 11482 RVA: 0x0011CA24 File Offset: 0x0011AC24
	public void refresh()
	{
		this.titleLabel.text = this.filterLabels[this.currentFilterType];
		this.UIStage.DestroyChildren();
		this.wrappers.Clear();
		this.scrollView.InvalidateBounds();
		IEnumerable<InventoryItem> enumerable = from x in this.buildInventory
		where this.IsInSearch(x)
		select x;
		this.tabs.Init(enumerable.ToList<InventoryItem>(), null);
		this.currentFilterType = this.tabs.CurrentCategory;
		this.currentSortType = this.tabs.SortType;
		foreach (InventoryItem inventoryItem in UIInventory.GetSortedItems(this.currentSortType, enumerable))
		{
			if (this.currentFilterType == UIInventory.FilterType.All)
			{
				UIHouseItemList.UIHouseItemWrapper uihouseItemWrapper = new GameObject("Wrapper").AddComponent<UIHouseItemList.UIHouseItemWrapper>();
				uihouseItemWrapper.Init(inventoryItem, this.HouseItemTemplate, this.assetLoader, this.UIStage);
				this.wrappers.Add(uihouseItemWrapper);
			}
			else if (!string.IsNullOrEmpty(inventoryItem.Tags))
			{
				string[] first = inventoryItem.Tags.ToLower().Split(',', StringSplitOptions.None);
				List<string> second;
				if (this.CategoryTagMap.TryGetValue(this.currentFilterType, out second) && first.Intersect(second).Any<string>())
				{
					UIHouseItemList.UIHouseItemWrapper uihouseItemWrapper2 = new GameObject("Wrapper").AddComponent<UIHouseItemList.UIHouseItemWrapper>();
					uihouseItemWrapper2.Init(inventoryItem, this.HouseItemTemplate, this.assetLoader, this.UIStage);
					this.wrappers.Add(uihouseItemWrapper2);
				}
			}
		}
		this.scrollBottom.position = this.calculatedUIPosition(this.wrappers.Count + 1) - this.UIStage.position + this.topLeft.position;
		this.stretchContainer.UpdateAnchors();
		this.scrollView.ResetPosition();
	}

	// Token: 0x06002CDB RID: 11483 RVA: 0x0011CC14 File Offset: 0x0011AE14
	private void OnDestroy()
	{
		this.assetLoader.DisposeAll();
		foreach (UIHouseItemList.UIHouseItemWrapper uihouseItemWrapper in this.wrappers)
		{
			Util.SafeDestroy(uihouseItemWrapper.gameObject);
		}
		this.wrappers.Clear();
		this.detail.Clear();
		Util.SafeDestroy(this.UIStage.gameObject);
	}

	// Token: 0x06002CDC RID: 11484 RVA: 0x0011CC9C File Offset: 0x0011AE9C
	protected override void Destroy()
	{
		UnityEngine.Object.Destroy(this);
		base.Destroy();
	}

	// Token: 0x04002AB1 RID: 10929
	public static UIHouseItemList instance;

	// Token: 0x04002AB2 RID: 10930
	public float ObjectScale;

	// Token: 0x04002AB3 RID: 10931
	public UIViewport Viewport;

	// Token: 0x04002AB4 RID: 10932
	public Transform ObjectCamera;

	// Token: 0x04002AB5 RID: 10933
	public UICamera uiCamera;

	// Token: 0x04002AB6 RID: 10934
	public Transform UIStage;

	// Token: 0x04002AB7 RID: 10935
	public UIHouseItem HouseItemTemplate;

	// Token: 0x04002AB8 RID: 10936
	public UIScrollView scrollView;

	// Token: 0x04002AB9 RID: 10937
	public SpringPanel springPanel;

	// Token: 0x04002ABA RID: 10938
	public UIButton btnMain;

	// Token: 0x04002ABB RID: 10939
	public UIHouseItemDetail detail;

	// Token: 0x04002ABC RID: 10940
	public BoxCollider InstantiationBounds;

	// Token: 0x04002ABD RID: 10941
	public Transform scrollTopLeft;

	// Token: 0x04002ABE RID: 10942
	public Transform topLeft;

	// Token: 0x04002ABF RID: 10943
	public Transform center;

	// Token: 0x04002AC0 RID: 10944
	public Transform bottomRight;

	// Token: 0x04002AC1 RID: 10945
	public Transform scrollBottom;

	// Token: 0x04002AC2 RID: 10946
	public Vector3 cameraOffset;

	// Token: 0x04002AC3 RID: 10947
	public UIInventoryTabs tabs;

	// Token: 0x04002AC4 RID: 10948
	public UIScrollBar scrollBar;

	// Token: 0x04002AC5 RID: 10949
	public UIWidget stretchContainer;

	// Token: 0x04002AC6 RID: 10950
	public UILabel titleLabel;

	// Token: 0x04002AC7 RID: 10951
	public UIInput SearchInput;

	// Token: 0x04002AC8 RID: 10952
	public UIButton SearchClear;

	// Token: 0x04002AC9 RID: 10953
	private AssetLoader<GameObject> assetLoader;

	// Token: 0x04002ACA RID: 10954
	private Dictionary<UIInventory.FilterType, List<string>> CategoryTagMap;

	// Token: 0x04002ACB RID: 10955
	private Dictionary<UIInventory.FilterType, string> filterLabels;

	// Token: 0x04002ACC RID: 10956
	private List<InventoryItem> buildInventory;

	// Token: 0x04002ACD RID: 10957
	private bool isHouseInventory;

	// Token: 0x04002ACE RID: 10958
	private List<UIHouseItemList.UIHouseItemWrapper> wrappers = new List<UIHouseItemList.UIHouseItemWrapper>();

	// Token: 0x04002ACF RID: 10959
	private float panelHeight;

	// Token: 0x04002AD0 RID: 10960
	private const int numColumns = 2;

	// Token: 0x04002AD1 RID: 10961
	private bool isDragging;

	// Token: 0x04002AD2 RID: 10962
	private bool isScrolling;

	// Token: 0x04002AD3 RID: 10963
	private bool allowDragPlace;

	// Token: 0x04002AD4 RID: 10964
	private string search;

	// Token: 0x04002AD5 RID: 10965
	private UIInventory.FilterType currentFilterType;

	// Token: 0x04002AD6 RID: 10966
	private UIInventory.SortType currentSortType;

	// Token: 0x02000D26 RID: 3366
	public class UIHouseItemWrapper : MonoBehaviour
	{
		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06004ABE RID: 19134 RVA: 0x001C719A File Offset: 0x001C539A
		public bool isInitialized
		{
			get
			{
				return this.uiHouseItem != null;
			}
		}

		// Token: 0x06004ABF RID: 19135 RVA: 0x001C71A8 File Offset: 0x001C53A8
		public void Enable()
		{
			UIHouseItem uihouseItem = this.uiHouseItem;
			if (uihouseItem == null)
			{
				return;
			}
			GameObject gameObject = uihouseItem.gameObject;
			if (gameObject == null)
			{
				return;
			}
			gameObject.SetActive(true);
		}

		// Token: 0x06004AC0 RID: 19136 RVA: 0x001C71C5 File Offset: 0x001C53C5
		public void Disable()
		{
			UIHouseItem uihouseItem = this.uiHouseItem;
			if (uihouseItem == null)
			{
				return;
			}
			GameObject gameObject = uihouseItem.gameObject;
			if (gameObject == null)
			{
				return;
			}
			gameObject.SetActive(false);
		}

		// Token: 0x06004AC1 RID: 19137 RVA: 0x001C71E4 File Offset: 0x001C53E4
		public void Show(Vector3 position)
		{
			if (this.uiHouseItem == null)
			{
				this.uiHouseItem = UnityEngine.Object.Instantiate<UIHouseItem>(this.template);
			}
			this.uiHouseItem.Init(this.iItem, this.assetLoader, this);
			this.uiHouseItem.transform.position = position;
			this.uiHouseItem.transform.SetParent(this.parent, true);
			this.uiHouseItem.transform.localScale = Vector3.one;
			this.uiHouseItem.gameObject.SetActive(true);
		}

		// Token: 0x06004AC2 RID: 19138 RVA: 0x001C7278 File Offset: 0x001C5478
		private void OnDestroy()
		{
			if (this.uiHouseItem != null)
			{
				Util.SafeDestroy(this.uiHouseItem.gameObject);
			}
			this.uiHouseItem = null;
			this.parent = null;
			this.assetLoader = null;
			this.iItem = null;
			UnityEngine.Object.Destroy(base.gameObject);
		}

		// Token: 0x06004AC3 RID: 19139 RVA: 0x001C72CA File Offset: 0x001C54CA
		public void Destroy()
		{
		}

		// Token: 0x06004AC4 RID: 19140 RVA: 0x001C72CC File Offset: 0x001C54CC
		public void Init(InventoryItem iItem, UIHouseItem template, AssetLoader<GameObject> assetLoader, Transform parent)
		{
			this.iItem = iItem;
			this.template = template;
			this.assetLoader = assetLoader;
			this.parent = parent;
			base.transform.SetParent(parent);
		}

		// Token: 0x04004D3B RID: 19771
		public InventoryItem iItem;

		// Token: 0x04004D3C RID: 19772
		public UIHouseItem uiHouseItem;

		// Token: 0x04004D3D RID: 19773
		private UIHouseItem template;

		// Token: 0x04004D3E RID: 19774
		private AssetLoader<GameObject> assetLoader;

		// Token: 0x04004D3F RID: 19775
		private Transform parent;
	}
}
