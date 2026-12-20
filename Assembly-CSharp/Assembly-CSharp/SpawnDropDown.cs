using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000638 RID: 1592
public class SpawnDropDown : MonoBehaviour
{
	// Token: 0x060028E4 RID: 10468 RVA: 0x000EF4B4 File Offset: 0x000ED6B4
	public void RemoveSpawn()
	{
		if (!this.IsDB)
		{
			return;
		}
		string message = "Are you sure you want to Remove SpawnID#" + this.SpawnID.ToString() + " AND delete all of its npcs?";
		if (this.IsDB && NPCSpawn.InactiveMap.ContainsKey(this.SpawnID))
		{
			message = "Are you sure you want to Convert SpawnID#" + this.SpawnID.ToString() + " back to Map?";
		}
		Confirmation.Show("Spawn Editor", message, delegate(bool b)
		{
			if (b)
			{
				AEC.getInstance().sendRequest(new RequestDeleteSpawn(this.SpawnID));
			}
		}, false, true, false);
	}

	// Token: 0x060028E5 RID: 10469 RVA: 0x000EF534 File Offset: 0x000ED734
	public void OnClick()
	{
		this.isOpen = !this.isOpen;
		foreach (GameObject gameObject in this.Contents)
		{
			gameObject.SetActive(this.isOpen);
		}
		this.UpdateIcons();
		this.Grid.Reposition();
	}

	// Token: 0x060028E6 RID: 10470 RVA: 0x000EF5AC File Offset: 0x000ED7AC
	public void Clear(ObjectPool<GameObject> pool)
	{
		foreach (GameObject obj in this.Contents)
		{
			pool.Release(obj);
		}
		this.Contents.Clear();
	}

	// Token: 0x060028E7 RID: 10471 RVA: 0x000EF60C File Offset: 0x000ED80C
	private void UpdateIcons()
	{
		if (!this.isOpen)
		{
			this.PlusIcon.GetComponent<UILabel>().text = "+";
			this.PlusIcon.transform.localPosition = new Vector2(-20f, -2f);
			this.PlusIcon.transform.localScale = new Vector2(0.7f, 0.7f);
			return;
		}
		this.PlusIcon.GetComponent<UILabel>().text = "-";
		this.PlusIcon.transform.localPosition = new Vector2(-21f, 0f);
		this.PlusIcon.transform.localScale = new Vector2(1.3f, 0.7f);
	}

	// Token: 0x060028E8 RID: 10472 RVA: 0x000EF6DC File Offset: 0x000ED8DC
	private bool DoesNPCContainText(ComNPCMeta npc, string text)
	{
		text = text.ToLower();
		return (text == "db" && this.IsDB) || (npc != null && (npc.NameOverride.ToLower().Contains(text) || this.SpawnID.ToString().Contains(text) || npc.NPCID.ToString().Contains(text)));
	}

	// Token: 0x060028E9 RID: 10473 RVA: 0x000EF74C File Offset: 0x000ED94C
	public void BuildList(List<ComNPCMeta> npcs, ObjectPool<GameObject> pool, string searchText)
	{
		this.DeleteBtn.SetActive(this.IsDB);
		if (npcs != null)
		{
			if (!string.IsNullOrEmpty(searchText))
			{
				npcs = (from npc in npcs
				where this.DoesNPCContainText(npc, searchText)
				select npc).ToList<ComNPCMeta>();
			}
			foreach (ComNPCMeta npc2 in npcs)
			{
				GameObject gameObject = pool.Get();
				gameObject.transform.SetParent(base.gameObject.transform.parent, false);
				gameObject.SetActive(true);
				gameObject.transform.SetAsLastSibling();
				gameObject.GetComponent<UINPCItem>().Load(this.SpawnID, npc2, this.IsDB, false);
				this.Contents.Add(gameObject);
			}
		}
		if (this.reqReload)
		{
			this.Title.GetComponent<UILabel>().color = Color.red;
		}
		this.Title.GetComponent<UILabel>().text = "ID# " + this.SpawnID.ToString() + (this.IsDB ? " (DB)" : "");
	}

	// Token: 0x040026B2 RID: 9906
	public UIGrid Grid;

	// Token: 0x040026B3 RID: 9907
	public List<GameObject> Contents = new List<GameObject>();

	// Token: 0x040026B4 RID: 9908
	public bool isOpen = true;

	// Token: 0x040026B5 RID: 9909
	public UILabel PlusIcon;

	// Token: 0x040026B6 RID: 9910
	public GameObject NPCPrefab;

	// Token: 0x040026B7 RID: 9911
	public GameObject DeleteBtn;

	// Token: 0x040026B8 RID: 9912
	public GameObject Title;

	// Token: 0x040026B9 RID: 9913
	public GameObject Subtitle;

	// Token: 0x040026BA RID: 9914
	public int SpawnID;

	// Token: 0x040026BB RID: 9915
	public bool IsDB;

	// Token: 0x040026BC RID: 9916
	public bool reqReload;
}
