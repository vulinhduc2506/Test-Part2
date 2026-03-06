using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoardController : MonoBehaviour
{
    public bool IsBusy { get; private set; } 

    private Board m_board;
    private GameManager m_gameManager;
    private Camera m_cam;
    private GameSettings m_gameSettings;
    private bool m_gameOver;

    public void StartGame(GameManager gameManager, GameSettings gameSettings)
    {
        m_gameManager = gameManager;
        m_gameSettings = gameSettings;
        m_gameManager.StateChangedAction += OnGameStateChange;
        
        m_cam = Camera.main;
        m_board = new Board(this.transform, gameSettings);
        
        Fill();
    }

    private void Fill()
    {
        m_board.Fill();
    }

    private void OnGameStateChange(GameManager.eStateGame state)
    {
        switch (state)
        {
            case GameManager.eStateGame.GAME_STARTED:
                IsBusy = false;
                m_gameOver = false;
                break;
            case GameManager.eStateGame.PAUSE:
                IsBusy = true;
                break;
            case GameManager.eStateGame.GAME_OVER:
            case GameManager.eStateGame.GAME_WIN: 
                m_gameOver = true;
                break;
        }
    }

    public void Update()
    {
        
        if (m_gameOver || IsBusy) return;

        if (Input.GetMouseButtonDown(0))
        {
            var hit = Physics2D.Raycast(m_cam.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
            
            if (hit.collider != null)
            {
                Cell clickedCell = hit.collider.GetComponent<Cell>();

                if (clickedCell != null && !clickedCell.IsEmpty)
                {
                    Item clickedItem = clickedCell.Item;
                    clickedCell.Free(); 

                    // Đưa thẳng xuống khay chứa
                    TrayController.Instance.AddItemToTray(clickedItem);
                }
            }
        }
    }

    internal void Clear()
    {
        if (m_board != null) m_board.Clear();
    }
}