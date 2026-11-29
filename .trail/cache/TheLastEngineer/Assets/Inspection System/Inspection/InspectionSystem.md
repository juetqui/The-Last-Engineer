# TheLastEngineer/Assets/Inspection System/Inspection/InspectionSystem.cs

- InspectionSystem · class · L6-L136 — public class InspectionSystem : MonoBehaviour
- CanRotate · variable · L26-L26 — public bool CanRotate { get { return _canRotate; } }
- Awake · method · L30-L33 — private void Awake()
- Start · method · L35-L42 — private void Start()
- OnDestroy · method · L44-L51 — private void OnDestroy()
- Update · method · L53-L57 — private void Update()
- RightClickStarted · method · L59-L66 — private void RightClickStarted(InputAction.CallbackContext context)
- RightClickCanceled · method · L68-L74 — private void RightClickCanceled(InputAction.CallbackContext context)
- OnRotatePerformed · method · L76-L89 — private void OnRotatePerformed(InputAction.CallbackContext context)
- ResetRot · method · L91-L91 — public void ResetRot() => ResetPos();
- ResetRot · method · L93-L96 — private void ResetRot(InputAction.CallbackContext context)
- RotateObjectForGamepad · method · L98-L110 — private void RotateObjectForGamepad()
- SetHoldValues · method · L112-L115 — public void SetHoldValues(bool isHolding, bool canRotate)
- ResetPos · method · L117-L135 — private void ResetPos()
