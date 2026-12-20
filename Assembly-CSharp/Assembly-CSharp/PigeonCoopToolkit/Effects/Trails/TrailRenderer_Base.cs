using System;
using System.Collections.Generic;
using System.Linq;
using PigeonCoopToolkit.Utillities;
using UnityEngine;

namespace PigeonCoopToolkit.Effects.Trails
{
	// Token: 0x02000835 RID: 2101
	public abstract class TrailRenderer_Base : MonoBehaviour
	{
		// Token: 0x060039C7 RID: 14791 RVA: 0x0018C310 File Offset: 0x0018A510
		protected virtual void Awake()
		{
			TrailRenderer_Base.GlobalTrailRendererCount++;
			if (TrailRenderer_Base.GlobalTrailRendererCount == 1)
			{
				TrailRenderer_Base._matToTrailList = new Dictionary<Material, List<PCTrail>>();
				TrailRenderer_Base._toClean = new List<Mesh>();
			}
			this._fadingTrails = new List<PCTrail>();
			this._t = base.transform;
			this._emit = this.Emit;
			if (this._emit)
			{
				this._activeTrail = new PCTrail(this.GetMaxNumberOfPoints());
				this._activeTrail.IsActiveTrail = true;
				this.OnStartEmit();
			}
		}

		// Token: 0x060039C8 RID: 14792 RVA: 0x0018C393 File Offset: 0x0018A593
		protected virtual void Start()
		{
		}

		// Token: 0x060039C9 RID: 14793 RVA: 0x0018C398 File Offset: 0x0018A598
		protected virtual void LateUpdate()
		{
			if (TrailRenderer_Base._hasRenderer)
			{
				return;
			}
			TrailRenderer_Base._hasRenderer = true;
			foreach (KeyValuePair<Material, List<PCTrail>> keyValuePair in TrailRenderer_Base._matToTrailList)
			{
				CombineInstance[] array = new CombineInstance[keyValuePair.Value.Count];
				for (int i = 0; i < keyValuePair.Value.Count; i++)
				{
					array[i] = new CombineInstance
					{
						mesh = keyValuePair.Value[i].Mesh,
						subMeshIndex = 0,
						transform = Matrix4x4.identity
					};
				}
				Mesh mesh = new Mesh();
				mesh.CombineMeshes(array, true, false);
				TrailRenderer_Base._toClean.Add(mesh);
				this.DrawMesh(mesh, keyValuePair.Key);
				keyValuePair.Value.Clear();
			}
		}

		// Token: 0x060039CA RID: 14794 RVA: 0x0018C498 File Offset: 0x0018A698
		protected virtual void Update()
		{
			if (TrailRenderer_Base._hasRenderer)
			{
				TrailRenderer_Base._hasRenderer = false;
				if (TrailRenderer_Base._toClean.Count > 0)
				{
					foreach (Mesh obj in TrailRenderer_Base._toClean)
					{
						if (Application.isEditor)
						{
							UnityEngine.Object.DestroyImmediate(obj, true);
						}
						else
						{
							UnityEngine.Object.Destroy(obj);
						}
					}
				}
				TrailRenderer_Base._toClean.Clear();
			}
			if (!TrailRenderer_Base._matToTrailList.ContainsKey(this.TrailData.TrailMaterial))
			{
				TrailRenderer_Base._matToTrailList.Add(this.TrailData.TrailMaterial, new List<PCTrail>());
			}
			if (this._activeTrail != null)
			{
				this.UpdatePoints(this._activeTrail, Time.deltaTime);
				this.UpdateTrail(this._activeTrail, Time.deltaTime);
				this.GenerateMesh(this._activeTrail);
				TrailRenderer_Base._matToTrailList[this.TrailData.TrailMaterial].Add(this._activeTrail);
			}
			for (int i = this._fadingTrails.Count - 1; i >= 0; i--)
			{
				if (this._fadingTrails[i] == null || !this._fadingTrails[i].Points.Any((PCTrailPoint a) => a.TimeActive() < this.TrailData.Lifetime))
				{
					if (this._fadingTrails[i] != null)
					{
						this._fadingTrails[i].Dispose();
					}
					this._fadingTrails.RemoveAt(i);
				}
				else
				{
					this.UpdatePoints(this._fadingTrails[i], Time.deltaTime);
					this.UpdateTrail(this._fadingTrails[i], Time.deltaTime);
					this.GenerateMesh(this._fadingTrails[i]);
					TrailRenderer_Base._matToTrailList[this.TrailData.TrailMaterial].Add(this._fadingTrails[i]);
				}
			}
			this.CheckEmitChange();
		}

		// Token: 0x060039CB RID: 14795 RVA: 0x0018C690 File Offset: 0x0018A890
		protected virtual void OnDestroy()
		{
			TrailRenderer_Base.GlobalTrailRendererCount--;
			if (TrailRenderer_Base.GlobalTrailRendererCount == 0)
			{
				if (TrailRenderer_Base._toClean != null && TrailRenderer_Base._toClean.Count > 0)
				{
					foreach (Mesh obj in TrailRenderer_Base._toClean)
					{
						if (Application.isEditor)
						{
							UnityEngine.Object.DestroyImmediate(obj, true);
						}
						else
						{
							UnityEngine.Object.Destroy(obj);
						}
					}
				}
				TrailRenderer_Base._toClean = null;
				TrailRenderer_Base._matToTrailList.Clear();
			}
			if (this._activeTrail != null)
			{
				if (TrailRenderer_Base._matToTrailList.ContainsKey(this.TrailData.TrailMaterial))
				{
					TrailRenderer_Base._matToTrailList[this.TrailData.TrailMaterial].Remove(this._activeTrail);
				}
				this._activeTrail.Dispose();
				this._activeTrail = null;
			}
			if (this._fadingTrails != null)
			{
				foreach (PCTrail pctrail in this._fadingTrails)
				{
					if (pctrail != null)
					{
						if (TrailRenderer_Base._matToTrailList.ContainsKey(this.TrailData.TrailMaterial))
						{
							TrailRenderer_Base._matToTrailList[this.TrailData.TrailMaterial].Remove(pctrail);
						}
						pctrail.Dispose();
					}
				}
				this._fadingTrails.Clear();
			}
		}

		// Token: 0x060039CC RID: 14796 RVA: 0x0018C804 File Offset: 0x0018AA04
		protected virtual void OnStopEmit()
		{
		}

		// Token: 0x060039CD RID: 14797 RVA: 0x0018C806 File Offset: 0x0018AA06
		protected virtual void OnStartEmit()
		{
		}

		// Token: 0x060039CE RID: 14798 RVA: 0x0018C808 File Offset: 0x0018AA08
		protected virtual void OnTranslate(Vector3 t)
		{
		}

		// Token: 0x060039CF RID: 14799
		protected abstract int GetMaxNumberOfPoints();

		// Token: 0x060039D0 RID: 14800 RVA: 0x0018C80C File Offset: 0x0018AA0C
		protected virtual void Reset()
		{
			if (this.TrailData == null)
			{
				this.TrailData = new PCTrailRendererData();
			}
			this.TrailData.Lifetime = 1f;
			this.TrailData.UsingSimpleColor = false;
			this.TrailData.UsingSimpleSize = false;
			this.TrailData.ColorOverLife = new Gradient();
			this.TrailData.SimpleColorOverLifeStart = Color.white;
			this.TrailData.SimpleColorOverLifeEnd = new Color(1f, 1f, 1f, 0f);
			this.TrailData.SizeOverLife = new AnimationCurve(new Keyframe[]
			{
				new Keyframe(0f, 1f),
				new Keyframe(1f, 0f)
			});
			this.TrailData.SimpleSizeOverLifeStart = 1f;
			this.TrailData.SimpleSizeOverLifeEnd = 0f;
		}

		// Token: 0x060039D1 RID: 14801 RVA: 0x0018C8FA File Offset: 0x0018AAFA
		protected virtual void InitialiseNewPoint(PCTrailPoint newPoint)
		{
		}

		// Token: 0x060039D2 RID: 14802 RVA: 0x0018C8FC File Offset: 0x0018AAFC
		protected virtual void UpdateTrail(PCTrail trail, float deltaTime)
		{
		}

		// Token: 0x060039D3 RID: 14803 RVA: 0x0018C900 File Offset: 0x0018AB00
		protected void AddPoint(PCTrailPoint newPoint, Vector3 pos)
		{
			if (this._activeTrail == null)
			{
				return;
			}
			newPoint.Position = pos;
			newPoint.PointNumber = ((this._activeTrail.Points.Count == 0) ? 0 : (this._activeTrail.Points[this._activeTrail.Points.Count - 1].PointNumber + 1));
			this.InitialiseNewPoint(newPoint);
			newPoint.SetDistanceFromStart((this._activeTrail.Points.Count == 0) ? 0f : (this._activeTrail.Points[this._activeTrail.Points.Count - 1].GetDistanceFromStart() + Vector3.Distance(this._activeTrail.Points[this._activeTrail.Points.Count - 1].Position, pos)));
			if (this.TrailData.UseForwardOverride)
			{
				newPoint.Forward = (this.TrailData.ForwardOverrideRelative ? this._t.TransformDirection(this.TrailData.ForwardOverride.normalized) : this.TrailData.ForwardOverride.normalized);
			}
			this._activeTrail.Points.Add(newPoint);
		}

		// Token: 0x060039D4 RID: 14804 RVA: 0x0018CA3C File Offset: 0x0018AC3C
		private void GenerateMesh(PCTrail trail)
		{
			trail.Mesh.Clear(false);
			Vector3 vector = (Camera.main != null) ? Camera.main.transform.forward : Vector3.forward;
			if (this.TrailData.UseForwardOverride)
			{
				vector = this.TrailData.ForwardOverride.normalized;
			}
			trail.activePointCount = this.NumberOfActivePoints(trail);
			if (trail.activePointCount < 2)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < trail.Points.Count; i++)
			{
				PCTrailPoint pctrailPoint = trail.Points[i];
				float num2 = pctrailPoint.TimeActive() / this.TrailData.Lifetime;
				if (pctrailPoint.TimeActive() <= this.TrailData.Lifetime)
				{
					if (this.TrailData.UseForwardOverride && this.TrailData.ForwardOverrideRelative)
					{
						vector = pctrailPoint.Forward;
					}
					Vector3 a = Vector3.zero;
					if (i < trail.Points.Count - 1)
					{
						a = Vector3.Cross((trail.Points[i + 1].Position - pctrailPoint.Position).normalized, vector).normalized;
					}
					else
					{
						a = Vector3.Cross((pctrailPoint.Position - trail.Points[i - 1].Position).normalized, vector).normalized;
					}
					Color color = this.TrailData.StretchColorToFit ? (this.TrailData.UsingSimpleColor ? Color.Lerp(this.TrailData.SimpleColorOverLifeStart, this.TrailData.SimpleColorOverLifeEnd, 1f - (float)num / (float)trail.activePointCount / 2f) : this.TrailData.ColorOverLife.Evaluate(1f - (float)num / (float)trail.activePointCount / 2f)) : (this.TrailData.UsingSimpleColor ? Color.Lerp(this.TrailData.SimpleColorOverLifeStart, this.TrailData.SimpleColorOverLifeEnd, num2) : this.TrailData.ColorOverLife.Evaluate(num2));
					float d = this.TrailData.StretchSizeToFit ? (this.TrailData.UsingSimpleSize ? Mathf.Lerp(this.TrailData.SimpleSizeOverLifeStart, this.TrailData.SimpleSizeOverLifeEnd, 1f - (float)num / (float)trail.activePointCount / 2f) : this.TrailData.SizeOverLife.Evaluate(1f - (float)num / (float)trail.activePointCount / 2f)) : (this.TrailData.UsingSimpleSize ? Mathf.Lerp(this.TrailData.SimpleSizeOverLifeStart, this.TrailData.SimpleSizeOverLifeEnd, num2) : this.TrailData.SizeOverLife.Evaluate(num2));
					trail.verticies[num] = pctrailPoint.Position + a * d;
					if (this.TrailData.MaterialTileLength <= 0f)
					{
						trail.uvs[num] = new Vector2((float)num / (float)trail.activePointCount / 2f, 0f);
					}
					else
					{
						trail.uvs[num] = new Vector2(pctrailPoint.GetDistanceFromStart() / this.TrailData.MaterialTileLength, 0f);
					}
					trail.normals[num] = vector;
					trail.colors[num] = color;
					num++;
					trail.verticies[num] = pctrailPoint.Position - a * d;
					if (this.TrailData.MaterialTileLength <= 0f)
					{
						trail.uvs[num] = new Vector2((float)num / (float)trail.activePointCount / 2f, 1f);
					}
					else
					{
						trail.uvs[num] = new Vector2(pctrailPoint.GetDistanceFromStart() / this.TrailData.MaterialTileLength, 1f);
					}
					trail.normals[num] = vector;
					trail.colors[num] = color;
					num++;
				}
			}
			Vector2 v = trail.verticies[num - 1];
			for (int j = num; j < trail.verticies.Length; j++)
			{
				trail.verticies[j] = v;
			}
			int num3 = 0;
			for (int k = 0; k < 2 * (trail.activePointCount - 1); k++)
			{
				if (k % 2 == 0)
				{
					trail.indicies[num3] = k;
					num3++;
					trail.indicies[num3] = k + 1;
					num3++;
					trail.indicies[num3] = k + 2;
				}
				else
				{
					trail.indicies[num3] = k + 2;
					num3++;
					trail.indicies[num3] = k + 1;
					num3++;
					trail.indicies[num3] = k;
				}
				num3++;
			}
			int num4 = trail.indicies[num3 - 1];
			for (int l = num3; l < trail.indicies.Length; l++)
			{
				trail.indicies[l] = num4;
			}
			trail.Mesh.vertices = trail.verticies;
			trail.Mesh.SetIndices(trail.indicies, MeshTopology.Triangles, 0);
			trail.Mesh.uv = trail.uvs;
			trail.Mesh.normals = trail.normals;
			trail.Mesh.colors = trail.colors;
		}

		// Token: 0x060039D5 RID: 14805 RVA: 0x0018CFAF File Offset: 0x0018B1AF
		private void DrawMesh(Mesh trailMesh, Material trailMaterial)
		{
			Graphics.DrawMesh(trailMesh, Matrix4x4.identity, trailMaterial, base.gameObject.layer);
		}

		// Token: 0x060039D6 RID: 14806 RVA: 0x0018CFC8 File Offset: 0x0018B1C8
		private void UpdatePoints(PCTrail line, float deltaTime)
		{
			for (int i = 0; i < line.Points.Count; i++)
			{
				line.Points[i].Update(this._noDecay ? 0f : deltaTime);
			}
		}

		// Token: 0x060039D7 RID: 14807 RVA: 0x0018D00C File Offset: 0x0018B20C
		[Obsolete("UpdatePoint is deprecated, you should instead override UpdateTrail and loop through the individual points yourself (See Smoke or Smoke Plume scripts for how to do this).", true)]
		protected virtual void UpdatePoint(PCTrailPoint pCTrailPoint, float deltaTime)
		{
		}

		// Token: 0x060039D8 RID: 14808 RVA: 0x0018D010 File Offset: 0x0018B210
		private void CheckEmitChange()
		{
			if (this._emit != this.Emit)
			{
				this._emit = this.Emit;
				if (this._emit)
				{
					this._activeTrail = new PCTrail(this.GetMaxNumberOfPoints());
					this._activeTrail.IsActiveTrail = true;
					this.OnStartEmit();
					return;
				}
				this.OnStopEmit();
				this._activeTrail.IsActiveTrail = false;
				this._fadingTrails.Add(this._activeTrail);
				this._activeTrail = null;
			}
		}

		// Token: 0x060039D9 RID: 14809 RVA: 0x0018D090 File Offset: 0x0018B290
		private int NumberOfActivePoints(PCTrail line)
		{
			int num = 0;
			for (int i = 0; i < line.Points.Count; i++)
			{
				if (line.Points[i].TimeActive() < this.TrailData.Lifetime)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x060039DA RID: 14810 RVA: 0x0018D0D8 File Offset: 0x0018B2D8
		[ContextMenu("Toggle inspector size input method")]
		protected void ToggleSizeInputStyle()
		{
			this.TrailData.UsingSimpleSize = !this.TrailData.UsingSimpleSize;
		}

		// Token: 0x060039DB RID: 14811 RVA: 0x0018D0F3 File Offset: 0x0018B2F3
		[ContextMenu("Toggle inspector color input method")]
		protected void ToggleColorInputStyle()
		{
			this.TrailData.UsingSimpleColor = !this.TrailData.UsingSimpleColor;
		}

		// Token: 0x060039DC RID: 14812 RVA: 0x0018D10E File Offset: 0x0018B30E
		public void LifeDecayEnabled(bool enabled)
		{
			this._noDecay = !enabled;
		}

		// Token: 0x060039DD RID: 14813 RVA: 0x0018D11C File Offset: 0x0018B31C
		public void Translate(Vector3 t)
		{
			if (this._activeTrail != null)
			{
				for (int i = 0; i < this._activeTrail.Points.Count; i++)
				{
					this._activeTrail.Points[i].Position += t;
				}
			}
			if (this._fadingTrails != null)
			{
				foreach (PCTrail pctrail in this._fadingTrails)
				{
					for (int j = 0; j < pctrail.Points.Count; j++)
					{
						pctrail.Points[j].Position += t;
					}
				}
			}
			this.OnTranslate(t);
		}

		// Token: 0x060039DE RID: 14814 RVA: 0x0018D1F0 File Offset: 0x0018B3F0
		public void CreateTrail(Vector3 from, Vector3 to, float distanceBetweenPoints)
		{
			float num = Vector3.Distance(from, to);
			Vector3 normalized = (to - from).normalized;
			float num2 = 0f;
			CircularBuffer<PCTrailPoint> circularBuffer = new CircularBuffer<PCTrailPoint>(this.GetMaxNumberOfPoints());
			int num3 = 0;
			while (num2 < num)
			{
				PCTrailPoint pctrailPoint = new PCTrailPoint();
				pctrailPoint.PointNumber = num3;
				pctrailPoint.Position = from + normalized * num2;
				circularBuffer.Add(pctrailPoint);
				this.InitialiseNewPoint(pctrailPoint);
				num3++;
				if (distanceBetweenPoints <= 0f)
				{
					break;
				}
				num2 += distanceBetweenPoints;
			}
			PCTrailPoint pctrailPoint2 = new PCTrailPoint();
			pctrailPoint2.PointNumber = num3;
			pctrailPoint2.Position = to;
			circularBuffer.Add(pctrailPoint2);
			this.InitialiseNewPoint(pctrailPoint2);
			PCTrail pctrail = new PCTrail(this.GetMaxNumberOfPoints());
			pctrail.Points = circularBuffer;
			this._fadingTrails.Add(pctrail);
		}

		// Token: 0x060039DF RID: 14815 RVA: 0x0018D2C0 File Offset: 0x0018B4C0
		public void ClearSystem(bool emitState)
		{
			if (this._activeTrail != null)
			{
				this._activeTrail.Dispose();
				this._activeTrail = null;
			}
			if (this._fadingTrails != null)
			{
				foreach (PCTrail pctrail in this._fadingTrails)
				{
					if (pctrail != null)
					{
						pctrail.Dispose();
					}
				}
				this._fadingTrails.Clear();
			}
			this.Emit = emitState;
			this._emit = !emitState;
			this.CheckEmitChange();
		}

		// Token: 0x060039E0 RID: 14816 RVA: 0x0018D35C File Offset: 0x0018B55C
		public int NumSegments()
		{
			int num = 0;
			if (this._activeTrail != null && this.NumberOfActivePoints(this._activeTrail) != 0)
			{
				num++;
			}
			return num + this._fadingTrails.Count;
		}

		// Token: 0x040038FC RID: 14588
		public PCTrailRendererData TrailData;

		// Token: 0x040038FD RID: 14589
		public bool Emit;

		// Token: 0x040038FE RID: 14590
		protected bool _emit;

		// Token: 0x040038FF RID: 14591
		protected bool _noDecay;

		// Token: 0x04003900 RID: 14592
		private PCTrail _activeTrail;

		// Token: 0x04003901 RID: 14593
		private List<PCTrail> _fadingTrails;

		// Token: 0x04003902 RID: 14594
		protected Transform _t;

		// Token: 0x04003903 RID: 14595
		private static Dictionary<Material, List<PCTrail>> _matToTrailList;

		// Token: 0x04003904 RID: 14596
		private static List<Mesh> _toClean;

		// Token: 0x04003905 RID: 14597
		private static bool _hasRenderer;

		// Token: 0x04003906 RID: 14598
		private static int GlobalTrailRendererCount;
	}
}
