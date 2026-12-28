using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    private LevelManager _levelManager;
    private PlayerMovement _playerMov;
    public GameObject story;
    public GameObject lastScene;
    void Start()
    {
        _levelManager = GameObject.FindWithTag("GameManager").GetComponent<LevelManager>();
        _playerMov = GetComponent<PlayerMovement>();
        _playerMov.IsPlaying = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Laser") || collision.CompareTag("Arrow") || collision.CompareTag("Spike"))
        {
            _levelManager.Die();
            
        }
        else if (collision.CompareTag("Door"))
        {
            _levelManager.winMenu.SetActive(true);
            Debug.Log("Messisisisisisi");
        }
        else if (collision.CompareTag("WhitePlayer"))
        {
            SceneManager.LoadScene("lastScene");
        }
        else if (collision.CompareTag("Start"))
        {
            story.SetActive(true);
        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _playerMov._animator.SetBool("isJumping", false);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Side"))
        {
            _levelManager.Die();
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
