using UnityEditor;
using UnityEngine;

public class DestroyNPC : MonoBehaviour
{
    public DialogManager dialogManager;
    private NPC npc;
    void Start()
    {
        npc = GetComponent<NPC>();
    }

    void Update()
    {
        if(npc.interacted && dialogManager.currentDialog.Count == 0)
        {
            Debug.Log("Destroying Self via scripting");
            Destroy(this.gameObject);
        }
    }

    //private void OnTriggerExit2D(Collider2D collision)
    //{
    //    if (collision.CompareTag("Player"))
    //    {
    //        Debug.Log("Destroying Self via collision");
    //        //dialogManager.End();
    //        Destroy(this.gameObject);
    //    }
    //}
}
