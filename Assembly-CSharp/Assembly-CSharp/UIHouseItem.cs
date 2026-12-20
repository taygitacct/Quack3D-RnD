using System;
using Assets.Scripts.Game;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000676 RID: 1654
public class UIHouseItem : MonoBehaviour
{
	// Token: 0x06002C94 RID: 11412 RVA: 0x0011AEF0 File Offset: 0x001190F0
	private void OnEnable()
	{
		HousingManager.Instance.OnHouseItemAdded += this.OnHouseItemAdded;
		HousingManager.Instance.OnHouseItemRemoved += this.OnHouseItemRemoved;
		HousingManager.Instance.OnHouseItemClearAll += this.OnHouseItemClearAll;
	}

	// Token: 0x06002C95 RID: 11413 RVA: 0x0011AF40 File Offset: 0x00119140
	private void OnDisable()
	{
		HousingManager.Instance.OnHouseItemAdded -= this.OnHouseItemAdded;
		HousingManager.Instance.OnHouseItemRemoved -= this.OnHouseItemRemoved;
		HousingManager.Instance.OnHouseItemClearAll -= this.OnHouseItemClearAll;
	}

	// Token: 0x06002C96 RID: 11414 RVA: 0x0011AF8F File Offset: 0x0011918F
	private void OnDestroy()
	{
		Util.SafeDestroy(this.ObjectMount.gameObject);
	}

	// Token: 0x06002C97 RID: 11415 RVA: 0x0011AFA4 File Offset: 0x001191A4
	private void updateQtyText()
	{
		if (!(HousingManager.Instance.houseInstance != null))
		{
			this.Qty.text = string.Format("{0}", this.iItem.Qty);
			return;
		}
		int num;
		if (HousingManager.Instance.houseInstance != null && HousingManager.Instance.houseInstance.BuildData.HouseItemCounts.TryGetValue(this.iItem.ID, out num))
		{
			this.Qty.text = string.Format("{0} / {1}", this.iItem.Qty - num, this.iItem.Qty);
			return;
		}
		this.Qty.text = string.Format("{0} / {1}", this.iItem.Qty, this.iItem.Qty);
	}

	// Token: 0x06002C98 RID: 11416 RVA: 0x0011B093 File Offset: 0x00119293
	private void OnHouseItemAdded(ComHouseItem hItem)
	{
		if (hItem.ItemID == this.iItem.ID)
		{
			this.updateQtyText();
		}
	}

	// Token: 0x06002C99 RID: 11417 RVA: 0x0011B0AE File Offset: 0x001192AE
	private void OnHouseItemRemoved(int itemID, int houseItemID, int houseID)
	{
		if (itemID == this.iItem.ID)
		{
			this.updateQtyText();
		}
	}

	// Token: 0x06002C9A RID: 11418 RVA: 0x0011B0C4 File Offset: 0x001192C4
	private void OnHouseItemClearAll()
	{
		this.updateQtyText();
	}

	// Token: 0x06002C9B RID: 11419 RVA: 0x0011B0CC File Offset: 0x001192CC
	public void Init(InventoryItem iItem, AssetLoader<GameObject> assetLoader, UIHouseItemList.UIHouseItemWrapper wrapper)
	{
		base.gameObject.SetActive(true);
		this.ItemName.text = string.Concat(new string[]
		{
			"[",
			iItem.RarityColor,
			"]",
			iItem.Name,
			"[-]"
		});
		this.iItem = iItem;
		this.updateQtyText();
		assetLoader.Get(iItem.AssetName, iItem.bundle, delegate(GameObject asset)
		{
			if (asset == null)
			{
				return;
			}
			if (this == null)
			{
				return;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(asset);
			ParticleSystem[] componentsInChildren = gameObject.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].main.simulationSpace = ParticleSystemSimulationSpace.Local;
			}
			this.ProcessAsset(gameObject);
			this.InitObjectInstance(gameObject, wrapper);
			this.Asset = gameObject;
			if (UIHouseItemList.instance != null && UIHouseItemList.instance.detail.isActiveAndEnabled && UIHouseItemList.instance.detail.iItem.ID == iItem.ID)
			{
				UIHouseItemList.instance.detail.SetAsset(gameObject);
			}
			asset = null;
		}, true);
	}

	// Token: 0x06002C9C RID: 11420 RVA: 0x0011B188 File Offset: 0x00119388
	private void ProcessAsset(GameObject go)
	{
		foreach (object obj in go.transform)
		{
			Transform transform = (Transform)obj;
			this.ProcessAsset(transform.gameObject);
		}
		go.layer = Layers.UIORTHO;
		Renderer component = go.GetComponent<Renderer>();
		if (component != null)
		{
			component.shadowCastingMode = ShadowCastingMode.Off;
			component.receiveShadows = false;
			component.lightProbeUsage = LightProbeUsage.Off;
			component.reflectionProbeUsage = ReflectionProbeUsage.Off;
		}
		Collider component2 = go.GetComponent<Collider>();
		if (component2 != null)
		{
			UnityEngine.Object.Destroy(component2);
		}
		Rigidbody component3 = go.GetComponent<Rigidbody>();
		if (component3 != null)
		{
			UnityEngine.Object.Destroy(component3);
		}
	}

	// Token: 0x06002C9D RID: 11421 RVA: 0x0011B250 File Offset: 0x00119450
	public void InitObjectInstance(GameObject obj, UIHouseItemList.UIHouseItemWrapper wrapper)
	{
		Bounds meshBounds = Util.GetMeshBounds(obj);
		float num = Mathf.Max(new float[]
		{
			meshBounds.size.x,
			meshBounds.size.y,
			meshBounds.size.z
		});
		float num2 = Mathf.Lerp(0.4f, 1f, num / 4f);
		float d = (this.BackgroundWidget.worldCorners[1].y - this.BackgroundWidget.worldCorners[0].y) / num * num2 * 0.55f;
		obj.transform.localScale *= d;
		meshBounds = Util.GetMeshBounds(obj);
		obj.transform.SetParent(wrapper.transform);
		obj.transform.rotation = this.ObjectMount.transform.rotation * obj.transform.rotation;
		Vector3 b = meshBounds.center + Vector3.down * meshBounds.extents.y;
		obj.transform.position = obj.transform.position + (this.ObjectMount.transform.position - b);
		obj.SetActive(true);
		this.Orb.SetActive(false);
	}

	// Token: 0x04002A8D RID: 10893
	public UIWidget BackgroundWidget;

	// Token: 0x04002A8E RID: 10894
	public Transform ObjectMount;

	// Token: 0x04002A8F RID: 10895
	public UILabel Qty;

	// Token: 0x04002A90 RID: 10896
	public UILabel ItemName;

	// Token: 0x04002A91 RID: 10897
	public GameObject Orb;

	// Token: 0x04002A92 RID: 10898
	public GameObject Asset;

	// Token: 0x04002A93 RID: 10899
	public InventoryItem iItem;

	// Token: 0x04002A94 RID: 10900
	private const float BOUNDING_CUBE_PERCENT = 0.55f;

	// Token: 0x04002A95 RID: 10901
	private const float SMALL_ITEM_SIZE_THRESHOLD = 4f;

	// Token: 0x04002A96 RID: 10902
	private const float MIN_OBJECT_SIZE_PERCENT = 0.4f;

	// Token: 0x04002A97 RID: 10903
	private Vector3 originalScale;
}
