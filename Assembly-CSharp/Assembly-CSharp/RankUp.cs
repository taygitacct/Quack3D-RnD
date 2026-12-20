using System;
using UnityEngine;

// Token: 0x0200060A RID: 1546
public class RankUp : MonoBehaviour
{
	// Token: 0x06002712 RID: 10002 RVA: 0x000E671A File Offset: 0x000E491A
	public static void Show()
	{
		UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/RankUp"), UIManager.Instance.transform);
	}

	// Token: 0x06002713 RID: 10003 RVA: 0x000E6738 File Offset: 0x000E4938
	private void Start()
	{
		CharClass currentClass = Session.MyPlayerData.CurrentClass;
		CombatClass combatClass = currentClass.ToCombatClass();
		ClassRankDetails classRankDetails2;
		if (!combatClass.ClassRankDetails.ContainsKey(currentClass.ClassRank))
		{
			ClassRankDetails classRankDetails = new ClassRankDetails();
			classRankDetails.ClassID = currentClass.ClassID;
			classRankDetails.ClassRank = Session.MyPlayerData.GetClassRank(currentClass.ClassID);
			classRankDetails.RewardID = combatClass.ClassTokenID;
			classRankDetails2 = classRankDetails;
			classRankDetails.RewardType = 2;
		}
		else
		{
			classRankDetails2 = combatClass.ClassRankDetails[currentClass.ClassRank];
		}
		ClassRankDetails classRankDetails3 = classRankDetails2;
		this.NameLabel.text = "Rank " + classRankDetails3.ClassRank.ToString();
		this.SkillIcon.spriteName = classRankDetails3.Icon;
		if (classRankDetails3.RewardID != 0 && classRankDetails3.RewardID == CombatClass.GetClassByID(classRankDetails3.ClassID).ClassTokenID)
		{
			this.SkillIcon.spriteName = Items.Get(classRankDetails3.RewardID).Icon;
			this.IconFg.spriteName = Items.Get(classRankDetails3.RewardID).IconFg;
			this.IconFg.gameObject.SetActive(true);
			this.DescriptionLabel.text = Items.Get(classRankDetails3.RewardID).Name + " x 25";
			return;
		}
		this.SkillIcon.spriteName = classRankDetails3.Icon;
		this.DescriptionLabel.text = classRankDetails3.GetDescription(true);
	}

	// Token: 0x06002714 RID: 10004 RVA: 0x000E689C File Offset: 0x000E4A9C
	private void Remove()
	{
		UnityEngine.Object.Destroy(base.transform.parent.gameObject);
	}

	// Token: 0x06002715 RID: 10005 RVA: 0x000E68B3 File Offset: 0x000E4AB3
	private void ActivateParticles()
	{
	}

	// Token: 0x040024EB RID: 9451
	public Animator Anime;

	// Token: 0x040024EC RID: 9452
	public ParticleSystem ParticleSystem;

	// Token: 0x040024ED RID: 9453
	public GameObject ClassRankItemTemplate;

	// Token: 0x040024EE RID: 9454
	public UILabel NameLabel;

	// Token: 0x040024EF RID: 9455
	public UILabel DescriptionLabel;

	// Token: 0x040024F0 RID: 9456
	public UISprite SkillIcon;

	// Token: 0x040024F1 RID: 9457
	public UISprite IconFg;
}
