using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class NPC : MonoBehaviour
{
    public DialogManager dialogManager;
    public bool inTrigger;
    public bool wait;
    public InputActionReference interact;
    public List<DialogObject> dialog = new List<DialogObject>();
    public bool interacted;
    public bool temp;

    private void OnEnable()
    {
        interact.action.started += Interact;
        interact.action.canceled += Interact;
    }

    private void OnDisable()
    {
        interact.action.started -= Interact;
        interact.action.canceled -= Interact;
    }

    void Update()
    {
        if (inTrigger && temp)
        {
            dialogManager.dialogActive = !dialogManager.dialogActive;
            if (dialogManager.dialogActive && dialog.Count > 0)
            {
                for (int i = 0; i < dialog.Count; i++)
                {
                    dialogManager.currentDialog.Add(dialog[i]);
                }
            }
            interacted = true;
            temp = false;
            StartCoroutine(Wait());
        }
    }

    private void Interact(InputAction.CallbackContext obj)
    {
        if (inTrigger && interact.action.ReadValue<float>() > .1f && !wait)
        {
            dialogManager.dialogActive = !dialogManager.dialogActive;
            if (dialogManager.dialogActive && dialog.Count > 0)
            {
                for (int i = 0; i < dialog.Count; i++)
                {
                    dialogManager.currentDialog.Add(dialog[i]);
                }
            }
            StartCoroutine(Wait());
        }
    }

    public IEnumerator Wait()
    {
        wait = true;
        yield return new WaitForSeconds(.1f);
        wait = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inTrigger = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            inTrigger = false;
        }
    }
}
