using System;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x02000847 RID: 2119
	internal class Pay : MenuBase
	{
		// Token: 0x06003A30 RID: 14896 RVA: 0x0018EDB5 File Offset: 0x0018CFB5
		protected override void GetGui()
		{
			base.LabelAndTextField("Product: ", ref this.payProduct);
			if (base.Button("Call Pay"))
			{
				this.CallFBPay();
			}
			GUILayout.Space(10f);
		}

		// Token: 0x06003A31 RID: 14897 RVA: 0x0018EDE8 File Offset: 0x0018CFE8
		private void CallFBPay()
		{
			string product = this.payProduct;
			string action = "purchaseitem";
			int quantity = 1;
			FacebookDelegate<IPayResult> callback = new FacebookDelegate<IPayResult>(base.HandleResult);
			FB.Canvas.Pay(product, action, quantity, null, null, null, null, null, callback);
		}

		// Token: 0x04003966 RID: 14694
		private string payProduct = string.Empty;
	}
}
