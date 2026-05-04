using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KnifeUI : MonoBehaviour
{
    public GameObject knifeIconPrefab;
    public Transform holder;

    private List<GameObject> knifeIcon = new();

    public void SetUp(int totalKnifes)
    {
        foreach (var icon in knifeIcon)
            Destroy(icon);

        knifeIcon.Clear();

        for (int i = 0; i < totalKnifes; i++)
        {
            GameObject icon = Instantiate(knifeIconPrefab, holder);
            icon.SetActive(true);
            knifeIcon.Add(icon);

        }
    }

    public void UseKnife(int usedKnife)
    {
        if (usedKnife <= knifeIcon.Count)
        {
            knifeIcon[usedKnife - 1].GetComponent<Image>().color = new Color(1f,1f, 1f, 0.3f);
        }
    }
}
