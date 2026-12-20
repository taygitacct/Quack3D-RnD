using System;
using System.Collections;
using UnityEngine;

// Token: 0x020003C3 RID: 963
public class MapRegionsBtn : MonoBehaviour
{
	// Token: 0x06001F58 RID: 8024 RVA: 0x000C0BA0 File Offset: 0x000BEDA0
	private void Start()
	{
		if (this.hasMaterial)
		{
			this.rend = base.GetComponent<Renderer>();
			this.rend.sharedMaterial.renderQueue = 3300;
			this.currentColor = this.rend.sharedMaterial.color;
		}
		if (this.myMap == null)
		{
			this.myMap = base.GetComponentInParent<MapController>();
		}
	}

	// Token: 0x06001F59 RID: 8025 RVA: 0x000C0C06 File Offset: 0x000BEE06
	private void SetAlpha(float alpha)
	{
		this.currentColor.a = alpha;
		RendererPropertyBlock.SetColor(this.rend, 0, MapRegionsBtn.ColorId, this.currentColor);
	}

	// Token: 0x06001F5A RID: 8026 RVA: 0x000C0C2B File Offset: 0x000BEE2B
	private void OnHover(bool isOver)
	{
		if (this.hasMaterial)
		{
			if (isOver)
			{
				base.StartCoroutine(this.Fade());
				return;
			}
			base.StopAllCoroutines();
			this.SetAlpha(0f);
		}
	}

	// Token: 0x06001F5B RID: 8027 RVA: 0x000C0C57 File Offset: 0x000BEE57
	private IEnumerator Fade()
	{
		while ((double)this.currentColor.a < 0.7)
		{
			this.SetAlpha(this.currentColor.a + 0.2f);
			yield return null;
		}
		yield break;
	}

	// Token: 0x06001F5C RID: 8028 RVA: 0x000C0C66 File Offset: 0x000BEE66
	private IEnumerator FadeOut()
	{
		while (this.currentColor.a > 0f)
		{
			this.SetAlpha(this.currentColor.a - 0.02f);
			yield return null;
		}
		yield break;
	}

	// Token: 0x06001F5D RID: 8029 RVA: 0x000C0C78 File Offset: 0x000BEE78
	public void OnClick()
	{
		if (this.hasMaterial)
		{
			this.SetAlpha(0f);
		}
		if (!(base.name == "WorldMapBtn") && !(base.name == "WorldMapExit"))
		{
			this.myMap.LoadRegion(this.myRegionPrefab);
			return;
		}
		if (base.name == "WorldMapExit")
		{
			base.transform.parent.GetComponent<MapController>().Close();
		}
		this.myWordMapBg.SetActive(true);
		if (base.transform.parent.GetComponent<MapController>().currentRegion)
		{
			UnityEngine.Object.Destroy(base.transform.parent.GetComponent<MapController>().currentRegion);
			return;
		}
		base.transform.parent.GetComponent<MapController>().Close();
	}

	// Token: 0x0400189A RID: 6298
	private static readonly int ColorId = Shader.PropertyToID("_Color");

	// Token: 0x0400189B RID: 6299
	public MapController myMap;

	// Token: 0x0400189C RID: 6300
	public GameObject myWordMapBg;

	// Token: 0x0400189D RID: 6301
	public GameObject myRegionPrefab;

	// Token: 0x0400189E RID: 6302
	public GameObject myRegion;

	// Token: 0x0400189F RID: 6303
	public bool hasMaterial = true;

	// Token: 0x040018A0 RID: 6304
	public float duration = 1f;

	// Token: 0x040018A1 RID: 6305
	private Renderer rend;

	// Token: 0x040018A2 RID: 6306
	private Color currentColor;
}
