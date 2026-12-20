using System;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000657 RID: 1623
public class UIClassRankItem : MonoBehaviour
{
	// Token: 0x06002A47 RID: 10823 RVA: 0x000F7E08 File Offset: 0x000F6008
	public void Init(ClassRankDetails rankDetails)
	{
		this.NameLabel.text = "Rank " + rankDetails.ClassRank.ToString();
		this.SkillIcon.spriteName = rankDetails.Icon;
		this.SkillIcon.spriteName = rankDetails.Icon;
		this.DescriptionLabel.text = rankDetails.GetDescription(false);
		bool flag = Session.MyPlayerData.GetClassRank(rankDetails.ClassID) >= rankDetails.ClassRank;
		this.LockIcon.gameObject.SetActive(!flag);
		this.Highlight.SetActive(rankDetails.ClassRank == 5 || rankDetails.ClassRank == 10);
		if (flag)
		{
			this.NameLabel.color = UIClassRankItem.UnlockedRankColor;
			this.DescriptionLabel.color = UIClassRankItem.UnlockedDescriptionColor;
			this.BackgroundImage.color = UIClassRankItem.UnlockedBackgroundColor;
			this.SkillIcon.color = Color.white;
			return;
		}
		this.NameLabel.color = UIClassRankItem.LockedRankColor;
		this.DescriptionLabel.color = UIClassRankItem.LockedDescriptionColor;
		this.BackgroundImage.color = UIClassRankItem.LockedBackgroundColor;
		this.SkillIcon.color = new Color(0.3f, 0.3f, 0.3f);
	}

	// Token: 0x04002807 RID: 10247
	private static readonly Color LockedBackgroundColor = new Color32(0, 0, 0, 100);

	// Token: 0x04002808 RID: 10248
	private static readonly Color UnlockedBackgroundColor = Color.clear;

	// Token: 0x04002809 RID: 10249
	private static readonly Color LockedRankColor = new Color32(byte.MaxValue, 195, 0, byte.MaxValue);

	// Token: 0x0400280A RID: 10250
	private static readonly Color UnlockedRankColor = Color.black;

	// Token: 0x0400280B RID: 10251
	private static readonly Color LockedDescriptionColor = Color.white;

	// Token: 0x0400280C RID: 10252
	private static readonly Color UnlockedDescriptionColor = new Color32(0, 0, 0, 200);

	// Token: 0x0400280D RID: 10253
	[FormerlySerializedAs("labelName")]
	public UILabel NameLabel;

	// Token: 0x0400280E RID: 10254
	[FormerlySerializedAs("labelDescription")]
	public UILabel DescriptionLabel;

	// Token: 0x0400280F RID: 10255
	[FormerlySerializedAs("sprite")]
	public UISprite SkillIcon;

	// Token: 0x04002810 RID: 10256
	[FormerlySerializedAs("sprite")]
	public UISprite IconFg;

	// Token: 0x04002811 RID: 10257
	public UISprite LockIcon;

	// Token: 0x04002812 RID: 10258
	public UISprite BackgroundImage;

	// Token: 0x04002813 RID: 10259
	public GameObject Highlight;
}
