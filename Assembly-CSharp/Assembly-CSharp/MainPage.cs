using System;
using Facebook.Unity;
using UnityEngine;

// Token: 0x0200003C RID: 60
public class MainPage : MonoBehaviour
{
	// Token: 0x060001A2 RID: 418 RVA: 0x0000C814 File Offset: 0x0000AA14
	private void Awake()
	{
		this._logScroller = base.transform.root.GetComponent<UIState>().logScroller;
		this._logScroller.Log(Application.identifier);
		if (!FB.IsInitialized)
		{
			this._LogText("FB.Init called");
			FB.Init(new InitDelegate(this._OnInitComplete), null, null);
		}
	}

	// Token: 0x060001A3 RID: 419 RVA: 0x0000C874 File Offset: 0x0000AA74
	public void OnLogAcessTokenBtnClick()
	{
		AccessToken currentAccessToken = AccessToken.CurrentAccessToken;
		if (currentAccessToken == null)
		{
			this._LogText("CurrentAccessToken is empty");
			return;
		}
		this._LogText("CurrentAccessToken: " + currentAccessToken.ToString());
	}

	// Token: 0x060001A4 RID: 420 RVA: 0x0000C8AC File Offset: 0x0000AAAC
	public void OnLogPayloadBtnClick()
	{
		this._LogText("Getting Payload");
		FBGamingServices.GetPayload(delegate(IPayloadResult result)
		{
			this._LogText("payload\n" + JsonUtility.ToJson(result.Payload));
		});
	}

	// Token: 0x060001A5 RID: 421 RVA: 0x0000C8CA File Offset: 0x0000AACA
	public void OnNavBtnClick(string pageName)
	{
		this._menu.NavToPage(pageName);
	}

	// Token: 0x060001A6 RID: 422 RVA: 0x0000C8D8 File Offset: 0x0000AAD8
	private void _LogText(string text)
	{
		this._logScroller.Log(text);
	}

	// Token: 0x060001A7 RID: 423 RVA: 0x0000C8E6 File Offset: 0x0000AAE6
	private void _OnInitComplete()
	{
		if (FB.IsInitialized)
		{
			this._LogText("FB.Init Successful; FBGamingServices.InitCloudGame called");
			FBGamingServices.InitCloudGame(new FacebookDelegate<IInitCloudGameResult>(this._OnInitCloud));
			return;
		}
		this._LogText("ERR: FB.Init failed");
	}

	// Token: 0x060001A8 RID: 424 RVA: 0x0000C917 File Offset: 0x0000AB17
	private void _OnInitCloud(IInitCloudGameResult result)
	{
		if (result.Error == null && result.ResultDictionary != null)
		{
			this._LogText("InitCloudGame Successful");
			return;
		}
		this._LogText("ERR: InitCloudGame failed\n" + result.Error.ToString());
	}

	// Token: 0x04000155 RID: 341
	[SerializeField]
	private Menu _menu;

	// Token: 0x04000156 RID: 342
	private LogScroller _logScroller;
}
