using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager GM_Instance;

    public GameObject DialogueBox;

    private void Awake()
    {
        GM_Instance = this;
    }

    public GameObject Create(GameObject obj, Transform par)
    {
        return Instantiate(obj, par);
    }

    public void Destroy(GameObject obj) => Destroy(obj);
}
