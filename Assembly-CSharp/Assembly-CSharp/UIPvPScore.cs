using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000765 RID: 1893
public class UIPvPScore : MonoBehaviour
{
	// Token: 0x060036F7 RID: 14071 RVA: 0x00180C68 File Offset: 0x0017EE68
	private void Start()
	{
		if (UIPvPScore.instance == null)
		{
			UIPvPScore.instance = this;
			this.capStates = new List<int>
			{
				0,
				0,
				0
			};
			for (int i = 0; i < 100; i++)
			{
				this.capStates.Add(0);
			}
			UIPvPScore uipvPScore = UIPvPScore.instance;
			uipvPScore.captureProgressDel = (UIPvPScore.captureProgressUI)Delegate.Combine(uipvPScore.captureProgressDel, new UIPvPScore.captureProgressUI(this.OnUpdateCaptureProgress));
			return;
		}
		UnityEngine.Object.Destroy(this);
	}

	// Token: 0x060036F8 RID: 14072 RVA: 0x00180CF0 File Offset: 0x0017EEF0
	public void Show()
	{
		if (Game.Instance.AreaData.PvpType == PvpType.Siege)
		{
			this.siegeUI.Init();
			this.siegeUI.gameObject.SetActive(true);
		}
		else
		{
			this.capturePointUI.SetActive(true);
		}
		base.gameObject.SetActive(true);
	}

	// Token: 0x060036F9 RID: 14073 RVA: 0x00180D45 File Offset: 0x0017EF45
	public void Hide()
	{
		this.siegeUI.gameObject.SetActive(false);
		this.capturePointUI.SetActive(false);
		base.gameObject.SetActive(false);
	}

	// Token: 0x060036FA RID: 14074 RVA: 0x00180D70 File Offset: 0x0017EF70
	public void updateCaptureUI(List<int> states)
	{
		this.capStates = states;
		if (states != null)
		{
			for (int i = 0; i < states.Count - 1; i++)
			{
				int num = 0;
				if (states[i] != 0)
				{
					if (states[i] == Entities.Instance.me.teamID)
					{
						num = 1;
					}
					else
					{
						num = 2;
					}
				}
				if (i < this.pointSprites.Length)
				{
					this.pointSprites[i].color = this.captureColors[num];
					this.pointBorderSprites[i].color = this.captureColorsBorder[num];
				}
				UIPvPScore.changedCaptureState changedCaptureState = this.captureDel;
				if (changedCaptureState != null)
				{
					changedCaptureState(i, num);
				}
			}
		}
	}

	// Token: 0x060036FB RID: 14075 RVA: 0x00180E1C File Offset: 0x0017F01C
	public void updateCaptureProgressBar(int capID, List<float> vals)
	{
		if (this.capStates.Count > 1)
		{
			float num = 0f;
			int num2 = 0;
			int team = 0;
			for (int i = 0; i < vals.Count; i++)
			{
				if (vals[i] < 100f && vals[i] > num)
				{
					num = vals[i];
					num2 = i;
				}
			}
			if (this.capStates[capID - 1] == 0)
			{
				if (num2 == Entities.Instance.me.teamID)
				{
					team = 1;
				}
				else
				{
					team = 2;
				}
			}
			else if (capID < 4)
			{
				if (this.capStates[capID - 1] == Entities.Instance.me.teamID)
				{
					team = 2;
				}
				else
				{
					team = 1;
				}
			}
			UIPvPScore.captureProgressUI captureProgressUI = this.captureProgressDel;
			if (captureProgressUI == null)
			{
				return;
			}
			captureProgressUI(capID, num / 100f, team);
		}
	}

	// Token: 0x060036FC RID: 14076 RVA: 0x00180EE4 File Offset: 0x0017F0E4
	public void OnUpdateCaptureProgress(int pointID, float progress, int teamID)
	{
		if (pointID <= 3)
		{
			if (progress > 0.01f && progress < 0.99f)
			{
				this.captureProgressBars[pointID - 1].gameObject.SetActive(true);
				this.captureProgressBars[pointID - 1].value = progress;
				this.fillSprites[pointID - 1].color = this.captureColors[teamID];
				return;
			}
			this.captureProgressBars[pointID - 1].gameObject.SetActive(false);
		}
	}

	// Token: 0x060036FD RID: 14077 RVA: 0x00180F5C File Offset: 0x0017F15C
	public void updateScore(List<int> vals)
	{
		this.scoreFriendly.text = "";
		this.scoreEnemy.text = "";
		for (int i = 0; i < vals.Count; i++)
		{
			if (i == 0)
			{
				if (Entities.Instance.me.teamID == 1)
				{
					UILabel uilabel = this.scoreFriendly;
					uilabel.text = uilabel.text + vals[0].ToString() + "\n";
				}
				else
				{
					UILabel uilabel2 = this.scoreFriendly;
					uilabel2.text = uilabel2.text + vals[1].ToString() + "\n";
				}
			}
			else if (Entities.Instance.me.teamID == 1)
			{
				UILabel uilabel3 = this.scoreEnemy;
				uilabel3.text = uilabel3.text + vals[1].ToString() + "\n";
			}
			else
			{
				UILabel uilabel4 = this.scoreEnemy;
				uilabel4.text = uilabel4.text + vals[0].ToString() + "\n";
			}
		}
	}

	// Token: 0x060036FE RID: 14078 RVA: 0x00181078 File Offset: 0x0017F278
	public void startTimer(float startTime)
	{
		this.time = startTime;
		base.gameObject.SetActive(true);
		base.StopAllCoroutines();
		base.StartCoroutine(this.TickTimer());
	}

	// Token: 0x060036FF RID: 14079 RVA: 0x001810A0 File Offset: 0x0017F2A0
	public IEnumerator TickTimer()
	{
		while (this.time > 0f)
		{
			this.time -= 1f;
			this.updateTimer();
			yield return new WaitForSeconds(1f);
		}
		yield break;
	}

	// Token: 0x06003700 RID: 14080 RVA: 0x001810B0 File Offset: 0x0017F2B0
	public void updateTimer()
	{
		string str = Mathf.FloorToInt(this.time / 60f).ToString();
		int num = Mathf.FloorToInt(this.time % 60f);
		string str2;
		if (this.time > 0f)
		{
			str2 = ((num >= 10) ? num.ToString() : ("0" + num.ToString()));
		}
		else
		{
			str = "0";
			str2 = "00";
		}
		this.timeLabel.text = str + ":" + str2;
	}

	// Token: 0x06003701 RID: 14081 RVA: 0x00181144 File Offset: 0x0017F344
	public void OnEnable()
	{
		UIWidget component = UIGame.Instance.PortraitTarget.GetComponent<UIWidget>();
		component.bottomAnchor.Set(component.bottomAnchor.target, component.bottomAnchor.relative, (float)(component.bottomAnchor.absolute - 45));
		component.topAnchor.Set(component.topAnchor.target, component.topAnchor.relative, (float)(component.topAnchor.absolute - 45));
		component = UIGame.Instance.PortraitMob.GetComponent<UIWidget>();
		component.bottomAnchor.Set(component.bottomAnchor.target, component.bottomAnchor.relative, (float)(component.bottomAnchor.absolute - 45));
		component.topAnchor.Set(component.topAnchor.target, component.topAnchor.relative, (float)(component.topAnchor.absolute - 45));
		component = UIGame.Instance.PortraitNPC.GetComponent<UIWidget>();
		component.bottomAnchor.Set(component.bottomAnchor.target, component.bottomAnchor.relative, (float)(component.bottomAnchor.absolute - 45));
		component.topAnchor.Set(component.topAnchor.target, component.topAnchor.relative, (float)(component.topAnchor.absolute - 45));
		component = UIGame.Instance.PortraitBoss.GetComponent<UIWidget>();
		component.bottomAnchor.Set(component.bottomAnchor.target, component.bottomAnchor.relative, (float)(component.bottomAnchor.absolute - 45));
		component.topAnchor.Set(component.topAnchor.target, component.topAnchor.relative, (float)(component.topAnchor.absolute - 45));
		component = UIGame.Instance.PortraitResourceNode.GetComponent<UIWidget>();
		component.bottomAnchor.Set(component.bottomAnchor.target, component.bottomAnchor.relative, (float)(component.bottomAnchor.absolute - 45));
		component.topAnchor.Set(component.topAnchor.target, component.topAnchor.relative, (float)(component.topAnchor.absolute - 45));
		this.timeLabel.text = "10:00";
		for (int i = 0; i < this.pointSprites.Length; i++)
		{
			this.pointSprites[i].color = this.captureColors[0];
			this.pointBorderSprites[i].color = this.captureColorsBorder[0];
		}
		this.time = 600f;
		for (int j = 1; j < 4; j++)
		{
			this.OnUpdateCaptureProgress(j, 0f, 0);
		}
	}

	// Token: 0x06003702 RID: 14082 RVA: 0x001813FC File Offset: 0x0017F5FC
	public void OnDisable()
	{
		UIWidget component = UIGame.Instance.PortraitTarget.GetComponent<UIWidget>();
		component.bottomAnchor.Set(component.bottomAnchor.target, component.bottomAnchor.relative, (float)(component.bottomAnchor.absolute + 45));
		component.topAnchor.Set(component.topAnchor.target, component.topAnchor.relative, (float)(component.topAnchor.absolute + 45));
		component = UIGame.Instance.PortraitMob.GetComponent<UIWidget>();
		component.bottomAnchor.Set(component.bottomAnchor.target, component.bottomAnchor.relative, (float)(component.bottomAnchor.absolute + 45));
		component.topAnchor.Set(component.topAnchor.target, component.topAnchor.relative, (float)(component.topAnchor.absolute + 45));
		component = UIGame.Instance.PortraitNPC.GetComponent<UIWidget>();
		component.bottomAnchor.Set(component.bottomAnchor.target, component.bottomAnchor.relative, (float)(component.bottomAnchor.absolute + 45));
		component.topAnchor.Set(component.topAnchor.target, component.topAnchor.relative, (float)(component.topAnchor.absolute + 45));
		component = UIGame.Instance.PortraitBoss.GetComponent<UIWidget>();
		component.bottomAnchor.Set(component.bottomAnchor.target, component.bottomAnchor.relative, (float)(component.bottomAnchor.absolute + 45));
		component.topAnchor.Set(component.topAnchor.target, component.topAnchor.relative, (float)(component.topAnchor.absolute + 45));
		component = UIGame.Instance.PortraitResourceNode.GetComponent<UIWidget>();
		component.bottomAnchor.Set(component.bottomAnchor.target, component.bottomAnchor.relative, (float)(component.bottomAnchor.absolute + 45));
		component.topAnchor.Set(component.topAnchor.target, component.topAnchor.relative, (float)(component.topAnchor.absolute + 45));
	}

	// Token: 0x040034D1 RID: 13521
	public static UIPvPScore instance;

	// Token: 0x040034D2 RID: 13522
	public UILabel scoreFriendly;

	// Token: 0x040034D3 RID: 13523
	public UILabel scoreEnemy;

	// Token: 0x040034D4 RID: 13524
	public UISprite[] pointSprites;

	// Token: 0x040034D5 RID: 13525
	public UISprite[] pointBorderSprites;

	// Token: 0x040034D6 RID: 13526
	public UISlider[] captureProgressBars;

	// Token: 0x040034D7 RID: 13527
	public UISprite[] fillSprites;

	// Token: 0x040034D8 RID: 13528
	public UISprite[] siegeSprites;

	// Token: 0x040034D9 RID: 13529
	public Color[] captureColors;

	// Token: 0x040034DA RID: 13530
	public Color[] captureColorsBorder;

	// Token: 0x040034DB RID: 13531
	private Dictionary<int, List<float>> capturePointsCaptureProgress;

	// Token: 0x040034DC RID: 13532
	public List<int> capStates;

	// Token: 0x040034DD RID: 13533
	public UIPvPScore.changedCaptureState captureDel;

	// Token: 0x040034DE RID: 13534
	public UIPvPScore.captureProgressUI captureProgressDel;

	// Token: 0x040034DF RID: 13535
	public UILabel timeLabel;

	// Token: 0x040034E0 RID: 13536
	private float time;

	// Token: 0x040034E1 RID: 13537
	public UIPvPSiege siegeUI;

	// Token: 0x040034E2 RID: 13538
	public GameObject capturePointUI;

	// Token: 0x02000E10 RID: 3600
	// (Invoke) Token: 0x06004E04 RID: 19972
	public delegate void changedCaptureState(int captureID, int colorIndex);

	// Token: 0x02000E11 RID: 3601
	// (Invoke) Token: 0x06004E08 RID: 19976
	public delegate void captureProgressUI(int captureID, float progress, int team);
}
