// ... (保留原本的头部引用)
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(StelController))]
public class StelMouseZoom : MonoBehaviour {

    public float minFieldOfView = 2.0f;
    public float maxFieldOfView = 120.0f;
    public bool linearScaling=true; 
    public float stepOrFactor=1; 

    // --- 新增变量 ---
    [Header("Control Settings")]
    public bool isZoomEnabled = false; // 默认关闭，拼装时不会误触
    public KeyCode toggleKey = KeyCode.Tab; // 切换按键
    // ----------------

    private float lastFoV=200; 
    private StelController controller; 

    void Awake()
    {
        controller = gameObject.GetComponent<StelController>();
        if (controller==null)
            Debug.LogWarning("StelMouseZoom: Cannot find StelController!");
    }

    void Start()
    {
        // (保留原本的Start代码，如果有的话)
    }

    void Update () {
        // --- 新增：检测开关切换 ---
        if (Input.GetKeyDown(toggleKey))
        {
            isZoomEnabled = !isZoomEnabled;
            Debug.Log("望远镜变焦模式: " + (isZoomEnabled ? "开启" : "关闭"));
        }

        // --- 新增：只有开启模式才响应滚轮 ---
        if (!isZoomEnabled) return; 
        // ------------------------------------

        if (Input.GetAxis("Mouse ScrollWheel") > 0) // forward
        {
            if (linearScaling)
            {
                Camera.main.fieldOfView = Mathf.Max(Camera.main.fieldOfView - stepOrFactor, minFieldOfView);
            }
            else
            {
                Camera.main.fieldOfView = Mathf.Max(Camera.main.fieldOfView *(1.0f-stepOrFactor), minFieldOfView);
            }
        }
        if (Input.GetAxis("Mouse ScrollWheel") < 0) // backward
        {
            if (linearScaling)
            {
                Camera.main.fieldOfView = Mathf.Min(Camera.main.fieldOfView + stepOrFactor, maxFieldOfView);
            }
            else
            {
                Camera.main.fieldOfView = Mathf.Min(Camera.main.fieldOfView *(1.0f+stepOrFactor), maxFieldOfView);
            }
        }

        // 下面这段代码负责把 Unity 的 FOV 同步给 Stellarium
        // 因为上面只有 isZoomEnabled 为 true 才会改变 Camera.main.fieldOfView
        // 所以这里也就间接被开关控制住了
        if (controller && controller.connectToStellarium && controller.spoutMode)
        {
            if (Mathf.Abs(lastFoV - Camera.main.fieldOfView) > 0.01f) // 稍微加个阈值优化性能
            {
                lastFoV = Camera.main.fieldOfView;
                StartCoroutine(controller.SetFoV(lastFoV));
            }
        }
    }
}