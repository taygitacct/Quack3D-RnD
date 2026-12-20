using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000635 RID: 1589
public class UIWar : MonoBehaviour
{
	// Token: 0x060028D4 RID: 10452 RVA: 0x000EEF47 File Offset: 0x000ED147
	protected virtual void Awake()
	{
		this.WarBar.gameObject.name = "WarBar_TEMPLATE";
		this.WarBar.gameObject.SetActive(false);
		this.Visible = false;
		Wars.WarsUpdated += this.OnWarsUpdated;
	}

	// Token: 0x1700048F RID: 1167
	// (get) Token: 0x060028D5 RID: 10453 RVA: 0x000EEF87 File Offset: 0x000ED187
	// (set) Token: 0x060028D6 RID: 10454 RVA: 0x000EEF90 File Offset: 0x000ED190
	public bool Visible
	{
		get
		{
			return this.visible;
		}
		set
		{
			if (this.visible != value)
			{
				this.visible = value;
				if (this.visible)
				{
					foreach (War war in Wars.All)
					{
						WarBar warBar = UnityEngine.Object.Instantiate<WarBar>(this.WarBar, this.Grid.transform);
						warBar.gameObject.SetActive(true);
						warBar.gameObject.name = "WarBar_" + war.Name;
						warBar.Init(war);
						this.WarBars.Add(war.WarID, warBar);
					}
					this.Grid.Reposition();
					return;
				}
				foreach (WarBar warBar2 in this.WarBars.Values)
				{
					UnityEngine.Object.Destroy(warBar2.gameObject);
				}
				this.WarBars.Clear();
			}
		}
	}

	// Token: 0x060028D7 RID: 10455 RVA: 0x000EF0B0 File Offset: 0x000ED2B0
	private void OnWarsUpdated()
	{
		foreach (War war in Wars.All)
		{
			if (this.WarBars.ContainsKey(war.WarID))
			{
				this.WarBars[war.WarID].Init(war);
			}
		}
	}

	// Token: 0x060028D8 RID: 10456 RVA: 0x000EF128 File Offset: 0x000ED328
	protected virtual void OnDestroy()
	{
		Wars.WarsUpdated -= this.OnWarsUpdated;
	}

	// Token: 0x040026A1 RID: 9889
	public WarBar WarBar;

	// Token: 0x040026A2 RID: 9890
	public UIGrid Grid;

	// Token: 0x040026A3 RID: 9891
	private Dictionary<int, WarBar> WarBars = new Dictionary<int, WarBar>();

	// Token: 0x040026A4 RID: 9892
	private bool visible = true;
}
