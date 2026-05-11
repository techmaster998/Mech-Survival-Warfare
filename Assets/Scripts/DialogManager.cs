using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class DialogManager : MonoBehaviour
{
    public TMP_Text speakerName;
    public Image dialogPortrait;
    public TMP_Text dialogText;
    public GameObject DialogUI;

    public List<DialogObject> currentDialog = new List<DialogObject>();
    public int characterCounter;
    public int textCounter;
    public bool finished;

    public bool pause;
    public bool wait;
    public List<char> characters;

    public bool dialogActive;

    public InputActionReference continueDialog;
    public TMP_Text spaceToContinue;

    public PlayerMovement movement;
    void Start()
    {
        speakerName.text = "";
        dialogText.text = "";
    }

    private void OnEnable()
    {
        continueDialog.action.started += Continue;
    }

    private void OnDisable()
    {
        continueDialog.action.started -= Continue;
    }

    void Update()
    {
        DialogUI.SetActive(dialogActive);
        if (dialogActive)
        {
            if (!finished)
            {
                movement.dialogAcitve = true;
                TypeWrite();
                if (currentDialog[textCounter].dialogPortrait != null)
                {
                    dialogPortrait.enabled = true;
                    dialogPortrait.sprite = currentDialog[textCounter].dialogPortrait;
                    dialogPortrait.preserveAspect = true;
                }
                if (currentDialog[textCounter].dialogPortrait == null)
                {
                    dialogPortrait.enabled = false;
                }
                if(characterCounter == characters.Count)
                {
                    spaceToContinue.gameObject.SetActive(true);
                }
                if(characterCounter != characters.Count)
                {
                    spaceToContinue.gameObject.SetActive(false);
                }
            }
            if (finished)
            {
                dialogActive = !dialogActive;
                finished = false;
                currentDialog.Clear();
                movement.dialogAcitve = false;
            }
        }
    }

    public void TypeWrite()
    {
        if (!pause)
        {
            characters = currentDialog[textCounter].dialog.ToList();
            speakerName.text = currentDialog[textCounter].speakerName;
            if (dialogText.text.Length < characters.Count && !wait)
            {
                dialogText.text += characters[characterCounter];
                characterCounter++;
                StartCoroutine(WaitToType());
            }
        }
    }
    public IEnumerator WaitToType()
    {
        wait = true;
        yield return new WaitForSeconds(0f);
        wait = false;
    }
    public void Continue(InputAction.CallbackContext obj)
    {
        if (characterCounter == characters.Count)
        {
            NextLine();
        }
        if (characterCounter < characters.Count)
        {
            FinishLine();
        }
        if (textCounter == currentDialog.Count)
        {
            End();
        }
    }
    public void FinishLine()
    {
        pause = true;
        dialogText.text = currentDialog[textCounter].dialog;
        characterCounter = characters.Count;
    }

    public void NextLine()
    {
        pause = true;
        characters.Clear();
        dialogText.text = "";
        characterCounter = 0;
        textCounter++;
        pause = false;
    }
    public void End()
    {
        dialogText.text = "";
        characterCounter = 0;
        textCounter = 0;
        finished = true;
    }
}
