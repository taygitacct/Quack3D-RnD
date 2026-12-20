using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000652 RID: 1618
public class UICharReport : UIWindow
{
	// Token: 0x06002A20 RID: 10784 RVA: 0x000F71A8 File Offset: 0x000F53A8
	public static void Show(string name, string additionalContext = null, int reportType = 1, int refID = 0)
	{
		if (name.ToLower() == Entities.Instance.me.name.ToLower())
		{
			return;
		}
		if (UICharReport.instance == null)
		{
			UIWindow.ClearWindows();
			UICharReport.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/CharReport"), UIManager.Instance.transform).GetComponent<UICharReport>();
		}
		UICharReport.instance.Init(name, additionalContext, reportType, refID);
	}

	// Token: 0x06002A21 RID: 10785 RVA: 0x000F721C File Offset: 0x000F541C
	private void Init(string name, string additionalContext, int reportType, int refID)
	{
		this.additionalContext = additionalContext;
		this.targetName = name;
		this.lblTitle.text = ((reportType == 4) ? "Report Mail" : "Report");
		this.lblName.text = name;
		this.ReportType = reportType;
		this.RefID = refID;
		UIEventListener uieventListener = UIEventListener.Get(this.btnSend.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnReportClick));
	}

	// Token: 0x06002A22 RID: 10786 RVA: 0x000F72A0 File Offset: 0x000F54A0
	public void OnSelectedItem(UIReportSelection selected)
	{
		this.DeSelectItems();
		this.reason = selected.label.text;
		selected.bitSelect = true;
		selected.SetColor(Color.yellow);
		Debug.Log("Reason set to : " + this.reason + " FOCUS? " + UICamera.inputHasFocus.ToString());
	}

	// Token: 0x06002A23 RID: 10787 RVA: 0x000F7300 File Offset: 0x000F5500
	private void DeSelectItems()
	{
		foreach (UIReportSelection uireportSelection in this.items)
		{
			uireportSelection.bitSelect = false;
			uireportSelection.SetColor(Color.white);
		}
	}

	// Token: 0x06002A24 RID: 10788 RVA: 0x000F735C File Offset: 0x000F555C
	private void OnReportClick(GameObject go)
	{
		string text = this.inputDetails.value;
		text = ((this.additionalContext == null) ? text.ToLower() : (this.additionalContext + " Player Comment: " + text.ToLower()));
		if (UICharReport.IsReportCooldown(this.targetName))
		{
			MessageBox.Show("Report", "You cannot submit another report for " + this.targetName + " yet.", null);
			return;
		}
		Game.Instance.aec.sendRequest(new RequestReport(this.ReportType, this.RefID, this.targetName.ToLower(), this.reason.ToLower(), text));
		UICharReport.AddToReportRecord(this.targetName);
	}

	// Token: 0x06002A25 RID: 10789 RVA: 0x000F740C File Offset: 0x000F560C
	private void removeListeners()
	{
	}

	// Token: 0x06002A26 RID: 10790 RVA: 0x000F740E File Offset: 0x000F560E
	private static void AddToReportRecord(string user)
	{
		UICharReport.recordList[user.ToLower()] = DateTime.Now;
	}

	// Token: 0x06002A27 RID: 10791 RVA: 0x000F7428 File Offset: 0x000F5628
	private static bool IsReportCooldown(string user)
	{
		user = user.ToLower();
		return UICharReport.recordList.ContainsKey(user) && UICharReport.recordList[user].AddMinutes((double)UICharReport.reportCooldownMins) > DateTime.Now;
	}

	// Token: 0x040027E1 RID: 10209
	private string reason = "";

	// Token: 0x040027E2 RID: 10210
	public int ReportType;

	// Token: 0x040027E3 RID: 10211
	public int RefID;

	// Token: 0x040027E4 RID: 10212
	public List<UIReportSelection> items;

	// Token: 0x040027E5 RID: 10213
	public UILabel lblName;

	// Token: 0x040027E6 RID: 10214
	public UILabel lblTitle;

	// Token: 0x040027E7 RID: 10215
	public UIButton btnSend;

	// Token: 0x040027E8 RID: 10216
	public UIInput inputDetails;

	// Token: 0x040027E9 RID: 10217
	public string targetName;

	// Token: 0x040027EA RID: 10218
	public string additionalContext;

	// Token: 0x040027EB RID: 10219
	private static UICharReport instance;

	// Token: 0x040027EC RID: 10220
	private static Dictionary<string, DateTime> recordList = new Dictionary<string, DateTime>();

	// Token: 0x040027ED RID: 10221
	private static int reportCooldownMins = 5;

	// Token: 0x02000C1D RID: 3101
	public enum ReportReasons
	{
		// Token: 0x04004A53 RID: 19027
		Vulgarity,
		// Token: 0x04004A54 RID: 19028
		Hacking,
		// Token: 0x04004A55 RID: 19029
		Lewdness,
		// Token: 0x04004A56 RID: 19030
		Bullying
	}
}
