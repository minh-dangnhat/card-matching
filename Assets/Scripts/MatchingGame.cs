using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Random = UnityEngine.Random;

public class MatchingGame : MonoBehaviour
{
    enum GameStatus {
        WaitEnoughRevealedCards,
        ProcessingRevealedCards,
        WaitForCloseAllCards
    }

    public GameData Data;
    public PanelShowUp PanelSU;

    [HideInInspector]
    public List<Cell> Cells;

    GameStatus status;

    List<Cell> BeginRevealedCells, EndRevealedCells;

    private void Start()
    {
        Cells = new List<Cell>(GetComponentsInChildren<Cell>());

        int[] ids = new int[Cells.Count];

        for(int id = 0; id < Data.Items.Count; id++)
        {
            ids[id] = id;
            ids[id + Data.Items.Count] = id;
        }
        Array.Sort(ids, new CellRandomComparer());


        int i = 0;
        foreach(Cell c in Cells)
        {
            int id = ids[i];
            CellData data = new CellData()
            {
                ID = (i + 1).ToString(),
                Photo = Data.Items[id].Photo,
                Value = id
            };
            c.SetData(data);
            c.OnBeginFlip.AddListener(OnCellBeginFlip);
            c.OnEndFlip.AddListener(OnCellEndFlip);
            c.OnHide.AddListener(OnCellHide);
            i++;
        }

        BeginRevealedCells = new List<Cell>();
        EndRevealedCells = new List<Cell>();
    }

    void OnCellHide(Cell cell)
    {
        if(!PanelSU.IsShow)
            PanelSU.Show(Data.Items[cell.Data.Value]);
    }

    void OnCellBeginFlip(Cell cell)
    {
        if (cell.IsRevealed)
        {
            BeginRevealedCells.Add(cell);
        }
        else
        {
            BeginRevealedCells.Remove(cell);
        }
    }


    void OnCellEndFlip(Cell cell)
    {
        if (cell.IsRevealed)
        {
            BeginRevealedCells.Remove(cell);
            EndRevealedCells.Add(cell);
        }
        else
        {
            EndRevealedCells.Remove(cell);
        }
    }

    void setStatus(GameStatus _status)
    {
        status = _status;

        if (status == GameStatus.WaitEnoughRevealedCards)
        {
            setEnableAllCells(true);
        }

        if (status == GameStatus.ProcessingRevealedCards)
        {
            setEnableAllCells(false);
            processRevealed();
        }

        if (status == GameStatus.WaitForCloseAllCards)
        {
            foreach (Cell c in EndRevealedCells)
            {
                if (c.IsRevealed)
                    c.Flip();
            }
        }
    }

    private void Update()
    {
        if(status == GameStatus.WaitEnoughRevealedCards)
        {
            if(BeginRevealedCells.Count == 2)
            {
                setEnableAllCells(false);
            }

            if(EndRevealedCells.Count == 2)
            {
                setStatus(GameStatus.ProcessingRevealedCards);
            }
        }

        if(status == GameStatus.ProcessingRevealedCards)
        {
            
        }

        if(status == GameStatus.WaitForCloseAllCards)
        {
            if (EndRevealedCells.Count == 0)
                setStatus(GameStatus.WaitEnoughRevealedCards);
        }
    }

    void setEnableAllCells(bool enable)
    {
        foreach (Cell c in Cells)
        {
            c.IsEnabled = enable;
        }
    }

    void processRevealed()
    {
        if(EndRevealedCells[0].Data.Value == EndRevealedCells[1].Data.Value)
        {
            foreach (Cell c in EndRevealedCells)
            {
                c.Hide();
            }

            EndRevealedCells.Clear();
            BeginRevealedCells.Clear();
        }

        setStatus(GameStatus.WaitForCloseAllCards);
    }
}

class CellRandomComparer : IComparer<int>
{
    public int Compare(int x, int y)
    {
        return Random.Range(-1, 2);
    }
}
