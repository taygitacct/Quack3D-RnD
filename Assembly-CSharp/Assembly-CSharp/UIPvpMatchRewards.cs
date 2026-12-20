using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200076D RID: 1901
public class UIPvpMatchRewards : MonoBehaviour
{
	// Token: 0x06003728 RID: 14120 RVA: 0x00181EDC File Offset: 0x001800DC
	private void OnEnable()
	{
		this.glow.alpha = 0.6f;
		base.StartCoroutine(this.IncreaseGlow());
	}

	// Token: 0x06003729 RID: 14121 RVA: 0x00181EFB File Offset: 0x001800FB
	private void OnDisable()
	{
		base.StopAllCoroutines();
	}

	// Token: 0x0600372A RID: 14122 RVA: 0x00181F03 File Offset: 0x00180103
	public void Init(Dictionary<PvpMatchRewardType, int> rewards)
	{
		this.ClearRewards();
		this.AddRewards(rewards);
	}

	// Token: 0x0600372B RID: 14123 RVA: 0x00181F14 File Offset: 0x00180114
	public void Show()
	{
		int num = 0;
		foreach (PvpMatchRewardType key in this.rewardPrefabs.Keys)
		{
			this.rewardPrefabs[key].GetComponent<UIPvpMatchReward>().Show(0.25f * (float)num);
			num++;
		}
	}

	// Token: 0x0600372C RID: 14124 RVA: 0x00181F8C File Offset: 0x0018018C
	public void Hide()
	{
		foreach (PvpMatchRewardType key in this.rewardPrefabs.Keys)
		{
			this.rewardPrefabs[key].GetComponent<UIPvpMatchReward>().Hide();
		}
	}

	// Token: 0x0600372D RID: 14125 RVA: 0x00181FF4 File Offset: 0x001801F4
	private void ClearRewards()
	{
		foreach (PvpMatchRewardType key in this.rewardPrefabs.Keys)
		{
			this.rewardPrefabs[key].SetActive(false);
			UnityEngine.Object.Destroy(this.rewardPrefabs[key]);
		}
		this.rewardPrefabs.Clear();
	}

	// Token: 0x0600372E RID: 14126 RVA: 0x00182074 File Offset: 0x00180274
	private void AddRewards(Dictionary<PvpMatchRewardType, int> rewards)
	{
		foreach (PvpMatchRewardType key in rewards.Keys)
		{
			GameObject value = UnityEngine.Object.Instantiate<GameObject>(Resources.Load("UIElements/Pvp/Rewards/" + this.rewardPrefabPaths[key]) as GameObject, this.grid.transform);
			this.rewardPrefabs.Add(key, value);
		}
		this.grid.Reposition();
		foreach (PvpMatchRewardType key2 in this.rewardPrefabs.Keys)
		{
			this.rewardPrefabs[key2].GetComponent<UIPvpMatchReward>().Init(rewards[key2]);
		}
	}

	// Token: 0x0600372F RID: 14127 RVA: 0x0018216C File Offset: 0x0018036C
	private float GetRandomGlowAlpha()
	{
		return UnityEngine.Random.Range(0.6f, 1f);
	}

	// Token: 0x06003730 RID: 14128 RVA: 0x0018217D File Offset: 0x0018037D
	private float GetRandomGlowSpeed()
	{
		return UnityEngine.Random.Range(0.05f, 0.15f);
	}

	// Token: 0x06003731 RID: 14129 RVA: 0x0018218E File Offset: 0x0018038E
	private IEnumerator IncreaseGlow()
	{
		float glowAlpha = this.GetRandomGlowAlpha();
		float glowSpeed = this.GetRandomGlowSpeed();
		for (;;)
		{
			this.glow.alpha += Time.deltaTime * glowSpeed;
			if (this.glow.alpha >= glowAlpha)
			{
				break;
			}
			yield return null;
		}
		this.glow.alpha = glowAlpha;
		base.StartCoroutine(this.DecreaseGlow());
		yield break;
	}

	// Token: 0x06003732 RID: 14130 RVA: 0x0018219D File Offset: 0x0018039D
	private IEnumerator DecreaseGlow()
	{
		float glowAlpha = this.GetRandomGlowAlpha();
		float glowSpeed = this.GetRandomGlowSpeed();
		for (;;)
		{
			this.glow.alpha -= Time.deltaTime * glowSpeed;
			if (this.glow.alpha <= glowAlpha)
			{
				break;
			}
			yield return null;
		}
		this.glow.alpha = glowAlpha;
		base.StartCoroutine(this.IncreaseGlow());
		yield break;
	}

	// Token: 0x04003517 RID: 13591
	private const float MaxGlowAlpha = 1f;

	// Token: 0x04003518 RID: 13592
	private const float MinGlowAlpha = 0.6f;

	// Token: 0x04003519 RID: 13593
	private const float MaxGlowSpeed = 0.15f;

	// Token: 0x0400351A RID: 13594
	private const float MinGlowSpeed = 0.05f;

	// Token: 0x0400351B RID: 13595
	private const float RewardDelay = 0.25f;

	// Token: 0x0400351C RID: 13596
	private const string RewardsPath = "UIElements/Pvp/Rewards/";

	// Token: 0x0400351D RID: 13597
	private readonly Dictionary<PvpMatchRewardType, string> rewardPrefabPaths = new Dictionary<PvpMatchRewardType, string>
	{
		{
			PvpMatchRewardType.Gold,
			"UIPvpMatchReward_Gold"
		},
		{
			PvpMatchRewardType.MarkOfGlory,
			"UIPvpMatchReward_MarkOfGlory"
		},
		{
			PvpMatchRewardType.XP,
			"UIPvpMatchReward_XP"
		},
		{
			PvpMatchRewardType.ClassXP,
			"UIPvpMatchReward_ClassXP"
		},
		{
			PvpMatchRewardType.Glory,
			"UIPvpMatchReward_Glory"
		}
	};

	// Token: 0x0400351E RID: 13598
	[SerializeField]
	private UISprite glow;

	// Token: 0x0400351F RID: 13599
	[SerializeField]
	private UIGrid grid;

	// Token: 0x04003520 RID: 13600
	private Dictionary<PvpMatchRewardType, GameObject> rewardPrefabs = new Dictionary<PvpMatchRewardType, GameObject>();
}
