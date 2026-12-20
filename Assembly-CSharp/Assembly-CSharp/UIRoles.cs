using System;
using System.Collections.Generic;
using Assets.Scripts.Housing;
using UnityEngine;

// Token: 0x02000783 RID: 1923
public class UIRoles : MonoBehaviour
{
	// Token: 0x06003798 RID: 14232 RVA: 0x001839F0 File Offset: 0x00181BF0
	public void Init(HouseRole role)
	{
		this.role = role;
		this.NameLabel.text = role.CharName;
		bool canEdit = role.CanEditRoleType(HouseRoleType.Builder);
		foreach (UIRoleButton uiroleButton in this.roleButtons)
		{
			uiroleButton.Init(role, canEdit);
		}
		this.refresh();
	}

	// Token: 0x06003799 RID: 14233 RVA: 0x00183A68 File Offset: 0x00181C68
	private void refresh()
	{
	}

	// Token: 0x0600379A RID: 14234 RVA: 0x00183A6A File Offset: 0x00181C6A
	private void OnEnable()
	{
	}

	// Token: 0x0600379B RID: 14235 RVA: 0x00183A6C File Offset: 0x00181C6C
	private void OnDisable()
	{
	}

	// Token: 0x040035B9 RID: 13753
	public UILabel NameLabel;

	// Token: 0x040035BA RID: 13754
	public List<UIRoleButton> roleButtons;

	// Token: 0x040035BB RID: 13755
	private HouseRole role;
}
