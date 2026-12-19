using UnityEngine;
using UnityEngine.UI;

namespace StudyUI
{
    // При экстремальных пропорциях оставляем место для кнопок и заголовка.
    public class AspectFit : MonoBehaviour
    {
        private CanvasScaler scaler;
        void Awake() => scaler = GetComponent<CanvasScaler>();
        void Update()
        {
            float ratio = (float)Screen.width / Mathf.Max(1, Screen.height);
            scaler.screenMatchMode = ratio < .42f || ratio > 3.2f
                ? CanvasScaler.ScreenMatchMode.Expand
                : CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        }
    }
}
