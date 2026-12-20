using System;
using UnityEngine;

// Token: 0x02000649 RID: 1609
public class UIButtonPressParticle : MonoBehaviour
{
	// Token: 0x060029AE RID: 10670 RVA: 0x000F3464 File Offset: 0x000F1664
	private void Start()
	{
		this.ParticleSystem = base.GetComponent<ParticleSystem>();
		this.sprite = base.transform.parent.GetComponent<UISprite>();
		this.button = base.transform.parent.GetComponent<UIButton>();
		this.GlowScaleX = (float)this.sprite.width / 322.58f;
		this.GlowScaleY = (float)this.sprite.height / 357.14f;
		ParticleSystem.ShapeModule shape = this.ParticleSystem.shape;
		Vector3 scale = new Vector3(this.GlowScaleX, this.GlowScaleY, 0f);
		ParticleSystemShapeType shapeType = ParticleSystemShapeType.Box;
		shape.shapeType = shapeType;
		shape.scale = scale;
		UIEventListener uieventListener = UIEventListener.Get(this.button.gameObject);
		uieventListener.onClick = (UIEventListener.VoidDelegate)Delegate.Combine(uieventListener.onClick, new UIEventListener.VoidDelegate(this.ClickParticle));
	}

	// Token: 0x060029AF RID: 10671 RVA: 0x000F3540 File Offset: 0x000F1740
	private void ClickParticle(GameObject go)
	{
		this.ParticleSystem.Stop();
		this.ParticleSystem.Play();
	}

	// Token: 0x060029B0 RID: 10672 RVA: 0x000F3558 File Offset: 0x000F1758
	private void Update()
	{
	}

	// Token: 0x04002756 RID: 10070
	private float GlowScaleX;

	// Token: 0x04002757 RID: 10071
	private float GlowScaleY;

	// Token: 0x04002758 RID: 10072
	private ParticleSystem ParticleSystem;

	// Token: 0x04002759 RID: 10073
	private UISprite sprite;

	// Token: 0x0400275A RID: 10074
	private UIButton button;
}
