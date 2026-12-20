using System;
using System.Collections;
using UnityEngine;

// Token: 0x0200023E RID: 574
public class ParticlePlayer : MonoBehaviour
{
	// Token: 0x06000FC3 RID: 4035 RVA: 0x0005CCF6 File Offset: 0x0005AEF6
	private void OnEnable()
	{
		this.childParticleSystem = base.GetComponentsInChildren<ParticleSystem>();
		base.StartCoroutine(this.Increase());
	}

	// Token: 0x06000FC4 RID: 4036 RVA: 0x0005CD11 File Offset: 0x0005AF11
	private IEnumerator Increase()
	{
		float speed = 1f;
		while (speed <= 2f)
		{
			for (int i = 0; i < this.childParticleSystem.Length; i++)
			{
				speed = Mathf.Lerp(speed, 2f, Time.deltaTime);
				this.childParticleSystem[i].main.simulationSpeed = speed;
			}
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x06000FC5 RID: 4037 RVA: 0x0005CD20 File Offset: 0x0005AF20
	private void OnDisable()
	{
		base.StopCoroutine(this.Increase());
	}

	// Token: 0x04000B8B RID: 2955
	private ParticleSystem[] childParticleSystem;
}
