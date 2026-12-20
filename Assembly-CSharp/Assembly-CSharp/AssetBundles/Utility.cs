using System;
using UnityEngine;

namespace AssetBundles
{
	// Token: 0x0200082B RID: 2091
	public class Utility
	{
		// Token: 0x06003988 RID: 14728 RVA: 0x0018B017 File Offset: 0x00189217
		public static string GetPlatformName()
		{
			return Utility.GetPlatformForAssetBundles(Application.platform);
		}

		// Token: 0x06003989 RID: 14729 RVA: 0x0018B023 File Offset: 0x00189223
		private static string GetPlatformForAssetBundles(RuntimePlatform platform)
		{
			if (platform <= RuntimePlatform.WindowsPlayer)
			{
				if (platform == RuntimePlatform.OSXPlayer)
				{
					return "OSX";
				}
				if (platform == RuntimePlatform.WindowsPlayer)
				{
					return "Windows";
				}
			}
			else
			{
				if (platform == RuntimePlatform.IPhonePlayer)
				{
					return "iOS";
				}
				if (platform == RuntimePlatform.Android)
				{
					return "Android";
				}
				if (platform == RuntimePlatform.WebGLPlayer)
				{
					return "WebGL";
				}
			}
			return null;
		}

		// Token: 0x040038DB RID: 14555
		public const string AssetBundlesOutputPath = "AssetBundles";
	}
}
