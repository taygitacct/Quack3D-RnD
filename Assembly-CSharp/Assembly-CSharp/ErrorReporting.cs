using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020002A5 RID: 677
public class ErrorReporting : MonoBehaviour
{
	// Token: 0x1700029A RID: 666
	// (get) Token: 0x060014CA RID: 5322 RVA: 0x0007D950 File Offset: 0x0007BB50
	public static ErrorReporting Instance
	{
		get
		{
			return ErrorReporting.instance;
		}
	}

	// Token: 0x060014CB RID: 5323 RVA: 0x0007D957 File Offset: 0x0007BB57
	public void Awake()
	{
		ErrorReporting.instance = this;
	}

	// Token: 0x060014CC RID: 5324 RVA: 0x0007D960 File Offset: 0x0007BB60
	private void Update()
	{
		if (ErrorReporting.unprocessedErrors.Count > 0 && !ErrorReporting.processingList)
		{
			ErrorReporting.processingList = true;
			List<ErrorObject> listClone = new List<ErrorObject>(ErrorReporting.unprocessedErrors);
			ErrorReporting.unprocessedErrors.Clear();
			base.StartCoroutine(this.ProcessList(listClone));
		}
	}

	// Token: 0x060014CD RID: 5325 RVA: 0x0007D9AA File Offset: 0x0007BBAA
	private IEnumerator ProcessList(List<ErrorObject> listClone)
	{
		int UserID = 0;
		int CharID = 0;
		if (Session.MyPlayerData != null && Session.MyPlayerData.UserID > 0)
		{
			UserID = Session.MyPlayerData.UserID;
		}
		else if (Session.Account != null && Session.Account.UserID > 0)
		{
			UserID = Session.Account.UserID;
		}
		if (Session.MyPlayerData != null && Session.MyPlayerData.ID > 0)
		{
			CharID = Session.MyPlayerData.ID;
		}
		else if (Session.Account != null && Session.Account.chars.Count > 0)
		{
			CharID = Session.Account.SelectedCharacter.ID;
		}
		foreach (ErrorObject errorObject in listClone)
		{
			WWWForm wwwform = new WWWForm();
			wwwform.AddField("UserID", UserID);
			wwwform.AddField("CharID", CharID);
			wwwform.AddField("ClientID", Main.ClientID);
			wwwform.AddField("DevBuild", Main.DevBuild);
			wwwform.AddField("ClientDisplayVersion", Main.ClientDisplayVersion);
			wwwform.AddField("DeviceUniqueIdentifier", SystemInfo.deviceUniqueIdentifier);
			wwwform.AddField("Title", errorObject.Title);
			wwwform.AddField("StackTrace", errorObject.StackTrace);
			wwwform.AddField("Message", errorObject.Message);
			wwwform.AddField("Context", errorObject.Context);
			wwwform.AddField("Form", errorObject.Form);
			using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/RecordErrorReport", wwwform))
			{
				yield return www.SendWebRequest();
			}
			UnityWebRequest www = null;
		}
		List<ErrorObject>.Enumerator enumerator = default(List<ErrorObject>.Enumerator);
		ErrorReporting.processingList = false;
		yield break;
		yield break;
	}

	// Token: 0x060014CE RID: 5326 RVA: 0x0007D9BC File Offset: 0x0007BBBC
	private void ReportErrorToDB_WebAPI(string errorTitle, string errorMessage, string stackTrace, string context, string form)
	{
		if (!Main.EnvironmentsInitialized)
		{
			Debug.Log("Environments must be initialized to Record to the database");
			return;
		}
		ErrorObject errorObject = new ErrorObject(errorTitle, errorMessage, stackTrace, context, form);
		if (this.IsNewErrorThisSession(errorObject))
		{
			ErrorReporting.sessionErrors.Add(errorObject);
			ErrorReporting.unprocessedErrors.Add(errorObject);
		}
	}

	// Token: 0x060014CF RID: 5327 RVA: 0x0007DA08 File Offset: 0x0007BC08
	public void ReportHttpError(string errorTitle, string friendlyMessage, string technicalMessage, long httpResponseCode, WWWForm form = null, string customContext = "", Exception e = null, bool showMessageBox = true, Action messageBoxCallback = null, MessageBoxWithDetails.Type type = MessageBoxWithDetails.Type.Status)
	{
		technicalMessage = "Http Response Code: " + httpResponseCode.ToString() + "\nHttp Error: " + technicalMessage;
		ErrorReporting.Instance.ReportError(errorTitle, friendlyMessage, technicalMessage, form, customContext, e, showMessageBox, messageBoxCallback, type);
	}

	// Token: 0x060014D0 RID: 5328 RVA: 0x0007DA48 File Offset: 0x0007BC48
	public void ReportNetworkError(string errorTitle, string friendlyMessage, string technicalMessage, WWWForm form = null, string customContext = "", Exception e = null, bool showMessageBox = true, Action messageBoxCallback = null, MessageBoxWithDetails.Type type = MessageBoxWithDetails.Type.Status)
	{
		technicalMessage = "Network Error: " + technicalMessage;
		ErrorReporting.Instance.ReportError(errorTitle, friendlyMessage, technicalMessage, form, customContext, e, showMessageBox, messageBoxCallback, type);
	}

	// Token: 0x060014D1 RID: 5329 RVA: 0x0007DA7C File Offset: 0x0007BC7C
	public void ReportError(string errorTitle, string friendlyMessage, string technicalMessage, WWWForm form = null, string customContext = "", Exception e = null, bool showMessageBox = true, Action messageBoxCallback = null, MessageBoxWithDetails.Type type = MessageBoxWithDetails.Type.Status)
	{
		string text = (customContext != "") ? ("INFO\n" + customContext) : "";
		string text2 = (form != null) ? new string(Encoding.UTF8.GetChars(form.data)) : "";
		string text3 = (form != null) ? ("FORM:\n" + text2) : "";
		string text4 = (technicalMessage != null) ? ("TECHNICAL INFO\n" + technicalMessage) : "";
		string text5 = errorTitle + "\n\n";
		text5 += ((friendlyMessage != "") ? (friendlyMessage + "\n\n") : "");
		text5 += ((text4 != "") ? (text4 + "\n\n") : "");
		text5 += ((text != "") ? (text + "\n\n") : "");
		text5 += ((text3 != "") ? text3 : "");
		if (e == null)
		{
			e = new Exception(text5);
		}
		Debug.LogException(new Exception(text5, e));
		string text6 = "";
		text6 += ((friendlyMessage != "") ? (friendlyMessage + "\n\n") : "");
		text6 += ((text4 != "") ? (text4 + "\n\n") : "");
		if (showMessageBox)
		{
			MessageBoxWithDetails.Show(errorTitle, friendlyMessage, type, text6, messageBoxCallback);
		}
		if (Game.Instance != null)
		{
			Game.Instance.ReportErrorToDB_Socket(errorTitle, friendlyMessage + " - " + technicalMessage, e.StackTrace, customContext, text2);
		}
		this.ReportErrorToDB_WebAPI(errorTitle, friendlyMessage + " - " + technicalMessage, e.StackTrace, customContext, text2);
	}

	// Token: 0x060014D2 RID: 5330 RVA: 0x0007DC6C File Offset: 0x0007BE6C
	public RequestReportError GetRequestReportError(string errorTitle, string errorMessage, string stacktrace, string context, string form)
	{
		int userID = 0;
		int charID = 0;
		if (Session.MyPlayerData != null && Session.MyPlayerData.UserID > 0)
		{
			userID = Session.MyPlayerData.UserID;
		}
		else if (Session.Account != null && Session.Account.UserID > 0)
		{
			userID = Session.Account.UserID;
		}
		if (Session.MyPlayerData != null && Session.MyPlayerData.ID > 0)
		{
			charID = Session.MyPlayerData.ID;
		}
		else if (Session.Account != null && Session.Account.chars.Count > 0)
		{
			charID = Session.Account.SelectedCharacter.ID;
		}
		RequestReportError requestReportError = new RequestReportError();
		requestReportError.UserID = userID;
		requestReportError.CharID = charID;
		requestReportError.ClientID = Main.ClientID;
		requestReportError.DevBuild = Main.DevBuild;
		requestReportError.ClientDisplayVersion = Main.ClientDisplayVersion;
		requestReportError.DeviceUniqueIdentifier = SystemInfo.deviceUniqueIdentifier;
		if (errorTitle != null)
		{
			requestReportError.Title = ((errorTitle.Length > 150) ? errorTitle.Substring(0, 150) : errorTitle);
		}
		if (errorMessage != null)
		{
			requestReportError.Message = ((errorMessage.Length > 250) ? errorMessage.Substring(0, 250) : errorMessage);
		}
		if (stacktrace != null)
		{
			requestReportError.StackTrace = ((stacktrace.Length > 250) ? stacktrace.Substring(0, 250) : stacktrace);
		}
		if (context != null)
		{
			requestReportError.Context = ((context.Length > 200) ? context.Substring(0, 200) : context);
		}
		if (form != null)
		{
			requestReportError.Form = ((form.Length > 150) ? form.Substring(0, 150) : form);
		}
		return requestReportError;
	}

	// Token: 0x060014D3 RID: 5331 RVA: 0x0007DE0C File Offset: 0x0007C00C
	private bool IsNewErrorThisSession(ErrorObject error)
	{
		return (from e in ErrorReporting.sessionErrors
		where e.StackTrace == error.StackTrace && e.Message == error.Message
		select e).FirstOrDefault<ErrorObject>() == null;
	}

	// Token: 0x04000EF6 RID: 3830
	private static List<ErrorObject> sessionErrors = new List<ErrorObject>();

	// Token: 0x04000EF7 RID: 3831
	private static List<ErrorObject> unprocessedErrors = new List<ErrorObject>();

	// Token: 0x04000EF8 RID: 3832
	private static bool processingList = false;

	// Token: 0x04000EF9 RID: 3833
	private static ErrorReporting instance;
}
