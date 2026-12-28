using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public GameObject dieMenu;
    public GameObject winMenu;
    public GameObject Menu;
    public GameObject Menu2;
    public List<GameObject> Levels;

    private PlayerMovement _playerMov;
    private LevelGenerator _levelGenerator;

    public GameObject laserMoving;

    public GameObject Player;


     // Start is called before the first frame update
    void Start()
    {
        _levelGenerator = GameObject.FindWithTag("GameManager").GetComponent<LevelGenerator>();
        _playerMov = GameObject.FindWithTag("Player").GetComponent<PlayerMovement>();
        if (!PlayerPrefs.HasKey("Level"))
        {
            PlayerPrefs.SetInt("Level", 0);
        }
    }
    public void StartGame()
    {

        _playerMov.IsPlaying = true;
        laserMoving.SetActive(true);
        //_levelGenerator.SpawnLevel();
        Levels[PlayerPrefs.GetInt("Level")].SetActive(true);
        laserMoving.transform.position = new(-10.9f, 0f);
        Menu.SetActive(false);
        Menu2.SetActive(false);
        Player.transform.position = new Vector2(-5.36f, 0f);
    }
    public void RestartGame()
    {
        _playerMov.IsPlaying = true;
        laserMoving.transform.position = new(-10.9f, 0f);
        dieMenu.SetActive(false);
        Player.transform.position = new Vector2(-5.36f, 0f);
    }

    public void Die()
    {
        _playerMov.IsPlaying = false;
        _playerMov.rb.linearVelocity = new(0f, 0f);
        dieMenu.SetActive(true); 
    }
    public void WinGame()
    {
        _playerMov.IsPlaying = true;
        Levels[PlayerPrefs.GetInt("Level")].SetActive(false);
        PlayerPrefs.SetInt("Level", PlayerPrefs.GetInt("Level") + 1);
        laserMoving.transform.position = new(-10.9f, 0f);
        Levels[PlayerPrefs.GetInt("Level")].SetActive(true);
        Player.transform.position = new Vector2(-5.36f, 0f);

    }
}
