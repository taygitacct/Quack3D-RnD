using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200076C RID: 1900
public class UIPvpMatchReward : MonoBehaviour
{
	// Token: 0x0600371F RID: 14111 RVA: 0x00181D40 File Offset: 0x0017FF40
	public void Init(int reward)
	{
		if (!this.resourcesLoaded)
		{
			this.LoadResources();
		}
		this.label.text = ArtixString.AddCommas(reward);
	}

	// Token: 0x06003720 RID: 14112 RVA: 0x00181D61 File Offset: 0x0017FF61
	public void OnTooltip(bool show)
	{
		if (show)
		{
			this.toolTip.Show();
			return;
		}
		this.toolTip.Hide();
	}

	// Token: 0x06003721 RID: 14113 RVA: 0x00181D7D File Offset: 0x0017FF7D
	public void Show(float delay)
	{
		base.StartCoroutine(this.FloatAndAppear(delay));
	}

	// Token: 0x06003722 RID: 14114 RVA: 0x00181D8D File Offset: 0x0017FF8D
	public void Hide()
	{
		base.StopAllCoroutines();
	}

	// Token: 0x06003723 RID: 14115 RVA: 0x00181D98 File Offset: 0x0017FF98
	private void LoadResources()
	{
		this.toolTipPrefab = (UnityEngine.Object.Instantiate(Resources.Load("UIElements/Pvp/ToolTips/" + this.ToolTipPrefabPaths[this.rewardType]), base.transform) as GameObject);
		this.toolTip = this.toolTipPrefab.GetComponent<UIPvpMatchToolTip>();
		this.trigger = base.GetComponent<BoxCollider2D>();
		this.trigger.enabled = false;
		this.end = base.transform.localPosition;
		this.start = this.end - this.InitialOffset;
		this.resourcesLoaded = true;
	}

	// Token: 0x06003724 RID: 14116 RVA: 0x00181E33 File Offset: 0x00180033
	private IEnumerator FloatAndAppear(float delay)
	{
		this.label.alpha = 0f;
		this.sprite.alpha = 0f;
		yield return new WaitForEndOfFrame();
		yield return new WaitForEndOfFrame();
		base.transform.localPosition = this.start;
		yield return new WaitForSeconds(delay);
		for (;;)
		{
			float num = Time.deltaTime / 0.65f;
			this.label.alpha += num;
			this.sprite.alpha += num;
			base.transform.localPosition += new Vector3(0f, num * 100f, 0f);
			if (this.label.alpha >= 1f)
			{
				break;
			}
			yield return null;
		}
		this.label.alpha = 1f;
		this.sprite.alpha = 1f;
		base.transform.localPosition = this.end;
		base.StartCoroutine(this.ScaleUp());
		yield break;
	}

	// Token: 0x06003725 RID: 14117 RVA: 0x00181E49 File Offset: 0x00180049
	private IEnumerator ScaleUp()
	{
		for (;;)
		{
			float num = Time.deltaTime / 0.25f;
			base.transform.localScale += new Vector3(num, num, num);
			if (base.transform.localScale.x >= 1.5f)
			{
				break;
			}
			yield return null;
		}
		base.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
		base.StartCoroutine(this.ScaleDown());
		yield break;
	}

	// Token: 0x06003726 RID: 14118 RVA: 0x00181E58 File Offset: 0x00180058
	private IEnumerator ScaleDown()
	{
		for (;;)
		{
			float num = Time.deltaTime / 0.25f;
			base.transform.localScale -= new Vector3(num, num, num);
			if (base.transform.localScale.x <= 1f)
			{
				break;
			}
			yield return null;
		}
		base.transform.localScale = new Vector3(1f, 1f, 1f);
		this.trigger.enabled = true;
		yield break;
	}

	// Token: 0x04003507 RID: 13575
	private const float FloatAndAppearTime = 0.65f;

	// Token: 0x04003508 RID: 13576
	private const float Offset = 100f;

	// Token: 0x04003509 RID: 13577
	private const float ScaleTime = 0.25f;

	// Token: 0x0400350A RID: 13578
	private const float ScaleMax = 1.5f;

	// Token: 0x0400350B RID: 13579
	private const float ScaleMin = 1f;

	// Token: 0x0400350C RID: 13580
	private readonly Vector3 InitialOffset = new Vector3(0f, 100f, 0f);

	// Token: 0x0400350D RID: 13581
	private readonly Dictionary<PvpMatchRewardType, string> ToolTipPrefabPaths = new Dictionary<PvpMatchRewardType, string>
	{
		{
			PvpMatchRewardType.Gold,
			"UIPvpMatchToolTip_Gold"
		},
		{
			PvpMatchRewardType.MarkOfGlory,
			"UIPvpMatchToolTip_MarkOfGlory"
		},
		{
			PvpMatchRewardType.XP,
			"UIPvpMatchToolTip_XP"
		},
		{
			PvpMatchRewardType.ClassXP,
			"UIPvpMatchToolTip_ClassXP"
		},
		{
			PvpMatchRewardType.Glory,
			"UIPvpMatchToolTip_Glory"
		}
	};

	// Token: 0x0400350E RID: 13582
	[SerializeField]
	private PvpMatchRewardType rewardType;

	// Token: 0x0400350F RID: 13583
	[SerializeField]
	private UILabel label;

	// Token: 0x04003510 RID: 13584
	[SerializeField]
	private UISprite sprite;

	// Token: 0x04003511 RID: 13585
	private UIPvpMatchToolTip toolTip;

	// Token: 0x04003512 RID: 13586
	private BoxCollider2D trigger;

	// Token: 0x04003513 RID: 13587
	private GameObject toolTipPrefab;

	// Token: 0x04003514 RID: 13588
	private Vector3 end;

	// Token: 0x04003515 RID: 13589
	private Vector3 start;

	// Token: 0x04003516 RID: 13590
	private bool resourcesLoaded;
}
