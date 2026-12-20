using System;
using UnityEngine;

// Token: 0x020002B7 RID: 695
public class SM_TransRimShaderFader : MonoBehaviour
{
	// Token: 0x06001531 RID: 5425 RVA: 0x0008098E File Offset: 0x0007EB8E
	public void Start()
	{
		this.r = base.GetComponent<Renderer>();
	}

	// Token: 0x06001532 RID: 5426 RVA: 0x0008099C File Offset: 0x0007EB9C
	public void Update()
	{
		this.timeGoes += Time.deltaTime * this.speed * this.startStr;
		this.currStr = this.startStr - this.timeGoes;
		if (this.r != null && this.r.isVisible)
		{
			RendererPropertyBlock.SetFloat(this.r, 0, SM_TransRimShaderFader.AllPowerId, this.currStr);
		}
	}

	// Token: 0x04000F81 RID: 3969
	public float startStr = 2f;

	// Token: 0x04000F82 RID: 3970
	public float speed = 3f;

	// Token: 0x04000F83 RID: 3971
	private float timeGoes;

	// Token: 0x04000F84 RID: 3972
	private float currStr;

	// Token: 0x04000F85 RID: 3973
	private static readonly int AllPowerId = Shader.PropertyToID("_AllPower");

	// Token: 0x04000F86 RID: 3974
	private Renderer r;
}
