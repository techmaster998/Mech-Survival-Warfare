using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    public InputActionReference look;
    public Vector2 mousePos;
    public float angle;
    public Vector2 publicLookDir;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void FixedUpdate()
    {

        mousePos = Camera.main.ScreenToWorldPoint(look.action.ReadValue<Vector2>());
        mousePos.x = mousePos.x - transform.position.x;
        mousePos.y = mousePos.y - transform.position.y;
        //Debug.Log(mousePos);

        angle = Mathf.Atan2(mousePos.y, mousePos.x) * Mathf.Rad2Deg;
        angle = angle - 90f;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
}
