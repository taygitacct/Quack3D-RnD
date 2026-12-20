using System;
using UnityEngine;

// Token: 0x020001EE RID: 494
[RequireComponent(typeof(UISlider))]
[AddComponentMenu("NGUI/Interaction/Sound Volume")]
public class UISoundVolume : MonoBehaviour
{
	// Token: 0x06000984 RID: 2436 RVA: 0x000317BA File Offset: 0x0002F9BA
	private void Awake()
	{
		UISlider component = base.GetComponent<UISlider>();
		component.value = NGUITools.soundVolume;
		EventDelegate.Add(component.onChange, new EventDelegate.Callback(this.OnChange));
	}

	// Token: 0x06000985 RID: 2437 RVA: 0x000317E4 File Offset: 0x0002F9E4
	private void OnChange()
	{
		NGUITools.soundVolume = UIProgressBar.current.value;
	}
}
