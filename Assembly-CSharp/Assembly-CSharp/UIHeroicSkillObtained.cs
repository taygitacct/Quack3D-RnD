using System;
using UnityEngine;

// Token: 0x02000751 RID: 1873
public class UIHeroicSkillObtained : MonoBehaviour
{
	// Token: 0x06003641 RID: 13889 RVA: 0x0017D3D4 File Offset: 0x0017B5D4
	public static void Show(SpellTemplate spellT)
	{
		UIHeroicSkillObtained componentInChildren = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/HeroicSkillObtained"), UIManager.Instance.transform).GetComponentInChildren<UIHeroicSkillObtained>();
		componentInChildren.SkillIcon.spriteName = spellT.icon;
		componentInChildren.DescriptionLabel.text = spellT.name;
		AudioManager.PlaySfx(new AudioClipSettings("sfx_engine_powerhit", SFXType.NotClassified, 0f, null, null, 0f, 1f, 0f, true, false, false, false, -1f, false));
	}

	// Token: 0x06003642 RID: 13890 RVA: 0x0017D451 File Offset: 0x0017B651
	private void Remove()
	{
		UnityEngine.Object.Destroy(base.transform.parent.gameObject);
	}

	// Token: 0x06003643 RID: 13891 RVA: 0x0017D468 File Offset: 0x0017B668
	private void ActivateParticles()
	{
	}

	// Token: 0x0400342B RID: 13355
	public UILabel DescriptionLabel;

	// Token: 0x0400342C RID: 13356
	public UISprite SkillIcon;
}
