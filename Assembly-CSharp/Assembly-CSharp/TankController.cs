using System;
using System.Collections.Generic;
using PigeonCoopToolkit.Effects.Trails;
using UnityEngine;

// Token: 0x02000248 RID: 584
public class TankController : MonoBehaviour
{
	// Token: 0x06000FE0 RID: 4064 RVA: 0x0005D28C File Offset: 0x0005B48C
	private void Update()
	{
		this.Animator.SetBool("InControl", this.InControl);
		if (this.InControl)
		{
			this.WeaponController.enabled = true;
			if (Input.GetKey(KeyCode.W))
			{
				this.Animator.SetBool("Forward", true);
				this.Animator.SetBool("Backward", false);
				this._moveSpeed += this.MoveAcceleration * Time.deltaTime * 2f;
				if (this._moveSpeed > this.MoveSpeed)
				{
					this._moveSpeed = this.MoveSpeed;
				}
			}
			else if (Input.GetKey(KeyCode.S))
			{
				this.Animator.SetBool("Backward", true);
				this.Animator.SetBool("Forward", false);
				this._moveSpeed -= this.MoveAcceleration * Time.deltaTime * 2f;
				if (this._moveSpeed < -this.MoveSpeed)
				{
					this._moveSpeed = -this.MoveSpeed;
				}
			}
			else
			{
				this.Animator.SetBool("Backward", false);
				this.Animator.SetBool("Forward", false);
			}
			if (Input.GetKey(KeyCode.D))
			{
				this._rotateSpeed += this.RotateAcceleration * Time.deltaTime * 2f;
				if (this._rotateSpeed > this.RotateSpeed)
				{
					this._rotateSpeed = this.RotateSpeed;
				}
			}
			else if (Input.GetKey(KeyCode.A))
			{
				this._rotateSpeed -= this.RotateAcceleration * Time.deltaTime * 2f;
				if (this._rotateSpeed < -this.RotateSpeed)
				{
					this._rotateSpeed = -this.RotateSpeed;
				}
			}
		}
		else
		{
			this.WeaponController.enabled = false;
		}
		if (Mathf.Abs(this._moveSpeed) > 0f)
		{
			this.TankTrackTrails.ForEach(delegate(Trail trail)
			{
				trail.Emit = true;
			});
		}
		else
		{
			this.TankTrackTrails.ForEach(delegate(Trail trail)
			{
				trail.Emit = false;
			});
		}
		base.transform.position += base.transform.forward * this._moveSpeed * Time.deltaTime;
		base.transform.RotateAround(base.transform.position, base.transform.up, this._rotateSpeed);
		this.TrailMaterial.mainTextureOffset = new Vector2(this.TrailMaterial.mainTextureOffset.x + Mathf.Sign(this._moveSpeed) * Mathf.Lerp(0f, this.TrailMaterialOffsetSpeed, Mathf.Abs(this._moveSpeed / this.MoveSpeed) + Mathf.Abs(this._rotateSpeed / this.RotateSpeed)), this.TrailMaterial.mainTextureOffset.y);
		this._moveSpeed = Mathf.MoveTowards(this._moveSpeed, 0f, this.MoveFriction * Time.deltaTime);
		this._rotateSpeed = Mathf.MoveTowards(this._rotateSpeed, 0f, this.RotateFriction * Time.deltaTime);
	}

	// Token: 0x04000BA9 RID: 2985
	public float TrailMaterialOffsetSpeed;

	// Token: 0x04000BAA RID: 2986
	public float MoveSpeed;

	// Token: 0x04000BAB RID: 2987
	public float MoveFriction;

	// Token: 0x04000BAC RID: 2988
	public float MoveAcceleration;

	// Token: 0x04000BAD RID: 2989
	public float RotateSpeed;

	// Token: 0x04000BAE RID: 2990
	public float RotateFriction;

	// Token: 0x04000BAF RID: 2991
	public float RotateAcceleration;

	// Token: 0x04000BB0 RID: 2992
	public Material TrailMaterial;

	// Token: 0x04000BB1 RID: 2993
	public Animator Animator;

	// Token: 0x04000BB2 RID: 2994
	public List<Trail> TankTrackTrails;

	// Token: 0x04000BB3 RID: 2995
	public TankWeaponController WeaponController;

	// Token: 0x04000BB4 RID: 2996
	private float _moveSpeed;

	// Token: 0x04000BB5 RID: 2997
	private float _rotateSpeed;

	// Token: 0x04000BB6 RID: 2998
	public bool InControl;
}
