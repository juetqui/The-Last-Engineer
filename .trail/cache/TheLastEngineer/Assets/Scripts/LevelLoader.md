# TheLastEngineer/Assets/Scripts/LevelLoader.cs

- LevelLoader · class · L8-L148 — public class LevelLoader : MonoBehaviour
- FadePanel · variable · L39-L39 — public Image FadePanel => loadingFade;
- IsLoading · variable · L42-L42 — public bool IsLoading => _isLoading;
- Awake · method · L44-L58 — private void Awake()
- Start · method · L60-L65 — private void Start()
- OnDestroy · method · L67-L76 — private void OnDestroy()
- WaitForLoadingScreen · method · L80-L84 — private async Task WaitForLoadingScreen()
- ChangeLevel · method · L86-L117 — private async Task ChangeLevel()
- SetScene · method · L119-L124 — public void SetScene(string scene)
- SetFade · method · L126-L145 — private async void SetFade(string scene)
- PerformDebug · method · L147-L147 — public void PerformDebug() => SetScene(debugScene);
