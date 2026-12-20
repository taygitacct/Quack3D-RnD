using System;
using UnityEngine;

// Token: 0x020003C1 RID: 961
public class MapController : UIWindow
{
	// Token: 0x06001F4B RID: 8011 RVA: 0x000C08A8 File Offset: 0x000BEAA8
	private void Awake()
	{
		UIWindow.ClearWindows();
		this.Init();
	}

	// Token: 0x06001F4C RID: 8012 RVA: 0x000C08B8 File Offset: 0x000BEAB8
	private void Start()
	{
		Debug.Log("Log ____________ " + Game.Instance.AreaData.name);
		Debug.Log("Log ____________ " + this.MapPrefabs[1].name);
		string name = Game.Instance.AreaData.name;
		for (int i = 0; i < this.MapPrefabs.Length; i++)
		{
			if (this.MapPrefabs[i].name == name)
			{
				this.LoadRegion(this.MapPrefabs[i]);
			}
		}
	}

	// Token: 0x06001F4D RID: 8013 RVA: 0x000C0945 File Offset: 0x000BEB45
	public void SetTeleportInfo(string s, int c, int id)
	{
		this.myChoice = s;
		this.myCellID = c;
		this.mySpawnID = id;
	}

	// Token: 0x06001F4E RID: 8014 RVA: 0x000C095C File Offset: 0x000BEB5C
	public void GoToNode(string nodeName, string nodeDescription, string choice, int CellID, int SpawnID)
	{
		this.myChoice = choice;
		this.myCellID = CellID;
		this.mySpawnID = SpawnID;
		this.RegionPopUp.SetActive(true);
		this.RegionPopUpTitle.text = nodeName;
		this.RegionPopUpDescription.text = nodeDescription;
	}

	// Token: 0x06001F4F RID: 8015 RVA: 0x000C099C File Offset: 0x000BEB9C
	public void LoadRegion(GameObject TeleportToRegion)
	{
		this.MyTeleportToRegion = TeleportToRegion;
		if (this.currentRegion)
		{
			UnityEngine.Object.Destroy(this.currentRegion);
		}
		this.myRegion.transform.SetParent(base.transform);
		this.myRegion.transform.localScale = Vector3.one;
		this.myRegion.SetActive(true);
		this.currentRegion = this.myRegion;
		this.myWordMapBg.SetActive(false);
	}

	// Token: 0x06001F50 RID: 8016 RVA: 0x000C0A17 File Offset: 0x000BEC17
	public void RemoveRegionPopUp()
	{
		this.RegionPopUp.SetActive(false);
	}

	// Token: 0x06001F51 RID: 8017 RVA: 0x000C0A25 File Offset: 0x000BEC25
	public void TeleportPlayer()
	{
		this.RemoveRegionPopUp();
	}

	// Token: 0x04001883 RID: 6275
	public GameObject currentRegion;

	// Token: 0x04001884 RID: 6276
	public GameObject myWordMapBg;

	// Token: 0x04001885 RID: 6277
	public GameObject myRegion;

	// Token: 0x04001886 RID: 6278
	public int mapZoom;

	// Token: 0x04001887 RID: 6279
	public string myChoice;

	// Token: 0x04001888 RID: 6280
	public int myCellID;

	// Token: 0x04001889 RID: 6281
	public int mySpawnID;

	// Token: 0x0400188A RID: 6282
	public GameObject RegionPopUp;

	// Token: 0x0400188B RID: 6283
	public UILabel RegionPopUpTitle;

	// Token: 0x0400188C RID: 6284
	public UILabel RegionPopUpLevel;

	// Token: 0x0400188D RID: 6285
	public UILabel RegionPopUpDescription;

	// Token: 0x0400188E RID: 6286
	public GameObject MyTeleportToRegion;

	// Token: 0x0400188F RID: 6287
	public GameObject[] MapPrefabs = new GameObject[10];

	// Token: 0x04001890 RID: 6288
	private UIMainMenu mainMenu;
}
