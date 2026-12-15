# TheLastEngineer/Assets/Scripts/MainMenu/MainMenu.cs

- MainMenu · class · L12-L184 — public class MainMenu : MonoBehaviour
- PanelStop · class · L15-L23 — [Serializable]
- Panel · variable · L21-L21 — public MenuPanel Panel => _panel;
- CameraPose · variable · L22-L22 — public Transform CameraPose => _cameraPose;
- Start · method · L40-L55 — void Start()
- GoToPanel · method · L58-L80 — public void GoToPanel(MenuPanel panel)
- MoveToPosAndFade · method · L83-L96 — public void MoveToPosAndFade(Transform newPos)
- SetTargetLevel · method · L98-L101 — public void SetTargetLevel(string targetLevel)
- Quit · method · L103-L106 — public void Quit()
- OnDestroy · method · L108-L111 — private void OnDestroy()
- MoveCamera · method · L113-L126 — private void MoveCamera(Transform pose, Action onArrived)
- OptionsOf · method · L128-L129 — private static OptionsPanel OptionsOf(IMenuPanel page) =>
- LoadTargetLevel · method · L131-L149 — private void LoadTargetLevel()
- ShareEventCamera · method · L153-L171 — private void ShareEventCamera()
- FindStop · method · L173-L183 — private PanelStop FindStop(MenuPanel panel)
