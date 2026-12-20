using System;
using UnityEngine;
using UnityEngine.SignInWithApple;

// Token: 0x0200078B RID: 1931
public class SignInWithAppleTest : MonoBehaviour
{
	// Token: 0x060037C5 RID: 14277 RVA: 0x0018431A File Offset: 0x0018251A
	public void Start()
	{
		base.gameObject.AddComponent<SignInWithApple>();
		this.Open();
	}

	// Token: 0x060037C6 RID: 14278 RVA: 0x0018432E File Offset: 0x0018252E
	public void Open()
	{
		base.gameObject.SetActive(true);
	}

	// Token: 0x060037C7 RID: 14279 RVA: 0x0018433C File Offset: 0x0018253C
	public void Close()
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x060037C8 RID: 14280 RVA: 0x0018434A File Offset: 0x0018254A
	public void ButtonPress()
	{
		base.gameObject.GetComponent<SignInWithApple>().Login(new SignInWithApple.Callback(this.OnLogin));
	}

	// Token: 0x060037C9 RID: 14281 RVA: 0x00184368 File Offset: 0x00182568
	public void CredentialButton()
	{
		base.gameObject.GetComponent<SignInWithApple>().GetCredentialState("<userid>", new SignInWithApple.Callback(this.OnCredentialState));
	}

	// Token: 0x060037CA RID: 14282 RVA: 0x0018438B File Offset: 0x0018258B
	private void OnCredentialState(SignInWithApple.CallbackArgs args)
	{
		Debug.Log("User credential state is: " + args.credentialState.ToString());
	}

	// Token: 0x060037CB RID: 14283 RVA: 0x001843AE File Offset: 0x001825AE
	private void OnLogin(SignInWithApple.CallbackArgs args)
	{
		Debug.Log("Sign in with Apple login has completed.");
	}
}
