using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using DG.Tweening;

public class CellData
{
    public int Value;
    public string ID;
    public Sprite Photo;
}

public class Cell : MonoBehaviour
{
    public GameObject Back, Front;
    public Image ImagePhoto;
    public Text TextNumber;
    public Button ButtonFlip;

    public UnityEvent<Cell> OnBeginFlip, OnEndFlip, OnHide;

    public CellData Data;

    [HideInInspector]
    public bool IsEnabled = true, IsHide = false;
    bool isFlipping = false;

    [HideInInspector]
    public bool IsRevealed = false;

    private void Awake()
    {
        OnBeginFlip = new UnityEvent<Cell>();
        OnEndFlip = new UnityEvent<Cell>();
        OnHide = new UnityEvent<Cell>();
    }

    void Start()
    {
        ButtonFlip.onClick.AddListener(() => {
            if(IsEnabled  && !IsHide && !isFlipping)
                Flip();
        });
    }

    public void Flip()
    {
        IsRevealed = !IsRevealed;
        doFlip();
    }

    public void Flip(bool reveal)
    {
        IsRevealed = reveal;
        doFlip();
        Debug.Log(ToString());
    }

    void doFlip()
    {
        isFlipping = true;

        Sequence seq = DOTween.Sequence();
        OnBeginFlip.Invoke(this);
        seq.Append(transform.DOScale(new Vector3(1.2f, 1.2f, 1.2f), 0.4f));
        seq.AppendCallback(() =>
        {
            Back.gameObject.SetActive(!IsRevealed);
            Front.gameObject.SetActive(IsRevealed);
        });
        seq.Append(transform.DOScale(new Vector3(1, 1, 1), 0.4f));
        seq.AppendCallback(() => {
            isFlipping = false;
            OnEndFlip.Invoke(this);
        });
    }

    public void SetData(CellData data)
    {
        Data = data;
        ImagePhoto.sprite = Data.Photo;
        TextNumber.text = Data.ID;
    }

    public void Hide()
    {
        IsHide = true;
        Sequence seq = DOTween.Sequence();
        seq.Append(transform.DOScale(Vector3.zero, 0.5f));
        seq.AppendCallback(() =>
        {
            OnHide.Invoke(this);
        });
    }

    public override string ToString()
    {
        return string.Format("{0} {1} {2}", Data.ID, Data.Value, IsRevealed);
    }
}
