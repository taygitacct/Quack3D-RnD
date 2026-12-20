using System;
using StatCurves;
using TMPro;
using UnityEngine;

// Token: 0x02000055 RID: 85
public class FishingUpParticle : MonoBehaviour
{
	// Token: 0x06000231 RID: 561 RVA: 0x0000F1E4 File Offset: 0x0000D3E4
	private void Start()
	{
		if (this.frontText)
		{
			this.frontText.text = ((base.transform.parent.GetComponent<EntityController>().Entity as Player).tradeSkillLevel[TradeSkillType.Fishing].ToString() ?? "");
		}
		base.Invoke("TurnOnShields", 5f);
		base.Invoke("TurnOffShield", 15f);
	}

	// Token: 0x06000232 RID: 562 RVA: 0x0000F260 File Offset: 0x0000D460
	private void TurnOnShields()
	{
		this.shield.SetActive(true);
		AudioManager.PlaySfx(new AudioClipSettings("SFX_LevelUP", SFXType.UI, 0f, null, base.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
	}

	// Token: 0x06000233 RID: 563 RVA: 0x0000F2AE File Offset: 0x0000D4AE
	private void TurnOffShield()
	{
		this.swordAndShieldAnimator.SetTrigger("Finish");
	}

	// Token: 0x06000234 RID: 564 RVA: 0x0000F2C0 File Offset: 0x0000D4C0
	public void DestroyNow()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x040001AD RID: 429
	public TextMeshProUGUI frontText;

	// Token: 0x040001AE RID: 430
	public GameObject shield;

	// Token: 0x040001AF RID: 431
	public Animator swordAndShieldAnimator;
}
