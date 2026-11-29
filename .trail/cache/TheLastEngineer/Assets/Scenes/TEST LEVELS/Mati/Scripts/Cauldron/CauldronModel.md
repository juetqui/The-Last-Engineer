# TheLastEngineer/Assets/Scenes/TEST LEVELS/Mati/Scripts/Cauldron/CauldronModel.cs

- CauldronModel · class · L3-L33 — public class CauldronModel
- CurrentStep · variable · L8-L8 — public int CurrentStep => _currentStep;
- MaxSteps · variable · L9-L9 — public int MaxSteps => _maxSteps;
- Progress · variable · L12-L12 — public float Progress => _maxSteps > 0 ? (float)_currentStep / _maxSteps : 0f;
- CauldronModel · method · L14-L17 — public CauldronModel(int maxSteps)
- StepForward · method · L20-L20 — public bool StepForward() => SetStep(_currentStep + 1);
- StepBack · method · L21-L21 — public bool StepBack() => SetStep(_currentStep - 1);
- SetStep · method · L23-L32 — private bool SetStep(int step)
