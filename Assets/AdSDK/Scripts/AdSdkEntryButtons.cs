using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 主界面 AdSDK 入口按钮：
/// - 绿色「广告奖励」按钮：弹出激励视频确认框 AdConfirm
/// - 蓝色「侧边栏」按钮：打开 cebianPanel 侧边栏面板
/// 挂在 LeftPanel 下的两个 Button 节点上，Awake 时自动绑定点击。
/// </summary>
public class AdSdkEntryButtons : MonoBehaviour
{
    public enum EntryType
    {
        AdReward,   // 绿色广告奖励 -> AdConfirm
        SidePanel   // 蓝色侧边栏 -> cebianPanel
    }

    [SerializeField] private EntryType entryType = EntryType.AdReward;

    private void Awake()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.AddListener(OnClick);
        }
        else
        {
            Debug.LogError("[AdSDK] 入口按钮节点缺少 Button 组件: " + gameObject.name);
        }
    }

    private void OnDestroy()
    {
        Button btn = GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveListener(OnClick);
        }
    }

    private void OnClick()
    {
        if (entryType == EntryType.AdReward)
        {
            Debug.Log("[AdSDK] 点击广告奖励入口，弹出激励视频确认框");
            // 看完抖音激励视频后发放金币（编辑器下 AdConfirm 会直接回调，便于测试）
            AdConfirm.Show(GrantCoinReward);
        }
        else
        {
            Debug.Log("[AdSDK] 点击侧边栏入口，打开 cebianPanel");
            CebianPanel.Show();
        }
    }

    private void GrantCoinReward()
    {
        // 与游戏内金币系统一致，使用 PlayerPrefs 的 "Coins" 键
        const int rewardAmount = 200;
        int coins = PlayerPrefs.GetInt("Coins", 0) + rewardAmount;
        PlayerPrefs.SetInt("Coins", coins);
        PlayerPrefs.Save();
        Menu.UI.HomeCoinPanelController.RefreshAll();
        Debug.Log($"[AdSDK] 抖音激励视频完成，发放金币 {rewardAmount}，当前 {coins}");
    }
}
