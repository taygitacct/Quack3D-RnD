using System;
using UnityEngine;

// Token: 0x0200064A RID: 1610
[RequireComponent(typeof(UIButton))]
public class UIButtonSound : MonoBehaviour
{
	// Token: 0x060029B2 RID: 10674 RVA: 0x000F3562 File Offset: 0x000F1762
	private void Start()
	{
	}

	// Token: 0x060029B3 RID: 10675 RVA: 0x000F3564 File Offset: 0x000F1764
	public void OnClick()
	{
		switch (this.type)
		{
		case UIButtonSound.ButtonType.Silent:
		case UIButtonSound.ButtonType.VeryLight:
			break;
		case UIButtonSound.ButtonType.Light:
			AudioManager.PlaySfx("SFX_UI_Light");
			return;
		case UIButtonSound.ButtonType.Medium:
			AudioManager.PlaySfx("SFX_UI_Medium");
			return;
		case UIButtonSound.ButtonType.Heavy:
			AudioManager.PlaySfx("SFX_UI_Login");
			return;
		case UIButtonSound.ButtonType.Heaviest:
			AudioManager.PlaySfx("SFX_UI_Play");
			return;
		case UIButtonSound.ButtonType.Settings:
			AudioManager.PlaySfx("SFX_UI_Settings");
			break;
		default:
			return;
		}
	}

	// Token: 0x0400275B RID: 10075
	public UIButtonSound.ButtonType type = UIButtonSound.ButtonType.VeryLight;

	// Token: 0x02000C13 RID: 3091
	public enum ButtonType
	{
		// Token: 0x04004A31 RID: 18993
		Silent,
		// Token: 0x04004A32 RID: 18994
		VeryLight,
		// Token: 0x04004A33 RID: 18995
		Light,
		// Token: 0x04004A34 RID: 18996
		Medium,
		// Token: 0x04004A35 RID: 18997
		Heavy,
		// Token: 0x04004A36 RID: 18998
		Heaviest,
		// Token: 0x04004A37 RID: 18999
		Settings
	}
}
