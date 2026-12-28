using System.Collections;
using TMPro;
using UnityEngine;

public class TextTyping : MonoBehaviour
{
    public float typingSpeed = 0.05f; // Yazma hýzý (saniyede harf baþýna)
    private TMP_Text textMesh;
    private string fullText;
    private string currentText = "";

    private void Start()
    {
        textMesh = GetComponent<TMP_Text>();
        fullText = textMesh.text;
        textMesh.text = ""; // Metni baþlangýçta boþalt
        StartCoroutine(StartTyping());
    }

    private IEnumerator StartTyping()
    {
        foreach (char c in fullText)
        {
            currentText += c;
            textMesh.text = currentText;
            yield return new WaitForSeconds(typingSpeed);
        }
    }
}