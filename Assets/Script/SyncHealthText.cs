using UnityEngine;
using TMPro;

public class SyncHealthText : MonoBehaviour
{
    private TextMeshProUGUI textMesh;
    void Start() { textMesh = GetComponentInChildren<TextMeshProUGUI>(); }
    void Update()
    {
        if (GameManager.instance != null)
            textMesh.text = "HP: " + GameManager.instance.playerHP;
    }
}