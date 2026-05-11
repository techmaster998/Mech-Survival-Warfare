using UnityEngine;
using UnityEngine.InputSystem;

public class Bomb : MonoBehaviour
{
    public InputActionReference bomb;
    public GameObject bombObject;
    public float bombSpeed;
    public Vector3 maxScale;
    public float bombDuration;
    public int bombCount;

    private void OnEnable()
    {
        bomb.action.started += UseBomb;
    }

    private void OnDisable()
    {
        bomb.action.started += UseBomb;
    }

    private void UseBomb(InputAction.CallbackContext obj)
    {
        if(bombCount > 0)
        {
            bombCount--;
            GameObject newBomb = Instantiate(bombObject, transform);
            newBomb.GetComponent<bombObject>().expansionSpeed = bombSpeed;
            newBomb.GetComponent<bombObject>().maxScale = maxScale;
            newBomb.GetComponent<bombObject>().despawnTime = bombDuration;
            newBomb.transform.parent = null;
        }
    }

}
