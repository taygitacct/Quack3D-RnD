using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

// Token: 0x020006B7 RID: 1719
public class UINewsListItem : MonoBehaviour
{
	// Token: 0x06003192 RID: 12690 RVA: 0x0015CE20 File Offset: 0x0015B020
	public void init(NPCIA npcia)
	{
		this.npcia = npcia;
		this.Title.text = npcia.Label;
		this.Subheading.text = npcia.ImageTitle;
		this.Body.text = npcia.ImageDesc;
		this.ButtonLabel.text = npcia.children[0].Label;
		base.StartCoroutine(this.ShowApopImageNew());
	}

	// Token: 0x06003193 RID: 12691 RVA: 0x0015CE90 File Offset: 0x0015B090
	private IEnumerator ShowApopImageNew()
	{
		if (this.npcia.ImageUrl != this.Preview.name)
		{
			using (UnityWebRequest www = UnityWebRequestTexture.GetTexture(Main.APPLICATION_PATH + "/" + this.npcia.ImageUrl))
			{
				string errorTitle = "Load Error";
				string friendlyMsg = "Failed to load news image: " + this.npcia.ImageUrl;
				yield return www.SendWebRequest();
				if (www.isHttpError)
				{
					ErrorReporting.Instance.ReportHttpError(errorTitle, friendlyMsg, www.error, www.responseCode, null, "", null, true, null, MessageBoxWithDetails.Type.Status);
				}
				else if (www.isNetworkError)
				{
					ErrorReporting.Instance.ReportNetworkError(errorTitle, friendlyMsg, www.error, null, "", null, true, null, MessageBoxWithDetails.Type.Status);
				}
				else if (www.error != null)
				{
					ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, www.error, null, "", null, true, null, MessageBoxWithDetails.Type.Status);
				}
				else
				{
					try
					{
						Texture content = DownloadHandlerTexture.GetContent(www);
						UnityEngine.Object.DestroyImmediate(this.Preview.mainTexture, true);
						this.Preview.width = Mathf.CeilToInt((float)this.Preview.height * (float)content.width / (float)content.height);
						this.Preview.mainTexture = content;
						this.Preview.name = this.npcia.ImageUrl;
					}
					catch (Exception ex)
					{
						ErrorReporting.Instance.ReportError(errorTitle, friendlyMsg, ex.Message, null, "", null, true, null, MessageBoxWithDetails.Type.Status);
					}
				}
				errorTitle = null;
				friendlyMsg = null;
			}
			UnityWebRequest www = null;
		}
		if (BusyDialog.IsVisible)
		{
			BusyDialog.Close();
		}
		yield return null;
		yield break;
		yield break;
	}

	// Token: 0x06003194 RID: 12692 RVA: 0x0015CEA0 File Offset: 0x0015B0A0
	public void Load(NPCIA npcia)
	{
		NPCIA npcia2 = (from p in npcia.children
		where p.IsTriggerAvailable()
		select p).FirstOrDefault<NPCIA>();
		if (npcia2 != null)
		{
			if (npcia2 is NPCIAAction && ((NPCIAAction)npcia2).Action is CTAAsyncCore)
			{
				CTAAsyncCore ctaasyncCore = ((NPCIAAction)npcia2).Action as CTAAsyncCore;
				if (ctaasyncCore.OnCompleteActions != null && ctaasyncCore.OnCompleteActions.Count == 0)
				{
					CTANPCIACore ctanpciacore = new CTANPCIACore();
					npcia.Actions.Add(ctanpciacore);
					ctanpciacore.Title = "News";
					ctanpciacore.Apops = new List<NPCIA>
					{
						npcia
					};
					ctaasyncCore.OnCompleteActions.Add(ctanpciacore);
				}
			}
			Session.Set(npcia2.GetSessionDataID(), 0f);
			this.Load(npcia2);
			return;
		}
		using (List<IARequiredCore>.Enumerator enumerator = npcia.Requirements.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (!enumerator.Current.IsRequirementMet(Session.MyPlayerData))
				{
					return;
				}
				if (DateTime.Now <= npcia.DateStart || (DateTime.Now >= npcia.DateEnd && npcia.DateStart != DateTime.MinValue))
				{
					return;
				}
			}
		}
		if (npcia is NPCIAAction)
		{
			((NPCIAAction)npcia).Action.Execute();
			return;
		}
		if (npcia is NPCIAShop)
		{
			UIShop.LoadShop(((NPCIAShop)npcia).ShopID, ShopType.Shop, 0);
			return;
		}
		if (npcia is NPCIAQuest)
		{
			UIQuest.ShowQuests(((NPCIAQuest)npcia).QuestIDs, ((NPCIAQuest)npcia).QuestIDs);
		}
	}

	// Token: 0x06003195 RID: 12693 RVA: 0x0015D054 File Offset: 0x0015B254
	public void OnClick()
	{
		this.Load(this.npcia.children.FirstOrDefault<NPCIA>());
	}

	// Token: 0x04002F88 RID: 12168
	public UILabel Title;

	// Token: 0x04002F89 RID: 12169
	public UILabel Subheading;

	// Token: 0x04002F8A RID: 12170
	public UILabel Body;

	// Token: 0x04002F8B RID: 12171
	public UILabel ButtonLabel;

	// Token: 0x04002F8C RID: 12172
	public UITexture Preview;

	// Token: 0x04002F8D RID: 12173
	public UIButton Button;

	// Token: 0x04002F8E RID: 12174
	public NPCIA npcia;
}
