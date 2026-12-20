using System;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x02000848 RID: 2120
	internal class Subscription : MenuBase
	{
		// Token: 0x06003A33 RID: 14899 RVA: 0x0018EE3C File Offset: 0x0018D03C
		protected override void GetGui()
		{
			if (base.Button("Call Get Subscribable Catalog"))
			{
				this.CallGetSubscribableCatalog();
			}
			GUILayout.Space(10f);
			base.LabelAndTextField("Purchase Subscription Product Id: ", ref this.subscriptionProductId);
			if (base.Button("Call Purchase Subscription"))
			{
				this.CallPurchaseSubscription();
			}
			GUILayout.Space(10f);
			if (base.Button("Call Get Subscriptions"))
			{
				this.CallGetSubscriptions();
			}
			GUILayout.Space(10f);
			base.LabelAndTextField("Cancel Subscription Id: ", ref this.cancelSubscriptionProductId);
			if (base.Button("Call Cancel Subscription"))
			{
				this.CallCancelSubscription();
			}
			GUILayout.Space(10f);
		}

		// Token: 0x06003A34 RID: 14900 RVA: 0x0018EEDF File Offset: 0x0018D0DF
		private void CallGetSubscribableCatalog()
		{
			FB.GetSubscribableCatalog(new FacebookDelegate<ISubscribableCatalogResult>(base.HandleResult));
		}

		// Token: 0x06003A35 RID: 14901 RVA: 0x0018EEF2 File Offset: 0x0018D0F2
		private void CallPurchaseSubscription()
		{
			FB.PurchaseSubscription(this.subscriptionProductId, new FacebookDelegate<ISubscriptionResult>(base.HandleResult));
		}

		// Token: 0x06003A36 RID: 14902 RVA: 0x0018EF0B File Offset: 0x0018D10B
		private void CallGetSubscriptions()
		{
			FB.GetSubscriptions(new FacebookDelegate<ISubscriptionsResult>(base.HandleResult));
		}

		// Token: 0x06003A37 RID: 14903 RVA: 0x0018EF1E File Offset: 0x0018D11E
		private void CallCancelSubscription()
		{
			FB.CancelSubscription(this.cancelSubscriptionProductId, new FacebookDelegate<ICancelSubscriptionResult>(base.HandleResult));
		}

		// Token: 0x04003967 RID: 14695
		private string subscriptionProductId = string.Empty;

		// Token: 0x04003968 RID: 14696
		private string cancelSubscriptionProductId = string.Empty;
	}
}
