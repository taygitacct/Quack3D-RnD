using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200063C RID: 1596
public class TextAndSpriteSeprator : MonoBehaviour
{
	// Token: 0x060028F8 RID: 10488 RVA: 0x000EFD60 File Offset: 0x000EDF60
	private void OnValidate()
	{
		foreach (UILabel uilabel in base.GetComponentsInChildren<UILabel>())
		{
			uilabel.depth += ((uilabel.depth < 100) ? 100 : 0);
		}
		UISprite[] componentsInChildren2 = base.GetComponentsInChildren<UISprite>();
		List<string> list = new List<string>();
		foreach (UISprite uisprite in componentsInChildren2)
		{
			if (!list.Contains(uisprite.spriteName))
			{
				list.Add(uisprite.spriteName);
			}
		}
	}
}
