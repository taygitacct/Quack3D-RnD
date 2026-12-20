using System;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x0200004F RID: 79
public class FBWindowsReferralsManager : MonoBehaviour
{
	// Token: 0x06000212 RID: 530 RVA: 0x0000EA4C File Offset: 0x0000CC4C
	private void OnEnable()
	{
		this.Payload.text = this._referral_example_payload;
	}

	// Token: 0x06000213 RID: 531 RVA: 0x0000EA5F File Offset: 0x0000CC5F
	public void CreateReferral()
	{
		this.Logger.DebugLog("Creating Referral link ...");
		FB.Windows.CreateReferral(this.Payload.text, new FacebookDelegate<IReferralsCreateResult>(this.CallbackReferralsCreate));
	}

	// Token: 0x06000214 RID: 532 RVA: 0x0000EA90 File Offset: 0x0000CC90
	private void CallbackReferralsCreate(IReferralsCreateResult result)
	{
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog("Error Debug print call: " + result.RawResult);
			this.Logger.DebugErrorLog(result.Error);
			return;
		}
		this.Logger.DebugLog("Referral raw result: " + result.Raw);
		this.Logger.DebugLog("Referral link: " + result.ReferralLink);
		this.ReferralLinks.text = result.ReferralLink;
	}

	// Token: 0x06000215 RID: 533 RVA: 0x0000EB19 File Offset: 0x0000CD19
	public void GetDataReferral()
	{
		this.Logger.DebugLog("Getting Referral data ...");
		FB.Windows.GetDataReferral(new FacebookDelegate<IReferralsGetDataResult>(this.CallbackReferralsGetData));
	}

	// Token: 0x06000216 RID: 534 RVA: 0x0000EB3C File Offset: 0x0000CD3C
	private void CallbackReferralsGetData(IReferralsGetDataResult result)
	{
		if (result.Error != null)
		{
			this.Logger.DebugErrorLog("Error Debug print call: " + result.RawResult);
			this.Logger.DebugErrorLog(result.Error);
			return;
		}
		this.Logger.DebugLog("Referral raw result: " + result.Raw);
		this.Logger.DebugLog("Referral payload: " + result.Payload);
	}

	// Token: 0x04000195 RID: 405
	public FBWindowsLogsManager Logger;

	// Token: 0x04000196 RID: 406
	public InputField Payload;

	// Token: 0x04000197 RID: 407
	public InputField ReferralLinks;

	// Token: 0x04000198 RID: 408
	private string _referral_example_payload = "{\"worldID\": \"vxrvgq7d8\",\"giftID\": \"sword_gmewvn3qe8\"}";
}
