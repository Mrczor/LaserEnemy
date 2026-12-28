using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialogue : MonoBehaviour
{
    public string[] dialogues; // Diyalog dizisi
    private int currentDialogueIndex = 0; // Þu anki diyalog dizini

    public TMP_Text text;
    public AudioSource audio;

    public Image copoglu;
    public Image copelda;

    public GameObject ground1;
    public GameObject ground2;
    private void Start()
    {
        OpenDialogue();
    }
    private void Update()
    {
        // Oyuncu menzildeyse ve "E" tuþuna basýlýrsa diyalogu ilerlet
        if (Input.GetKeyDown(KeyCode.E))
        {
            ContinueDialogue();
        }
    }

    private void OpenDialogue()
    {
        // Diyalog penceresini aç ve ilk diyalogu göster
        if(currentDialogueIndex == 0)
        {

            text.text = "Trashelda: " + dialogues[currentDialogueIndex];
            copoglu.gameObject.SetActive(false);
            copelda.gameObject.SetActive(true);
        }
        else if(currentDialogueIndex % 2 == 0)
        {
            copoglu.gameObject.SetActive(false);
            copelda.gameObject.SetActive(true);
            text.text = "Trashelda: " + dialogues[currentDialogueIndex];
        }
        else
        {
            copoglu.gameObject.SetActive(true);
            copelda.gameObject.SetActive(false);
            text.text = "Binston: " + dialogues[currentDialogueIndex];
        }

        Debug.Log("NPC: " + dialogues[currentDialogueIndex]);
    }

    private void ContinueDialogue()
    {
        // Sonraki diyaloga geç veya diyalog penceresini kapat
        currentDialogueIndex++;
        if(currentDialogueIndex == 6)
        {
            audio.Play();
            text.text = "You're in control";
            copoglu.gameObject.SetActive(true);
            copelda.gameObject.SetActive(false);
            ground1.gameObject.SetActive(false);
            ground2.gameObject.SetActive(false);

        }
        else if (currentDialogueIndex < dialogues.Length && currentDialogueIndex % 2 == 0)
        {
            copoglu.gameObject.SetActive(false);
            copelda.gameObject.SetActive(true);
            text.text = "Trashelda: " + dialogues[currentDialogueIndex];
        }
        else if(currentDialogueIndex < dialogues.Length && (currentDialogueIndex % 2 != 0))
        {
            copoglu.gameObject.SetActive(true);
            copelda.gameObject.SetActive(false);
            text.text = "Binston: " + dialogues[currentDialogueIndex];
        }
        else
        {
            CloseDialogue();
        }
    }

    private void CloseDialogue()
    {
        // Diyalog penceresini kapat
        Debug.Log("Diyalog sona erdi.");
    }
}
