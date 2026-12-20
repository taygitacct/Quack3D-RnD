using System;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using AOT;

namespace UnityEngine.SignInWithApple
{
	// Token: 0x020007A8 RID: 1960
	public class SignInWithApple : MonoBehaviour
	{
		// Token: 0x06003801 RID: 14337 RVA: 0x001849FC File Offset: 0x00182BFC
		[MonoPInvokeCallback(typeof(SignInWithApple.LoginCompleted))]
		private static void LoginCompletedCallback(int result, [MarshalAs(UnmanagedType.Struct)] UserInfo info)
		{
			SignInWithApple.CallbackArgs args = default(SignInWithApple.CallbackArgs);
			if (result != 0)
			{
				args.userInfo = new UserInfo
				{
					idToken = info.idToken,
					displayName = info.displayName,
					email = info.email,
					userId = info.userId,
					userDetectionStatus = info.userDetectionStatus
				};
			}
			else
			{
				args.error = info.error;
			}
			SignInWithApple.s_LoginCompletedCallback(args);
			SignInWithApple.s_LoginCompletedCallback = null;
		}

		// Token: 0x06003802 RID: 14338 RVA: 0x00184A88 File Offset: 0x00182C88
		[MonoPInvokeCallback(typeof(SignInWithApple.GetCredentialStateCompleted))]
		private static void GetCredentialStateCallback([MarshalAs(UnmanagedType.SysInt)] UserCredentialState state)
		{
			SignInWithApple.CallbackArgs args = new SignInWithApple.CallbackArgs
			{
				credentialState = state
			};
			SignInWithApple.s_CredentialStateCallback(args);
			SignInWithApple.s_CredentialStateCallback = null;
		}

		// Token: 0x06003803 RID: 14339 RVA: 0x00184AB8 File Offset: 0x00182CB8
		public void GetCredentialState(string userID)
		{
			this.GetCredentialState(userID, new SignInWithApple.Callback(this.TriggerCredentialStateEvent));
		}

		// Token: 0x06003804 RID: 14340 RVA: 0x00184ACD File Offset: 0x00182CCD
		public void GetCredentialState(string userID, SignInWithApple.Callback callback)
		{
			if (SignInWithApple.s_CredentialStateCallback != null)
			{
				throw new InvalidOperationException("Credential state fetch called while another request is in progress");
			}
			SignInWithApple.s_CredentialStateCallback = callback;
			this.GetCredentialStateInternal(userID);
		}

		// Token: 0x06003805 RID: 14341 RVA: 0x00184AEE File Offset: 0x00182CEE
		private void GetCredentialStateInternal(string userID)
		{
		}

		// Token: 0x06003806 RID: 14342 RVA: 0x00184AF0 File Offset: 0x00182CF0
		public void Login()
		{
			this.Login(new SignInWithApple.Callback(this.TriggerOnLoginEvent));
		}

		// Token: 0x06003807 RID: 14343 RVA: 0x00184B04 File Offset: 0x00182D04
		public void Login(SignInWithApple.Callback callback)
		{
			if (SignInWithApple.s_LoginCompletedCallback != null)
			{
				throw new InvalidOperationException("Login called while another login is in progress");
			}
			SignInWithApple.s_LoginCompletedCallback = callback;
			this.LoginInternal();
		}

		// Token: 0x06003808 RID: 14344 RVA: 0x00184B24 File Offset: 0x00182D24
		private void LoginInternal()
		{
		}

		// Token: 0x06003809 RID: 14345 RVA: 0x00184B28 File Offset: 0x00182D28
		private void TriggerOnLoginEvent(SignInWithApple.CallbackArgs args)
		{
			if (args.error != null)
			{
				this.TriggerOnErrorEvent(args);
				return;
			}
			SignInWithApple.s_EventQueue.Enqueue(delegate
			{
				if (this.onLogin != null)
				{
					this.onLogin.Invoke(args);
				}
			});
		}

		// Token: 0x0600380A RID: 14346 RVA: 0x00184B7C File Offset: 0x00182D7C
		private void TriggerCredentialStateEvent(SignInWithApple.CallbackArgs args)
		{
			if (args.error != null)
			{
				this.TriggerOnErrorEvent(args);
				return;
			}
			SignInWithApple.s_EventQueue.Enqueue(delegate
			{
				if (this.onCredentialState != null)
				{
					this.onCredentialState.Invoke(args);
				}
			});
		}

		// Token: 0x0600380B RID: 14347 RVA: 0x00184BD0 File Offset: 0x00182DD0
		private void TriggerOnErrorEvent(SignInWithApple.CallbackArgs args)
		{
			SignInWithApple.s_EventQueue.Enqueue(delegate
			{
				if (this.onError != null)
				{
					this.onError.Invoke(args);
				}
			});
		}

		// Token: 0x0600380C RID: 14348 RVA: 0x00184C08 File Offset: 0x00182E08
		public void Update()
		{
			Action action;
			while (SignInWithApple.s_EventQueue.TryDequeue(out action))
			{
				action();
			}
		}

		// Token: 0x04003645 RID: 13893
		private static SignInWithApple.Callback s_LoginCompletedCallback;

		// Token: 0x04003646 RID: 13894
		private static SignInWithApple.Callback s_CredentialStateCallback;

		// Token: 0x04003647 RID: 13895
		private static readonly ConcurrentQueue<Action> s_EventQueue = new ConcurrentQueue<Action>();

		// Token: 0x04003648 RID: 13896
		[Header("Event fired when login is complete.")]
		public SignInWithAppleEvent onLogin;

		// Token: 0x04003649 RID: 13897
		[Header("Event fired when the users credential state has been retrieved.")]
		public SignInWithAppleEvent onCredentialState;

		// Token: 0x0400364A RID: 13898
		[Header("Event fired when there is an error.")]
		public SignInWithAppleEvent onError;

		// Token: 0x02000E2D RID: 3629
		public struct CallbackArgs
		{
			// Token: 0x040053C2 RID: 21442
			public UserCredentialState credentialState;

			// Token: 0x040053C3 RID: 21443
			public UserInfo userInfo;

			// Token: 0x040053C4 RID: 21444
			public string error;
		}

		// Token: 0x02000E2E RID: 3630
		// (Invoke) Token: 0x06004E9D RID: 20125
		public delegate void Callback(SignInWithApple.CallbackArgs args);

		// Token: 0x02000E2F RID: 3631
		// (Invoke) Token: 0x06004EA1 RID: 20129
		private delegate void LoginCompleted(int result, UserInfo info);

		// Token: 0x02000E30 RID: 3632
		// (Invoke) Token: 0x06004EA5 RID: 20133
		private delegate void GetCredentialStateCompleted(UserCredentialState state);
	}
}
