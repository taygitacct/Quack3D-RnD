using System;
using UnityEngine;

// Token: 0x0200057D RID: 1405
public class ShowOverdraw : MonoBehaviour
{
	// Token: 0x06002262 RID: 8802 RVA: 0x000CCBD0 File Offset: 0x000CADD0
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.G))
		{
			this.showOverdraw();
		}
	}

	// Token: 0x06002263 RID: 8803 RVA: 0x000CCBE4 File Offset: 0x000CADE4
	public void showOverdraw()
	{
		if (!this.enableOD)
		{
			if (this.replacementShader == null)
			{
				this.replacementShader = Shader.Find(this.shader);
			}
			if (this.replacementShader != null)
			{
				Camera.main.SetReplacementShader(this.replacementShader, "");
				Camera.main.backgroundColor = new Color(0f, 0f, 0f, 0f);
			}
		}
		else
		{
			Camera.main.SetReplacementShader(null, "RenderType");
		}
		this.enableOD = !this.enableOD;
	}

	// Token: 0x04001FA8 RID: 8104
	public Shader replacementShader;

	// Token: 0x04001FA9 RID: 8105
	public string shader;

	// Token: 0x04001FAA RID: 8106
	private bool enableOD;
}
