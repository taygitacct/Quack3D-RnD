using System;
using System.Collections;
using UnityEngine;

// Token: 0x020006CC RID: 1740
public class UIQueueNotification : MonoBehaviour
{
	// Token: 0x0600328A RID: 12938 RVA: 0x0016458F File Offset: 0x0016278F
	public void OnClick()
	{
		Confirmation.Show("Leave Queue", "Would you like to leave your current queue?", delegate(bool b)
		{
			if (b)
			{
				this.LeaveQueue();
			}
		}, false, true, false);
	}

	// Token: 0x0600328B RID: 12939 RVA: 0x001645AF File Offset: 0x001627AF
	private void LeaveQueue()
	{
		AEC.getInstance().sendRequest(new RequestLeaveQueue());
	}

	// Token: 0x0600328C RID: 12940 RVA: 0x001645C0 File Offset: 0x001627C0
	public void Toggle(bool isEnabled)
	{
		if (base.gameObject.activeInHierarchy == isEnabled)
		{
			return;
		}
		if (isEnabled)
		{
			AudioManager.PlaySfx("SFX_PVP_QueueJoin");
			Notification.ShowText("Queue Joined", 3f);
		}
		else
		{
			base.StopAllCoroutines();
		}
		base.gameObject.SetActive(isEnabled);
	}

	// Token: 0x0600328D RID: 12941 RVA: 0x0016460C File Offset: 0x0016280C
	public void UpdateQueueInfo(bool isEnabled, int current, int max, float queueDelayPenalty)
	{
		this.Toggle(isEnabled);
		base.StopAllCoroutines();
		if (queueDelayPenalty > 0f)
		{
			base.StartCoroutine(this.QueueDelayRoutine(queueDelayPenalty));
			return;
		}
		this.queueCount.color = Color.white;
		this.queueCount.text = ((max == 0) ? "Queued" : (current.ToString() + " / " + max.ToString()));
	}

	// Token: 0x0600328E RID: 12942 RVA: 0x0016467C File Offset: 0x0016287C
	private IEnumerator QueueDelayRoutine(float duration)
	{
		this.queueCount.color = Color.red;
		this.queuePenaltyRemaining = duration;
		while (this.queuePenaltyRemaining > 0f)
		{
			this.queueCount.text = ArtixString.FormatDuration((float)Mathf.CeilToInt(this.queuePenaltyRemaining));
			yield return new WaitForSecondsRealtime(1f);
			this.queuePenaltyRemaining -= 1f;
		}
		yield break;
	}

	// Token: 0x04003083 RID: 12419
	public UILabel queueCount;

	// Token: 0x04003084 RID: 12420
	private float queuePenaltyRemaining;
}
