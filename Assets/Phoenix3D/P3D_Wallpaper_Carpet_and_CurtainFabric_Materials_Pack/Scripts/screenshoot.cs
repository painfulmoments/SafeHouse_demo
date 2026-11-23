using UnityEngine;

public class SnapShot : MonoBehaviour
{
    private int shotCount = 0;

    void Update()
    {
        // 按下键盘 K 键即可截图
        if (Input.GetKeyDown(KeyCode.K))
        {
            shotCount++;
            string fileName = "SafeHouse_Shot_" + shotCount + ".png";
            // 最后的数字 2 代表超采样，会输出 4K (3840x2160) 的极度清晰画质！
            ScreenCapture.CaptureScreenshot(fileName, 2);
            Debug.Log("咔嚓！截图已保存到项目根目录: " + fileName);
        }
    }
}