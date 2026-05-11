using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class FollowMousePointer : MonoBehaviour
{
    public InputActionReference look;
    public Vector2 mousePos;

    // Update is called once per frame
    void Update()
    {
        mousePos = Camera.main.ScreenToWorldPoint(look.action.ReadValue<Vector2>());
        transform.position = mousePos;
    }
}
