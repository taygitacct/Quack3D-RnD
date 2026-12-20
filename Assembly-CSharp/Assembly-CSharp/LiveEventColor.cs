using System;
using UnityEngine;

// Token: 0x020003A8 RID: 936
public class LiveEventColor : MonoBehaviour
{
	// Token: 0x17000404 RID: 1028
	// (get) Token: 0x06001ED6 RID: 7894 RVA: 0x000BE138 File Offset: 0x000BC338
	private int MaterialPropertyId
	{
		get
		{
			if (this.materialPropertyIdName != this.MaterialPropertyName)
			{
				this.materialPropertyIdName = this.MaterialPropertyName;
				this.materialPropertyId = Shader.PropertyToID(this.MaterialPropertyName);
			}
			return this.materialPropertyId;
		}
	}

	// Token: 0x06001ED7 RID: 7895 RVA: 0x000BE170 File Offset: 0x000BC370
	public Color GetColor()
	{
		return RendererPropertyBlock.GetColor(this.MeshRenderer, 0, this.MaterialPropertyId);
	}

	// Token: 0x06001ED8 RID: 7896 RVA: 0x000BE184 File Offset: 0x000BC384
	public void SetColor(Color color)
	{
		RendererPropertyBlock.SetColor(this.MeshRenderer, 0, this.MaterialPropertyId, color);
	}

	// Token: 0x04001800 RID: 6144
	public MeshRenderer MeshRenderer;

	// Token: 0x04001801 RID: 6145
	public string MaterialPropertyName;

	// Token: 0x04001802 RID: 6146
	public Coroutine Coroutine;

	// Token: 0x04001803 RID: 6147
	private int materialPropertyId;

	// Token: 0x04001804 RID: 6148
	private string materialPropertyIdName;
}
