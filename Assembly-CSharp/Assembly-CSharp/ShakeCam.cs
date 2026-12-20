using System;
using UnityEngine;

// Token: 0x02000021 RID: 33
public class ShakeCam : MonoBehaviour
{
	// Token: 0x060000D0 RID: 208 RVA: 0x000089C0 File Offset: 0x00006BC0
	private void Start()
	{
		this.position = base.transform.localPosition;
		this.rotationQuat = (this.initialRotation = base.transform.localRotation);
	}

	// Token: 0x060000D1 RID: 209 RVA: 0x000089F8 File Offset: 0x00006BF8
	private void Update()
	{
		if (this.type == ShakeCam.NoiseType.Position || this.type == ShakeCam.NoiseType.Dual)
		{
			this.ShakePosition();
		}
		if (this.type == ShakeCam.NoiseType.Rotation || this.type == ShakeCam.NoiseType.Dual)
		{
			this.ShakeRotation();
		}
	}

	// Token: 0x060000D2 RID: 210 RVA: 0x00008A2C File Offset: 0x00006C2C
	public void ShakeRotation()
	{
		this.rotationQuat = Quaternion.Euler(this.initialRotation.eulerAngles + Vector3.Scale(SmoothRandom.GetVector3(this.rotationShakeSpeed), this.rotationShakeRange));
		base.transform.localRotation = this.rotationQuat;
	}

	// Token: 0x060000D3 RID: 211 RVA: 0x00008A7B File Offset: 0x00006C7B
	public void ShakePosition()
	{
		base.transform.localPosition = this.position + Vector3.Scale(SmoothRandom.GetVector3(this.positionShakeSpeed), this.positionShakeRange);
	}

	// Token: 0x040000D4 RID: 212
	public float positionShakeSpeed = 0.1f;

	// Token: 0x040000D5 RID: 213
	public Vector3 positionShakeRange = new Vector3(0.1f, 0.1f, 0.1f);

	// Token: 0x040000D6 RID: 214
	public float rotationShakeSpeed = 0.1f;

	// Token: 0x040000D7 RID: 215
	public Vector3 rotationShakeRange = new Vector3(4f, 4f, 4f);

	// Token: 0x040000D8 RID: 216
	private Vector3 position;

	// Token: 0x040000D9 RID: 217
	private Quaternion initialRotation;

	// Token: 0x040000DA RID: 218
	private Quaternion rotationQuat;

	// Token: 0x040000DB RID: 219
	public ShakeCam.NoiseType type = ShakeCam.NoiseType.Dual;

	// Token: 0x020008F1 RID: 2289
	public enum NoiseType
	{
		// Token: 0x04003B69 RID: 15209
		None,
		// Token: 0x04003B6A RID: 15210
		Position,
		// Token: 0x04003B6B RID: 15211
		Rotation,
		// Token: 0x04003B6C RID: 15212
		Dual
	}
}
