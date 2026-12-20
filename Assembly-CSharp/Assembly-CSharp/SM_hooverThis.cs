using System;
using System.Collections;
using UnityEngine;

// Token: 0x020002BF RID: 703
public class SM_hooverThis : MonoBehaviour
{
	// Token: 0x0600154B RID: 5451 RVA: 0x000811A1 File Offset: 0x0007F3A1
	private void Start()
	{
		base.StartCoroutine(this.Hoover());
	}

	// Token: 0x0600154C RID: 5452 RVA: 0x000811B0 File Offset: 0x0007F3B0
	private IEnumerator Hoover()
	{
		Debug.Log(1);
		Vector3 start = base.transform.position;
		Vector3 end = this.UpAndDown ? (base.transform.position + Vector3.up * this.Amount) : (base.transform.position + Vector3.left * this.Amount);
		float elapsedTime = 0f;
		while (elapsedTime < this.Duration)
		{
			float num = elapsedTime / this.Duration;
			num = num * num * (3f - 2f * num);
			base.transform.position = Vector3.Lerp(start, end, num);
			elapsedTime += Time.deltaTime;
			if (elapsedTime >= this.Duration)
			{
				Vector3 vector = start;
				start = end;
				end = vector;
				elapsedTime = 0f;
			}
			yield return new WaitForEndOfFrame();
		}
		yield break;
	}

	// Token: 0x04000FAF RID: 4015
	public float Amount = 1f;

	// Token: 0x04000FB0 RID: 4016
	public float Duration = 1f;

	// Token: 0x04000FB1 RID: 4017
	public bool UpAndDown = true;
}
