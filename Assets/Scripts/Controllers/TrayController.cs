using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Linq;

public class TrayController : MonoBehaviour
{
    public static TrayController Instance { get; private set; }

    private GameManager m_gameManager;

    [Header("UI Configuration")]
    [Tooltip("Kéo thả 5 cái Image Slot trong Canvas vào mảng này")]
    public Transform[] traySlots; 
    
    private List<NormalItem> currentItemsInTray = new List<NormalItem>();

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        m_gameManager = FindObjectOfType<GameManager>();
    }

    private void CheckForMatch()
    {
        var matchedGroup = currentItemsInTray.GroupBy(i => i.ItemType).FirstOrDefault(g => g.Count() >= 3);

        if (matchedGroup != null)
        {
            var itemsToDestroy = matchedGroup.Take(3).ToList();

            for (int i = 0; i < itemsToDestroy.Count; i++)
            {
                var item = itemsToDestroy[i];
                currentItemsInTray.Remove(item);

                bool isLastItem = (i == itemsToDestroy.Count - 1);

                item.View.DOScale(Vector3.zero, 0.15f).OnComplete(() => 
                {
                    Destroy(item.View.gameObject);
                    
                    if (isLastItem) 
                    {
                        CheckWinCondition();
                    }
                });
            }

            ShiftItemsLeft();
        }
        else 
        {
            if (CheckBoardIsEmpty())
            {
                CheckWinCondition();
            }
            else if (currentItemsInTray.Count >= 5) 
            {
                m_gameManager?.GameOver(); 
            }
        }
    }

    private void CheckWinCondition()
    {
        if (CheckBoardIsEmpty())
        {
            m_gameManager.GameWin();
        }
    }

    public void AddItemToTray(Item baseItem)
    {
        NormalItem item = baseItem as NormalItem;
        if (item == null) return;

        if (currentItemsInTray.Count >= 5) return;

        currentItemsInTray.Add(item);
        int targetIndex = currentItemsInTray.Count - 1;

        item.View.SetParent(traySlots[targetIndex]);
        item.View.SetAsLastSibling(); 
        Vector3 newScale = new Vector3(45f, 45f, 1f);

        item.View.DOScale(newScale, 0.2f); 
        
        Vector3 targetLocalPos = new Vector3(0, 0, -1f);
        item.View.DOLocalMove(targetLocalPos, 0.2f).OnComplete(() => 
        {
            CheckForMatch();
        });
    }

    private void ShiftItemsLeft()
    {
        for (int i = 0; i < currentItemsInTray.Count; i++)
        {
            NormalItem item = currentItemsInTray[i];
            
            item.View.SetParent(traySlots[i]);
        
            item.View.DOLocalMove(Vector3.zero, 0.15f);
        }
    }

    public void ClearTray()
    {
        foreach (var item in currentItemsInTray)
        {
            if (item != null && item.View != null)
            {
                item.View.DOKill(); 
                Destroy(item.View.gameObject);
            }
        }
                
        currentItemsInTray.Clear();
    }

    private bool CheckBoardIsEmpty()
    {
        // Quét tìm tất cả các ô lưới trên màn hình
        Cell[] allCells = FindObjectsOfType<Cell>();
        
        foreach (Cell cell in allCells)
        {
            
            if (!cell.IsEmpty) 
            {
                return false; 
            }
        }
        
        return true; 
    }

}
