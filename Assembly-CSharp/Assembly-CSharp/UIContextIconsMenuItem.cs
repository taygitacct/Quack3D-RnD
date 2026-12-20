using System;
using UnityEngine;

// Token: 0x02000742 RID: 1858
public class UIContextIconsMenuItem : MonoBehaviour
{
	// Token: 0x0600356E RID: 13678 RVA: 0x00176634 File Offset: 0x00174834
	public void Init(int i, string s, string sprite)
	{
		this.Index = i;
		this.Label.text = s;
		this.Sprite.spriteName = sprite;
	}

	// Token: 0x0600356F RID: 13679 RVA: 0x00176655 File Offset: 0x00174855
	private void OnClick()
	{
		if (this.parent != null)
		{
			this.parent.ContextSelect(this.Index);
		}
	}

	// Token: 0x04003340 RID: 13120
	public UIContextIconsMenu parent;

	// Token: 0x04003341 RID: 13121
	public int Index;

	// Token: 0x04003342 RID: 13122
	public UILabel Label;

	// Token: 0x04003343 RID: 13123
	public UISprite Sprite;
}
