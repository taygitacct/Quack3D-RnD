using System;
using System.Collections;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000785 RID: 1925
public class UISummonWord : UIMenuWindow
{
	// Token: 0x060037A4 RID: 14244 RVA: 0x00183CAE File Offset: 0x00181EAE
	public static void Show()
	{
		if (UISummonWord.instance == null)
		{
			UISummonWord.instance = UnityEngine.Object.Instantiate<GameObject>(Resources.Load<GameObject>("UIElements/SummonFriend"), UIManager.Instance.transform).GetComponent<UISummonWord>();
		}
		UISummonWord.instance.Init();
	}

	// Token: 0x060037A5 RID: 14245 RVA: 0x00183CEC File Offset: 0x00181EEC
	protected override void Init()
	{
		base.Init();
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnGetWord.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnGetWordClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnCopyWord.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.CopyCode));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnCopyURL.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.CopyURL));
		UIEventListener uieventListener5 = UIEventListener.Get(this.btnSummonJoin.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnJoinClicked));
		if (string.IsNullOrEmpty(Session.SummonWord))
		{
			this.GetWord();
			return;
		}
		UISummonWord.instance.input.text = Session.SummonWord;
	}

	// Token: 0x060037A6 RID: 14246 RVA: 0x00183E1C File Offset: 0x0018201C
	public void OnJoinClicked(GameObject go)
	{
		if (UISummonWord.instance.SummonWordInput.value.Length == 0)
		{
			return;
		}
		this.validateSummonWord(UISummonWord.instance.SummonWordInput.value.Trim(' '));
	}

	// Token: 0x060037A7 RID: 14247 RVA: 0x00183E54 File Offset: 0x00182054
	private void GetWord()
	{
		WWWForm wwwform = new WWWForm();
		wwwform.AddField("cid", Session.MyPlayerData.ID);
		wwwform.AddField("t", Session.Account.strToken);
		base.StartCoroutine(UISummonWord.instance.GrabWord(wwwform));
	}

	// Token: 0x060037A8 RID: 14248 RVA: 0x00183EA3 File Offset: 0x001820A3
	private IEnumerator GrabWord(WWWForm form)
	{
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/GetSummonWord", form))
		{
			string errorTitle = "Failed to grab Summon Word!";
			string friendlyMsg = "Unable to communicate with the server.";
			string customContext = "URL: " + www.url;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
			}
			else
			{
				try
				{
					APIResponse apiresponse = JsonConvert.DeserializeObject<APIResponse>(www.downloadHandler.text);
					if (apiresponse.Error == null)
					{
						this.word = apiresponse.Message;
						this.input.text = this.word;
						Session.SummonWord = this.word;
					}
				}
				catch (Exception ex)
				{
					customContext = "Download Handler: " + www.downloadHandler.text + " " + customContext;
					friendlyMsg = "Unable to process response from the server.";
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, form, customContext, ex, true, null, MessageBoxWithDetails.Type.Status);
				}
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x060037A9 RID: 14249 RVA: 0x00183EB9 File Offset: 0x001820B9
	private void OnGetWordClick(GameObject go)
	{
		this.GetWord();
	}

	// Token: 0x060037AA RID: 14250 RVA: 0x00183EC1 File Offset: 0x001820C1
	public void CopyCode(GameObject go)
	{
		Util.Clipboard = this.input.text;
	}

	// Token: 0x060037AB RID: 14251 RVA: 0x00183ED3 File Offset: 0x001820D3
	public void CopyURL(GameObject go)
	{
		Util.Clipboard = this.inputURL.text;
	}

	// Token: 0x060037AC RID: 14252 RVA: 0x00183EE8 File Offset: 0x001820E8
	protected override void Destroy()
	{
		UIEventListener uieventListener = UIEventListener.Get(this.btnClose.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener.onClick, new UIEventListener.VoidDelegate(this.OnCloseClick));
		UIEventListener uieventListener2 = UIEventListener.Get(this.btnGetWord.gameObject);
		uieventListener2.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener2.onClick, new UIEventListener.VoidDelegate(this.OnGetWordClick));
		UIEventListener uieventListener3 = UIEventListener.Get(this.btnCopyWord.gameObject);
		uieventListener3.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener3.onClick, new UIEventListener.VoidDelegate(this.CopyCode));
		UIEventListener uieventListener4 = UIEventListener.Get(this.btnCopyURL.gameObject);
		uieventListener4.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener4.onClick, new UIEventListener.VoidDelegate(this.CopyURL));
		UIEventListener uieventListener5 = UIEventListener.Get(this.btnSummonJoin.gameObject);
		uieventListener5.onClick = (UIEventListener.VoidDelegate)Delegate.Remove(uieventListener5.onClick, new UIEventListener.VoidDelegate(this.OnJoinClicked));
		base.Destroy();
	}

	// Token: 0x060037AD RID: 14253 RVA: 0x00183FF4 File Offset: 0x001821F4
	public void validateSummonWord(string code)
	{
		if (string.IsNullOrEmpty(code))
		{
			return;
		}
		WWWForm wwwform = new WWWForm();
		wwwform.AddField("q", code);
		base.StartCoroutine(UISummonWord.instance.ValidateSummonWordRoutine(wwwform, code));
	}

	// Token: 0x060037AE RID: 14254 RVA: 0x0018402F File Offset: 0x0018222F
	private IEnumerator ValidateSummonWordRoutine(WWWForm form, string code)
	{
		using (UnityWebRequest www = UnityWebRequest.Post(Main.WebServiceURL + "/Game/FindSummon", form))
		{
			string errorTitle = "Failed to validate Summon Word!";
			string friendlyMsg = "Unable to communicate with the server.";
			string customContext = "Summon Word: " + code;
			yield return www.SendWebRequest();
			customContext = UnityWebRequestHelper.AppendCloudFlareRay(www, customContext);
			if (www.isHttpError)
			{
				ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.isNetworkError)
			{
				ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			if (www.error != null)
			{
				ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, form, customContext, null, true, null, MessageBoxWithDetails.Type.Status);
				yield break;
			}
			try
			{
				APIResponse apiresponse = JsonConvert.DeserializeObject<APIResponse>(www.downloadHandler.text);
				if (apiresponse.Error == null)
				{
					string[] array = apiresponse.Message.Split(',', StringSplitOptions.None);
					if (array.Length <= 1)
					{
						throw new Exception("Error parsing request");
					}
					int charID;
					int.TryParse(array[0], out charID);
					int num;
					int.TryParse(array[1], out num);
					if (Game.Instance.aec.ID == num || (num == -1 && Game.Instance.aec.IP == "localhost"))
					{
						Game.Instance.SendGotoRequest(charID, code);
					}
					else
					{
						Confirmation.Show("Switch Server", "Your friend is on a different server.  Would you like to switch servers?", delegate(bool b)
						{
							if (b)
							{
								Session.pendingGoto = new GotoInfo(code);
								AEC.getInstance().sendRequest(new RequestDisconnect());
							}
						}, false, true, false);
					}
				}
			}
			catch (Exception)
			{
				MessageBox.Show("Error", "Invalid Friend Code. Your friend may be offline. Please try again later.", null);
			}
			errorTitle = null;
			friendlyMsg = null;
			customContext = null;
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x040035C4 RID: 13764
	public UILabel input;

	// Token: 0x040035C5 RID: 13765
	public UILabel inputURL;

	// Token: 0x040035C6 RID: 13766
	public UIInput SummonWordInput;

	// Token: 0x040035C7 RID: 13767
	public UIButton btnSummonJoin;

	// Token: 0x040035C8 RID: 13768
	public UIButton btnGetWord;

	// Token: 0x040035C9 RID: 13769
	public UIButton btnCopyWord;

	// Token: 0x040035CA RID: 13770
	public UIButton btnCopyURL;

	// Token: 0x040035CB RID: 13771
	private string word;

	// Token: 0x040035CC RID: 13772
	private string summon_link;

	// Token: 0x040035CD RID: 13773
	private static UISummonWord instance;
}
