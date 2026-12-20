using System;
using UnityEngine;

// Token: 0x020006FA RID: 1786
public class DragRotate : MonoBehaviour
{
	// Token: 0x060033FF RID: 13311 RVA: 0x0016C9F5 File Offset: 0x0016ABF5
	private void Start()
	{
		if (Input.touchSupported)
		{
			this.rotationSpeed /= 3f;
		}
	}

	// Token: 0x06003400 RID: 13312 RVA: 0x0016CA10 File Offset: 0x0016AC10
	public void SetTarget(Transform NewTransform)
	{
		this.target = NewTransform;
	}

	// Token: 0x06003401 RID: 13313 RVA: 0x0016CA19 File Offset: 0x0016AC19
	public void OnDrag(Vector2 d)
	{
		this.lastSpeed = d;
		this.target.transform.Rotate(0f, d.x * this.rotationSpeed, 0f);
	}

	// Token: 0x06003402 RID: 13314 RVA: 0x0016CA49 File Offset: 0x0016AC49
	public void OnDragEnd()
	{
		this.theSpeed = this.lastSpeed;
	}

	// Token: 0x06003403 RID: 13315 RVA: 0x0016CA58 File Offset: 0x0016AC58
	private void Update()
	{
		if (this.target != null)
		{
			this.theSpeed = Vector2.Lerp(this.theSpeed, Vector2.zero, Time.deltaTime * this.lerpSpeed);
			this.target.transform.Rotate(0f, this.theSpeed.x * this.rotationSpeed, 0f);
		}
	}

	// Token: 0x040031CE RID: 12750
	public Transform target;

	// Token: 0x040031CF RID: 12751
	public float rotationSpeed = -1f;

	// Token: 0x040031D0 RID: 12752
	public float lerpSpeed = 8f;

	// Token: 0x040031D1 RID: 12753
	private Vector2 theSpeed;

	// Token: 0x040031D2 RID: 12754
	private Vector2 lastSpeed;
}
