using System;
using System.Collections;
using UnityEngine;

// Token: 0x020006E5 RID: 1765
public class UISpeedrunTimer : MonoBehaviour
{
	// Token: 0x0600339E RID: 13214 RVA: 0x0016AF22 File Offset: 0x00169122
	public void Awake()
	{
		this.Stop();
	}

	// Token: 0x0600339F RID: 13215 RVA: 0x0016AF2A File Offset: 0x0016912A
	public void Update()
	{
		if (this.isPaused)
		{
			return;
		}
		this.speedrunTime += GameTime.realtimeSinceServerStartup - this.lastTimeStamp;
		this.lastTimeStamp = GameTime.realtimeSinceServerStartup;
		this.SetTimeText();
	}

	// Token: 0x060033A0 RID: 13216 RVA: 0x0016AF60 File Offset: 0x00169160
	public void Init(string description, float startTime, bool isPaused = false)
	{
		this.root.SetActive(true);
		this.lastTimeStamp = GameTime.realtimeSinceServerStartup;
		this.speedrunTime = 0f;
		this.description.text = description;
		this.isPaused = isPaused;
		this.SetTimeText();
		base.StartCoroutine(this.ShowSpeedrunTimer());
	}

	// Token: 0x060033A1 RID: 13217 RVA: 0x0016AFB5 File Offset: 0x001691B5
	public void Pause()
	{
		this.isPaused = true;
	}

	// Token: 0x060033A2 RID: 13218 RVA: 0x0016AFBE File Offset: 0x001691BE
	public void Unpause()
	{
		this.isPaused = false;
		this.lastTimeStamp = GameTime.realtimeSinceServerStartup;
	}

	// Token: 0x060033A3 RID: 13219 RVA: 0x0016AFD4 File Offset: 0x001691D4
	public void Stop()
	{
		this.root.SetActive(false);
		this.root.transform.parent = this.origin.parent;
		this.root.transform.localPosition = this.origin.localPosition;
		this.root.transform.localScale = Vector3.zero;
	}

	// Token: 0x060033A4 RID: 13220 RVA: 0x0016B038 File Offset: 0x00169238
	private void SetTimeText()
	{
		this.time.text = TimeSpan.FromSeconds((double)this.speedrunTime).ToString("hh\\:mm\\:ss");
	}

	// Token: 0x060033A5 RID: 13221 RVA: 0x0016B069 File Offset: 0x00169269
	private IEnumerator ShowSpeedrunTimer()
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

	// Token: 0x04003185 RID: 12677
	public GameObject root;

	// Token: 0x04003186 RID: 12678
	public Transform target;

	// Token: 0x04003187 RID: 12679
	public Transform origin;

	// Token: 0x04003188 RID: 12680
	public UILabel description;

	// Token: 0x04003189 RID: 12681
	public UILabel time;

	// Token: 0x0400318A RID: 12682
	private float speedrunTime;

	// Token: 0x0400318B RID: 12683
	private bool isPaused;

	// Token: 0x0400318C RID: 12684
	private float lastTimeStamp;
}
