using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Game
{
	// Token: 0x020007FB RID: 2043
	public class AssetLoader<T> where T : class
	{
		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x060038A3 RID: 14499 RVA: 0x001859AD File Offset: 0x00183BAD
		public bool IsFinished
		{
			get
			{
				return this.pendingDownloads.Count == 0;
			}
		}

		// Token: 0x060038A4 RID: 14500 RVA: 0x001859C0 File Offset: 0x00183BC0
		public void DisposeAll()
		{
			foreach (AssetLoader<T>.BundleDownload bundleDownload in this.completedDownloads.Values)
			{
				bundleDownload.OnComplete = null;
				bundleDownload.BundleLoader.Dispose();
			}
			foreach (AssetLoader<T>.BundleDownload bundleDownload2 in this.pendingDownloads.Values)
			{
				bundleDownload2.OnComplete = null;
				bundleDownload2.BundleLoader.Dispose();
			}
			this.pendingDownloads.Clear();
			this.completedDownloads.Clear();
		}

		// Token: 0x060038A5 RID: 14501 RVA: 0x00185A88 File Offset: 0x00183C88
		public void Get(string assetName, BundleInfo bInfo, Action<T> onRecieved, bool isAssetCacheEnabled = false)
		{
			AssetLoader<T>.<>c__DisplayClass6_0 CS$<>8__locals1 = new AssetLoader<T>.<>c__DisplayClass6_0();
			CS$<>8__locals1.onRecieved = onRecieved;
			CS$<>8__locals1.bInfo = bInfo;
			CS$<>8__locals1.assetName = assetName;
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.isAssetCacheEnabled = isAssetCacheEnabled;
			if (CS$<>8__locals1.assetName == null || CS$<>8__locals1.bInfo == null)
			{
				return;
			}
			AssetLoader<T>.BundleDownload bundleDownload4;
			if (CS$<>8__locals1.isAssetCacheEnabled && this.completedDownloads.TryGetValue(CS$<>8__locals1.assetName, out bundleDownload4))
			{
				AssetBundleRequest abr = bundleDownload4.BundleLoader.Asset.LoadAssetAsync(CS$<>8__locals1.assetName);
				abr.completed += delegate(AsyncOperation _)
				{
					Action<T> onRecieved2 = CS$<>8__locals1.onRecieved;
					if (onRecieved2 == null)
					{
						return;
					}
					onRecieved2(abr.asset as T);
				};
				return;
			}
			AssetLoader<T>.BundleDownload bundleDownload2;
			if (this.pendingDownloads.TryGetValue(CS$<>8__locals1.assetName, out bundleDownload2))
			{
				AssetLoader<T>.BundleDownload bundleDownload3 = bundleDownload2;
				bundleDownload3.OnComplete = (Action<T>)Delegate.Combine(bundleDownload3.OnComplete, new Action<T>(delegate(T asset)
				{
					Action<T> onRecieved2 = CS$<>8__locals1.onRecieved;
					if (onRecieved2 == null)
					{
						return;
					}
					onRecieved2(asset);
				}));
				return;
			}
			AssetLoader<T>.BundleDownload bundleDownload = new AssetLoader<T>.BundleDownload();
			bundleDownload.OnComplete = delegate(T asset)
			{
				Action<T> onRecieved2 = CS$<>8__locals1.onRecieved;
				if (onRecieved2 == null)
				{
					return;
				}
				onRecieved2(asset);
			};
			this.pendingDownloads.Add(CS$<>8__locals1.assetName, bundleDownload);
			bundleDownload.BundleLoader = AssetBundleManager.LoadAssetBundle(CS$<>8__locals1.bInfo, delegate(AssetBundle bundle)
			{
				if (!(bundle == null))
				{
					AssetBundleRequest abr = bundle.LoadAssetAsync(CS$<>8__locals1.assetName);
					abr.completed += delegate(AsyncOperation _)
					{
						CS$<>8__locals1.<>4__this.pendingDownloads.Remove(CS$<>8__locals1.assetName);
						if (CS$<>8__locals1.isAssetCacheEnabled && abr.asset != null)
						{
							CS$<>8__locals1.<>4__this.completedDownloads.Add(CS$<>8__locals1.assetName, bundleDownload);
						}
						Action<T> onComplete2 = bundleDownload.OnComplete;
						if (onComplete2 == null)
						{
							return;
						}
						onComplete2(abr.asset as T);
					};
					return;
				}
				Debug.LogError(string.Concat(new string[]
				{
					"AssetLoader: bundle ",
					CS$<>8__locals1.bInfo.FileName,
					" failed to load, asset ",
					CS$<>8__locals1.assetName,
					" unavailable"
				}));
				CS$<>8__locals1.<>4__this.pendingDownloads.Remove(CS$<>8__locals1.assetName);
				Action<T> onComplete = bundleDownload.OnComplete;
				if (onComplete == null)
				{
					return;
				}
				onComplete(default(T));
			});
		}

		// Token: 0x04003731 RID: 14129
		private Dictionary<string, AssetLoader<T>.BundleDownload> pendingDownloads = new Dictionary<string, AssetLoader<T>.BundleDownload>();

		// Token: 0x04003732 RID: 14130
		private Dictionary<string, AssetLoader<T>.BundleDownload> completedDownloads = new Dictionary<string, AssetLoader<T>.BundleDownload>();

		// Token: 0x02000E37 RID: 3639
		private class BundleDownload
		{
			// Token: 0x040053D8 RID: 21464
			public Action<T> OnComplete;

			// Token: 0x040053D9 RID: 21465
			public AssetBundleLoader BundleLoader;
		}
	}
}
