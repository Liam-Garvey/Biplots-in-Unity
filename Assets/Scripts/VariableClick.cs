using TMPro;
using UnityEngine;
public class VariableClick : MonoBehaviour
{
    private string patientID;
    private int patientStatus;
    private string[] clinicalData;
    private static GameObject leftDisplay;
    private static GameObject rightDisplay;
    private static GameObject recentDisplay;
    public void GeneticInfo(string id, int status)
    {
        if (patientID != null) { return; }
        patientID = id;
        patientStatus = status;
    }
    public void ClinicalInfo(string[] data)
    {
        clinicalData = data;
    }
    public void OnMouseDown()
    {
        GameObject variableDisplay;
        if (leftDisplay == null) { leftDisplay = GameObject.Find("Variable Display").transform.GetChild(0).gameObject; }
        if (rightDisplay == null) { rightDisplay = GameObject.Find("Variable Display").transform.GetChild(1).gameObject; }
        if (!leftDisplay.activeSelf) { variableDisplay = leftDisplay; recentDisplay = leftDisplay; variableDisplay.SetActive(true); }
        else if (!rightDisplay.activeSelf) { variableDisplay = rightDisplay; recentDisplay = rightDisplay; variableDisplay.SetActive(true); }
        else
        {
            if (recentDisplay == leftDisplay) { variableDisplay = rightDisplay; recentDisplay = rightDisplay; }
            else { variableDisplay = leftDisplay; recentDisplay = leftDisplay; }
        }
        TextMeshProUGUI variableText = variableDisplay.transform.Find("Variable Info").GetComponent<TextMeshProUGUI>();
        variableText.text = GetGeneticData();
        variableText.text += GetClinicalData();
    }
    private string GetGeneticData()
    {
        float xPos = Mathf.Round(transform.position.x * 1000) / 1000;
        float yPos = Mathf.Round(transform.position.y * 1000) / 1000;
        float zPos = Mathf.Round(transform.position.z * 1000) / 1000;
        return patientID + "\n\n" + patientStatus + "\n\n" + xPos + "/" + yPos + "/" + zPos + "\n\n";
    }
    private string GetClinicalData()
    {
        string clinicalText = "";
        clinicalText += clinicalData[0] + "/" + clinicalData[1] + "\n\n";
        clinicalText += clinicalData[2] + "\n\n";
        clinicalText += clinicalData[3] + "\n\n";
        clinicalText += clinicalData[4] + "\n\n";
        clinicalText += clinicalData[5] + "\n\n";
        clinicalText += clinicalData[6] + "\n\n";
        clinicalText += clinicalData[7] + "/" + clinicalData[8];
        return clinicalText;
    }
}