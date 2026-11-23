
using System.Collections;
using UnityEngine;

public class RefreshEnvironmentLighting : MonoBehaviour
{
    private IEnumerator Start()
    {
        // 等待场景初始化完成
        yield return null;
        yield return new WaitForSeconds(0.5f);

        Debug.Log(
            "[Lighting] 更新前 Probe = " +
            RenderSettings.ambientProbe[0, 0]
        );

        // 请求重新更新天空盒环境光
        DynamicGI.UpdateEnvironment();

        // 给环境更新留出时间
        yield return new WaitForSeconds(2f);

        Debug.Log(
            "[Lighting] 更新后 Probe = " +
            RenderSettings.ambientProbe[0, 0]
        );
    }
}
