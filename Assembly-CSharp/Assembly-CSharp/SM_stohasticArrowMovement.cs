using System;
using UnityEngine;

// Token: 0x020002C8 RID: 712
public class SM_stohasticArrowMovement : MonoBehaviour
{
	// Token: 0x06001564 RID: 5476 RVA: 0x00081AD3 File Offset: 0x0007FCD3
	public void RandomizeSpeed()
	{
		this.speed = UnityEngine.Random.Range(this.minSpeed, this.maxSpeed);
	}

	// Token: 0x06001565 RID: 5477 RVA: 0x00081AEC File Offset: 0x0007FCEC
	public void RandomizeXRot()
	{
		float num = UnityEngine.Random.value * this.rotRandomPlus;
		this.curRotSpeedX = this.rotSpeed * num;
	}

	// Token: 0x06001566 RID: 5478 RVA: 0x00081B14 File Offset: 0x0007FD14
	public void RandomizeYRot()
	{
		float num = UnityEngine.Random.value * this.rotRandomPlus;
		this.curRotSpeedY = this.rotSpeed * num;
	}

	// Token: 0x06001567 RID: 5479 RVA: 0x00081B3C File Offset: 0x0007FD3C
	public void Start()
	{
		this.RandomizeSpeed();
		if ((double)UnityEngine.Random.value > 0.5)
		{
			this.xDir = !this.xDir;
		}
		if ((double)UnityEngine.Random.value > 0.5)
		{
			this.yDir = !this.yDir;
		}
		this.timeToChangeY = UnityEngine.Random.Range(this.changeRotMin, this.changeRotMax);
		this.timeToChangeX = UnityEngine.Random.Range(this.changeRotMin, this.changeRotMax);
		this.timeToChangeSpeed = UnityEngine.Random.Range(this.changeSpeedMin, this.changeSpeedMax);
		this.curRotSpeedX = UnityEngine.Random.Range(this.rotSpeed, this.rotSpeed + this.rotRandomPlus);
		this.curRotSpeedY = UnityEngine.Random.Range(this.rotSpeed, this.rotSpeed + this.rotRandomPlus);
	}

	// Token: 0x06001568 RID: 5480 RVA: 0x00081C10 File Offset: 0x0007FE10
	public void Update()
	{
		if (this.xDir)
		{
			this.lendX += Time.deltaTime * this.curRotSpeedX;
		}
		if (!this.xDir)
		{
			this.lendX -= Time.deltaTime * this.curRotSpeedX;
		}
		if (this.yDir)
		{
			this.lendY += Time.deltaTime * this.curRotSpeedY;
		}
		if (!this.yDir)
		{
			this.lendY -= Time.deltaTime * this.curRotSpeedY;
		}
		if (this.lendX > this.rotTreshold)
		{
			this.lendX = this.rotTreshold;
			this.xDir = !this.xDir;
		}
		if (this.lendX > this.rotTreshold)
		{
			this.lendX = -this.rotTreshold;
			this.xDir = !this.xDir;
		}
		if (this.lendY > this.rotTreshold)
		{
			this.lendY = this.rotTreshold;
			this.yDir = !this.yDir;
		}
		if (this.lendY > this.rotTreshold)
		{
			this.lendY = -this.rotTreshold;
			this.yDir = !this.yDir;
		}
		base.transform.Rotate(this.lendX * Time.deltaTime, this.lendY * Time.deltaTime, 0f);
		base.transform.Translate(0f, this.speed * Time.deltaTime, 0f);
		this.timeGoesX += Time.deltaTime;
		this.timeGoesY += Time.deltaTime;
		this.timeGoesSpeed += Time.deltaTime;
		if (this.timeGoesX > this.timeToChangeX)
		{
			this.xDir = !this.xDir;
			this.timeGoesX -= this.timeGoesX;
			this.timeToChangeX = UnityEngine.Random.Range(this.changeRotMin, this.changeRotMax);
			this.curRotSpeedX = UnityEngine.Random.Range(this.rotSpeed, this.rotSpeed + this.rotRandomPlus);
		}
		if (this.timeGoesY > this.timeToChangeY)
		{
			this.yDir = !this.yDir;
			this.timeGoesY -= this.timeGoesY;
			this.timeToChangeY = UnityEngine.Random.Range(this.changeRotMin, this.changeRotMax);
			this.curRotSpeedY = UnityEngine.Random.Range(this.rotSpeed, this.rotSpeed + this.rotRandomPlus);
		}
		if (this.timeGoesSpeed > this.timeToChangeSpeed)
		{
			this.RandomizeSpeed();
			this.timeGoesSpeed -= this.timeGoesSpeed;
			this.timeToChangeSpeed = UnityEngine.Random.Range(this.changeSpeedMin, this.changeSpeedMax);
			Debug.Log("hejj");
		}
	}

	// Token: 0x04000FE9 RID: 4073
	public float rotSpeed = 3f;

	// Token: 0x04000FEA RID: 4074
	public float rotRandomPlus = 0.5f;

	// Token: 0x04000FEB RID: 4075
	public float rotTreshold = 50f;

	// Token: 0x04000FEC RID: 4076
	public float changeRotMin = 1f;

	// Token: 0x04000FED RID: 4077
	public float changeRotMax = 2f;

	// Token: 0x04000FEE RID: 4078
	public float minSpeed = 0.5f;

	// Token: 0x04000FEF RID: 4079
	public float maxSpeed = 2f;

	// Token: 0x04000FF0 RID: 4080
	public float changeSpeedMin = 0.5f;

	// Token: 0x04000FF1 RID: 4081
	public float changeSpeedMax = 2f;

	// Token: 0x04000FF2 RID: 4082
	private float speed;

	// Token: 0x04000FF3 RID: 4083
	private float timeGoesX;

	// Token: 0x04000FF4 RID: 4084
	private float timeGoesY;

	// Token: 0x04000FF5 RID: 4085
	private float timeGoesSpeed;

	// Token: 0x04000FF6 RID: 4086
	private float timeToChangeX = 0.1f;

	// Token: 0x04000FF7 RID: 4087
	private float timeToChangeY = 0.1f;

	// Token: 0x04000FF8 RID: 4088
	private float timeToChangeSpeed = 0.1f;

	// Token: 0x04000FF9 RID: 4089
	private bool xDir = true;

	// Token: 0x04000FFA RID: 4090
	private bool yDir = true;

	// Token: 0x04000FFB RID: 4091
	private float curRotSpeedX;

	// Token: 0x04000FFC RID: 4092
	private float curRotSpeedY;

	// Token: 0x04000FFD RID: 4093
	private float lendX;

	// Token: 0x04000FFE RID: 4094
	private float lendY;
}
