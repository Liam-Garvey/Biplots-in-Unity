using UnityEngine;
using UnityEngine.InputSystem;
public class InputManager : MonoBehaviour
{
    InputAction moveAction;
    InputAction lookAction;
    InputAction zoomAction;
    InputAction moveZaction;
    Camera cam;
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        moveZaction = InputSystem.actions.FindAction("3DMove");
        lookAction = InputSystem.actions.FindAction("Look");
        zoomAction = InputSystem.actions.FindAction("Zoom");
        cam = Camera.main;
    }
    void Update()
    {
        if (cam == null) { cam = Camera.main; }
        if (cam == null || cam.orthographic) { return; }
        Vector2 moveValue = moveAction.ReadValue<Vector2>();
        Vector2 lookValue = lookAction.ReadValue<Vector2>();
        float zoomValue = zoomAction.ReadValue<float>();
        float moveZValue = moveZaction.ReadValue<float>();
        cam.fieldOfView += zoomValue * 5;
        if (cam.fieldOfView < 1.6) {  cam.fieldOfView = 1.6f; }
        else if (cam.fieldOfView > 112) { cam.orthographicSize = 112; }
        Vector3 newPos = new Vector3(moveValue.x, moveValue.y, moveZValue);
        cam.transform.position += newPos*Time.deltaTime*10;
        if (Mouse.current.rightButton.isPressed) { RightMouseClicked(); }
        
    }
    private void RightMouseClicked()
    {
        Vector3 mousePos = Mouse.current.position.ReadValue();
        mousePos.z = cam.nearClipPlane;
        mousePos = Camera.main.ScreenToWorldPoint(mousePos);
        Quaternion target = Quaternion.LookRotation(mousePos - cam.transform.position);
        cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, target, Time.deltaTime*2);
    }
}