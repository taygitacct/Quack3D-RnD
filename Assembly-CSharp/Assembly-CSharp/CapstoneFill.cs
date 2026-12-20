using System;
using UnityEngine;

// Token: 0x020005C0 RID: 1472
public class CapstoneFill : MonoBehaviour
{
	// Token: 0x060024BA RID: 9402 RVA: 0x000D75AA File Offset: 0x000D57AA
	public static void Show()
	{
		UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/CapstoneFill"), UIManager.Instance.transform);
	}

	// Token: 0x060024BB RID: 9403 RVA: 0x000D75C8 File Offset: 0x000D57C8
	private void Start()
	{
		Item item;
		if (Entities.Instance.me.Level == Session.MyPlayerData.EndGame)
		{
			item = Items.Get(Session.MyPlayerData.InfusedCapstoneItemID);
		}
		else
		{
			item = Items.Get(Session.MyPlayerData.CapstoneItemID);
		}
		this.SkillIcon.spriteName = item.Icon;
		this.IconFg.spriteName = item.IconFg;
		this.NameLabel.text = "Capstones Awarded!";
		this.DescriptionLabel.text = string.Format("Reward: {0}x {1}s!", Session.MyPlayerData.CapstonesPerLevelUp, item.Name);
	}

	// Token: 0x060024BC RID: 9404 RVA: 0x000D766E File Offset: 0x000D586E
	private void Remove()
	{
		UnityEngine.Object.Destroy(base.transform.parent.gameObject);
	}

	// Token: 0x060024BD RID: 9405 RVA: 0x000D7685 File Offset: 0x000D5885
	private void ActivateParticles()
	{
	}

	// Token: 0x040022D9 RID: 8921
	public Animator Anime;

	// Token: 0x040022DA RID: 8922
	public ParticleSystem ParticleSystem;

	// Token: 0x040022DB RID: 8923
	public GameObject ClassRankItemTemplate;

	// Token: 0x040022DC RID: 8924
	public UILabel NameLabel;

	// Token: 0x040022DD RID: 8925
	public UILabel DescriptionLabel;

	// Token: 0x040022DE RID: 8926
	public UISprite SkillIcon;

	// Token: 0x040022DF RID: 8927
	public UISprite IconFg;
}
