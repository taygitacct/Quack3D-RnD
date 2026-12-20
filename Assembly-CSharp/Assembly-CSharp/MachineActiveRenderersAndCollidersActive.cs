using System;
using UnityEngine;

// Token: 0x02000170 RID: 368
public class MachineActiveRenderersAndCollidersActive : MachineActive
{
	// Token: 0x06000585 RID: 1413 RVA: 0x00018B70 File Offset: 0x00016D70
	public void Start()
	{
		try
		{
			this.InteractiveObject.ActiveUpdated += this.OnMachineActiveUpdated;
			this.OnMachineActiveUpdated(this.InteractiveObject.IsActive);
		}
		catch (Exception innerException)
		{
			Debug.LogException(new Exception("AQ3DException-> [GameObject:" + this.GetPath() + "]", innerException), base.gameObject);
		}
	}

	// Token: 0x06000586 RID: 1414 RVA: 0x00018BE0 File Offset: 0x00016DE0
	private void OnMachineActiveUpdated(bool active)
	{
		foreach (Renderer renderer in base.TargetTransform.GetComponentsInChildren<Renderer>(true))
		{
			if (renderer.gameObject.layer != 10)
			{
				renderer.enabled = this.InteractiveObject.IsActive;
				ParticleSystemRenderer particleSystemRenderer = renderer as ParticleSystemRenderer;
				if (particleSystemRenderer != null)
				{
					ParticleSystem component = particleSystemRenderer.GetComponent<ParticleSystem>();
					if (component != null && !component.main.loop)
					{
						component.Play();
					}
				}
			}
		}
		Collider[] componentsInChildren2 = base.TargetTransform.GetComponentsInChildren<Collider>(true);
		for (int i = 0; i < componentsInChildren2.Length; i++)
		{
			componentsInChildren2[i].enabled = this.InteractiveObject.IsActive;
		}
	}
}
