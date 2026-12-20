using System;
using UnityEngine;

// Token: 0x02000637 RID: 1591
public class WarBar : MonoBehaviour
{
	// Token: 0x060028DE RID: 10462 RVA: 0x000EF320 File Offset: 0x000ED520
	public void Init(War war)
	{
		this.teamBadge = war.TeamBadge;
		this.Label.text = war.Name;
		this.Slider.value = war.ProgressPercent;
		this.Fill.color = war.ColorFill.ToColor32();
		this.FrameLeft.color = (this.FrameRight.color = war.ColorFrame.ToColor32());
		this.Label.color = war.ColorText.ToColor32();
		this.Label.text = war.Name;
		UILabel label = this.Label;
		label.text += (war.IsWinner ? " (Winner)" : (" (" + ((int)((float)war.Progress * 100f / (float)war.Target)).ToString() + "%)"));
		this.refreshBadgeFlag();
	}

	// Token: 0x060028DF RID: 10463 RVA: 0x000EF423 File Offset: 0x000ED623
	private void refreshBadgeFlag()
	{
		if (this.teamBadge == null)
		{
			return;
		}
		this.TeamFlag.SetActive(Session.MyPlayerData.HasBadge(this.teamBadge));
	}

	// Token: 0x060028E0 RID: 10464 RVA: 0x000EF449 File Offset: 0x000ED649
	private void OnEnable()
	{
		Session.MyPlayerData.BitFlagUpdated += this.OnBitFlagUpdated;
	}

	// Token: 0x060028E1 RID: 10465 RVA: 0x000EF461 File Offset: 0x000ED661
	private void OnDisable()
	{
		Session.MyPlayerData.BitFlagUpdated -= this.OnBitFlagUpdated;
	}

	// Token: 0x060028E2 RID: 10466 RVA: 0x000EF479 File Offset: 0x000ED679
	private void OnBitFlagUpdated(string flagName, byte index, bool value)
	{
		if (this.teamBadge == null)
		{
			return;
		}
		if (this.teamBadge.BitFlagName == flagName && this.teamBadge.BitFlagIndex == (int)index)
		{
			this.refreshBadgeFlag();
		}
	}

	// Token: 0x040026AA RID: 9898
	public UISprite Icon;

	// Token: 0x040026AB RID: 9899
	public UILabel Label;

	// Token: 0x040026AC RID: 9900
	public UISlider Slider;

	// Token: 0x040026AD RID: 9901
	public UISprite Fill;

	// Token: 0x040026AE RID: 9902
	public UISprite FrameLeft;

	// Token: 0x040026AF RID: 9903
	public UISprite FrameRight;

	// Token: 0x040026B0 RID: 9904
	public GameObject TeamFlag;

	// Token: 0x040026B1 RID: 9905
	private Badge teamBadge;
}
