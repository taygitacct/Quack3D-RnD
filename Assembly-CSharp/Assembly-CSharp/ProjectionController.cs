using System;
using System.Collections.Generic;
using Assets.Scripts.Game;
using UnityEngine;

// Token: 0x020005A4 RID: 1444
public class ProjectionController : MonoBehaviour
{
	// Token: 0x0600241B RID: 9243 RVA: 0x000D52E0 File Offset: 0x000D34E0
	public Material GetOwnedMaterial(Material template)
	{
		Material material;
		if (!this.ownedMaterials.TryGetValue(template, out material) || material == null)
		{
			material = new Material(template);
			this.ownedMaterials[template] = material;
		}
		else
		{
			material.CopyPropertiesFromMaterial(template);
		}
		return material;
	}

	// Token: 0x0600241C RID: 9244 RVA: 0x000D5324 File Offset: 0x000D3524
	private void OnDestroy()
	{
		foreach (Material material in this.ownedMaterials.Values)
		{
			if (material != null)
			{
				UnityEngine.Object.Destroy(material);
			}
		}
		this.ownedMaterials.Clear();
	}

	// Token: 0x1700044B RID: 1099
	// (get) Token: 0x0600241D RID: 9245 RVA: 0x000D5390 File Offset: 0x000D3590
	private static Transform getProjectorsPoolTransform
	{
		get
		{
			if (ProjectionController.projectorsPoolTransform == null)
			{
				ProjectionController.projectorsPoolTransform = new GameObject("ProjectorPool").transform;
				UnityEngine.Object.DontDestroyOnLoad(ProjectionController.projectorsPoolTransform.gameObject);
			}
			return ProjectionController.projectorsPoolTransform;
		}
	}

	// Token: 0x0600241E RID: 9246 RVA: 0x000D53C8 File Offset: 0x000D35C8
	static ProjectionController()
	{
		ProjectionController.projectorPool = new SuperObjectPool<ProjectionController>(0, 100, 20).SetGenerate(delegate
		{
			ProjectionController projectionController = new GameObject("pivot").AddComponent<ProjectionController>();
			projectionController.transform.SetParent(ProjectionController.getProjectorsPoolTransform);
			Projector projector = new GameObject("projector").AddComponent<Projector>();
			projector.transform.SetParent(projectionController.transform);
			projector.nearClipPlane = 0.05f;
			projector.farClipPlane = 10f;
			projector.aspectRatio = 1f;
			projector.orthographic = true;
			projector.orthographicSize = 1f;
			projector.ignoreLayers = ~(1 << Layers.DEFAULT | 1 << Layers.WATER | 1 << Layers.TERRAIN | 1 << Layers.CLOSE | 1 << Layers.MIDDLE | 1 << Layers.MIDDLEFAR | 1 << Layers.FAR | 1 << Layers.SNOW | 1 << Layers.BG);
			projectionController.Projector = projector;
			return projectionController;
		}).SetDispose(delegate(ProjectionController projector)
		{
			if (projector != null)
			{
				UnityEngine.Object.Destroy(projector.gameObject);
			}
		}).SetOnBorrow(delegate(ProjectionController projector)
		{
			projector.gameObject.SetActive(true);
			projector.Projector.aspectRatio = 1f;
			projector.Projector.transform.localPosition = Vector3.zero;
			projector.Projector.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
		}).SetOnReturn(delegate(ProjectionController projector)
		{
			if (projector != null)
			{
				projector.gameObject.SetActive(false);
			}
		});
	}

	// Token: 0x0600241F RID: 9247 RVA: 0x000D5447 File Offset: 0x000D3647
	public static void Init()
	{
		UIGame.Instance.ActionBar.ActionHovered += ProjectionController.ActionBar_ActionHovered1;
		ProjectionController.isInitialized = true;
	}

	// Token: 0x06002420 RID: 9248 RVA: 0x000D546A File Offset: 0x000D366A
	public static void Close()
	{
		if (ProjectionController.isInitialized)
		{
			UIGame.Instance.ActionBar.ActionHovered -= ProjectionController.ActionBar_ActionHovered1;
		}
		ProjectionController.isInitialized = false;
	}

	// Token: 0x06002421 RID: 9249 RVA: 0x000D5494 File Offset: 0x000D3694
	private static void ActionBar_ActionHovered1(InputAction action, bool show)
	{
		if (!show)
		{
			return;
		}
		SpellTemplate mySpellTemplate = Game.Instance.combat.GetMySpellTemplate(action);
		ProjectionController.ShowSpellProjections(Entities.Instance.me, mySpellTemplate, ProjectionController.TelegraphType.SpellHover, -1f);
	}

	// Token: 0x06002422 RID: 9250 RVA: 0x000D54CC File Offset: 0x000D36CC
	public static void ShowSpellProjections(Entity caster, SpellTemplate spellT, ProjectionController.TelegraphType type, float chargeTime)
	{
		if (spellT == null || !Game.Instance.IsUIVisible || caster.wrapper == null || Entities.Instance.me.wrapper == null)
		{
			return;
		}
		foreach (SpellAction spellAction in spellT.GetCastableActions(caster))
		{
			ProjectionController.ShowActionProjections(caster, spellT, type, spellAction, chargeTime);
		}
	}

	// Token: 0x06002423 RID: 9251 RVA: 0x000D5558 File Offset: 0x000D3758
	private static void ShowActionProjections(Entity caster, SpellTemplate spellT, ProjectionController.TelegraphType type, SpellAction spellAction, float chargeTime)
	{
		if (!ProjectionController.ShouldShowProjection(caster, spellAction))
		{
			return;
		}
		if (type == ProjectionController.TelegraphType.SpellCast && spellAction.aura == null)
		{
			return;
		}
		List<AoeLocation> list = new List<AoeLocation>();
		if ((type == ProjectionController.TelegraphType.SpellCharge || type == ProjectionController.TelegraphType.SpellCast) && caster.spellCastData != null)
		{
			list = caster.spellCastData.aoeLocations;
		}
		else if (type == ProjectionController.TelegraphType.SpellHover)
		{
			list = Game.Instance.combat.GetActionAoeLocations(caster, spellT, spellAction);
		}
		foreach (AoeLocation aoeLocation in list)
		{
			ProjectionController.ShowProjectionByLocation(caster, spellT, spellAction, type, aoeLocation, chargeTime);
		}
	}

	// Token: 0x06002424 RID: 9252 RVA: 0x000D55FC File Offset: 0x000D37FC
	private static void ShowProjectionByLocation(Entity caster, SpellTemplate spellT, SpellAction spellAction, ProjectionController.TelegraphType type, AoeLocation aoeLocation, float chargeTime)
	{
		if (spellAction.ID != aoeLocation.actionId)
		{
			return;
		}
		if (type == ProjectionController.TelegraphType.SpellCast && !aoeLocation.isAura)
		{
			return;
		}
		Entity entity = Entities.Instance.GetEntity(aoeLocation.aoeSourceType, aoeLocation.aoeSourceId);
		if (!ProjectionController.AoeInVisibilityRange(entity.position))
		{
			return;
		}
		AoeShape aoeById = spellAction.GetAoeById(aoeLocation.aoeId, aoeLocation.isAura);
		if (aoeById.isFixed && type != ProjectionController.TelegraphType.SpellHover)
		{
			ProjectionController.ShowFixedProjection(caster, spellT, spellAction, entity, aoeById, type, aoeLocation.ID, aoeLocation.position + aoeLocation.randomOffset, aoeLocation.rotation, chargeTime);
			return;
		}
		ProjectionController.ShowFollowProjection(caster, spellT, spellAction, entity, aoeById, type, aoeLocation.ID, chargeTime);
	}

	// Token: 0x06002425 RID: 9253 RVA: 0x000D56B8 File Offset: 0x000D38B8
	private static void ShowFixedProjection(Entity caster, SpellTemplate spellT, SpellAction spellAction, Entity aoeSource, AoeShape aoeShape, ProjectionController.TelegraphType type, int aoeLocationId, Vector3 position, Quaternion rotation, float chargeTime)
	{
		BaseTelegraph telegraph = aoeShape.GetTelegraph(caster, aoeSource);
		if (telegraph == null)
		{
			return;
		}
		Color color = InterfaceColors.Telegraphs.GetColor(spellT.IsAoeHarmful(spellAction), caster.CanAttack(Entities.Instance.me), caster.isMe);
		ProjectionController.projectorPool.Borrow().InitFixedProjection(telegraph, caster, aoeSource, color, type, position, rotation, aoeShape.height, aoeLocationId, aoeShape.isAura, chargeTime);
	}

	// Token: 0x06002426 RID: 9254 RVA: 0x000D5728 File Offset: 0x000D3928
	private static void ShowFollowProjection(Entity caster, SpellTemplate spellT, SpellAction spellAction, Entity aoeSource, AoeShape aoeShape, ProjectionController.TelegraphType type, int aoeLocationId, float chargeTime)
	{
		BaseTelegraph telegraph = aoeShape.GetTelegraph(caster, aoeSource);
		if (telegraph == null)
		{
			return;
		}
		Color color = InterfaceColors.Telegraphs.GetColor(spellT.IsAoeHarmful(spellAction), caster.CanAttack(Entities.Instance.me), caster.isMe);
		ProjectionController.projectorPool.Borrow().InitFollowProjection(telegraph, caster, aoeSource, color, type, aoeShape.height, aoeLocationId, aoeShape.isAura, chargeTime);
	}

	// Token: 0x06002427 RID: 9255 RVA: 0x000D5794 File Offset: 0x000D3994
	private static bool ShouldShowProjection(Entity caster, SpellAction spellAction)
	{
		return (spellAction.isAoe || spellAction.makesAura) && !spellAction.hideTelegraphs && (!spellAction.isHarmful || caster.CanAttack(Entities.Instance.me) || caster.isMe);
	}

	// Token: 0x06002428 RID: 9256 RVA: 0x000D57E0 File Offset: 0x000D39E0
	private static bool AoeInVisibilityRange(Vector3 aoePosition)
	{
		Entity me = Entities.Instance.me;
		return me != null && !(me.wrapperTransform == null) && (aoePosition - me.wrapperTransform.position).magnitude <= 60f;
	}

	// Token: 0x06002429 RID: 9257 RVA: 0x000D5830 File Offset: 0x000D3A30
	private void InitFixedProjection(BaseTelegraph telegraph, Entity caster, Entity aoeSource, Color color, ProjectionController.TelegraphType type, Vector3 position, Quaternion rotation, float height, int aoeLocationId, bool isAura, float chargeTime)
	{
		this.InitProjection(telegraph, caster, aoeSource, color, type, aoeLocationId, isAura, chargeTime);
		position.y += height / 2f;
		this.Projector.farClipPlane = height;
		this.isFixedPosition = false;
		base.transform.position = position;
		base.transform.rotation = rotation;
	}

	// Token: 0x0600242A RID: 9258 RVA: 0x000D5894 File Offset: 0x000D3A94
	private void InitFollowProjection(BaseTelegraph telegraph, Entity caster, Entity aoeSource, Color color, ProjectionController.TelegraphType type, float height, int aoeLocationId, bool isAura, float chargeTime)
	{
		this.InitProjection(telegraph, caster, aoeSource, color, type, aoeLocationId, isAura, chargeTime);
		this.isFixedPosition = true;
		this.CasterTransform = caster.wrapper.transform;
		this.SourceTransform = aoeSource.wrapper.transform;
		this.OffsetPosition = new Vector3(telegraph.OffsetPosition.x, height / 2f, telegraph.OffsetPosition.z);
		this.OffsetRotation = new Vector3(0f, telegraph.OffsetRotation, 0f);
		this.Projector.farClipPlane = height;
		if (aoeSource != caster)
		{
			aoeSource.Destroyed += this.OnAoeSourceDestroyed;
		}
	}

	// Token: 0x0600242B RID: 9259 RVA: 0x000D5944 File Offset: 0x000D3B44
	private void InitProjection(BaseTelegraph telegraph, Entity caster, Entity aoeSource, Color color, ProjectionController.TelegraphType type, int aoeLocationId, bool isAura, float chargeTime)
	{
		this.aoeLocationId = aoeLocationId;
		this.caster = caster;
		this.aoeSource = aoeSource;
		this.type = type;
		this.isAura = isAura;
		this.isChargeFinished = false;
		this.chargeTime = chargeTime;
		this.startTime = GameTime.realtimeSinceServerStartup;
		telegraph.Draw(this.Projector, color);
		float value = (chargeTime == -1f) ? 0f : 1f;
		this.Projector.material.SetFloat(ProjectionController.FillTimeId, value);
		caster.Destroyed += this.OnAoeSourceDestroyed;
		if (type == ProjectionController.TelegraphType.SpellHover)
		{
			UIGame.Instance.ActionBar.ActionHovered += this.ActionBar_ActionHovered;
		}
		else if (type == ProjectionController.TelegraphType.SpellCharge)
		{
			caster.ChargeEnded += this.OnChargeEnded;
			caster.ChannelEnded += this.OnChannelEnded;
			caster.CastCanceled += this.OnCastCanceled;
		}
		if (isAura)
		{
			caster.AoeDestroyed += this.OnAoeDestroyed;
		}
	}

	// Token: 0x0600242C RID: 9260 RVA: 0x000D5A4F File Offset: 0x000D3C4F
	private void OnChargeEnded()
	{
		this.isChargeFinished = true;
		if (!this.isAura)
		{
			this.Dispose();
		}
	}

	// Token: 0x0600242D RID: 9261 RVA: 0x000D5A66 File Offset: 0x000D3C66
	private void OnChannelEnded()
	{
		if (!this.isAura)
		{
			this.Dispose();
		}
	}

	// Token: 0x0600242E RID: 9262 RVA: 0x000D5A76 File Offset: 0x000D3C76
	private void OnCastCanceled()
	{
		if (this.isAura && this.isChargeFinished)
		{
			return;
		}
		this.Dispose();
	}

	// Token: 0x0600242F RID: 9263 RVA: 0x000D5A8F File Offset: 0x000D3C8F
	private void OnAoeSourceDestroyed()
	{
		this.Dispose();
	}

	// Token: 0x06002430 RID: 9264 RVA: 0x000D5A97 File Offset: 0x000D3C97
	private void ActionBar_ActionHovered(InputAction _, bool show)
	{
		if (!show)
		{
			this.Dispose();
		}
	}

	// Token: 0x06002431 RID: 9265 RVA: 0x000D5AA2 File Offset: 0x000D3CA2
	private void OnAoeDestroyed(int aoeLocationId)
	{
		if (this.aoeLocationId != aoeLocationId)
		{
			return;
		}
		this.Dispose();
	}

	// Token: 0x06002432 RID: 9266 RVA: 0x000D5AB4 File Offset: 0x000D3CB4
	private void Dispose()
	{
		this.caster.Destroyed -= this.OnAoeSourceDestroyed;
		if (this.aoeSource != this.caster)
		{
			this.aoeSource.Destroyed -= this.OnAoeSourceDestroyed;
		}
		if (this.type == ProjectionController.TelegraphType.SpellHover)
		{
			UIGame.Instance.ActionBar.ActionHovered -= this.ActionBar_ActionHovered;
		}
		else if (this.type == ProjectionController.TelegraphType.SpellCharge)
		{
			this.caster.ChargeEnded -= this.OnChargeEnded;
			this.caster.ChannelEnded -= this.OnChannelEnded;
			this.caster.CastCanceled -= this.OnCastCanceled;
		}
		if (this.isAura)
		{
			this.caster.AoeDestroyed -= this.OnAoeDestroyed;
		}
		this.SourceTransform = null;
		this.CasterTransform = null;
		ProjectionController.projectorPool.Return(this);
	}

	// Token: 0x06002433 RID: 9267 RVA: 0x000D5BA8 File Offset: 0x000D3DA8
	private void Update()
	{
		if (this.chargeTime <= 0f)
		{
			return;
		}
		float num = Mathf.Clamp01((GameTime.realtimeSinceServerStartup - this.startTime) / this.chargeTime);
		this.Projector.material.SetFloat(ProjectionController.FillTimeId, 1f - num);
	}

	// Token: 0x06002434 RID: 9268 RVA: 0x000D5BF8 File Offset: 0x000D3DF8
	private void LateUpdate()
	{
		if (this.CasterTransform == null)
		{
			return;
		}
		if (this.type == ProjectionController.TelegraphType.SpellCharge && !this.isFixedPosition)
		{
			return;
		}
		Quaternion quaternion = this.CasterTransform.rotation;
		if (this.CasterTransform != this.SourceTransform)
		{
			Vector3 vector = this.SourceTransform.position - this.CasterTransform.position;
			if (vector.x != 0f || vector.z != 0f)
			{
				vector.y = 0f;
				quaternion = Quaternion.LookRotation(vector);
			}
		}
		base.transform.position = this.SourceTransform.position + quaternion * this.OffsetPosition;
		base.transform.rotation = quaternion * Quaternion.Euler(this.OffsetRotation);
	}

	// Token: 0x0400224F RID: 8783
	private static readonly SuperObjectPool<ProjectionController> projectorPool;

	// Token: 0x04002250 RID: 8784
	private const float MaxTelegraphDistance = 60f;

	// Token: 0x04002251 RID: 8785
	private static Transform projectorsPoolTransform;

	// Token: 0x04002252 RID: 8786
	private static bool isInitialized;

	// Token: 0x04002253 RID: 8787
	private Entity caster;

	// Token: 0x04002254 RID: 8788
	private Entity aoeSource;

	// Token: 0x04002255 RID: 8789
	private int aoeLocationId;

	// Token: 0x04002256 RID: 8790
	private bool isAura;

	// Token: 0x04002257 RID: 8791
	private bool isChargeFinished;

	// Token: 0x04002258 RID: 8792
	private float chargeTime;

	// Token: 0x04002259 RID: 8793
	private float startTime;

	// Token: 0x0400225A RID: 8794
	private ProjectionController.TelegraphType type;

	// Token: 0x0400225B RID: 8795
	private Projector Projector;

	// Token: 0x0400225C RID: 8796
	private Transform SourceTransform;

	// Token: 0x0400225D RID: 8797
	private Transform CasterTransform;

	// Token: 0x0400225E RID: 8798
	private Vector3 OffsetPosition;

	// Token: 0x0400225F RID: 8799
	private Vector3 OffsetRotation;

	// Token: 0x04002260 RID: 8800
	private bool isFixedPosition;

	// Token: 0x04002261 RID: 8801
	private static readonly int FillTimeId = Shader.PropertyToID("_FillTime");

	// Token: 0x04002262 RID: 8802
	private readonly Dictionary<Material, Material> ownedMaterials = new Dictionary<Material, Material>();

	// Token: 0x02000BAB RID: 2987
	public enum TelegraphType
	{
		// Token: 0x0400485C RID: 18524
		SpellCharge,
		// Token: 0x0400485D RID: 18525
		SpellHover,
		// Token: 0x0400485E RID: 18526
		SpellCast
	}
}
