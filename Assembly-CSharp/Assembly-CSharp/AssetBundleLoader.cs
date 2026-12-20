using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200025D RID: 605
public class AssetBundleLoader : IEnumerator
{
	// Token: 0x0600101B RID: 4123 RVA: 0x0005E1AE File Offset: 0x0005C3AE
	public AssetBundleLoader(BundleInfo bundleinfo, Action<AssetBundle> OnComplete)
	{
		this.bundleinfo = bundleinfo;
		this.FullUrl = AssetBundleLoader.GetFullUrl(bundleinfo);
		this.IsLocal = LocalBundleOverride.IsLocalUrl(this.FullUrl);
	}

	// Token: 0x0600101C RID: 4124 RVA: 0x0005E1DA File Offset: 0x0005C3DA
	public AssetBundleLoader(BundleInfo bundleinfo)
	{
		this.bundleinfo = bundleinfo;
		this.FullUrl = AssetBundleLoader.GetFullUrl(bundleinfo);
		this.IsLocal = LocalBundleOverride.IsLocalUrl(this.FullUrl);
	}

	// Token: 0x0600101D RID: 4125 RVA: 0x0005E206 File Offset: 0x0005C406
	public static string GetFullUrl(BundleInfo bundleinfo)
	{
		return LocalBundleOverride.ResolveUrl(bundleinfo.FileName) ?? (Main.AssetBundleURL + bundleinfo.FileName);
	}

	// Token: 0x1700023C RID: 572
	// (get) Token: 0x0600101E RID: 4126 RVA: 0x0005E227 File Offset: 0x0005C427
	public uint Version
	{
		get
		{
			return (uint)this.bundleinfo.Version;
		}
	}

	// Token: 0x1700023D RID: 573
	// (get) Token: 0x0600101F RID: 4127 RVA: 0x0005E234 File Offset: 0x0005C434
	public long CRC
	{
		get
		{
			return this.bundleinfo.CRC;
		}
	}

	// Token: 0x06001020 RID: 4128 RVA: 0x0005E241 File Offset: 0x0005C441
	public void Complete(string error, AssetBundle asset)
	{
		this.Error = error;
		this.Asset = asset;
		this.HoldsReference = (asset != null && string.IsNullOrEmpty(error));
		this.isComplete = true;
		Action<AssetBundle> onComplete = this.OnComplete;
		if (onComplete == null)
		{
			return;
		}
		onComplete(asset);
	}

	// Token: 0x06001021 RID: 4129 RVA: 0x0005E281 File Offset: 0x0005C481
	public float GetProgress()
	{
		return Mathf.Clamp01(AssetBundleManager.GetProgress(this));
	}

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x06001022 RID: 4130 RVA: 0x0005E28E File Offset: 0x0005C48E
	public object Current
	{
		get
		{
			return null;
		}
	}

	// Token: 0x06001023 RID: 4131 RVA: 0x0005E291 File Offset: 0x0005C491
	public bool MoveNext()
	{
		return !this.isDone;
	}

	// Token: 0x06001024 RID: 4132 RVA: 0x0005E29C File Offset: 0x0005C49C
	public void Reset()
	{
	}

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x06001025 RID: 4133 RVA: 0x0005E29E File Offset: 0x0005C49E
	public bool isDone
	{
		get
		{
			return this.isComplete;
		}
	}

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x06001026 RID: 4134 RVA: 0x0005E2A6 File Offset: 0x0005C4A6
	public bool isError
	{
		get
		{
			return this.isDone && !string.IsNullOrEmpty(this.Error);
		}
	}

	// Token: 0x06001027 RID: 4135 RVA: 0x0005E2C0 File Offset: 0x0005C4C0
	public void Dispose()
	{
		AssetBundleManager.Remove(this);
	}

	// Token: 0x04000BED RID: 3053
	private bool isComplete;

	// Token: 0x04000BEE RID: 3054
	public string FullUrl;

	// Token: 0x04000BEF RID: 3055
	public bool IsLocal;

	// Token: 0x04000BF0 RID: 3056
	public string Error;

	// Token: 0x04000BF1 RID: 3057
	public BundleInfo bundleinfo;

	// Token: 0x04000BF2 RID: 3058
	public Action<AssetBundle> OnComplete;

	// Token: 0x04000BF3 RID: 3059
	public AssetBundle Asset;

	// Token: 0x04000BF4 RID: 3060
	internal bool HoldsReference;
}
