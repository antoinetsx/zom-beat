using UnityEngine;
using TMPro;

public class SyncHealthText : MonoBehaviour
{
    private TextMeshProUGUI textMesh;
    void Start() { textMesh = GetComponent<TextMeshProUGUI>(); }
    void Update()
    {
        if (GameManager.instance != null && textMesh != null)
            textMesh.text = "HP: " + GameManager.instance.playerHP;
    }
}