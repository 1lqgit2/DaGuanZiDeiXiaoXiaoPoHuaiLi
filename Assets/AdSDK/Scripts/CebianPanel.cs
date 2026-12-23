using UnityEngine;
using UnityEngine.UI;
using TTSDK;
using TTSDK.UNBridgeLib.LitJson;

/// <summary>
/// cebianPanel 侧边栏面板控制器。
/// - Show()：Resources 加载并实例化面板（单例复用，避免重复创建）
/// - close 按钮：关闭（隐藏）面板
/// - 前往按钮：跳转抖音侧边栏（沿用原 cebian.cs 逻辑）
/// 挂在 cebianPanel.prefab 根节点上。
/// </summary>
public class CebianPanel : MonoBehaviour
{
    private static CebianPanel instance;

    [SerializeField] private Button btnClose;
    [SerializeField] private Button btnGo;

    public static void Show()
    {
        if (instance == null)
        {
            GameObject prefab = Resources.Load<GameObject>("cebianPanel");
            if (prefab == null)
            {
                Debug.LogError("[AdSDK] cebianPanel 预制体未找到，请确保位于 Resources 文件夹中");
                return;
            }
            GameObject go = Instantiate(prefab);
            instance = go.GetComponent<CebianPanel>();
            if (instance == null)
            {
                Debug.LogError("[AdSDK] cebianPanel 根节点缺少 CebianPanel 脚本");
                Destroy(go);
                return;
            }
        }
        instance.gameObject.SetActive(true);
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        // 自动查找按钮，避免手动拖引用遗漏
        if (btnClose == null)
        {
            Transform t = transform.Find("box/close");
            if (t != null) btnClose = t.GetComponent<Button>();
        }
        if (btnGo == null)
        {
            Transform t = transform.Find("box/go");
            if (t != null) btnGo = t.GetComponent<Button>();
        }

        if (btnClose != null) btnClose.onClick.AddListener(OnClose);
        else Debug.LogError("[AdSDK] cebianPanel 未找到 box/close 按钮");

        if (btnGo != null) btnGo.onClick.AddListener(OnGo);
        else Debug.LogWarning("[AdSDK] cebianPanel 未找到 box/go 按钮，前往功能不可用");
    }

    private void OnDestroy()
    {
        if (btnClose != null) btnClose.onClick.RemoveListener(OnClose);
        if (btnGo != null) btnGo.onClick.RemoveListener(OnGo);
        if (instance == this) instance = null;
    }

    private void OnClose()
    {
        Debug.Log("[AdSDK] 关闭 cebianPanel");
        gameObject.SetActive(false);
    }

    private void OnGo()
    {
#if UNITY_EDITOR
        // 编辑器下 TTSDK 为 mock，无法真实跳转到抖音侧边栏，仅给出提示，避免误报异常
        Debug.Log("[AdSDK] 点击前往按钮：编辑器环境跳过抖音侧边栏跳转（真机生效）");
#else
        try
        {
            var data = new JsonData
            {
                ["scene"] = "sidebar",
            };
            TT.NavigateToScene(data,
                () => { Debug.Log("navigate to scene success"); },
                () => { Debug.Log("navigate to scene complete"); },
                (errCode, errMsg) => { Debug.Log($"navigate to scene error, errCode:{errCode}, errMsg:{errMsg}"); });
        }
        catch (System.Exception e)
        {
            Debug.LogError("跳转到侧边栏异常: " + e.Message);
        }
#endif
    }
}
