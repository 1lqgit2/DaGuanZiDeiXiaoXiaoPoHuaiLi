using IAP;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Shop
{
	public class CoinOnlyShopItem : ShopItemBase
	{
		private const string StackedCoinIconPath = "UIIcons/ShopCoinsIcon";

		[SerializeField]
		private Image rewardIcon;

		[SerializeField]
		private TextMeshProUGUI rewardAmountText;

		protected override void Prepare()
		{
			EnsureRewardRefs();
			DisableShopItemEffects();
			base.Prepare();
			int amount = GetCoinAmount(iapType);
			if (rewardAmountText != null)
			{
				rewardAmountText.text = FormatAmount(amount);
				rewardAmountText.ForceMeshUpdate(true);
			}

			ApplyIcon();
		}

		private void EnsureRewardRefs()
		{
			if (rewardAmountText == null)
			{
				var tmps = GetComponentsInChildren<TextMeshProUGUI>(true);
				foreach (var tmp in tmps)
				{
					if (tmp != null && tmp.gameObject.name == "RewardText")
					{
						rewardAmountText = tmp;
						break;
					}
				}
			}

			if (rewardIcon == null)
			{
				var images = GetComponentsInChildren<Image>(true);
				foreach (var img in images)
				{
					if (img != null && img.gameObject.name == "RewardIcon")
					{
						rewardIcon = img;
						break;
					}
				}
			}
		}

		/// <summary>
		/// 关掉金币包上的粒子/光晕/闪光（IconParticle、CoinGlow、Shine 等），只留静态图标。
		/// </summary>
		private void DisableShopItemEffects()
		{
			var transforms = GetComponentsInChildren<Transform>(true);
			foreach (var t in transforms)
			{
				if (t == null || t == transform)
				{
					continue;
				}

				string n = t.name;
				bool isEffectRoot =
					n == "IconParticle" ||
					n == "CoinGlow" ||
					n == "CoinGlowDark" ||
					n == "CoinHitParticle" ||
					n.IndexOf("Shine", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
					n.IndexOf("Glow", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
					n.IndexOf("Particle", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
					n.IndexOf("FX", System.StringComparison.OrdinalIgnoreCase) >= 0 ||
					n.IndexOf("Effect", System.StringComparison.OrdinalIgnoreCase) >= 0;

				// 购买按钮上的 Shine 也关掉，避免盖住价格
				if (isEffectRoot)
				{
					t.gameObject.SetActive(false);
				}
			}

			var particles = GetComponentsInChildren<ParticleSystem>(true);
			foreach (var ps in particles)
			{
				if (ps != null)
				{
					ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
					ps.gameObject.SetActive(false);
				}
			}

			var animators = GetComponentsInChildren<Animator>(true);
			foreach (var anim in animators)
			{
				if (anim != null)
				{
					anim.enabled = false;
				}
			}

			var animations = GetComponentsInChildren<Animation>(true);
			foreach (var anim in animations)
			{
				if (anim != null)
				{
					anim.Stop();
					anim.enabled = false;
				}
			}
		}

		private void ApplyIcon()
		{
			if (rewardIcon == null)
			{
				EnsureRewardRefs();
			}

			if (rewardIcon == null || rewardIcon.gameObject.name != "RewardIcon")
			{
				return;
			}

			var sprite = Menu.MenuRuntimeFix.GetUiSprite(StackedCoinIconPath);
			if (sprite == null)
			{
				sprite = Menu.MenuRuntimeFix.GetUiSprite("ShopIcons/ShopCoinsIcon");
			}

			if (sprite == null)
			{
				Debug.LogWarning("[CoinOnlyShopItem] 未找到堆叠金币贴图 UIIcons/ShopCoinsIcon");
				return;
			}

			rewardIcon.gameObject.SetActive(true);
			rewardIcon.sprite = sprite;
			rewardIcon.overrideSprite = null;
			rewardIcon.material = null;
			rewardIcon.type = Image.Type.Simple;
			rewardIcon.preserveAspect = true;
			rewardIcon.useSpriteMesh = false;
			rewardIcon.raycastTarget = false;
			var c = rewardIcon.color;
			c.r = 1f;
			c.g = 1f;
			c.b = 1f;
			c.a = 1f;
			rewardIcon.color = c;
			rewardIcon.enabled = true;
			rewardIcon.SetAllDirty();
		}

		private static string FormatAmount(int number)
		{
			return number.ToString("N0", new System.Globalization.CultureInfo("de-DE"));
		}
	}
}
