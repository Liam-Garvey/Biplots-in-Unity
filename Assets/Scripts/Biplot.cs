using TMPro;
using UnityEngine;
public class Biplot : MonoBehaviour
{
    [SerializeField] GameObject variable;
    [SerializeField] GameObject featureLine;
    [SerializeField] GameObject featureHead;
    [SerializeField] string pcaName;
    private PCA pcaData;
    private int scale = 16;
    void Start()
    {
        pcaData = GameObject.Find(pcaName).GetComponent<LoadData>().pcaData;
        CreatePlots();
    }
    private void CreatePlots()
    {
        ScorePlot();
        LoadingsPlot();
    }
    private void ScorePlot()
    {
        //int xPos = 0, yPos = 0, zPos = 0;
        double[][] variables = pcaData.finalData;
        for (int i = 0; i < variables.Length; ++i)
        {
            float xCoord = (float) variables[i][0] * scale/2 + transform.position.x;
            float yCoord = (float) variables[i][1] * scale/2 + transform.position.y;
            float zCoord = (float)variables[i][2] * scale/2 + transform.position.z;
            Vector3 coordPos = new Vector3(xCoord, yCoord, zCoord);
            CreateVariable(coordPos, i);
            //if (variables[i][0] > 0) { ++xPos; }
            //if (variables[i][1] > 0) { ++yPos; }
            //if (variables[i][2] > 0) { ++zPos; }
        }
        //Debug.Log(xPos + " || " + yPos + " || " + zPos);
        //Debug.Log((variables.Length - xPos) + " | " + (variables.Length - yPos) + " | " + (variables.Length - zPos));
    }
    private void LoadingsPlot()
    {
        double[][] features = pcaData.GetEigenvectors();
        for (int i = 0; i < features.Length; ++i)
        {
            float xCoord = (float)features[i][0] * scale*3 + transform.position.x;
            float yCoord = (float)features[i][1] * scale*3 + transform.position.y;
            float zCoord = (float)features[i][2] * scale*3 + transform.position.z;
            Vector3 coordPos = new Vector3(xCoord, yCoord, zCoord);
            string geneName = pcaData.geneList[i];
            CreateFeature(coordPos, transform.position, geneName);
        }
    }
    private void CreateVariable(Vector3 coordPos, int indexPos)
    {
        GameObject circleObject = Instantiate(variable, coordPos, Quaternion.identity, transform);
        circleObject.GetComponent<VariableClick>().GeneticInfo(pcaData.patientIDList[indexPos], pcaData.patientStatusList[indexPos]);
        circleObject.GetComponent<VariableClick>().ClinicalInfo(pcaData.clinicalData[indexPos]);
        circleObject.GetComponent<MeshRenderer>().material.color = GetColor(pcaData.patientIDList[indexPos]);
        if (circleObject.GetComponent<MeshRenderer>().material.color == Color.black)
        {
            circleObject.transform.localScale = circleObject.transform.localScale * 2;
        }
    }
    private void CreateFeature(Vector3 endPos, Vector3 originPos, string geneName)
    {
        Vector3 midPos = (endPos + originPos)/2;
        GameObject arrowLine = Instantiate(featureLine, midPos, Quaternion.LookRotation(endPos - originPos), transform);
        var tempScale = arrowLine.GetComponentInChildren<CapsuleCollider>().transform.localScale;
        tempScale.y = Vector3.Distance(originPos, endPos)/2;
        arrowLine.GetComponentInChildren<CapsuleCollider>().transform.localScale = tempScale;
        GameObject arrowHead = Instantiate(featureHead, endPos, Quaternion.identity, transform);
        arrowHead.GetComponentInChildren<TextMeshProUGUI>().text = geneName;
    }
    private Color GetColor(string id)
    {
        if (id.Contains("GSM")) { return Color.darkRed; }
        else if (id.Contains("aml")) { return Color.purple; }
        else if (id.Contains("TARGET")) { return Color.green; }
        else if (id.Contains("TCGA")) { return Color.yellow; }
        return Color.black;
    }
}