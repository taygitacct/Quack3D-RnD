using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200062E RID: 1582
public class UICellTimer : MonoBehaviour
{
	// Token: 0x0600287F RID: 10367 RVA: 0x000ED7EC File Offset: 0x000EB9EC
	public void Awake()
	{
		this.Stop();
	}

	// Token: 0x06002880 RID: 10368 RVA: 0x000ED7F4 File Offset: 0x000EB9F4
	public void Update()
	{
		if (this.isPaused)
		{
			return;
		}
		this.timeRemaining -= GameTime.realtimeSinceServerStartup - this.lastTimeStamp;
		this.lastTimeStamp = GameTime.realtimeSinceServerStartup;
		this.SetTimeText();
	}

	// Token: 0x06002881 RID: 10369 RVA: 0x000ED82C File Offset: 0x000EBA2C
	public void Init(string description, float timeRemaining, bool isPaused = false)
	{
		this.root.SetActive(true);
		this.lastTimeStamp = GameTime.realtimeSinceServerStartup;
		this.timeRemaining = timeRemaining;
		this.description.text = description;
		this.isPaused = isPaused;
		this.SetTimeText();
		base.StartCoroutine(this.ShowCellTimer());
	}

	// Token: 0x06002882 RID: 10370 RVA: 0x000ED87D File Offset: 0x000EBA7D
	public void Pause()
	{
		this.isPaused = true;
	}

	// Token: 0x06002883 RID: 10371 RVA: 0x000ED886 File Offset: 0x000EBA86
	public void Unpause()
	{
		this.isPaused = false;
		this.lastTimeStamp = GameTime.realtimeSinceServerStartup;
	}

	// Token: 0x06002884 RID: 10372 RVA: 0x000ED89C File Offset: 0x000EBA9C
	public void Stop()
	{
		this.root.SetActive(false);
		this.root.transform.parent = this.origin.parent;
		this.root.transform.localPosition = this.origin.localPosition;
		this.root.transform.localScale = Vector3.zero;
	}

	// Token: 0x06002885 RID: 10373 RVA: 0x000ED900 File Offset: 0x000EBB00
	private void SetTimeText()
	{
		this.time.text = TimeSpan.FromSeconds((double)this.timeRemaining).ToString("hh\\:mm\\:ss");
	}

	// Token: 0x06002886 RID: 10374 RVA: 0x000ED931 File Offset: 0x000EBB31
	private IEnumerator ShowCellTimer()
	{
		iTween.ScaleTo(this.root, this.origin.localScale, 1f);
		yield return new WaitForSeconds(2f);
		this.root.transform.parent = this.target.parent;
		iTween.MoveTo(this.root, iTween.Hash(new object[]
		{
			"position",
			this.target.localPosition,
			"islocal",
			true,
			"time",
			1
		}));
		iTween.ScaleTo(this.root, this.target.localScale, 1f);
		yield break;
	}

	// Token: 0x0400265B RID: 9819
	public GameObject root;

	// Token: 0x0400265C RID: 9820
	public Transform target;

	// Token: 0x0400265D RID: 9821
	public Transform origin;

	// Token: 0x0400265E RID: 9822
	public UILabel description;

	// Token: 0x0400265F RID: 9823
	public UILabel time;

	// Token: 0x04002660 RID: 9824
	private float timeRemaining;

	// Token: 0x04002661 RID: 9825
	private bool isPaused;

	// Token: 0x04002662 RID: 9826
	private float lastTimeStamp;
}
