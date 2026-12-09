# TheLastEngineer/Assets/Scripts/MainMenu/MainMenu.cs

- MainMenu · class · L8-L183 — public class MainMenu : MonoBehaviour
- PanelStop · class · L11-L19 — [Serializable]
- Panel · variable · L17-L17 — public MenuPanel Panel => _panel;
- CameraPose · variable · L18-L18 — public Transform CameraPose => _cameraPose;
- Start · method · L39-L56 — void Start()
- GoToPanel · method · L59-L71 — public void GoToPanel(MenuPanel panel)
- MoveToPos · method · L73-L76 — public void MoveToPos(Transform newPos)
- MoveToPosAndFade · method · L78-L92 — public void MoveToPosAndFade(Transform newPos)
- SetTargetLevel · method · L94-L97 — public void SetTargetLevel(string targetLevel)
- Quit · method · L99-L102 — public void Quit()
- OnDestroy · method · L104-L107 — private void OnDestroy()
- MoveCamera · method · L109-L122 — private void MoveCamera(Transform pose, Action onArrived)
- ShareEventCamera · method · L126-L144 — private void ShareEventCamera()
- FindStop · method · L146-L156 — private PanelStop FindStop(MenuPanel panel)
- FadeTo · method · L158-L182 — private IEnumerator FadeTo(float targetValue, bool loadLevel = false)
