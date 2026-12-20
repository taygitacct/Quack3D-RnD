using System;
using UnityEngine;

namespace Facebook.Unity.Example
{
	// Token: 0x02000844 RID: 2116
	internal class DialogShare : MenuBase
	{
		// Token: 0x06003A21 RID: 14881 RVA: 0x0018E3A5 File Offset: 0x0018C5A5
		protected override bool ShowDialogModeSelector()
		{
			return false;
		}

		// Token: 0x06003A22 RID: 14882 RVA: 0x0018E3A8 File Offset: 0x0018C5A8
		protected override void GetGui()
		{
			bool enabled = GUI.enabled;
			if (base.Button("Share - Link"))
			{
				FB.ShareLink(new Uri("https://developers.facebook.com/"), "", "", null, new FacebookDelegate<IShareResult>(base.HandleResult));
			}
			if (base.Button("Share - Link Photo"))
			{
				FB.ShareLink(new Uri("https://developers.facebook.com/"), "Link Share", "Look I'm sharing a link", new Uri("http://i.imgur.com/j4M7vCO.jpg"), new FacebookDelegate<IShareResult>(base.HandleResult));
			}
			base.LabelAndTextField("Link", ref this.shareLink);
			base.LabelAndTextField("Title", ref this.shareTitle);
			base.LabelAndTextField("Description", ref this.shareDescription);
			base.LabelAndTextField("Image", ref this.shareImage);
			if (base.Button("Share - Custom"))
			{
				FB.ShareLink(new Uri(this.shareLink), this.shareTitle, this.shareDescription, new Uri(this.shareImage), new FacebookDelegate<IShareResult>(base.HandleResult));
			}
			GUI.enabled = (enabled && (!Constants.IsEditor || (Constants.IsEditor && FB.IsLoggedIn)));
			if (base.Button("Feed Share - No To"))
			{
				FB.FeedShare(string.Empty, new Uri("https://developers.facebook.com/"), "Test Title", "Test caption", "Test Description", new Uri("http://i.imgur.com/zkYlB.jpg"), string.Empty, new FacebookDelegate<IShareResult>(base.HandleResult));
			}
			base.LabelAndTextField("To", ref this.feedTo);
			base.LabelAndTextField("Link", ref this.feedLink);
			base.LabelAndTextField("Title", ref this.feedTitle);
			base.LabelAndTextField("Caption", ref this.feedCaption);
			base.LabelAndTextField("Description", ref this.feedDescription);
			base.LabelAndTextField("Image", ref this.feedImage);
			base.LabelAndTextField("Media Source", ref this.feedMediaSource);
			if (base.Button("Feed Share - Custom"))
			{
				FB.FeedShare(this.feedTo, string.IsNullOrEmpty(this.feedLink) ? null : new Uri(this.feedLink), this.feedTitle, this.feedCaption, this.feedDescription, string.IsNullOrEmpty(this.feedImage) ? null : new Uri(this.feedImage), this.feedMediaSource, new FacebookDelegate<IShareResult>(base.HandleResult));
			}
			GUI.enabled = enabled;
		}

		// Token: 0x04003959 RID: 14681
		private string shareLink = "https://developers.facebook.com/";

		// Token: 0x0400395A RID: 14682
		private string shareTitle = "Link Title";

		// Token: 0x0400395B RID: 14683
		private string shareDescription = "Link Description";

		// Token: 0x0400395C RID: 14684
		private string shareImage = "http://i.imgur.com/j4M7vCO.jpg";

		// Token: 0x0400395D RID: 14685
		private string feedTo = string.Empty;

		// Token: 0x0400395E RID: 14686
		private string feedLink = "https://developers.facebook.com/";

		// Token: 0x0400395F RID: 14687
		private string feedTitle = "Test Title";

		// Token: 0x04003960 RID: 14688
		private string feedCaption = "Test Caption";

		// Token: 0x04003961 RID: 14689
		private string feedDescription = "Test Description";

		// Token: 0x04003962 RID: 14690
		private string feedImage = "http://i.imgur.com/zkYlB.jpg";

		// Token: 0x04003963 RID: 14691
		private string feedMediaSource = string.Empty;
	}
}
