using System;
using UnityEngine;

// Token: 0x020006E9 RID: 1769
public static class ArtixNGUI
{
	// Token: 0x060033C1 RID: 13249 RVA: 0x0016B443 File Offset: 0x00169643
	public static int CurrentIndex(this UIPopupList popupList)
	{
		return popupList.items.IndexOf(popupList.value);
	}

	// Token: 0x060033C2 RID: 13250 RVA: 0x0016B456 File Offset: 0x00169656
	public static void SetToIndex(this UIPopupList popupList, int index, bool notify = true)
	{
		if (index < 0 || index >= popupList.items.Count)
		{
			return;
		}
		popupList.Set(popupList.items[index], notify);
	}

	// Token: 0x060033C3 RID: 13251 RVA: 0x0016B47E File Offset: 0x0016967E
	public static float GetValue(this UISlider slider, float minValue, float maxValue)
	{
		return Mathf.Lerp(minValue, maxValue, slider.value);
	}

	// Token: 0x060033C4 RID: 13252 RVA: 0x0016B48D File Offset: 0x0016968D
	public static float GetValue(this UISlider slider, Vector2 range)
	{
		return slider.GetValue(range.x, range.y);
	}

	// Token: 0x060033C5 RID: 13253 RVA: 0x0016B4A1 File Offset: 0x001696A1
	public static void SetValue(this UISlider slider, float value, float minValue, float maxValue)
	{
		slider.value = (value - minValue) / (maxValue - minValue);
	}

	// Token: 0x060033C6 RID: 13254 RVA: 0x0016B4B0 File Offset: 0x001696B0
	public static void SetValue(this UISlider slider, float value, Vector2 range)
	{
		slider.SetValue(value, range.x, range.y);
	}
}
