using System;
using UnityEngine;

// Token: 0x020002C3 RID: 707
public class SM_prefabGenerator : MonoBehaviour
{
	// Token: 0x06001557 RID: 5463 RVA: 0x0008150B File Offset: 0x0007F70B
	public void Start()
	{
		if (this.thisManyTimes < 1)
		{
			this.thisManyTimes = 1;
		}
		this.trigger = this.overThisTime / (float)this.thisManyTimes;
	}

	// Token: 0x06001558 RID: 5464 RVA: 0x00081534 File Offset: 0x0007F734
	public void Update()
	{
		this.timeCounter += Time.deltaTime;
		if (this.timeCounter > this.trigger && this.effectCounter <= this.thisManyTimes)
		{
			this.rndNr = (int)Mathf.Floor(UnityEngine.Random.value * (float)this.createThis.Length);
			this.x_cur = base.transform.position.x + UnityEngine.Random.value * this.xWidth - this.xWidth * 0.5f;
			this.y_cur = base.transform.position.y + UnityEngine.Random.value * this.yWidth - this.yWidth * 0.5f;
			this.z_cur = base.transform.position.z + UnityEngine.Random.value * this.zWidth - this.zWidth * 0.5f;
			if (!this.allUseSameRotation || !this.allRotationDecided)
			{
				this.xRotCur = base.transform.rotation.x + UnityEngine.Random.value * this.xRotMax * 2f - this.xRotMax;
				this.yRotCur = base.transform.rotation.y + UnityEngine.Random.value * this.yRotMax * 2f - this.yRotMax;
				this.zRotCur = base.transform.rotation.z + UnityEngine.Random.value * this.zRotMax * 2f - this.zRotMax;
				this.allRotationDecided = true;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.createThis[this.rndNr], new Vector3(this.x_cur, this.y_cur, this.z_cur), base.transform.rotation);
			gameObject.transform.Rotate(this.xRotCur, this.yRotCur, this.zRotCur);
			if (!this.detachToWorld)
			{
				gameObject.transform.parent = base.transform;
			}
			this.timeCounter -= this.trigger;
			this.effectCounter++;
		}
	}

	// Token: 0x04000FC2 RID: 4034
	public GameObject[] createThis;

	// Token: 0x04000FC3 RID: 4035
	private int rndNr;

	// Token: 0x04000FC4 RID: 4036
	private int thisManyTimes = 3;

	// Token: 0x04000FC5 RID: 4037
	public float overThisTime = 1f;

	// Token: 0x04000FC6 RID: 4038
	public float xWidth;

	// Token: 0x04000FC7 RID: 4039
	public float yWidth;

	// Token: 0x04000FC8 RID: 4040
	public float zWidth;

	// Token: 0x04000FC9 RID: 4041
	public float xRotMax;

	// Token: 0x04000FCA RID: 4042
	public float yRotMax = 180f;

	// Token: 0x04000FCB RID: 4043
	public float zRotMax;

	// Token: 0x04000FCC RID: 4044
	public bool allUseSameRotation;

	// Token: 0x04000FCD RID: 4045
	private bool allRotationDecided;

	// Token: 0x04000FCE RID: 4046
	public bool detachToWorld = true;

	// Token: 0x04000FCF RID: 4047
	private float x_cur;

	// Token: 0x04000FD0 RID: 4048
	private float y_cur;

	// Token: 0x04000FD1 RID: 4049
	private float z_cur;

	// Token: 0x04000FD2 RID: 4050
	private float xRotCur;

	// Token: 0x04000FD3 RID: 4051
	private float yRotCur;

	// Token: 0x04000FD4 RID: 4052
	private float zRotCur;

	// Token: 0x04000FD5 RID: 4053
	private float timeCounter;

	// Token: 0x04000FD6 RID: 4054
	private int effectCounter;

	// Token: 0x04000FD7 RID: 4055
	private float trigger;
}
