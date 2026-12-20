using System;
using UnityEngine;

// Token: 0x0200063B RID: 1595
public class SystemPerformanceUI : MonoBehaviour
{
	// Token: 0x060028F1 RID: 10481 RVA: 0x000EFA4C File Offset: 0x000EDC4C
	private void Start()
	{
		this.wifiIcon.SetActive(false);
		this.cross.SetActive(false);
		this.exclamationMark.SetActive(false);
		this.pingText.gameObject.SetActive(false);
		this.wifiIconAnimator = this.wifiIcon.GetComponent<Animator>();
	}

	// Token: 0x060028F2 RID: 10482 RVA: 0x000EFAA0 File Offset: 0x000EDCA0
	private void Update()
	{
		float ping = Game.Instance.ping.GetPing();
		if (ping == this.lastPing)
		{
			return;
		}
		if (Game.Instance.ping.GetPing() >= (float)(Session.MyPlayerData.LatencyNotifyThreshold * 2))
		{
			this.ShowLostConnection();
		}
		else if (Game.Instance.ping.GetPing() >= (float)Session.MyPlayerData.LatencyNotifyThreshold)
		{
			this.ShowPoorConnection();
		}
		else
		{
			this.ShowGoodConnection();
		}
		this.lastPing = ping;
	}

	// Token: 0x060028F3 RID: 10483 RVA: 0x000EFB20 File Offset: 0x000EDD20
	private void ShowLostConnection()
	{
		this.wifiIconAnimator.SetBool("Flash", true);
		this.wifiIcon.SetActive(true);
		this.pingText.gameObject.SetActive(false);
		this.exclamationMark.SetActive(false);
		this.cross.SetActive(true);
		if (!this.isMobile && this.lastExecutedStatement != LastExecutedStatement.NoConnection)
		{
			this.RepositionGrids();
		}
		this.lastExecutedStatement = LastExecutedStatement.NoConnection;
	}

	// Token: 0x060028F4 RID: 10484 RVA: 0x000EFB90 File Offset: 0x000EDD90
	private void ShowPoorConnection()
	{
		this.wifiIconAnimator.SetBool("Flash", true);
		this.wifiIcon.SetActive(true);
		this.pingText.gameObject.SetActive(true);
		this.exclamationMark.SetActive(true);
		this.cross.SetActive(false);
		this.pingText.text = Game.Instance.ping.GetPing().ToString("0") + "ms";
		if (!this.isMobile && this.lastExecutedStatement != LastExecutedStatement.PoorConnection)
		{
			this.RepositionGrids();
		}
		this.lastExecutedStatement = LastExecutedStatement.PoorConnection;
	}

	// Token: 0x060028F5 RID: 10485 RVA: 0x000EFC34 File Offset: 0x000EDE34
	private void ShowGoodConnection()
	{
		this.wifiIconAnimator.SetBool("Flash", false);
		if (!SettingsManager.LatencyMonitor)
		{
			this.wifiIcon.SetActive(false);
			this.pingText.gameObject.SetActive(false);
			this.exclamationMark.SetActive(false);
			this.cross.SetActive(false);
			if (!this.isMobile && this.lastExecutedStatement != LastExecutedStatement.StableConnection)
			{
				this.RepositionGrids();
			}
			this.lastExecutedStatement = LastExecutedStatement.StableConnection;
			return;
		}
		this.wifiIcon.SetActive(true);
		this.pingText.gameObject.SetActive(true);
		this.exclamationMark.SetActive(false);
		this.cross.SetActive(false);
		if (!this.isMobile && this.lastExecutedStatement != LastExecutedStatement.StableConnection)
		{
			this.RepositionGrids();
		}
		this.lastExecutedStatement = LastExecutedStatement.StableConnection;
		this.pingText.text = ((int)Game.Instance.ping.GetPing()).ToString() + "ms";
	}

	// Token: 0x060028F6 RID: 10486 RVA: 0x000EFD32 File Offset: 0x000EDF32
	private void RepositionGrids()
	{
		this.notificationGrid.Reposition();
		this.pingGrid.Reposition();
	}

	// Token: 0x040026C8 RID: 9928
	public bool isMobile;

	// Token: 0x040026C9 RID: 9929
	public GameObject wifiIcon;

	// Token: 0x040026CA RID: 9930
	public GameObject exclamationMark;

	// Token: 0x040026CB RID: 9931
	public GameObject cross;

	// Token: 0x040026CC RID: 9932
	public UILabel pingText;

	// Token: 0x040026CD RID: 9933
	public UIGrid notificationGrid;

	// Token: 0x040026CE RID: 9934
	public UITable pingGrid;

	// Token: 0x040026CF RID: 9935
	private float lastPing = -1f;

	// Token: 0x040026D0 RID: 9936
	private LastExecutedStatement lastExecutedStatement;

	// Token: 0x040026D1 RID: 9937
	private Animator wifiIconAnimator;
}
