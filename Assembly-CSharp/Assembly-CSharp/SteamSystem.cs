using System;
using System.Collections;
using Newtonsoft.Json;
using Steamworks;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x02000731 RID: 1841
public class SteamSystem : MonoBehaviour
{
	// Token: 0x140000E8 RID: 232
	// (add) Token: 0x06003511 RID: 13585 RVA: 0x00174080 File Offset: 0x00172280
	// (remove) Token: 0x06003512 RID: 13586 RVA: 0x001740B4 File Offset: 0x001722B4
	public static event SteamSystem._stxn _StartTransaction;

	// Token: 0x06003513 RID: 13587 RVA: 0x001740E7 File Offset: 0x001722E7
	private void Update()
	{
	}

	// Token: 0x06003514 RID: 13588 RVA: 0x001740EC File Offset: 0x001722EC
	private void OnEnable()
	{
		if (SteamManager.Initialized)
		{
			this.m_GameOverlayActivated = Callback<GameOverlayActivated_t>.Create(new Callback<GameOverlayActivated_t>.DispatchDelegate(this.OnGameOverlayActivated));
			this.m_MicroTxnAuthorizationResponse = Callback<MicroTxnAuthorizationResponse_t>.Create(new Callback<MicroTxnAuthorizationResponse_t>.DispatchDelegate(this.MicroTxnAuthorizationResponse));
		}
		SteamSystem._StartTransaction += this._starttransaction;
		base.Invoke("LoginWithSteam", 1f);
	}

	// Token: 0x06003515 RID: 13589 RVA: 0x0017414F File Offset: 0x0017234F
	private void OnDisable()
	{
		SteamSystem._StartTransaction -= this._starttransaction;
	}

	// Token: 0x06003516 RID: 13590 RVA: 0x00174162 File Offset: 0x00172362
	public static void StartTransaction(long stid, int userid, string id)
	{
		if (SteamSystem._StartTransaction != null)
		{
			SteamSystem._StartTransaction(stid, userid, id);
		}
	}

	// Token: 0x06003517 RID: 13591 RVA: 0x00174178 File Offset: 0x00172378
	private void _starttransaction(long stid, int userid, string id)
	{
		base.StartCoroutine(this.S_StartNewTransaction(stid, userid, id));
	}

	// Token: 0x06003518 RID: 13592 RVA: 0x0017418A File Offset: 0x0017238A
	private IEnumerator S_StartNewTransaction(long stid, int userid, string id)
	{
		yield return null;
		string uri = string.Concat(new string[]
		{
			SteamStore.GetWEBAPIURL,
			"StartNewTransaction?prodid=",
			stid.ToString(),
			"&steamid=",
			id,
			"&userid=",
			userid.ToString(),
			"&webkey=Art789369!"
		});
		using (UnityWebRequest www = UnityWebRequest.Get(uri))
		{
			yield return www.SendWebRequest();
			if (string.IsNullOrEmpty(www.error))
			{
				string text = www.downloadHandler.text.Replace("\\", "").Remove(0, 1);
				SteamStore.NewTxnResponse = JsonConvert.DeserializeObject<InitTxnResponse>(text.Remove(text.Length - 1, 1));
				if (SteamStore.NewTxnResponse.response.result != "OK")
				{
					StrategySteam.Instance.SteamPurchaseFailed(SteamStore.NewTxnResponse.response.error.errordesc);
				}
				else
				{
					SteamTxn txn = new SteamTxn(SteamStore.NewTxnResponse);
					StrategySteam.Instance.PurchaseSuccess(txn);
				}
			}
			else
			{
				SteamStore.NewTxnResponse.response = new InitTxnR
				{
					error = new InitTxnResponseError
					{
						errorcode = -10,
						errordesc = www.error
					}
				};
				StrategySteam.Instance.SteamPurchaseFailed(SteamStore.NewTxnResponse.response.error.errordesc);
			}
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x06003519 RID: 13593 RVA: 0x001741A7 File Offset: 0x001723A7
	private IEnumerator S_FinalizeTransaction(MicroTxnAuthorizationResponse_t pCallback)
	{
		yield return null;
		string text = "0";
		try
		{
			text = SteamUser.GetSteamID().ToString();
		}
		catch
		{
		}
		string uri = string.Concat(new string[]
		{
			SteamStore.GetWEBAPIURL,
			"OnAuthorized?isAuthorized=",
			pCallback.m_bAuthorized.ToString(),
			"&appID=",
			pCallback.m_unAppID.ToString(),
			"&OrderID=",
			pCallback.m_ulOrderID.ToString(),
			"&webkey=Art789369!&userid=",
			Session.Account.UserID.ToString(),
			"&steamid=",
			text,
			"&charID=",
			Session.Account.SelectedCharID.ToString()
		});
		using (UnityWebRequest www = UnityWebRequest.Get(uri))
		{
			yield return www.SendWebRequest();
			if (string.IsNullOrEmpty(www.error))
			{
				SteamStore.FinalTxnResponse = JsonConvert.DeserializeObject<FinalizeTxnResponse>(www.downloadHandler.text.Replace("\\", " "));
				if (SteamStore.FinalTxnResponse.response.result == "OK")
				{
					SteamTxn txn = new SteamTxn(new InitTxnResponse
					{
						response = new InitTxnR
						{
							error = new InitTxnResponseError(),
							result = "OK",
							@params = new InitTxnResponseParams
							{
								orderid = SteamStore.FinalTxnResponse.response.@params.orderid,
								steamurl = "",
								transid = SteamStore.FinalTxnResponse.response.@params.transid
							}
						}
					});
					StrategySteam.Instance.ConsumeSuccess(txn, SteamStore.FinalTxnResponse.Data);
				}
				else
				{
					string str = (SteamStore.FinalTxnResponse.response.error.errorcode == 0) ? UnityWebRequest.UnEscapeURL(SteamStore.FinalTxnResponse.response.error.errordesc) : SteamStore.FinalTxnResponse.response.error.errordesc;
					Debug.LogError("Store Purchase Error Code: " + SteamStore.FinalTxnResponse.response.error.errorcode.ToString() + " Message: " + str);
					StrategySteam.Instance.OnPurchaseFailed("ERROR(" + SteamStore.FinalTxnResponse.response.error.errorcode.ToString() + "): " + str);
				}
			}
			else
			{
				SteamStore.FinalTxnResponse.response = new FinalizeTxnR
				{
					error = new InitTxnResponseError
					{
						errorcode = -10,
						errordesc = www.error
					}
				};
				StrategySteam.Instance.OnPurchaseFailed("ERROR(" + SteamStore.FinalTxnResponse.response.error.errorcode.ToString() + ")" + SteamStore.FinalTxnResponse.response.error.errordesc);
				Debug.LogError("<===== consume product error: " + www.url);
			}
		}
		UnityWebRequest www = null;
		yield break;
		yield break;
	}

	// Token: 0x0600351A RID: 13594 RVA: 0x001741B6 File Offset: 0x001723B6
	private void MicroTxnAuthorizationResponse(MicroTxnAuthorizationResponse_t pCallback)
	{
		base.StartCoroutine("S_FinalizeTransaction", pCallback);
	}

	// Token: 0x0600351B RID: 13595 RVA: 0x001741CA File Offset: 0x001723CA
	private void OnGameOverlayActivated(GameOverlayActivated_t pCallback)
	{
		byte bActive = pCallback.m_bActive;
	}

	// Token: 0x0600351C RID: 13596 RVA: 0x001741D4 File Offset: 0x001723D4
	public void LoginWithSteam()
	{
		this.m_GetAuthSessionTicketResponse = Callback<GetAuthSessionTicketResponse_t>.Create(new Callback<GetAuthSessionTicketResponse_t>.DispatchDelegate(this.OnGetAuthSessionTicketResponse));
		this.m_Ticket = new byte[1024];
		this.m_HAuthTicket = SteamUser.GetAuthSessionTicket(this.m_Ticket, 1024, out this.m_pcbTicket);
	}

	// Token: 0x0600351D RID: 13597 RVA: 0x00174224 File Offset: 0x00172424
	public string ByteArrayToString(byte[] ba)
	{
		return BitConverter.ToString(ba).Replace("-", "");
	}

	// Token: 0x0600351E RID: 13598 RVA: 0x0017423C File Offset: 0x0017243C
	private void OnGetAuthSessionTicketResponse(GetAuthSessionTicketResponse_t pCallback)
	{
		if (pCallback.m_eResult == EResult.k_EResultOK)
		{
			string str = SteamUser.GetSteamID().ToString();
			Debug.Log("Steam auth session ticket acquired for " + str);
			return;
		}
		string str2 = "STEAM Session error. Code: ";
		int eResult = (int)pCallback.m_eResult;
		Debug.LogError(str2 + eResult.ToString());
	}

	// Token: 0x040032BA RID: 12986
	protected Callback<GameOverlayActivated_t> m_GameOverlayActivated;

	// Token: 0x040032BB RID: 12987
	protected Callback<MicroTxnAuthorizationResponse_t> m_MicroTxnAuthorizationResponse;

	// Token: 0x040032BD RID: 12989
	private uint m_pcbTicket;

	// Token: 0x040032BE RID: 12990
	private byte[] m_Ticket;

	// Token: 0x040032BF RID: 12991
	private HAuthTicket m_HAuthTicket;

	// Token: 0x040032C0 RID: 12992
	protected Callback<GetAuthSessionTicketResponse_t> m_GetAuthSessionTicketResponse;

	// Token: 0x02000DE8 RID: 3560
	// (Invoke) Token: 0x06004D6D RID: 19821
	public delegate void _stxn(long stid, int userid, string id);
}
