using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000393 RID: 915
public class KickstarterWeaponMapper : MonoBehaviour
{
	// Token: 0x06001EB4 RID: 7860 RVA: 0x000BD478 File Offset: 0x000BB678
	private void Awake()
	{
		string[] array = this.Csv.text.Trim().Split(new string[]
		{
			System.Environment.NewLine
		}, StringSplitOptions.None);
		for (int i = 0; i < array.Length; i++)
		{
			string[] array2 = array[i].Trim().Split(',', StringSplitOptions.None);
			this.map.Add(int.Parse(array2[0]), new Dictionary<string, int>
			{
				{
					"shop",
					int.Parse(array2[1])
				},
				{
					"weapon",
					int.Parse(array2[2])
				}
			});
		}
		GameObject gameObject = GameObject.Find("Get Your Custom Item");
		if (this.map.ContainsKey(Session.MyPlayerData.UserID))
		{
			base.GetComponent<LoadItemById>().Id = this.map[Session.MyPlayerData.UserID]["weapon"];
			gameObject.GetComponent<IAUserRequired>().UserID = Session.MyPlayerData.UserID;
			gameObject.GetComponent<CTAShop>().ID = this.map[Session.MyPlayerData.UserID]["shop"];
			return;
		}
		bool flag = Session.MyPlayerData.CheckBitFlag("iu0", 8);
		bool flag2 = Session.MyPlayerData.CheckBitFlag("iu0", 2);
		if (flag)
		{
			base.GetComponent<LoadItemById>().Id = 230;
		}
		else if (flag2)
		{
			base.GetComponent<LoadItemById>().Id = 276;
		}
		else
		{
			base.GetComponent<LoadItemById>().Id = 230;
		}
		gameObject.transform.parent.GetComponent<NPCIATalk>().children.RemoveAt(gameObject.transform.GetSiblingIndex());
		UnityEngine.Object.Destroy(gameObject);
	}

	// Token: 0x040017E4 RID: 6116
	public TextAsset Csv;

	// Token: 0x040017E5 RID: 6117
	private Dictionary<int, Dictionary<string, int>> map = new Dictionary<int, Dictionary<string, int>>();
}
