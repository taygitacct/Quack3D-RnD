using System;
using UnityEngine;

// Token: 0x020002EB RID: 747
public class DevButton : MonoBehaviour, IClickable, IInteractable
{
	// Token: 0x06001691 RID: 5777 RVA: 0x0008C380 File Offset: 0x0008A580
	public void OnClick(Vector3 hitpoint)
	{
		if (this.entity != null)
		{
			if (this.ButtonType == 1)
			{
				if (((NPC)this.entity).ApopIDs != null)
				{
					AEC.getInstance().sendRequest(new RequestOpenApopAdmin(((NPC)this.entity).ApopIDs));
					return;
				}
			}
			else if (this.ButtonType == 2)
			{
				AEC.getInstance().sendRequest(new RequestOpenInAdmin(((NPC)this.entity).NPCID));
			}
		}
	}

	// Token: 0x06001692 RID: 5778 RVA: 0x0008C3F8 File Offset: 0x0008A5F8
	public void OnDoubleClick()
	{
	}

	// Token: 0x06001693 RID: 5779 RVA: 0x0008C3FA File Offset: 0x0008A5FA
	public void OnHover()
	{
	}

	// Token: 0x06001694 RID: 5780 RVA: 0x0008C3FC File Offset: 0x0008A5FC
	public void OnPress(Game.InteractableRaycastResult raycastResult, bool state)
	{
	}

	// Token: 0x06001695 RID: 5781 RVA: 0x0008C3FE File Offset: 0x0008A5FE
	public bool IsInteractable(Game.InteractableRaycastResult raycastResult)
	{
		return true;
	}

	// Token: 0x06001696 RID: 5782 RVA: 0x0008C401 File Offset: 0x0008A601
	public IInteractable.Priority GetPriority()
	{
		return IInteractable.Priority.NPC;
	}

	// Token: 0x06001697 RID: 5783 RVA: 0x0008C404 File Offset: 0x0008A604
	public void OnSecondTouchPress(Game.InteractableRaycastResult raycastResult, bool isPressed)
	{
	}

	// Token: 0x04001138 RID: 4408
	public Entity entity;

	// Token: 0x04001139 RID: 4409
	public int ButtonType;
}
