using System;
using System.Collections.Generic;
using Facebook.Unity;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000049 RID: 73
public class FBWindowsGraphAPIManager : MonoBehaviour
{
	// Token: 0x060001EE RID: 494 RVA: 0x0000DB7B File Offset: 0x0000BD7B
	private void Start()
	{
		this.GraphAPIVersionText.text = "v17.0";
	}

	// Token: 0x060001EF RID: 495 RVA: 0x0000DB8D File Offset: 0x0000BD8D
	private void OnEnable()
	{
		this.GraphAPIVersion.text = " Current Graph API version: " + FB.GraphApiVersion + "\n SDK Graph API version: v17.0";
	}

	// Token: 0x060001F0 RID: 496 RVA: 0x0000DBB0 File Offset: 0x0000BDB0
	public void GraphAPI()
	{
		HttpMethod method = (HttpMethod)Enum.Parse(typeof(HttpMethod), this.QueryType.options[this.QueryType.value].text);
		FB.API(this.QueryText.text, method, delegate(IGraphResult result)
		{
			this.Logger.DebugLog(result.RawResult);
		}, this.formData);
	}

	// Token: 0x060001F1 RID: 497 RVA: 0x0000DC15 File Offset: 0x0000BE15
	public void SetGraphAPiVersion()
	{
		if (this.GraphAPIVersionText.text != "")
		{
			FB.GraphApiVersion = this.GraphAPIVersionText.text;
		}
		this.OnEnable();
	}

	// Token: 0x04000182 RID: 386
	public FBWindowsLogsManager Logger;

	// Token: 0x04000183 RID: 387
	public InputField QueryText;

	// Token: 0x04000184 RID: 388
	public Dropdown QueryType;

	// Token: 0x04000185 RID: 389
	public InputField GraphAPIVersionText;

	// Token: 0x04000186 RID: 390
	public Text GraphAPIVersion;

	// Token: 0x04000187 RID: 391
	private IDictionary<string, string> formData;
}
