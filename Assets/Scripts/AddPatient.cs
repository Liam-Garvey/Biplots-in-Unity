using System;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
public class AddPatient : MonoBehaviour
{
    private TextMeshProUGUI inputField;
    private GameObject geneticDisplay;
    private GameObject clinicalDisplay;
    private GameObject patientDisplay;
    private string[] geneticNames;
    private string[] clinicalNames;
    private string[] pcaNames;
    string geneticData;
    string clinicalData;
    void Start()
    {
        UnityEngine.InputSystem.Keyboard.current.onTextInput += AddText;
        geneticDisplay = transform.GetChild(0).gameObject;
        clinicalDisplay = transform.GetChild(1).gameObject;
        patientDisplay = transform.GetChild(2).gameObject;
        geneticNames = new string[] { "Hovon_tworisks_LSC17_LSC17_Emulated", "OHSU_tworisks_LSC17_LSC17_Emulated",
            "Target_tworisks_LSC17_LSC17_Emulated", "TCGA_tworisks_LSC17_LSC17_Emulated", "Combined_tworisks_LSC17_LSC17_Emulated"};
        clinicalNames = new string[] { "Hovon_Clinical", "OHSU_Clinical", "Target_Clinical", "TCGA_Clinical", "Combined_Clinical" };
        pcaNames = new string[] { "HovonPCA", "OHSUPCA", "TargetPCA", "TCGAPCA", "CombinedPCA" };
    }
    public void SelectField()
    {
        var buttonClicked = EventSystem.current.currentSelectedGameObject;
        inputField = buttonClicked.GetComponentInChildren<TextMeshProUGUI>();
    }
    private void ResetField(int pos)
    {
        inputField = null;
        foreach (Transform column in transform.GetChild(pos).GetChild(0))
        {
            foreach (Transform field in column)
            {
                field.GetChild(1).GetComponentInChildren<TextMeshProUGUI>().text = "";
            }
        }
    }
    private string GatherData(int pos)
    {
        string tempData = "";
        foreach (Transform column in transform.GetChild(pos).GetChild(0))
        {
            foreach (Transform field in column)
            {
                string tempField = field.GetChild(1).GetComponentInChildren<TextMeshProUGUI>().text;
                if (tempField == "") { tempField = "0"; }
                tempData += tempField + ',';
            }
        }
        tempData = tempData[0..(tempData.Length-1)];
        return tempData;
    }
    public void ConfirmGeneticData()
    {
        geneticData = GatherData(0);
        ResetField(0);
        ChangeDataDisplay();
    }
    public void ConfirmClinicalData()
    {
        clinicalData = GatherData(1);
        ResetField(1);
        string[] tempClinicalData = clinicalData.Split(',');
        clinicalData = "New_" + tempClinicalData[0]; //removes patient status from clinical data
        for (int i = 2; i < tempClinicalData.Length; ++i)
        {
            clinicalData += ',' + tempClinicalData[i];
        }
        geneticData = "New_" + tempClinicalData[0] + ',' + tempClinicalData[1]  + ',' + geneticData; //adds the patient status and id to the geneticData to fit with the databases
        int pos = SceneManager.GetActiveScene().buildIndex - 1;
        if (pos == 0 || pos == 3)
        {
            string[] tempGeneticData = geneticData.Split(",");
            geneticData = tempGeneticData[0];
            for (int i = 1; i < tempGeneticData.Length; ++i)
            {
                if (i == 13) { continue; } //remove SMIM24 input from datasets that lack it
                geneticData += ',' + tempGeneticData[i];
            }
        }
        AppendData(geneticNames[pos], geneticData); //add the new patient to the dataset files
        AppendData(clinicalNames[pos], clinicalData);
        GameObject.Find(pcaNames[pos]).GetComponent<LoadData>().ReloadPCA(); //recalculate the PCA with the new data
        SceneManager.LoadSceneAsync(pos+1, LoadSceneMode.Single); //reloads the scene and biplot
        clinicalData = "";
        CancelClinicalData();
    }
    public void CancelGeneticData()
    {
        ResetField(0);
        gameObject.SetActive(false);
    }
    public void CancelClinicalData()
    {
        ResetField(1);
        ChangeDataDisplay();
        geneticData = "";
        gameObject.SetActive(false);
    }
    public void CancelFileMenu()
    {
        inputField = null;
        patientDisplay.transform.GetChild(1).GetChild(1).GetComponentInChildren<TextMeshProUGUI>().text = "";
        patientDisplay.transform.GetChild(2).GetChild(1).GetComponentInChildren<TextMeshProUGUI>().text = "";
        patientDisplay.SetActive(false);
        geneticDisplay.SetActive(true);
        gameObject.SetActive(false);
    }
    public void GeneticFileMenu()
    {
        geneticDisplay.SetActive(false);
        ResetField(0);
        patientDisplay.SetActive(true);
    }
    public void ClinicalFileMenu()
    {
        clinicalDisplay.SetActive(false);
        ResetField(1);
        geneticData = "";
        patientDisplay.SetActive(true);
    }
    public void AddPatientFile()
    {
        int number, pos = SceneManager.GetActiveScene().buildIndex - 1;
        string geneticPath = "Assets/Data/" + patientDisplay.transform.GetChild(1).GetChild(1).GetComponentInChildren<TextMeshProUGUI>().text + ".csv";
        string clinicalPath = "Assets/Data/" + patientDisplay.transform.GetChild(2).GetChild(1).GetComponentInChildren<TextMeshProUGUI>().text + ".csv";
        StreamReader geneticFile= new StreamReader(geneticPath);
        string line = geneticFile.ReadLine(); //trim the header
        string filePath = "Assets/Data/" + geneticNames[pos] + ".csv";
        if (Int32.TryParse(line[0].ToString(), out number)) { AppendData(filePath, line); }
        while (!geneticFile.EndOfStream)
        {
            line = geneticFile.ReadLine();
            AppendData(filePath, line);
        } geneticFile.Close();
        StreamReader clinicalFile = new StreamReader(clinicalPath);
        line = clinicalFile.ReadLine();
        filePath = "Assets/Data/" + clinicalNames[pos] + ".csv";
        if (Int32.TryParse(line[0].ToString(), out number)) { AppendData(filePath, line); }
        while (!clinicalFile.EndOfStream)
        {
            AppendData(filePath, clinicalFile.ReadLine());
        } clinicalFile.Close();
        GameObject.Find(pcaNames[pos]).GetComponent<LoadData>().ReloadPCA();
        SceneManager.LoadSceneAsync(pos + 1, LoadSceneMode.Single);
        CancelFileMenu();
    }
    private void AppendData(string filePath, string data)
    {
        //string filePath = "Assets/Data/" + fileName + ".csv";
        File.AppendAllText(filePath, data + Environment.NewLine);
    }
    private void ChangeDataDisplay()
    {
        geneticDisplay.SetActive(!geneticDisplay.activeSelf);
        clinicalDisplay.SetActive(!clinicalDisplay.activeSelf);
    }
    private void AddText(char c)
    {
        if (Convert.ToInt16(c) == 8)
        {
            if (inputField.text.Length > 0) { inputField.text =  inputField.text.Substring(0, inputField.text.Length - 1); }
            return;
        }
        if (inputField != null) { inputField.text += c; }
    }
}