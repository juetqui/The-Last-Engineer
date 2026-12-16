# TheLastEngineer/Assets/Scripts/LevelLoader.cs

- LevelLoader · class · L9-L197 — public class LevelLoader : MonoBehaviour
- FadePanel · variable · L47-L47 — public Image FadePanel => loadingFade;
- IsLoading · variable · L50-L50 — public bool IsLoading => _isLoading;
- Awake · method · L52-L66 — private void Awake()
- Start · method · L68-L73 — private void Start()
- OnDestroy · method · L75-L85 — private void OnDestroy()
- WaitForLoadingScreen · method · L89-L93 — private async Task WaitForLoadingScreen()
- ChangeLevel · method · L95-L129 — private async Task ChangeLevel()
- SetScene · method · L131-L143 — public void SetScene(string scene)
- BeginLoading · method · L145-L150 — private void BeginLoading()
- FinishLoading · method · L152-L157 — private void FinishLoading()
- BlockUIInput · method · L160-L167 — private void BlockUIInput()
- ReleaseUIInput · method · L169-L173 — private void ReleaseUIInput()
- SetFade · method · L175-L194 — private async void SetFade(string scene)
- PerformDebug · method · L196-L196 — public void PerformDebug() => SetScene(debugScene);
