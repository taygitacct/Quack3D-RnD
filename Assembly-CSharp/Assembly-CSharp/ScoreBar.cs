using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200025B RID: 603
public class ScoreBar : MonoBehaviour
{
	// Token: 0x0600100C RID: 4108 RVA: 0x0005DD30 File Offset: 0x0005BF30
	public void Init()
	{
		this.team1Meter.fillAmount = 0f;
		this.team2Meter.fillAmount = 0f;
		this.team1Point0.gameObject.SetActive(false);
		this.team1Point1.gameObject.SetActive(false);
		this.team2Point0.gameObject.SetActive(false);
		this.team2Point1.gameObject.SetActive(false);
	}

	// Token: 0x0600100D RID: 4109 RVA: 0x0005DDA1 File Offset: 0x0005BFA1
	public void Update()
	{
		this.UpdateTeam1Meter();
		this.UpdateTeam2Meter();
	}

	// Token: 0x0600100E RID: 4110 RVA: 0x0005DDAF File Offset: 0x0005BFAF
	public void UpdateScore()
	{
		this.UpdateTeam1Score();
		this.UpdateTeam1Icon();
		this.UpdateTeam2Score();
		this.UpdateTeam2Icon();
	}

	// Token: 0x0600100F RID: 4111 RVA: 0x0005DDCC File Offset: 0x0005BFCC
	private void UpdateTeam1Meter()
	{
		this.team1NPCTarget = Entities.Instance.GetNpcBySpawnId(Scoreboard.GetTeamNPC(1));
		if (this.team1NPCTarget != null && this.team1NPCTarget.Spawn != null && this.team1NPCTarget.serverState != Entity.State.Dead)
		{
			if (this.isTeam1MeterEmptying)
			{
				this.StopEmptyTeam1Meter();
				this.isTeam1MeterEmptying = false;
			}
			if (this.isTeam1MeterFull)
			{
				this.team1Meter.fillAmount = this.team1NPCTarget.HealthPercent;
				return;
			}
			this.team1Meter.fillAmount += 2f * Time.deltaTime;
			if (this.team1Meter.fillAmount >= this.team1NPCTarget.HealthPercent)
			{
				this.isTeam1MeterFull = true;
				return;
			}
		}
		else
		{
			this.team1Meter.fillAmount = 0f;
		}
	}

	// Token: 0x06001010 RID: 4112 RVA: 0x0005DE9C File Offset: 0x0005C09C
	private void UpdateTeam2Meter()
	{
		this.team2NPCTarget = Entities.Instance.GetNpcBySpawnId(Scoreboard.GetTeamNPC(2));
		if (this.team2NPCTarget != null && this.team2NPCTarget.Spawn != null && this.team2NPCTarget.serverState != Entity.State.Dead)
		{
			if (this.isTeam2MeterEmptying)
			{
				this.StopEmptyTeam2Meter();
				this.isTeam2MeterEmptying = false;
			}
			if (this.isTeam2MeterFull)
			{
				this.team2Meter.fillAmount = this.team2NPCTarget.HealthPercent;
				return;
			}
			this.team2Meter.fillAmount += 2f * Time.deltaTime;
			if (this.team2Meter.fillAmount >= this.team2NPCTarget.HealthPercent)
			{
				this.isTeam2MeterFull = true;
				return;
			}
		}
		else
		{
			this.team2Meter.fillAmount = 0f;
		}
	}

	// Token: 0x06001011 RID: 4113 RVA: 0x0005DF6C File Offset: 0x0005C16C
	private void UpdateTeam1Score()
	{
		if (this.team1CurrentScore != Scoreboard.GetTeamScore(1))
		{
			this.team1CurrentScore = Scoreboard.GetTeamScore(1);
			if (base.gameObject.activeSelf)
			{
				this.StopEmptyTeam1Meter();
				this.emptyTeam1Meter = base.StartCoroutine(this.EmptyTeam1Meter(1f));
			}
		}
		else if (base.gameObject.activeSelf)
		{
			this.StopEmptyTeam1Meter();
			this.emptyTeam1Meter = base.StartCoroutine(this.EmptyTeam1Meter(0f));
		}
		this.isTeam1MeterFull = false;
	}

	// Token: 0x06001012 RID: 4114 RVA: 0x0005DFF0 File Offset: 0x0005C1F0
	private void UpdateTeam2Score()
	{
		if (this.team2CurrentScore != Scoreboard.GetTeamScore(2))
		{
			this.team2CurrentScore = Scoreboard.GetTeamScore(2);
			if (base.gameObject.activeSelf)
			{
				this.StopEmptyTeam2Meter();
				base.StartCoroutine(this.EmptyTeam2Meter(1f));
			}
		}
		else if (base.gameObject.activeSelf)
		{
			this.StopEmptyTeam2Meter();
			this.emptyTeam2Meter = base.StartCoroutine(this.EmptyTeam2Meter(0f));
		}
		this.isTeam2MeterFull = false;
	}

	// Token: 0x06001013 RID: 4115 RVA: 0x0005E070 File Offset: 0x0005C270
	private void UpdateTeam1Icon()
	{
		if (this.team1CurrentScore == 1)
		{
			this.team1Point0.gameObject.SetActive(true);
			this.team1Point1.gameObject.SetActive(false);
			return;
		}
		if (this.team1CurrentScore == 2)
		{
			this.team1Point0.gameObject.SetActive(true);
			this.team1Point1.gameObject.SetActive(true);
		}
	}

	// Token: 0x06001014 RID: 4116 RVA: 0x0005E0D4 File Offset: 0x0005C2D4
	private void UpdateTeam2Icon()
	{
		if (this.team2CurrentScore == 1)
		{
			this.team2Point0.gameObject.SetActive(true);
			this.team2Point1.gameObject.SetActive(false);
			return;
		}
		if (this.team2CurrentScore == 2)
		{
			this.team2Point0.gameObject.SetActive(true);
			this.team2Point1.gameObject.SetActive(true);
		}
	}

	// Token: 0x06001015 RID: 4117 RVA: 0x0005E138 File Offset: 0x0005C338
	private IEnumerator EmptyTeam1Meter(float delay = 0f)
	{
		this.isTeam1MeterEmptying = true;
		float elapsed = 0f;
		while (elapsed < delay)
		{
			elapsed += Time.deltaTime;
			yield return null;
		}
		while (this.team1Meter.fillAmount > 0f && this.isTeam1MeterEmptying)
		{
			this.team1Meter.fillAmount -= 2f * Time.deltaTime;
			if (this.team1Meter.fillAmount < 0f)
			{
				this.team1Meter.fillAmount = 0f;
			}
			yield return null;
		}
		this.isTeam1MeterEmptying = false;
		yield break;
	}

	// Token: 0x06001016 RID: 4118 RVA: 0x0005E14E File Offset: 0x0005C34E
	private IEnumerator EmptyTeam2Meter(float delay = 0f)
	{
		this.isTeam2MeterEmptying = true;
		float elapsed = 0f;
		while (elapsed < delay)
		{
			elapsed += Time.deltaTime;
			yield return null;
		}
		while (this.team2Meter.fillAmount > 0f && this.isTeam2MeterEmptying)
		{
			this.team2Meter.fillAmount -= 2f * Time.deltaTime;
			if (this.team2Meter.fillAmount < 0f)
			{
				this.team2Meter.fillAmount = 0f;
			}
			yield return null;
		}
		this.isTeam2MeterEmptying = false;
		yield break;
	}

	// Token: 0x06001017 RID: 4119 RVA: 0x0005E164 File Offset: 0x0005C364
	private void StopEmptyTeam1Meter()
	{
		if (this.emptyTeam1Meter != null)
		{
			base.StopCoroutine(this.emptyTeam1Meter);
			this.emptyTeam1Meter = null;
		}
	}

	// Token: 0x06001018 RID: 4120 RVA: 0x0005E181 File Offset: 0x0005C381
	private void StopEmptyTeam2Meter()
	{
		if (this.emptyTeam2Meter != null)
		{
			base.StopCoroutine(this.emptyTeam2Meter);
			this.emptyTeam2Meter = null;
		}
	}

	// Token: 0x04000BDB RID: 3035
	private const float meterFillRate = 2f;

	// Token: 0x04000BDC RID: 3036
	public UISprite team1Meter;

	// Token: 0x04000BDD RID: 3037
	public UISprite team1Point0;

	// Token: 0x04000BDE RID: 3038
	public UISprite team1Point1;

	// Token: 0x04000BDF RID: 3039
	public UISprite team2Meter;

	// Token: 0x04000BE0 RID: 3040
	public UISprite team2Point0;

	// Token: 0x04000BE1 RID: 3041
	public UISprite team2Point1;

	// Token: 0x04000BE2 RID: 3042
	private int team1CurrentScore;

	// Token: 0x04000BE3 RID: 3043
	private int team2CurrentScore;

	// Token: 0x04000BE4 RID: 3044
	private bool isTeam1MeterFull;

	// Token: 0x04000BE5 RID: 3045
	private bool isTeam2MeterFull;

	// Token: 0x04000BE6 RID: 3046
	private bool isTeam1MeterEmptying;

	// Token: 0x04000BE7 RID: 3047
	private bool isTeam2MeterEmptying;

	// Token: 0x04000BE8 RID: 3048
	private NPC team1NPCTarget;

	// Token: 0x04000BE9 RID: 3049
	private NPC team2NPCTarget;

	// Token: 0x04000BEA RID: 3050
	private Coroutine emptyTeam1Meter;

	// Token: 0x04000BEB RID: 3051
	private Coroutine emptyTeam2Meter;
}
