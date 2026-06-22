using System;
using System.IO;
using TaleWorlds.Engine;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.Library;
using TaleWorlds.ModuleManager;
using TaleWorlds.TwoDimension;

namespace BaseOverhaul.SikaWorldEventSystem.UILoadPNGPackage;

public class LoadPNGUtils
{
	private static readonly Lazy<LoadPNGUtils> loadPNGUtils = new Lazy<LoadPNGUtils>(() => new LoadPNGUtils());

	public static LoadPNGUtils Instance => loadPNGUtils.Value;

	private string UIFolder { get; set; } = null;

	private int Width { get; set; } = 0;

	private int Height { get; set; } = 0;

	private string XmlUseName { get; set; } = null;

	private int SheetX { get; set; } = 0;

	private int SheetY { get; set; } = 0;

	private int SheetID { get; set; } = 0;

	private int SpriteSheetCount { get; set; } = 0;

	private LoadPNGUtils()
	{
	}

	public LoadPNGUtils SetWidth(int width)
	{
		Width = width;
		return Instance;
	}

	public LoadPNGUtils SetHeight(int height)
	{
		Height = height;
		return Instance;
	}

	public LoadPNGUtils SetXmlUseName(string xmlUseName)
	{
		XmlUseName = xmlUseName;
		return Instance;
	}

	public LoadPNGUtils SetSheetX(int sheetX)
	{
		SheetX = sheetX;
		return Instance;
	}

	public LoadPNGUtils SetSheetY(int sheetY)
	{
		SheetY = sheetY;
		return Instance;
	}

	public LoadPNGUtils SetSheetID(int sheetID)
	{
		SheetID = sheetID;
		return Instance;
	}

	public LoadPNGUtils SetSpriteSheetCount(int spriteSheetCount)
	{
		SpriteSheetCount = spriteSheetCount;
		return Instance;
	}

	private void Clear()
	{
		Width = 0;
		Height = 0;
		XmlUseName = null;
		SheetX = 0;
		SheetY = 0;
		SheetID = 0;
	}

	public void LoadPNG(string folder, string name)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected O, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected O, but got Unknown
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected O, but got Unknown
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Expected O, but got Unknown
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected O, but got Unknown
		UIFolder = folder;
		Texture val = null;
		SpriteData spriteData = UIResourceManager.SpriteData;
		val = ((!name.Contains(".png")) ? Texture.LoadTextureFromPath(name + ".png", ModuleHelper.GetModuleFullPath("TheLandOfSika") + "AssetSources/" + UIFolder) : Texture.LoadTextureFromPath(name, ModuleHelper.GetModuleFullPath("TheLandOfSika") + "AssetSources/" + UIFolder));
		val.PreloadTexture(true);
		Texture val2 = new Texture((ITexture)new EngineTexture(val));
		string text = name.Replace(".png", string.Empty);
		if (SpriteSheetCount == 0)
		{
			SpriteSheetCount = 1;
		}
		spriteData.SpriteCategories.Add(text, new SpriteCategory(text, spriteData, SpriteSheetCount, false));
		SpriteCategory val3 = spriteData.SpriteCategories[text];
		val3.SpriteSheets.Add(val2);
		if (Width == 0)
		{
			Width = val2.Width;
		}
		if (Height == 0)
		{
			Height = val2.Height;
		}
		val3.SheetSizes[0] = new Vec2i(Width, Height);
		val3.Load((ITwoDimensionResourceContext)(object)UIResourceManager.ResourceContext, UIResourceManager.UIResourceDepot);
		SpritePart val4 = new SpritePart(text, val3, Width, Height);
		if (SheetX == 0)
		{
			SheetX = 0;
		}
		if (SheetY == 0)
		{
			SheetY = 0;
		}
		val4.SheetX = SheetX;
		val4.SheetY = SheetY;
		if (SheetID == 0)
		{
			SheetID = 1;
		}
		val4.SheetID = SheetID;
		if (XmlUseName == null)
		{
			XmlUseName = text;
		}
		spriteData.SpritePartNames.Add(XmlUseName, val4);
		val4.UpdateInitValues();
		Sprite val5 = (Sprite)new SpriteGeneric(text, val4);
		spriteData.SpriteNames.Add(val5.Name, val5);
		UIResourceManager.BrushFactory.Initialize();
		Clear();
	}

	public void LoadPNG(string folder)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected O, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected O, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected O, but got Unknown
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected O, but got Unknown
		//IL_0238: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Expected O, but got Unknown
		UIFolder = folder;
		SpriteData spriteData = UIResourceManager.SpriteData;
		DirectoryInfo directoryInfo = new DirectoryInfo(ModuleHelper.GetModuleFullPath("TheLandOfSika") + "AssetSources/" + UIFolder);
		if (!directoryInfo.Exists)
		{
			return;
		}
		FileInfo[] files = directoryInfo.GetFiles("*.png");
		foreach (FileInfo fileInfo in files)
		{
			Texture val = Texture.LoadTextureFromPath(fileInfo.Name, ModuleHelper.GetModuleFullPath("TheLandOfSika") + "AssetSources/" + UIFolder);
			val.PreloadTexture(true);
			Texture val2 = new Texture((ITexture)new EngineTexture(val));
			string text = fileInfo.Name.Replace(".png", string.Empty);
			if (SpriteSheetCount == 0)
			{
				SpriteSheetCount = 1;
			}
			spriteData.SpriteCategories.Add(text, new SpriteCategory(text, spriteData, SpriteSheetCount, false));
			SpriteCategory val3 = spriteData.SpriteCategories[text];
			val3.SpriteSheets.Add(val2);
			if (Width == 0)
			{
				Width = val2.Width;
			}
			if (Height == 0)
			{
				Height = val2.Height;
			}
			val3.SheetSizes[0] = new Vec2i(Width, Height);
			val3.Load((ITwoDimensionResourceContext)(object)UIResourceManager.ResourceContext, UIResourceManager.UIResourceDepot);
			SpritePart val4 = new SpritePart(text, val3, Width, Height);
			if (SheetX == 0)
			{
				SheetX = 0;
			}
			if (SheetY == 0)
			{
				SheetY = 0;
			}
			val4.SheetX = SheetX;
			val4.SheetY = SheetY;
			if (SheetID == 0)
			{
				SheetID = 1;
			}
			val4.SheetID = SheetID;
			if (XmlUseName == null)
			{
				XmlUseName = text;
			}
			spriteData.SpritePartNames.Add(XmlUseName, val4);
			val4.UpdateInitValues();
			Sprite val5 = (Sprite)new SpriteGeneric(text, val4);
			spriteData.SpriteNames.Add(val5.Name, val5);
			Clear();
		}
		UIResourceManager.BrushFactory.Initialize();
	}

	public void LoadPNG(string folder, params (int width, int height, string xmlUseName, int sheetX, int sheetY, int spriteSheetCount, int sheetID)[] values)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected O, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected O, but got Unknown
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Expected O, but got Unknown
		//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Expected O, but got Unknown
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Expected O, but got Unknown
		UIFolder = folder;
		SpriteData spriteData = UIResourceManager.SpriteData;
		DirectoryInfo directoryInfo = new DirectoryInfo(ModuleHelper.GetModuleFullPath("TheLandOfSika") + "AssetSources/" + UIFolder);
		int num = 0;
		if (!directoryInfo.Exists)
		{
			return;
		}
		FileInfo[] files = directoryInfo.GetFiles("*.png");
		foreach (FileInfo fileInfo in files)
		{
			if (values.Length >= num)
			{
				SpriteSheetCount = values[num].spriteSheetCount;
				Width = values[num].width;
				Height = values[num].height;
				SheetX = values[num].sheetX;
				SheetY = values[num].sheetY;
				SheetID = values[num].sheetID;
				XmlUseName = values[num].xmlUseName;
			}
			num++;
			Texture val = Texture.LoadTextureFromPath(fileInfo.Name, ModuleHelper.GetModuleFullPath("TheLandOfSika") + "AssetSources/" + UIFolder);
			val.PreloadTexture(true);
			Texture val2 = new Texture((ITexture)new EngineTexture(val));
			string text = fileInfo.Name.Replace(".png", string.Empty);
			if (SpriteSheetCount == 0)
			{
				SpriteSheetCount = 1;
			}
			spriteData.SpriteCategories.Add(text, new SpriteCategory(text, spriteData, SpriteSheetCount, false));
			SpriteCategory val3 = spriteData.SpriteCategories[text];
			val3.SpriteSheets.Add(val2);
			if (Width == 0)
			{
				Width = val2.Width;
			}
			if (Height == 0)
			{
				Height = val2.Height;
			}
			val3.SheetSizes[0] = new Vec2i(Width, Height);
			val3.Load((ITwoDimensionResourceContext)(object)UIResourceManager.ResourceContext, UIResourceManager.UIResourceDepot);
			SpritePart val4 = new SpritePart(text, val3, Width, Height);
			if (SheetX == 0)
			{
				SheetX = 0;
			}
			if (SheetY == 0)
			{
				SheetY = 0;
			}
			val4.SheetX = SheetX;
			val4.SheetY = SheetY;
			if (SheetID == 0)
			{
				SheetID = 1;
			}
			val4.SheetID = SheetID;
			if (XmlUseName == null)
			{
				XmlUseName = text;
			}
			spriteData.SpritePartNames.Add(XmlUseName, val4);
			val4.UpdateInitValues();
			Sprite val5 = (Sprite)new SpriteGeneric(text, val4);
			spriteData.SpriteNames.Add(val5.Name, val5);
			Clear();
		}
		UIResourceManager.BrushFactory.Initialize();
	}
}
