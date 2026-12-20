using System;
using StatCurves;
using UnityEngine;

// Token: 0x02000641 RID: 1601
public class TradeSkillUp : MonoBehaviour
{
	// Token: 0x06002923 RID: 10531 RVA: 0x000F0FB0 File Offset: 0x000EF1B0
	public static void Show(TradeSkillType type)
	{
		UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/TradeSkillUp"), UIManager.Instance.transform).GetComponentInChildren<TradeSkillUp>().Init(type);
	}

	// Token: 0x06002924 RID: 10532 RVA: 0x000F0FD8 File Offset: 0x000EF1D8
	private void Init(TradeSkillType type)
	{
		string name = Enum.GetName(typeof(TradeSkillType), type);
		this.labelSkillUP.text = name + " UP!";
		this.labelSkillLevel.text = name + " Level Up";
		if (type == TradeSkillType.Fishing)
		{
			this.spriteIcon.spriteName = "Icon-FishingRod";
			return;
		}
		if (type != TradeSkillType.Mining)
		{
			return;
		}
		this.spriteIcon.spriteName = "Icon-FishingRod";
	}

	// Token: 0x06002925 RID: 10533 RVA: 0x000F1050 File Offset: 0x000EF250
	private void Remove()
	{
		UnityEngine.Object.Destroy(base.transform.parent.gameObject);
	}

	// Token: 0x06002926 RID: 10534 RVA: 0x000F1067 File Offset: 0x000EF267
	private void ActivateParticles()
	{
	}

	// Token: 0x040026F8 RID: 9976
	public Animator Anime;

	// Token: 0x040026F9 RID: 9977
	public UILabel labelDescription;

	// Token: 0x040026FA RID: 9978
	public UILabel labelSkillLevel;

	// Token: 0x040026FB RID: 9979
	public UILabel labelSkillUP;

	// Token: 0x040026FC RID: 9980
	public UISprite spriteIcon;
}
