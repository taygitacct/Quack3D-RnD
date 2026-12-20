using System;
using UnityEngine;

// Token: 0x020003C2 RID: 962
public class MapNode : MonoBehaviour
{
	// Token: 0x06001F53 RID: 8019 RVA: 0x000C0A42 File Offset: 0x000BEC42
	private void Start()
	{
	}

	// Token: 0x06001F54 RID: 8020 RVA: 0x000C0A44 File Offset: 0x000BEC44
	private void OnEnable()
	{
		UISprite component = base.GetComponent<UISprite>();
		if (component != null)
		{
			if (Session.MyPlayerData.CheckBitFlag(this.BitFlagName, this.BitFlagIndex))
			{
				switch (this.SetNodeType)
				{
				case MapNode.NodeType.QuestNPC:
					component.spriteName = "Icon-Quest";
					return;
				case MapNode.NodeType.Dungeon:
					component.spriteName = "DungeonMapIcon";
					return;
				case MapNode.NodeType.Teleport:
					component.spriteName = "ArrowMapIcon";
					return;
				case MapNode.NodeType.Location:
					component.spriteName = "NodeMapIcon";
					return;
				default:
					return;
				}
			}
			else
			{
				if (this.SetNodeType == MapNode.NodeType.Teleport)
				{
					component.spriteName = "ArrowMapIcon";
					return;
				}
				component.spriteName = "UndiscoveredMapIcon";
				this.locked = true;
			}
		}
	}

	// Token: 0x06001F55 RID: 8021 RVA: 0x000C0AF4 File Offset: 0x000BECF4
	public void OnClick()
	{
		if (this.locked)
		{
			Notification.ShowText("You must discover this location", 3f);
			return;
		}
		MapController component = base.transform.parent.parent.GetComponent<MapController>();
		if (this.SetNodeType == MapNode.NodeType.Teleport)
		{
			component.LoadRegion(this.TeleportToRegion);
			base.transform.parent.gameObject.SetActive(false);
			UnityEngine.Object.Destroy(base.transform.parent.gameObject);
			return;
		}
		component.GoToNode(base.name, this.description, this.choice, this.CellID, this.SpawnID);
	}

	// Token: 0x06001F56 RID: 8022 RVA: 0x000C0B94 File Offset: 0x000BED94
	private void Update()
	{
	}

	// Token: 0x04001891 RID: 6289
	public string BitFlagName;

	// Token: 0x04001892 RID: 6290
	public byte BitFlagIndex;

	// Token: 0x04001893 RID: 6291
	public MapNode.NodeType SetNodeType;

	// Token: 0x04001894 RID: 6292
	public GameObject TeleportToRegion;

	// Token: 0x04001895 RID: 6293
	[HideInInspector]
	public string choice;

	// Token: 0x04001896 RID: 6294
	public int CellID;

	// Token: 0x04001897 RID: 6295
	public int SpawnID;

	// Token: 0x04001898 RID: 6296
	private bool locked;

	// Token: 0x04001899 RID: 6297
	public string description;

	// Token: 0x02000B48 RID: 2888
	public enum NodeType
	{
		// Token: 0x0400452D RID: 17709
		QuestNPC,
		// Token: 0x0400452E RID: 17710
		Dungeon,
		// Token: 0x0400452F RID: 17711
		Teleport,
		// Token: 0x04004530 RID: 17712
		Location
	}
}
