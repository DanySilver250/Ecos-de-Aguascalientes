using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;

public class LobbyDoor : MonoBehaviour
{
    public int lvlDoor;
    public string sceneLoad;
   /* public Animator animator;
    public Collider doorCollider;
    void Start()
    {
        int current = GameManager.Instance.currentLvl;
        if (lvlDoor == 1 && current == 0)
        {
            doorCollider.enabled = true;
            animator.SetTrigger("Open");
            GameManager.Instance.MarkDoor(1);
            return;
        }

        if (lvlDoor <= current + 1)
        {
            doorCollider.enabled = true;

            if (GameManager.Instance.IsDoor(lvlDoor))
            {
                animator.SetTrigger("stayOpen");
            }
            else if (lvlDoor == current + 1 && current != 0)
            {
                animator.SetTrigger("Open");
                GameManager.Instance.MarkDoor(lvlDoor);
            }
        }
        else
        {
            doorCollider.enabled = false;
        }

    }*/
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("mainPlayer") || other.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneLoad);
        }
    }
    
public void cambiarEscena()
        {
            SceneManager.LoadScene(sceneLoad);
        }

   
}