using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityStandardAssets.ImageEffects;

// Token: 0x020006FF RID: 1791
[RequireComponent(typeof(Camera))]
public class GetCubeMap : MonoBehaviour
{
	// Token: 0x06003415 RID: 13333 RVA: 0x0016D094 File Offset: 0x0016B294
	public void CreateDialogueCube(string imageTypeInput)
	{
		this.texture2Ds = new Texture2D[5];
		this.sourceCamera = base.GetComponent<Camera>();
		this.layerMask = this.sourceCamera.cullingMask;
		this.sourceCamera.cullingMask = Layers.GetCutsceneMask(0);
		float fieldOfView = this.sourceCamera.fieldOfView;
		this.sourceCamera.fieldOfView = 90f;
		if (SettingsManager.UseBloom)
		{
			this.bloom = this.sourceCamera.GetComponent<BloomOptimized>();
			this.bloom.enabled = false;
		}
		if (SettingsManager.UseDepthOfField)
		{
			this.dof = this.sourceCamera.GetComponent<DepthOfField>();
			this.dof.enabled = false;
		}
		Vector3 position = base.transform.position;
		Vector3 eulerAngles = base.transform.eulerAngles;
		this.virtualPhoto = new Texture2D(1024, 1024);
		for (int i = 0; i < this.texture2Ds.Length; i++)
		{
			if (i == 0)
			{
				base.transform.eulerAngles = new Vector3(0f, eulerAngles.y, 0f);
			}
			if (i == 1)
			{
				base.transform.eulerAngles = new Vector3(0f, eulerAngles.y + 90f, 0f);
			}
			if (i == 2)
			{
				base.transform.eulerAngles = new Vector3(0f, eulerAngles.y - 90f, 0f);
			}
			if (i == 3)
			{
				base.transform.eulerAngles = new Vector3(-90f, eulerAngles.y, 0f);
			}
			if (i == 4)
			{
				base.transform.eulerAngles = new Vector3(90f, eulerAngles.y, 0f);
			}
			RenderTexture targetTexture = this.sourceCamera.targetTexture;
			RenderTexture renderTexture = new RenderTexture(512, 512, 16, RenderTextureFormat.ARGB32);
			renderTexture.antiAliasing = 8;
			renderTexture.anisoLevel = 16;
			this.sourceCamera.targetTexture = renderTexture;
			RenderTexture.active = this.sourceCamera.targetTexture;
			this.sourceCamera.Render();
			this.texture2Ds[i] = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);
			this.texture2Ds[i].ReadPixels(new Rect(0f, 0f, (float)renderTexture.width, (float)renderTexture.height), 0, 0);
			this.texture2Ds[i].Apply();
			RenderTexture.active = targetTexture;
			this.sourceCamera.targetTexture = targetTexture;
			if (i == 0)
			{
				this.virtualPhoto.SetPixels(256, 256, 512, 512, this.texture2Ds[i].GetPixels());
			}
			if (i == 1)
			{
				Color[] pixels = this.texture2Ds[i].GetPixels(0, 0, 256, 512);
				this.virtualPhoto.SetPixels(768, 256, 256, 512, pixels);
			}
			if (i == 2)
			{
				Color[] pixels2 = this.texture2Ds[i].GetPixels(256, 0, 256, 512);
				this.virtualPhoto.SetPixels(0, 256, 256, 512, pixels2);
			}
			if (i == 3)
			{
				Color[] pixels3 = this.texture2Ds[i].GetPixels(0, 0, 512, 256);
				this.virtualPhoto.SetPixels(256, 768, 512, 256, pixels3);
			}
			if (i == 4)
			{
				Color[] pixels4 = this.texture2Ds[i].GetPixels(0, 256, 512, 256);
				this.virtualPhoto.SetPixels(256, 0, 512, 256, pixels4);
			}
		}
		this.virtualPhoto.Apply();
		base.transform.eulerAngles = eulerAngles;
		this.sourceCamera.fieldOfView = fieldOfView;
		this.sourceCamera.cullingMask = this.layerMask;
		if (SettingsManager.UseBloom)
		{
			this.bloom = this.sourceCamera.GetComponent<BloomOptimized>();
			this.bloom.enabled = true;
		}
		if (SettingsManager.UseDepthOfField)
		{
			this.dof = this.sourceCamera.GetComponent<DepthOfField>();
			this.dof.enabled = true;
		}
		this.texture2Ds = null;
		if (imageTypeInput.ToLower() == "jpg" || imageTypeInput.ToLower() == "jpeg")
		{
			this.ImageType = GetCubeMap.encodetype.JPG;
		}
		else
		{
			this.ImageType = GetCubeMap.encodetype.PNG;
		}
		byte[] bytes = (this.ImageType == GetCubeMap.encodetype.PNG) ? this.virtualPhoto.EncodeToPNG() : this.virtualPhoto.EncodeToJPG(80);
		string text = this.OurTempSquareImageLocation();
		File.WriteAllBytes(text, bytes);
		Debug.Log("Image written: " + text);
	}

	// Token: 0x06003416 RID: 13334 RVA: 0x0016D568 File Offset: 0x0016B768
	[ContextMenu("cube")]
	public void createcube()
	{
		this.cube = new Cubemap(this.cubeMapRes, TextureFormat.RGB24, false);
		this.sourceCamera = base.GetComponent<Camera>();
		this.sourceCamera.RenderToCubemap(this.cube);
		this.virtualPhoto = new Texture2D(1024, 1024, TextureFormat.RGB24, false);
		if (this.cube != null)
		{
			switch (this.ImageDirection)
			{
			case GetCubeMap.WorldDirection.left:
				this.GenerateImage(CubemapFace.NegativeZ, "left", 0, 0, true);
				this.GenerateImage(CubemapFace.PositiveZ, "right", 0, 0, true);
				this.GenerateImage(CubemapFace.NegativeX, "front", 0, 0, true);
				break;
			case GetCubeMap.WorldDirection.right:
				this.GenerateImage(CubemapFace.PositiveZ, "left", 0, 0, true);
				this.GenerateImage(CubemapFace.NegativeZ, "right", 0, 0, true);
				this.GenerateImage(CubemapFace.PositiveX, "front", 0, 0, true);
				break;
			case GetCubeMap.WorldDirection.front:
				this.GenerateImage(CubemapFace.NegativeX, "left", 0, 0, true);
				this.GenerateImage(CubemapFace.PositiveX, "right", 0, 0, true);
				this.GenerateImage(CubemapFace.PositiveZ, "front", 0, 0, true);
				break;
			case GetCubeMap.WorldDirection.back:
				this.GenerateImage(CubemapFace.PositiveZ, "left", 0, 0, true);
				this.GenerateImage(CubemapFace.NegativeZ, "right", 0, 0, true);
				this.GenerateImage(CubemapFace.PositiveX, "front", 0, 0, true);
				break;
			}
			Color32[] pixels = this.virtualPhoto.GetPixels32();
			Array.Reverse<Color32>(pixels);
			this.virtualPhoto.SetPixels32(pixels);
			this.virtualPhoto.Apply();
			this.GenerateImage(CubemapFace.NegativeY, "down", 0, 0, true);
			this.GenerateImage(CubemapFace.PositiveY, "up", 0, 0, true);
			byte[] bytes = (this.ImageType == GetCubeMap.encodetype.PNG) ? this.virtualPhoto.EncodeToPNG() : this.virtualPhoto.EncodeToJPG();
			string text = this.OurTempSquareImageLocation();
			File.WriteAllBytes(text, bytes);
			Debug.Log("Image written: " + text);
			return;
		}
		Debug.LogError("WTF");
	}

	// Token: 0x06003417 RID: 13335 RVA: 0x0016D740 File Offset: 0x0016B940
	private string OurTempSquareImageLocation()
	{
		string str = (this.Location == string.Empty) ? (Application.persistentDataPath + "/") : (this.Location + "/");
		string str2 = (this.ImageType == GetCubeMap.encodetype.PNG) ? (this.Name + ".png") : (this.Name + ".jpg");
		return str + str2;
	}

	// Token: 0x06003418 RID: 13336 RVA: 0x0016D7B4 File Offset: 0x0016B9B4
	private Color32[] rotateSquare(Color32[] arr, double phi, Texture2D originTexture)
	{
		double num = Math.Sin(phi);
		double num2 = Math.Cos(phi);
		Color32[] pixels = originTexture.GetPixels32();
		int width = originTexture.width;
		int height = originTexture.height;
		int num3 = width / 2;
		int num4 = height / 2;
		for (int i = 0; i < height; i++)
		{
			for (int j = 0; j < width; j++)
			{
				pixels[i * width + j] = new Color32(0, 0, 0, 0);
				int num5 = (int)(num2 * (double)(j - num3) + num * (double)(i - num4) + (double)num3);
				int num6 = (int)(-num * (double)(j - num3) + num2 * (double)(i - num4) + (double)num4);
				if (num5 > -1 && num5 < width && num6 > -1 && num6 < height)
				{
					pixels[i * width + j] = arr[num6 * width + num5];
				}
			}
		}
		return pixels;
	}

	// Token: 0x06003419 RID: 13337 RVA: 0x0016D888 File Offset: 0x0016BA88
	public void GenerateImage(CubemapFace face, string name, int xoffset = 0, int yoffset = 0, bool flipx = true)
	{
		Color[] pixels = this.cube.GetPixels(face);
		Texture2D texture2D = new Texture2D(512, 512, TextureFormat.RGB24, false);
		texture2D.SetPixels(0, 0, 512, 512, pixels);
		switch (this.ImageDirection)
		{
		case GetCubeMap.WorldDirection.left:
			if (name == "up")
			{
				Color32[] pixels2 = this.rotateSquare(texture2D.GetPixels32(), 1.5707963267948966, texture2D);
				texture2D.SetPixels32(pixels2);
			}
			else if (name == "down")
			{
				Color32[] pixels3 = this.rotateSquare(texture2D.GetPixels32(), -1.5707963267948966, texture2D);
				texture2D.SetPixels32(pixels3);
			}
			break;
		case GetCubeMap.WorldDirection.right:
			if (name == "up")
			{
				Color32[] pixels4 = this.rotateSquare(texture2D.GetPixels32(), -1.5707963267948966, texture2D);
				texture2D.SetPixels32(pixels4);
			}
			else if (name == "down")
			{
				Color32[] pixels5 = this.rotateSquare(texture2D.GetPixels32(), 1.5707963267948966, texture2D);
				texture2D.SetPixels32(pixels5);
			}
			break;
		case GetCubeMap.WorldDirection.front:
			if (name == "up" || name == "down")
			{
				Color32[] pixels6 = this.rotateSquare(texture2D.GetPixels32(), 3.141592653589793, texture2D);
				texture2D.SetPixels32(pixels6);
			}
			break;
		}
		texture2D.Apply();
		this.SetImageData(texture2D, name);
	}

	// Token: 0x0600341A RID: 13338 RVA: 0x0016D9F0 File Offset: 0x0016BBF0
	public void SetImageData(Texture2D c, string direction)
	{
		if (!(direction == "up"))
		{
			if (!(direction == "down"))
			{
				if (!(direction == "left"))
				{
					if (!(direction == "right"))
					{
						if (direction == "front")
						{
							this.virtualPhoto.SetPixels(256, 256, 512, 512, c.GetPixels());
						}
					}
					else
					{
						Color[] pixels = c.GetPixels(0, 0, 256, 512);
						this.virtualPhoto.SetPixels(768, 256, 256, 512, pixels);
					}
				}
				else
				{
					Color[] pixels2 = c.GetPixels(256, 0, 256, 512);
					this.virtualPhoto.SetPixels(0, 256, 256, 512, pixels2);
				}
			}
			else
			{
				Color[] pixels3 = c.GetPixels(0, 256, 512, 256);
				this.virtualPhoto.SetPixels(256, 0, 512, 256, pixels3);
			}
		}
		else
		{
			Color[] pixels4 = c.GetPixels(0, 0, 512, 256);
			this.virtualPhoto.SetPixels(256, 768, 512, 256, pixels4);
		}
		this.virtualPhoto.Apply();
	}

	// Token: 0x0600341B RID: 13339 RVA: 0x0016DB58 File Offset: 0x0016BD58
	public RenderTexture GetRenderTexture()
	{
		if (this.renderTex != null)
		{
			return this.renderTex;
		}
		this.renderTex = new RenderTexture(this.cubeMapRes, this.cubeMapRes, 16);
		this.renderTex.dimension = TextureDimension.Cube;
		this.renderTex.hideFlags = HideFlags.HideAndDontSave;
		this.renderTex.autoGenerateMips = this.createMipMaps;
		this.sourceCamera.RenderToCubemap(this.renderTex);
		return this.renderTex;
	}

	// Token: 0x040031E4 RID: 12772
	private Camera sourceCamera;

	// Token: 0x040031E5 RID: 12773
	private int cubeMapRes = 512;

	// Token: 0x040031E6 RID: 12774
	private bool createMipMaps;

	// Token: 0x040031E7 RID: 12775
	[HideInInspector]
	public string Location = string.Empty;

	// Token: 0x040031E8 RID: 12776
	public string Name = "AtlasBG";

	// Token: 0x040031E9 RID: 12777
	public GetCubeMap.encodetype ImageType;

	// Token: 0x040031EA RID: 12778
	private GetCubeMap.WorldDirection ImageDirection = GetCubeMap.WorldDirection.front;

	// Token: 0x040031EB RID: 12779
	private Texture2D tempup2;

	// Token: 0x040031EC RID: 12780
	private RenderTexture renderTex;

	// Token: 0x040031ED RID: 12781
	private Cubemap cube;

	// Token: 0x040031EE RID: 12782
	private Texture2D[] texture2Ds;

	// Token: 0x040031EF RID: 12783
	private Texture2D virtualPhoto;

	// Token: 0x040031F0 RID: 12784
	private BloomOptimized bloom;

	// Token: 0x040031F1 RID: 12785
	private DepthOfField dof;

	// Token: 0x040031F2 RID: 12786
	private LayerMask layerMask;

	// Token: 0x02000DD9 RID: 3545
	public enum encodetype
	{
		// Token: 0x0400526F RID: 21103
		PNG,
		// Token: 0x04005270 RID: 21104
		JPG
	}

	// Token: 0x02000DDA RID: 3546
	public enum WorldDirection
	{
		// Token: 0x04005272 RID: 21106
		left,
		// Token: 0x04005273 RID: 21107
		right,
		// Token: 0x04005274 RID: 21108
		front,
		// Token: 0x04005275 RID: 21109
		back
	}
}
