using System;
using Assets.Scripts.Housing;
using UnityEngine;

// Token: 0x02000782 RID: 1922
public class UIRoleButton : MonoBehaviour
{
	// Token: 0x06003792 RID: 14226 RVA: 0x001838EC File Offset: 0x00181AEC
	public void Init(HouseRole role, bool canEdit)
	{
		this.role = role;
		this.Btn.isEnabled = canEdit;
		this.refresh();
	}

	// Token: 0x06003793 RID: 14227 RVA: 0x00183908 File Offset: 0x00181B08
	private void refresh()
	{
		if (this.role.HasRole(this.RoleType))
		{
			this.Btn.disabledColor = Color.white;
			this.Btn.defaultColor = Color.white;
			return;
		}
		this.Btn.disabledColor = Color.gray;
		this.Btn.defaultColor = Color.gray;
	}

	// Token: 0x06003794 RID: 14228 RVA: 0x00183969 File Offset: 0x00181B69
	private void OnEnable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.Btn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClick));
	}

	// Token: 0x06003795 RID: 14229 RVA: 0x0018399C File Offset: 0x00181B9C
	private void OnDisable()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.Btn.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnClick));
	}

	// Token: 0x06003796 RID: 14230 RVA: 0x001839CF File Offset: 0x00181BCF
	public void OnClick(GameObject go)
	{
		this.role.Toggle(this.RoleType);
		this.refresh();
	}

	// Token: 0x040035B6 RID: 13750
	public UIButton Btn;

	// Token: 0x040035B7 RID: 13751
	public HouseRoleType RoleType;

	// Token: 0x040035B8 RID: 13752
	private HouseRole role;
}
