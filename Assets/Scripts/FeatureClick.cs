using TMPro;
using UnityEngine;
public class FeatureClick : MonoBehaviour
{
    private static GameObject featureDisplay;
    private static TextMeshProUGUI featureTitle;
    private static TextMeshProUGUI featureText;
    public void OnMouseDown()
    {
        if (featureDisplay == null) { featureDisplay = GameObject.Find("Feature Display").transform.GetChild(0).gameObject; }
        featureDisplay.SetActive(true);
        if (featureTitle == null) { featureTitle = featureDisplay.transform.Find("Feature Title").GetComponent<TextMeshProUGUI>(); }
        featureTitle.text = transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>().text;
        if (featureText == null) { featureText = featureDisplay.transform.Find("Feature Info").GetComponent<TextMeshProUGUI>(); }
        float xPos = Mathf.Round(transform.position.x * 1000) / 1000;
        float yPos = Mathf.Round(transform.position.y * 1000) / 1000;
        float zPos = Mathf.Round((transform.position.z - 40) * 1000) / 1000;
        featureText.text = xPos + "\n\n" + yPos + "\n\n" + zPos;
    }
}