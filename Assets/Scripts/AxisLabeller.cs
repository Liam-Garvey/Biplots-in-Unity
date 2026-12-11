using TMPro;
using UnityEngine;
public class AxisLabeller : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI labelText;
    [SerializeField] private char axisPos;
    void Start()
    {
        LabelAxis();
    }
    private void LabelAxis()
    {
        float size;
        if (axisPos != 'X') { size = GetComponent<RectTransform>().rect.height; }
        else { size = GetComponent<RectTransform>().rect.width; }
        size = size / 2;
        float xPos = transform.position.x;
        float yPos = transform.position.y;
        float zPos = transform.position.z;
        for (float i = -size; i <= size; i = i + 10)
        {
            Vector3 pos = new Vector3(xPos, yPos, i + zPos);
            if (axisPos == 'X') { pos = new Vector3(xPos + i, yPos, zPos); }
            else if (axisPos == 'Y') { pos = new Vector3(xPos, i + yPos, zPos); }
            TextMeshProUGUI tempText = Instantiate(labelText, transform);
            tempText.transform.position = pos;
            tempText.text = i.ToString();
        }
    }
}