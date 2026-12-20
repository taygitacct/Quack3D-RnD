using System;
using Newtonsoft.Json.Linq;
using UnityEngine;

// Token: 0x020006A3 RID: 1699
public class UIMapEntityItem : MonoBehaviour
{
	// Token: 0x06002F9B RID: 12187 RVA: 0x00145AFA File Offset: 0x00143CFA
	public void DeleteEntity()
	{
		Confirmation.Show("Temporary Map Editor", "Are you sure you want to delete Map Entity ID#" + this.entity.ID.ToString() + "?", delegate(bool b)
		{
			if (b)
			{
				AEC.getInstance().sendRequest(new RequestDeleteMapEntity(this.entity.ID));
			}
		}, false, true, false);
	}

	// Token: 0x06002F9C RID: 12188 RVA: 0x00145B34 File Offset: 0x00143D34
	public void Load(ComMapEntity entity)
	{
		this.entity = entity;
		JObject jobject = null;
		if (entity.Data != null && entity.Data.Length > 0)
		{
			jobject = JObject.Parse(entity.Data);
		}
		switch (entity.Type)
		{
		case MapEntityTypes.PlayerSpawner:
			this.title.text = "Spawn ID# " + (string)jobject["SpawnID"];
			this.description.text = "";
			return;
		case MapEntityTypes.TransferPad:
			this.title.text = "Asset Name:  " + (string)jobject["AssetName"];
			this.description.text = "ID# " + entity.ID.ToString();
			return;
		case MapEntityTypes.Machine:
		{
			int num = 1;
			JToken jtoken;
			jobject.TryGetValue("MachineID", out jtoken);
			if (jtoken != null)
			{
				num = (int)jtoken;
			}
			if (UIMapEditor.nextMachineId <= num)
			{
				UIMapEditor.nextMachineId = num + 1;
			}
			this.MachineID = num;
			string str = "Machine";
			JToken jtoken2;
			jobject.TryGetValue("MachineName", out jtoken2);
			if (jtoken2 != null)
			{
				str = jtoken2.ToString();
			}
			this.title.text = str + ":  " + num.ToString();
			this.description.text = "ID# " + num.ToString();
			return;
		}
		default:
			this.title.text = "Unknown Type";
			this.description.text = "";
			return;
		}
	}

	// Token: 0x06002F9D RID: 12189 RVA: 0x00145CB4 File Offset: 0x00143EB4
	private void OnClick()
	{
		UIMapEditor.Instance.OnMapEntityClicked(this);
	}

	// Token: 0x06002F9E RID: 12190 RVA: 0x00145CC4 File Offset: 0x00143EC4
	public void OnTooltip(bool show)
	{
		if (show)
		{
			JObject jobject = JObject.Parse(this.entity.Data);
			string tooltipText = "";
			switch (this.entity.Type)
			{
			case MapEntityTypes.PlayerSpawner:
				tooltipText = "[000000]Spawn ID# " + (string)jobject["SpawnID"];
				break;
			case MapEntityTypes.TransferPad:
				tooltipText = string.Concat(new string[]
				{
					"[000000]Asset Bundle: ",
					(string)jobject["AssetBundle"],
					"\nAsset Name: ",
					(string)jobject["AssetName"],
					"\nUnique ID: ",
					(string)jobject["UniqueID"],
					"\nSpawn ID: ",
					(string)jobject["SpawnID"],
					"\nAreaID: ",
					(string)jobject["AreaID"],
					"\nCellID: ",
					(string)jobject["CellID"],
					"\nShowConfirmation: ",
					(string)jobject["ShowConfirmation"]
				});
				break;
			case MapEntityTypes.Machine:
				if (this.MachineID > 0)
				{
					tooltipText = "[000000]Machine ID# " + this.MachineID.ToString();
				}
				break;
			default:
				tooltipText = "Unknown Type";
				break;
			}
			Tooltip.ShowAtPosition(tooltipText, UIGame.Instance.MouseToolTipPosition, UIWidget.Pivot.TopRight);
			return;
		}
		Tooltip.Hide();
	}

	// Token: 0x04002DB1 RID: 11697
	public UILabel title;

	// Token: 0x04002DB2 RID: 11698
	public UILabel description;

	// Token: 0x04002DB3 RID: 11699
	public GameObject DeleteBtn;

	// Token: 0x04002DB4 RID: 11700
	public GameObject Highlight;

	// Token: 0x04002DB5 RID: 11701
	public ComMapEntity entity;

	// Token: 0x04002DB6 RID: 11702
	public string Type;

	// Token: 0x04002DB7 RID: 11703
	public int MachineID;
}
