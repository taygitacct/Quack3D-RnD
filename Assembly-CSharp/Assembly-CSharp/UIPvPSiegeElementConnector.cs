using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000768 RID: 1896
public class UIPvPSiegeElementConnector : MonoBehaviour
{
	// Token: 0x06003712 RID: 14098 RVA: 0x00181A3C File Offset: 0x0017FC3C
	public void OnEnable()
	{
		foreach (UIPvPSiegeElement uipvPSiegeElement in this.SiegeElements)
		{
			uipvPSiegeElement.StateUpdated += this.OnSpawnStateUpdated;
		}
		this.UpdateState();
	}

	// Token: 0x06003713 RID: 14099 RVA: 0x00181AA0 File Offset: 0x0017FCA0
	private void OnSpawnStateUpdated()
	{
		this.UpdateState();
	}

	// Token: 0x06003714 RID: 14100 RVA: 0x00181AA8 File Offset: 0x0017FCA8
	private void UpdateState()
	{
		Behaviour component = base.GetComponent<UISprite>();
		bool enabled;
		if (this.SiegeElements.All((UIPvPSiegeElement p) => p.spawn.State == 1))
		{
			enabled = this.SiegeElements.Any((UIPvPSiegeElement p) => !p.IsUnLocked);
		}
		else
		{
			enabled = false;
		}
		component.enabled = enabled;
	}

	// Token: 0x06003715 RID: 14101 RVA: 0x00181B1C File Offset: 0x0017FD1C
	public void OnDisable()
	{
		foreach (UIPvPSiegeElement uipvPSiegeElement in this.SiegeElements)
		{
			uipvPSiegeElement.StateUpdated -= this.OnSpawnStateUpdated;
		}
	}

	// Token: 0x040034F5 RID: 13557
	public List<UIPvPSiegeElement> SiegeElements;
}
