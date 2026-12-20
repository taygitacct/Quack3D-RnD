using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200028E RID: 654
public class NPCGhostFade : MonoBehaviour
{
	// Token: 0x17000260 RID: 608
	// (get) Token: 0x06001248 RID: 4680 RVA: 0x0006AAE8 File Offset: 0x00068CE8
	public bool HasGhostRenderers
	{
		get
		{
			if (this.targets.Count == 0)
			{
				this.Scan();
			}
			return this.targets.Count > 0;
		}
	}

	// Token: 0x06001249 RID: 4681 RVA: 0x0006AB0B File Offset: 0x00068D0B
	private void OnEnable()
	{
		this.Scan();
		this.current = 1f;
		if (this.FadeInOnSpawn && this.targets.Count > 0)
		{
			this.Begin(NPCGhostFade.Mode.In, 0f, 1f);
		}
	}

	// Token: 0x0600124A RID: 4682 RVA: 0x0006AB45 File Offset: 0x00068D45
	private void OnDisable()
	{
		if (this.mode == NPCGhostFade.Mode.None)
		{
			return;
		}
		if (this.destroyWhenDone)
		{
			this.Finish();
			return;
		}
		this.mode = NPCGhostFade.Mode.None;
		this.Apply(1f);
	}

	// Token: 0x0600124B RID: 4683 RVA: 0x0006AB74 File Offset: 0x00068D74
	private void LateUpdate()
	{
		if (this.mode == NPCGhostFade.Mode.None)
		{
			return;
		}
		this.elapsed += Time.deltaTime;
		if (this.elapsed >= 2f)
		{
			this.Finish();
			return;
		}
		this.Apply(Mathf.Lerp(this.from, this.to, this.elapsed / 2f));
	}

	// Token: 0x0600124C RID: 4684 RVA: 0x0006ABD4 File Offset: 0x00068DD4
	public void FadeOut(bool destroyWhenDone)
	{
		if (this.targets.Count == 0)
		{
			this.Scan();
		}
		this.destroyWhenDone = destroyWhenDone;
		float startAlpha = (this.mode == NPCGhostFade.Mode.In && this.elapsed <= 0f) ? 1f : this.current;
		this.Begin(NPCGhostFade.Mode.Out, startAlpha, 0f);
		if (this.targets.Count == 0)
		{
			this.Finish();
		}
	}

	// Token: 0x0600124D RID: 4685 RVA: 0x0006AC40 File Offset: 0x00068E40
	public void Finish()
	{
		if (this.mode == NPCGhostFade.Mode.None)
		{
			return;
		}
		int num = (int)this.mode;
		this.mode = NPCGhostFade.Mode.None;
		this.Apply(this.to);
		if (num == 2 && this.destroyWhenDone)
		{
			this.destroyWhenDone = false;
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x0600124E RID: 4686 RVA: 0x0006AC8C File Offset: 0x00068E8C
	private void Begin(NPCGhostFade.Mode m, float startAlpha, float endAlpha)
	{
		this.mode = m;
		this.from = startAlpha;
		this.to = endAlpha;
		this.elapsed = 0f;
		this.Apply(this.from);
	}

	// Token: 0x0600124F RID: 4687 RVA: 0x0006ACBC File Offset: 0x00068EBC
	private void Scan()
	{
		this.targets.Clear();
		foreach (Renderer renderer in base.GetComponentsInChildren<Renderer>(true))
		{
			foreach (Material material in renderer.sharedMaterials)
			{
				if (!(material == null) && !(material.shader == null) && material.shader.name.Contains("Ghost") && material.HasProperty(NPCGhostFade.RIM_COLOR))
				{
					this.targets.Add(new NPCGhostFade.Target
					{
						renderer = renderer,
						authored = material.GetColor(NPCGhostFade.RIM_COLOR)
					});
					break;
				}
			}
		}
	}

	// Token: 0x06001250 RID: 4688 RVA: 0x0006AD88 File Offset: 0x00068F88
	private void Apply(float t)
	{
		this.current = t;
		if (this.block == null)
		{
			this.block = new MaterialPropertyBlock();
		}
		for (int i = 0; i < this.targets.Count; i++)
		{
			NPCGhostFade.Target target = this.targets[i];
			if (!(target.renderer == null))
			{
				target.renderer.GetPropertyBlock(this.block);
				Color authored = target.authored;
				authored.a *= t;
				this.block.SetColor(NPCGhostFade.RIM_COLOR, authored);
				target.renderer.SetPropertyBlock(this.block);
			}
		}
	}

	// Token: 0x04000D84 RID: 3460
	public const float FADE_SECONDS = 2f;

	// Token: 0x04000D85 RID: 3461
	private const string SHADER_FAMILY = "Ghost";

	// Token: 0x04000D86 RID: 3462
	private static readonly int RIM_COLOR = Shader.PropertyToID("_Col");

	// Token: 0x04000D87 RID: 3463
	[Tooltip("Fade in from fully transparent every time the model is activated (spawn)")]
	public bool FadeInOnSpawn = true;

	// Token: 0x04000D88 RID: 3464
	private readonly List<NPCGhostFade.Target> targets = new List<NPCGhostFade.Target>();

	// Token: 0x04000D89 RID: 3465
	private MaterialPropertyBlock block;

	// Token: 0x04000D8A RID: 3466
	private NPCGhostFade.Mode mode;

	// Token: 0x04000D8B RID: 3467
	private float from;

	// Token: 0x04000D8C RID: 3468
	private float to;

	// Token: 0x04000D8D RID: 3469
	private float elapsed;

	// Token: 0x04000D8E RID: 3470
	private float current = 1f;

	// Token: 0x04000D8F RID: 3471
	private bool destroyWhenDone;

	// Token: 0x020009E5 RID: 2533
	private enum Mode
	{
		// Token: 0x04003EE4 RID: 16100
		None,
		// Token: 0x04003EE5 RID: 16101
		In,
		// Token: 0x04003EE6 RID: 16102
		Out
	}

	// Token: 0x020009E6 RID: 2534
	private struct Target
	{
		// Token: 0x04003EE7 RID: 16103
		public Renderer renderer;

		// Token: 0x04003EE8 RID: 16104
		public Color authored;
	}
}
