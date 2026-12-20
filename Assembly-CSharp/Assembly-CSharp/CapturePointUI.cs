using System;
using UnityEngine;

// Token: 0x0200026B RID: 619
internal class CapturePointUI : MonoBehaviour
{
	// Token: 0x0600106D RID: 4205 RVA: 0x0005FF74 File Offset: 0x0005E174
	private void Start()
	{
		UIPvPScore instance = UIPvPScore.instance;
		instance.captureDel = (UIPvPScore.changedCaptureState)Delegate.Combine(instance.captureDel, new UIPvPScore.changedCaptureState(this.OnUpdatedCapture));
		UIPvPScore instance2 = UIPvPScore.instance;
		instance2.captureProgressDel = (UIPvPScore.captureProgressUI)Delegate.Combine(instance2.captureProgressDel, new UIPvPScore.captureProgressUI(this.OnUpdatedCaptureProgress));
		this.OnUpdatedCaptureProgress(this.capturePointID, 0f, 1);
	}

	// Token: 0x0600106E RID: 4206 RVA: 0x0005FFE0 File Offset: 0x0005E1E0
	public void setCapturePointIcon(int pointID, bool passiveScoring)
	{
		this.capturePointID = pointID;
		if (!passiveScoring)
		{
			this.srIcon.gameObject.SetActive(true);
			this.srIcon.sprite = this.sprites[3];
			return;
		}
		this.srIcon.sprite = this.sprites[this.capturePointID - 1];
	}

	// Token: 0x0600106F RID: 4207 RVA: 0x00060038 File Offset: 0x0005E238
	private void OnUpdatedCapture(int pointID, int colorIndex)
	{
		if (pointID + 1 == this.capturePointID)
		{
			if (this.srCapColor.color != this.colors[colorIndex])
			{
				if (colorIndex == 1)
				{
					AudioManager.PlaySfx("SFX_PVP_Capture");
				}
				else if (colorIndex == 2)
				{
					AudioManager.PlaySfx("SFX_PVP_ZoneLost");
				}
			}
			this.srCapColor.color = this.colors[colorIndex];
			this.srIconBorder.color = this.colorsBorder[colorIndex];
			this.zoneColor.GetComponent<Renderer>().material = this.mats[colorIndex];
			this.zoneColor2.GetComponent<Renderer>().material = this.mats[colorIndex];
		}
	}

	// Token: 0x06001070 RID: 4208 RVA: 0x000600F0 File Offset: 0x0005E2F0
	private void OnUpdatedCaptureProgress(int pointID, float progress, int teamID)
	{
		if (this.capturePointID == pointID)
		{
			if (progress < 0.99f && progress > 0.01f)
			{
				this.progressBarBackground.SetActive(true);
				this.progressBarScaleHandle.SetActive(true);
				this.progressBarForeground.color = this.colors[teamID];
				this.progressBarScaleHandle.transform.localScale = new Vector3(this.progressBarBackground.transform.localScale.x * progress, this.progressBarBackground.transform.localScale.y, this.progressBarBackground.transform.localScale.z);
				return;
			}
			this.progressBarBackground.SetActive(false);
			this.progressBarScaleHandle.SetActive(false);
		}
	}

	// Token: 0x06001071 RID: 4209 RVA: 0x000601C0 File Offset: 0x0005E3C0
	private void OnDestroy()
	{
		UIPvPScore instance = UIPvPScore.instance;
		instance.captureDel = (UIPvPScore.changedCaptureState)Delegate.Remove(instance.captureDel, new UIPvPScore.changedCaptureState(this.OnUpdatedCapture));
		UIPvPScore instance2 = UIPvPScore.instance;
		instance2.captureProgressDel = (UIPvPScore.captureProgressUI)Delegate.Remove(instance2.captureProgressDel, new UIPvPScore.captureProgressUI(this.OnUpdatedCaptureProgress));
	}

	// Token: 0x04000C1C RID: 3100
	public Color[] colors;

	// Token: 0x04000C1D RID: 3101
	public Color[] colorsBorder;

	// Token: 0x04000C1E RID: 3102
	public Material[] mats;

	// Token: 0x04000C1F RID: 3103
	public Sprite[] sprites;

	// Token: 0x04000C20 RID: 3104
	public int capturePointID;

	// Token: 0x04000C21 RID: 3105
	public SpriteRenderer srIcon;

	// Token: 0x04000C22 RID: 3106
	public SpriteRenderer srCapColor;

	// Token: 0x04000C23 RID: 3107
	public SpriteRenderer progressBarForeground;

	// Token: 0x04000C24 RID: 3108
	public GameObject progressBarScaleHandle;

	// Token: 0x04000C25 RID: 3109
	public GameObject progressBarBackground;

	// Token: 0x04000C26 RID: 3110
	public GameObject zoneColor;

	// Token: 0x04000C27 RID: 3111
	public GameObject zoneColor2;

	// Token: 0x04000C28 RID: 3112
	public SpriteRenderer srIconBorder;
}
