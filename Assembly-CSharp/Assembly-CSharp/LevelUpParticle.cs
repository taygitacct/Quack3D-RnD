using System;
using TMPro;
using UnityEngine;

// Token: 0x02000062 RID: 98
public class LevelUpParticle : MonoBehaviour
{
	// Token: 0x06000258 RID: 600 RVA: 0x0000FA44 File Offset: 0x0000DC44
	private void Start()
	{
		if (this.frontText)
		{
			this.frontText.text = (base.transform.parent.GetComponent<EntityController>().Entity.Level.ToString() ?? "");
		}
		base.Invoke("TurnOnShields", 5f);
		base.Invoke("TurnOffShield", 15f);
	}

	// Token: 0x06000259 RID: 601 RVA: 0x0000FAB4 File Offset: 0x0000DCB4
	private void TurnOnShields()
	{
		this.shield.SetActive(true);
		AudioManager.PlaySfx(new AudioClipSettings("SFX_LevelUP", SFXType.UI, 0f, null, base.transform, 0f, 1f, 0f, true, false, false, false, -1f, false));
	}

	// Token: 0x0600025A RID: 602 RVA: 0x0000FB02 File Offset: 0x0000DD02
	private void TurnOffShield()
	{
		this.swordAndShieldAnimator.SetTrigger("Finish");
	}

	// Token: 0x0600025B RID: 603 RVA: 0x0000FB14 File Offset: 0x0000DD14
	public void DestroyNow()
	{
		UnityEngine.Object.Destroy(base.gameObject);
	}

	// Token: 0x040001D4 RID: 468
	public TextMeshProUGUI frontText;

	// Token: 0x040001D5 RID: 469
	public GameObject shield;

	// Token: 0x040001D6 RID: 470
	public Animator swordAndShieldAnimator;
}
