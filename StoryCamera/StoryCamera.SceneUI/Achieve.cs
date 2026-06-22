using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using StoryCamera.DialogBox.Core;
using StoryCamera.SceneUI.Layer;
using StoryCamera.SceneUI.ViewModels;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace StoryCamera.SceneUI;

public static class Achieve
{
	private static bool isOne = true;

	private static bool isTwo = true;

	private static bool isThree = true;

	private static bool isFour = true;

	private static List<Thread> ts = new List<Thread>();

	private static void FadeOut(bool yunxing)
	{
		int i = 0;
		while (yunxing && isOne)
		{
			isOne = false;
			foreach (TextObjectView item2 in (Collection<TextObjectView>)(object)SceneUIView.Current.TextObjectView)
			{
				foreach (TextVM item in (Collection<TextVM>)(object)item2.Text)
				{
					Thread thread = new Thread((ThreadStart)delegate
					{
						int num = i + 1;
						i = num;
						Thread.Sleep(num * 420);
						item.SetIsDisplay(isDisplay: true);
					});
					thread.Start();
					ts.Add(thread);
				}
			}
		}
	}

	private static void AfterTextDsplay()
	{
		if (((IEnumerable<TextVM>)((IEnumerable<TextObjectView>)SceneUIView.Current.TextObjectView).Last().Text).Last().IsDisplay && isFour)
		{
			isFour = false;
			Thread thread = new Thread((ThreadStart)delegate
			{
				Thread.Sleep(5000);
				SceneUIView.Current.AddStart(SceneUIView.Current.SkippableFunction2);
			});
			thread.Start();
			ts.Add(thread);
		}
	}

	private static void Timing()
	{
		while (isThree)
		{
			isThree = false;
			Thread thread = new Thread((ThreadStart)delegate
			{
				if (BannerlordConfig.Language.Contains("中文"))
				{
					Thread.Sleep(65000);
				}
				else
				{
					Thread.Sleep(80000);
				}
				SceneUIView.Current.AddStart(SceneUIView.Current.Skip);
			});
			thread.Start();
			ts.Add(thread);
		}
	}

	private static void DialogLogic()
	{
		while (isTwo)
		{
			isTwo = false;
			Thread thread = new Thread((ThreadStart)delegate
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Expected O, but got Unknown
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Expected O, but got Unknown
				//IL_0044: Unknown result type (might be due to invalid IL or missing references)
				//IL_0056: Expected O, but got Unknown
				//IL_005d: Unknown result type (might be due to invalid IL or missing references)
				//IL_007a: Expected O, but got Unknown
				Thread.Sleep(2500);
				DialogBoxEvent.AddDialogBox(new TextObject("{=strFullScreenSceneUISystem1001}The vibration of the earth in the distance was getting closer and closer, until a figure appeared from behind the hillside. Sunlight poured from the foot of the hillside, until the figure appears.", (Dictionary<string, object>)null));
				DialogBoxEvent.AddDialogBox(new TextObject("{=strFullScreenSceneUISystem1002}White steed, silver vest, and a golden horse helmet, with red feathers gently shaking in the wind. The huge figure on the horse finally appeared with the sun. The silver armor, silver helmet and huge spear in the hand were enough to make anyone afraid.", (Dictionary<string, object>)null));
				DialogBoxEvent.AddDialogBox(new TextObject("{=strFullScreenSceneUISystem1003}The man on the horse raised his spear high, as if he had given the order to charge. Then countless silver cavalry rushed out from behind the uphill slope and charged to the slave regiment.", (Dictionary<string, object>)null));
				DialogBoxEvent.AddDialogBox(new TextObject("{=strFullScreenSceneUISystem1004}With the cavalry charging, the troops of both sides quickly formed up. In the beginning, the battle was crushed by the cavalry, but the slave regiment still showed a certain resistance and managed to organize a counterattack. But this group of fully armed knights are not only well equipped, but also well trained.", (Dictionary<string, object>)null), 0, null, "", FadeOut);
			});
			thread.Start();
		}
	}

	public static void SceneUIOne(Action action = null)
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected O, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected O, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected O, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Expected O, but got Unknown
		SceneUIView sceneUIView = new SceneUIView();
		sceneUIView.Start -= sceneUIView.SkippableFunction;
		BackgroundView backgroundView = new BackgroundView();
		TextObjectView textObjectView = new TextObjectView();
		TextObjectView textObjectView2 = new TextObjectView();
		TextObjectView textObjectView3 = new TextObjectView();
		TextObjectView textObjectView4 = new TextObjectView();
		backgroundView.SetPngName("ui_background_1");
		DynamicView dynamicView = new DynamicView();
		DynamicView dynamicView2 = new DynamicView();
		DynamicView dynamicView3 = new DynamicView();
		DynamicView dynamicView4 = new DynamicView();
		DynamicView dynamicView5 = new DynamicView();
		DynamicView dynamicView6 = new DynamicView();
		DynamicView dynamicView7 = new DynamicView();
		DynamicView dynamicView8 = new DynamicView();
		DynamicView dynamicView9 = new DynamicView();
		DynamicView dynamicView10 = new DynamicView();
		TextObject val = new TextObject("{=strFullScreenSceneUISystem1005}Ants cause trouble and heaven also hurts", (Dictionary<string, object>)null);
		TextObject val2 = new TextObject("{=strFullScreenSceneUISystem1006}Sika Knight shows and the wind flies", (Dictionary<string, object>)null);
		TextObject val3 = new TextObject("{=strFullScreenSceneUISystem1007}The silver lance spins a hundred times", (Dictionary<string, object>)null);
		TextObject val4 = new TextObject("{=strFullScreenSceneUISystem1008}Save everyone, and bring the light to night!", (Dictionary<string, object>)null);
		TextObject val5 = new TextObject("{=strFullScreenSceneUISystem1009}Left click to continue", (Dictionary<string, object>)null);
		if (BannerlordConfig.Language.Contains("中文"))
		{
			textObjectView.SetIsVerticalBottomToTop(isVerticalBottomToTop: true).SetText(((object)val).ToString()).SetX(230)
				.SetY(85)
				.SetIsDisplay(isDisplay: true);
			textObjectView2.SetIsVerticalBottomToTop(isVerticalBottomToTop: true).SetText(((object)val2).ToString()).SetX(288)
				.SetY(161)
				.SetIsDisplay(isDisplay: true);
			textObjectView3.SetIsVerticalBottomToTop(isVerticalBottomToTop: true).SetText(((object)val3).ToString()).SetX(346)
				.SetY(85)
				.SetIsDisplay(isDisplay: true);
			textObjectView4.SetIsVerticalBottomToTop(isVerticalBottomToTop: true).SetText(((object)val4).ToString()).SetX(404)
				.SetY(161)
				.SetIsDisplay(isDisplay: true);
		}
		else
		{
			textObjectView.SetIsVerticalBottomToTop(isVerticalBottomToTop: false).SetText(((object)val).ToString()).SetX(180)
				.SetY(60)
				.SetIsDisplay(isDisplay: true);
			textObjectView2.SetIsVerticalBottomToTop(isVerticalBottomToTop: false).SetText(((object)val2).ToString()).SetX(210)
				.SetY(90)
				.SetIsDisplay(isDisplay: true);
			textObjectView3.SetIsVerticalBottomToTop(isVerticalBottomToTop: false).SetText(((object)val3).ToString()).SetX(240)
				.SetY(120)
				.SetIsDisplay(isDisplay: true);
			textObjectView4.SetIsVerticalBottomToTop(isVerticalBottomToTop: false).SetText(((object)val4).ToString()).SetX(260)
				.SetY(150)
				.SetIsDisplay(isDisplay: true);
		}
		dynamicView.SetPngName("cavalry_1").SetPngWidth(588).SetPngHeight(904)
			.SetX(500f)
			.SetSlopeAndOffsetDegree(0.25f, 25f);
		dynamicView2.SetPngName("cavalry_2").SetPngWidth(363).SetPngHeight(446)
			.SetX(963f)
			.SetY(433f)
			.SetSlopeAndOffsetDegree(0.25f, 25f)
			.SetReverseMove(isReverseMove: true);
		dynamicView3.SetPngName("cavalry_3").SetPngWidth(999).SetPngHeight(486)
			.SetX(640f)
			.SetY(593f)
			.SetSlopeAndOffsetDegree(0.25f, 25f)
			.SetReverseMove(isReverseMove: true);
		dynamicView4.SetPngName("grass_1").SetPngWidth(1920).SetPngHeight(1080);
		dynamicView5.SetPngName("grass_5").SetPngWidth(1920).SetPngHeight(878)
			.SetY(201f);
		dynamicView6.SetPngName("ui_background_3").SetPngWidth(1920).SetPngHeight(983);
		dynamicView7.SetPngName("grass_2").SetPngWidth(1208).SetPngHeight(771)
			.SetX(-198f)
			.SetY(309f)
			.SetSlopeAndOffsetDegree(0.25f, 25f)
			.SetReverseMove(isReverseMove: true);
		dynamicView8.SetPngName("grass_3").SetPngWidth(1092).SetPngHeight(387)
			.SetX(-197f)
			.SetY(692f)
			.SetSlopeAndOffsetDegree(0.25f, 25f);
		dynamicView9.SetPngName("flower_1").SetPngWidth(1100).SetPngHeight(225)
			.SetX(676f)
			.SetY(854f);
		dynamicView10.SetPngName("grass_4").SetPngWidth(1603).SetPngHeight(340)
			.SetX(316f)
			.SetY(740f);
		sceneUIView.SetBackgroundView(backgroundView).AddDynamicView(dynamicView6).AddDynamicView(dynamicView3)
			.AddDynamicView(dynamicView5)
			.AddDynamicView(dynamicView2)
			.AddDynamicView(dynamicView)
			.AddDynamicView(dynamicView9)
			.AddDynamicView(dynamicView10)
			.AddDynamicView(dynamicView8)
			.AddDynamicView(dynamicView7)
			.AddDynamicView(dynamicView4)
			.AddTextObjectView(textObjectView)
			.AddTextObjectView(textObjectView2)
			.AddTextObjectView(textObjectView3)
			.AddTextObjectView(textObjectView4)
			.SetSkippableText(((object)val5).ToString())
			.AddStart(DialogLogic)
			.AddStart(Timing)
			.AddStart(AfterTextDsplay)
			.AddFinish(delegate
			{
				isOne = true;
			})
			.AddFinish(delegate
			{
				isTwo = true;
			})
			.AddFinish(delegate
			{
				isThree = true;
			})
			.AddFinish(delegate
			{
				isFour = true;
			})
			.AddFinish(delegate
			{
				ts.ForEach(delegate(Thread x)
				{
					x.Abort();
				});
			});
		ScreenManager.AddGlobalLayer((GlobalLayer)(object)new SceneUIManager(sceneUIView), false);
	}
}
