using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
public class LoadData : MonoBehaviour
{
    [SerializeField] string genePath;
    [SerializeField] string clinicalPath;
    public PCA pcaData { get; private set; }
    private static List<string> isLoaded = new List<string>();
    private void Awake()
    {
        if (!isLoaded.Contains(genePath)) { isLoaded.Add(genePath); }
        else { Destroy(gameObject); return; }
        DontDestroyOnLoad(this);
        genePath += ".csv";
        clinicalPath += ".csv";
        pcaData = new PCA(genePath, clinicalPath);
    }
    void Start()
    {
        //DisplayVariableStatistics();
        //DisplayFeatureStatistics();
        //DisplayVariance();
    }
    public void ReloadPCA()
    {
        pcaData = new PCA(genePath, clinicalPath);
    }
    private void DisplayVariableStatistics()
    {
        int rows = pcaData.patientIDList.Length;
        for (int axis = 0; axis < 3; axis++)
        {
            Debug.Log(axis);
            double meansSum = 0, varSum = 0, maxVal = -100, minVal = 100;
            for (int i = 0; i < rows; ++i)
            {
                double val = pcaData.finalData[i][axis];
                if (val < minVal) { minVal = val; }
                else if (val > maxVal) { maxVal = val; }
            }
            double range = maxVal - minVal;
            Debug.Log("Maximum Value: " + maxVal);
            Debug.Log("Minimum Value: " + minVal);
            Debug.Log("Range: " + range);
            for (int i = 0; i < rows; ++i) { meansSum += Math.Abs(pcaData.finalData[i][axis]); }
            double mean = meansSum / rows; Debug.Log("Mean: " + mean);
            for (int i = 0;i < rows; ++i) { varSum += Math.Pow(Math.Abs(pcaData.finalData[i][axis]) - mean, 2); }
            double var = varSum / rows; Debug.Log("Variance: " + var);
            double stdev = Math.Sqrt(var); Debug.Log("Standard Deviation: " + stdev);
            string filePath = "Assets/Data/" + "variablePCAData" + ".csv";
            File.AppendAllText(filePath, maxVal + "," + minVal + "," + range + ",");
            File.AppendAllText(filePath, mean + "," + var + "," + stdev + Environment.NewLine);
        }
    }
    private void DisplayFeatureStatistics()
    {
        int xPos = 0, yPos = 0, zPos = 0;
        string filePath = "Assets/Data/" + "clinicalPCAData" + ".csv";
        for (int i = 0; i < pcaData.geneList.Length; ++i)
        {
            Debug.Log(pcaData.geneList[i]);
            double[] pcaValues = { pcaData.GetEigenvectors()[i][0], pcaData.GetEigenvectors()[i][1], pcaData.GetEigenvectors()[i][2] };
            double unscaledX = Math.Round(pcaValues[0] * 1000) / 1000;
            double unscaledY = Math.Round(pcaValues[1] * 1000) / 1000;
            double unscaledZ = Math.Round(pcaValues[2] * 1000) / 1000;
            double scaledX = Math.Round(pcaValues[0] * 48 * 1000) / 1000;
            double scaledY = Math.Round(pcaValues[1] * 48 * 1000) / 1000;
            double scaledZ = Math.Round(pcaValues[2] * 48 * 1000) / 1000;
            Debug.Log("X: " + unscaledX + " Y: " + unscaledY + " Z: " + unscaledZ);
            Debug.Log("X: " + pcaData.GetEigenvectors()[i][0] + " Y: " + pcaData.GetEigenvectors()[i][1] + " Z: " + pcaData.GetEigenvectors()[i][2]);
            Debug.Log("X: " + scaledX + " Y: " + scaledY + " Z: " + scaledZ);
            Debug.Log("X: " + pcaData.GetEigenvectors()[i][0]*48 + " Y: " + pcaData.GetEigenvectors()[i][1]*48 + " Z: " + pcaData.GetEigenvectors()[i][2]*48);
            File.AppendAllText(filePath, pcaData.geneList[i] + ",");
            File.AppendAllText(filePath, scaledX + " | " + unscaledX + ",");
            File.AppendAllText(filePath, scaledY + " | " + unscaledY + ",");
            File.AppendAllText(filePath, scaledZ + " | " + unscaledZ + Environment.NewLine);
            if (unscaledX > 0) { ++xPos; }
            if (unscaledY > 0) { ++yPos; }
            if (unscaledZ > 0) { ++zPos; }
        }
        Debug.Log(xPos + " || " + yPos + " || " + zPos);
    }
    private void DisplayVariance()
    {
        double sum = 0, combined = 0;
        foreach (double value in pcaData.GetEigenvalues()) { sum += value; }
        for (int i = 0; i < pcaData.GetEigenvalues().Count(); ++i)
        {
            double eigen = pcaData.GetEigenvalues()[i];
            Debug.Log("Variance: " + eigen/sum * 100);
            combined += eigen;
            Debug.Log("Components: " + (i+1) + " | Sum: " + combined / sum * 100);
        }
    }
}