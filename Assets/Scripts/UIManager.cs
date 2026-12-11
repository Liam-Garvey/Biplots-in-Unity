using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject navMenu;
    [SerializeField] private TextMeshProUGUI navText;
    [SerializeField] private GameObject helpMenu;
    [SerializeField] private TextMeshProUGUI helpText;
    [SerializeField] private GameObject helpOptions;
    [SerializeField] private TextMeshProUGUI helpTitle;
    [SerializeField] private TextMeshProUGUI helpDisplay;
    [SerializeField] private GameObject featureMenu;
    [SerializeField] private GameObject variableLeft;
    [SerializeField] private GameObject variableRight;
    [SerializeField] private GameObject addButton;
    [SerializeField] private GameObject patientMenu;
    private static bool isLoaded = false;
    private Vector3 camPos = Vector3.zero;
    void Start()
    {
        if (!isLoaded) { isLoaded = true; }
        else { Destroy(gameObject); }
        DontDestroyOnLoad(this);
    }
    public void ReturnToMain()
    {
        HideAddButton();
        SceneManager.LoadSceneAsync(0, LoadSceneMode.Single);
    }
    public void LoadHovonData()
    {
        ChangeMenu(1);
    }
    public void LoadOHSUData()
    {
        ChangeMenu(2);
    }
    public void LoadTargetData()
    {
        ChangeMenu(3);
    }
    public void LoadTCGAData()
    {
        ChangeMenu(4);
    }
    public void LoadCombinedData()
    {
        ChangeMenu(5);
    }
    private void ChangeMenu(int sceneNo)
    {
        if (helpMenu.activeSelf) { helpText.text = "Show Help Menu"; helpMenu.SetActive(false); }
        ShowAddButton();
        ToggleNavMenu();
        SceneManager.LoadSceneAsync(sceneNo, LoadSceneMode.Single);
    }
    public void ToggleNavMenu() {
        if (navMenu.activeSelf) { navText.text = "Show Navigation Menu"; navMenu.SetActive(false); }
        else { navText.text = "Hide Navigation Menu"; navMenu.SetActive(true); }
    }
    public void ToggleHelpMenu()
    {
        if (helpMenu.activeSelf) { helpText.text = "Show Help Menu"; helpMenu.SetActive(false); }
        else { helpText.text = "Hide Help Menu"; helpMenu.SetActive(true); }
    }
    public void ToggleFeatureMenu()
    {
        featureMenu.SetActive(false);
    }
    public void ToggleVariableLeft()
    {
        variableLeft.SetActive(false);
    }
    public void ToggleVariableRight()
    {
        variableRight.SetActive(false);
    }
    public void ChangeCamMode()
    {
        Camera cam = Camera.main;
        if (cam.orthographic) { cam.orthographic = false; }
        else { cam.orthographic = true; cam.transform.position = camPos; cam.transform.rotation = Quaternion.identity; }
    }
    public void ShowVariables()
    {
        ToggleHelpOptions("Variables");
        helpDisplay.text = "The variables of the graph are represented by grey spheres. Each sphere represents an individual patient, " +
            "with their position on the graph representing how much they correspond to the different principal components. " +
            "Variables can be added to the data, either manually, or a dataset file can be used be used to combined with the existing dataset.";
    }
    public void ShowFeatures()
    {
        ToggleHelpOptions("Features");
        helpDisplay.text = "The features are represented by red vectors, with a red sphere at the end. " +
            "Each one represents a gene and its position on the graph represents it's contribution to the principal components.";
    }
    public void ShowBiplotReading()
    {
        ToggleHelpOptions("Biplot Reading");
        helpDisplay.text = "The Biplot is represented ion three dimensions, with the x dimension representing PC1, " +
            "the y dimension representing PC2 and the z dimension representing PC3. " +
            "Position along a positive half of an axis represents positive correlation with its corresponding principal component, and vice versa for the negative half.";
    }
    public void ShowBiplotSelection()
    {
        ToggleHelpOptions("Biplot Selection");
        helpDisplay.text = "Both the features and variables displayed on the biplot can be selected by the user. " +
            "Selecting features will display the gene name and its contribution to the principal components. " +
            "Selecting a variable will display the patients name and status, and the principal components influence on them. Up to two variables can be selected to more directly compare them.";
    }
    public void ShowCameraMode()
    {
        ToggleHelpOptions("Biplot Selection");
        helpDisplay.text = "Pressing the change camera mode will change the camera between perspective and orthographic. " +
            "The program starts in orthographic, which will give you a general view of the data. " +
            "Switching to perspective mode will allow you to use navigation to further inspect the data. Switching to orthographic mode will reset the camera position.";
    }
    public void ShowMovement()
    {
        ToggleHelpOptions("Movement Controls");
        helpDisplay.text = "Navigation in the X and Y dimensions is controled by the WASD keys. " +
            "Navigation in the Z dimension is controlled by the E key (forward) and the Q key (backward). " +
            "Camera field of view can be changed by the mouse scroll wheel. The camera will rotate towards the mouse position when the right mouse button is held down.";
    }
    public void MenuReturn()
    {
        ToggleHelpOptions("Help");
    }
    public void ShowPatientMenu()
    {
        HideMenus();
        patientMenu.SetActive(true);
    }
    private void ToggleHelpOptions(string name)
    {
        helpOptions.SetActive(!helpOptions.activeSelf);
        helpDisplay.transform.parent.gameObject.SetActive(!helpDisplay.transform.parent.gameObject.activeSelf);
        helpTitle.text = name;
    }
    private void ShowAddButton()
    {
        addButton.SetActive(true);
    }
    private void HideAddButton()
    {
        addButton.SetActive(false);
    }
    private void HideMenus()
    {
        helpMenu.SetActive(false);
        navMenu.SetActive(false);
        featureMenu.SetActive(false);
        variableLeft.SetActive(false);
        variableRight.SetActive(false);
    }
}