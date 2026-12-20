using System;
using UnityEngine;

// Token: 0x02000739 RID: 1849
public class ProjectionFillTime : MonoBehaviour
{
	// Token: 0x06003537 RID: 13623 RVA: 0x00175684 File Offset: 0x00173884
	private void Start()
	{
		Projector component = base.GetComponent<Projector>();
		this.projectionMaterial = new Material(component.material);
		component.material = this.projectionMaterial;
	}

	// Token: 0x06003538 RID: 13624 RVA: 0x001756B8 File Offset: 0x001738B8
	private void Update()
	{
		if (!this.projectionMaterial)
		{
			return;
		}
		if (this.projectionTimeElapsed > 0f)
		{
			this.projectionTimeElapsed -= Time.deltaTime / this.projectionTimeComplete;
			if (this.projectionTimeElapsed <= 0f)
			{
				this.projectionTimeElapsed = 0f;
			}
			this.projectionMaterial.SetFloat("_FillTime", this.projectionTimeElapsed);
		}
	}

	// Token: 0x06003539 RID: 13625 RVA: 0x00175727 File Offset: 0x00173927
	private void OnEnable()
	{
		if (!this.projectionMaterial)
		{
			this.projectionMaterial = base.GetComponent<Projector>().material;
		}
		this.projectionMaterial.SetFloat("_FillTime", 1f);
	}

	// Token: 0x0600353A RID: 13626 RVA: 0x0017575C File Offset: 0x0017395C
	private void OnDisable()
	{
		this.projectionTimeElapsed = 1f;
	}

	// Token: 0x04003304 RID: 13060
	public float projectionTimeComplete;

	// Token: 0x04003305 RID: 13061
	private float projectionTimeElapsed;

	// Token: 0x04003306 RID: 13062
	private Material projectionMaterial;
}
