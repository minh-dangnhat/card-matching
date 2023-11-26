using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelShowUp : MonoBehaviour
{
    public Image[] ImagePhoto;
    public Image ImageDescription;
    public Text TextDescription;
    public GameObject Step1, Step2;

    [HideInInspector]
    public bool IsShow = false;

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public void Hide()
    {
        IsShow = false;
        gameObject.SetActive(false);
    }

    public void Show(Item item)
    {
        IsShow = true;
        gameObject.SetActive(true);
        Step1.SetActive(true);
        Step2.SetActive(false);

        foreach(Image img in ImagePhoto)
        {
            img.sprite = item.Photo;
        }

        ImageDescription.gameObject.SetActive(item.PhotoDescription != null);
        ImageDescription.sprite = item.PhotoDescription;

        TextDescription.text = item.Description.Replace("\\n", "\n");
    }

    public void GotoNextStep()
    {
        Step1.SetActive(false);
        Step2.SetActive(true);
    }
}
