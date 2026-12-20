using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020006B2 RID: 1714
public class UINPCItem : MonoBehaviour
{
	// Token: 0x06003166 RID: 12646 RVA: 0x0015C0BC File Offset: 0x0015A2BC
	public void TeleportToNPC()
	{
		ComSpawnMeta comSpawnMeta = (from x in Game.Instance.AreaData.spawnMetas
		where x.SpawnID == this.SpawnID
		select x).FirstOrDefault<ComSpawnMeta>();
		AEC.getInstance().sendRequest(new RequestTeleport(comSpawnMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.x, comSpawnMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.y, comSpawnMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.z, comSpawnMeta.RotationY.First<KeyValuePair<int, int>>().Value, GameTime.realtimeSinceServerStartup));
		Player me = Entities.Instance.me;
		me.position = new Vector3(comSpawnMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.x, comSpawnMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.y, comSpawnMeta.Path.First<KeyValuePair<int, ComVector3>>().Value.z);
		me.rotation = Quaternion.Euler(0f, (float)comSpawnMeta.RotationY.First<KeyValuePair<int, int>>().Value, 0f);
		me.wrapper.transform.SetPositionAndRotation(me.position, me.rotation);
	}

	// Token: 0x06003167 RID: 12647 RVA: 0x0015C201 File Offset: 0x0015A401
	public void OpenApop()
	{
		AEC.getInstance().sendRequest(new RequestOpenApopAdmin(this.npc.ApopIDs));
	}

	// Token: 0x06003168 RID: 12648 RVA: 0x0015C220 File Offset: 0x0015A420
	public void DeleteNPC()
	{
		Confirmation.Show("Spawn Editor", string.Concat(new string[]
		{
			"Are you sure you want to delete NPC ID#",
			this.npc.NPCID.ToString(),
			" from SpawnID#",
			this.SpawnID.ToString(),
			"?"
		}), delegate(bool b)
		{
			if (b)
			{
				AEC.getInstance().sendRequest(new RequestDeleteNPC(this.npc.SpawnListNpcID, this.SpawnID));
			}
		}, false, true, false);
	}

	// Token: 0x06003169 RID: 12649 RVA: 0x0015C28C File Offset: 0x0015A48C
	public void Load(int SpawnID, ComNPCMeta npc, bool IsDB = false, bool reqReload = false)
	{
		this.SpawnID = SpawnID;
		this.npc = npc;
		this.IsDB = IsDB;
		this.reqReload = reqReload;
		if (reqReload)
		{
			this.title.color = Color.red;
		}
		this.title.text = npc.NameOverride;
		this.description.text = string.Concat(new string[]
		{
			"NpcID ",
			npc.NPCID.ToString(),
			", Rate: ",
			npc.Rate.ToString(),
			"%"
		});
		this.ApopBtn.SetActive(npc.ApopIDs != null && npc.ApopIDs.Count > 0);
	}

	// Token: 0x0600316A RID: 12650 RVA: 0x0015C349 File Offset: 0x0015A549
	private void OnClick()
	{
		this.Highlight.SetActive(true);
		UINPCEditor.Instance.OnNpcClicked(this);
	}

	// Token: 0x0600316B RID: 12651 RVA: 0x0015C362 File Offset: 0x0015A562
	private void OnDoubleClick()
	{
		UINPCEditor.Instance.TeleToSpawner();
	}

	// Token: 0x0600316C RID: 12652 RVA: 0x0015C36E File Offset: 0x0015A56E
	public void OnTooltip(bool show)
	{
	}

	// Token: 0x04002F5D RID: 12125
	public UILabel title;

	// Token: 0x04002F5E RID: 12126
	public UILabel description;

	// Token: 0x04002F5F RID: 12127
	public GameObject DeleteBtn;

	// Token: 0x04002F60 RID: 12128
	public GameObject Highlight;

	// Token: 0x04002F61 RID: 12129
	public GameObject ApopBtn;

	// Token: 0x04002F62 RID: 12130
	public ComNPCMeta npc;

	// Token: 0x04002F63 RID: 12131
	public int SpawnID;

	// Token: 0x04002F64 RID: 12132
	public bool IsDB;

	// Token: 0x04002F65 RID: 12133
	public bool reqReload;
}
