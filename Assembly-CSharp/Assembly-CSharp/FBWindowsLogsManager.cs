using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200004C RID: 76
public class FBWindowsLogsManager : MonoBehaviour
{
	// Token: 0x06000202 RID: 514 RVA: 0x0000E034 File Offset: 0x0000C234
	private void Awake()
	{
		Debug.Log("This example is only for Windows devices.");
	}

	// Token: 0x06000203 RID: 515 RVA: 0x0000E040 File Offset: 0x0000C240
	public void DebugLog(string message)
	{
		Text logText = this.LogText;
		logText.text = logText.text + "<color=white>" + message + "</color> \n";
		this.ScrollToTheBottom();
	}

	// Token: 0x06000204 RID: 516 RVA: 0x0000E069 File Offset: 0x0000C269
	public void DebugErrorLog(string message)
	{
		Text logText = this.LogText;
		logText.text = logText.text + "<color=red>" + message + "</color> \n";
		this.ScrollToTheBottom();
	}

	// Token: 0x06000205 RID: 517 RVA: 0x0000E092 File Offset: 0x0000C292
	public void DebugWarningLog(string message)
	{
		Text logText = this.LogText;
		logText.text = logText.text + "<color=yellow>" + message + "</color> \n";
		this.ScrollToTheBottom();
	}

	// Token: 0x06000206 RID: 518 RVA: 0x0000E0BB File Offset: 0x0000C2BB
	public void DebugClean()
	{
		this.LogText.text = "";
	}

	// Token: 0x06000207 RID: 519 RVA: 0x0000E0CD File Offset: 0x0000C2CD
	private void ScrollToTheBottom()
	{
		this.ScrollView.verticalNormalizedPosition = 0f;
		Canvas.ForceUpdateCanvases();
	}

	// Token: 0x0400018D RID: 397
	public Text LogText;

	// Token: 0x0400018E RID: 398
	public ScrollRect ScrollView;
}
