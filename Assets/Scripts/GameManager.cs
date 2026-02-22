using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.IO;
using NativeGalleryNamespace;
using System;


public class GameManager : MonoBehaviour
{
    [Header("Pages")]
    public PageUI[] Pages;
    public GameObject[] PreviewPages;

    [Header("Main Menu Buttons")]
    public Button[] pageButtons;

    [Header("Data Storage")]
    public Data currentData;

    [Header("Notification")]
    public GameObject NotificationPanal;
    public TMP_Text Notification;
    public Button HomeBtn;

    [Header("Page three")]
    public RectTransform pgthree;

    private int currentPageIndex = 0;

    private void Start()
    {
        for (int i = 0; i < pageButtons.Length; i++)
        {
            int index = i; // Capture index for closure
            pageButtons[i].onClick.AddListener(() => OpenPage(index));
        }

        for (int i = 0; i < Pages.Length; i++)
        {
            int index = i;
            if (Pages[i].SaveButton) Pages[i].SaveButton.onClick.AddListener(() => SavePageData(index));
        }

        HomeBtn.onClick.AddListener(() => OpenPage(100));
       // OpenPage(0); // Default to first page
    }

    private void OpenPage(int index)
    {

        NotificationPanal.SetActive(false);
        currentPageIndex = index;
        for (int i = 0; i < Pages.Length; i++)
        {
            Pages[i].Panel.SetActive(i == index);
            
        }
        foreach (var p in PreviewPages)
        {
            p.SetActive(false);
        }
       
    }

    private void SavePageData(int index)
    {
        var page = Pages[index];
        bool allValid = true;

        for (int i = 0; i < page.Inputs.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(page.Inputs[i].text))
            {
                allValid = false;
                break;
            }
        }

        if (!allValid)
        {
            Debug.LogWarning("Please fill all fields.");
            return;
        }
        List<string> datax = new List<string>();
        // Set data (example for page 0)
        if (index == 0 || index ==1 || index == 2)
        {
          // foreach(VariablesP)

            for (int i = 0; i < page.Results.Length; i++)
            {
                datax.Add(page.Inputs[i].text.ToString());
                if(i == 0) page.Results[i].text = "Nu. "+ page.Inputs[i].text;
                else page.Results[i].text = page.Inputs[i].text;
                Debug.Log(page.Inputs[i].text.ToString());
            }
            for (int i = 0; i < page.Results.Length; i++)
            {
               // data.Add(page.Inputs[i].text.ToString());
                page.Results[i].text = datax[i].ToString();
            }
        }
        PreviewPages[index].SetActive(true);
        TakeScreenshot(index);
    }

    private void TakeScreenshot(int three)
    {
        if(three != 2)StartCoroutine(CaptureAndSaveScreenshot());
        else StartCoroutine(CaptureAndSavePanelScreenshot(pgthree));
    }

    public void GenerateRandomNumber(int length)
    {
        if (length <= 0)
        {
            Debug.LogError("Length must be positive.");
            return;
        }

        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        // Ensure first digit is not zero
        sb.Append(UnityEngine.Random.Range(1, 10));

        for (int i = 1; i < length; i++)
        {
            sb.Append(UnityEngine.Random.Range(0, 10));
        }

        string randomNumber = sb.ToString();

        if (length == 7)
        {
            Pages[currentPageIndex].Inputs[1].text = randomNumber;
        }
        else
        {
            if (currentPageIndex == 1) Pages[currentPageIndex].Inputs[2].text = randomNumber;
            else Pages[currentPageIndex].Inputs[1].text = randomNumber;
        }
    }
    public void GenrateTodaysDate(int index)
    {
        if (index == 3)
        {
            Pages[index-1].Inputs[4].text = DateTime.Now.ToString("dddd, dd MMM yyyy");
        }
        else if (index == 2)
        {
            Pages[index-1].Inputs[6].text = DateTime.Now.ToString("dd MMMM yyyy") ;

        }
        else if (index == 1)
        {
            Pages[index - 1].Inputs[5].text = DateTime.Now.ToString("dd MMMM yyyy");

        }
        Debug.Log(DateTime.Now.ToString("dd MMMM yyyy"));
    }
    public void GenrateTodaysTime(int index)
    {
        if (index == 3)
        {
            Pages[index-1].Inputs[5].text = DateTime.Now.ToString("hh:mm:ss tt"); 
        }
        else if (index == 2)
        {
            Pages[index-1].Inputs[7].text = DateTime.Now.ToString("hh:mm:ss tt");

        }
        else if (index == 1)
        {
            Pages[index - 1].Inputs[6].text = DateTime.Now.ToString("hh:mm:ss tt");

        }

    }
    private IEnumerator CaptureAndSaveScreenshot()
    {
        yield return new WaitForEndOfFrame();

        string filename = $"screenshot_{System.DateTime.Now:yyyyMMdd_HHmmss}.png";
        string path = Path.Combine(Application.persistentDataPath, filename);

        Texture2D screenImage = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        screenImage.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        screenImage.Apply();

        byte[] imageBytes = screenImage.EncodeToPNG();
        File.WriteAllBytes(path, imageBytes);

        Destroy(screenImage);

        // Correct way to save to gallery - no return value assignment
        NativeGallery.SaveImageToGallery(
            path,
            "MyAppScreenshots",
            filename,
            (success, savedPath) =>
            {
                string resultMessage = $"Screenshot save {(success ? "successful" : "failed")} at path: {savedPath}";

                // Debug log
                Debug.Log(resultMessage);

                // Notification text (assuming Notification is a Text or TextMeshPro component)
                NotificationPanal.SetActive(true);
                Notification.text = resultMessage;
            }
            
        );
    }





    private IEnumerator CaptureAndSavePanelScreenshot(RectTransform targetRect)
    {
        yield return new WaitForEndOfFrame();

        Vector3[] worldCorners = new Vector3[4];
        targetRect.GetWorldCorners(worldCorners);

        // Convert to screen coordinates
        int x = Mathf.RoundToInt(worldCorners[0].x);
        int y = Mathf.RoundToInt(worldCorners[0].y);
        int width = Mathf.RoundToInt(worldCorners[2].x - worldCorners[0].x);
        int height = Mathf.RoundToInt(worldCorners[2].y - worldCorners[0].y);

        // Flip Y coordinate for ReadPixels
        y = Screen.height - y - height;

        Texture2D screenImage = new Texture2D(width, height, TextureFormat.RGB24, false);
        screenImage.ReadPixels(new Rect(x, y, width, height), 0, 0);
        screenImage.Apply();

        byte[] imageBytes = screenImage.EncodeToPNG();
        string filename = $"panel_screenshot_{System.DateTime.Now:yyyyMMdd_HHmmss}.png";
        string path = Path.Combine(Application.persistentDataPath, filename);
        File.WriteAllBytes(path, imageBytes);

        Destroy(screenImage);

        NativeGallery.SaveImageToGallery(path, "MyAppScreenshots", filename,
            (success, savedPath) =>
            {
                string resultMessage = $"Screenshot save {(success ? "successful" : "failed")} at path: {savedPath}";
                Debug.Log(resultMessage);
                NotificationPanal.SetActive(true);
                Notification.text = resultMessage;
            });
    }
}

    [System.Serializable]
public class Data
{
    List<string> filds = new List<string>();
}
[System.Serializable]
public class PageUI
{
    public GameObject Panel;
    public GameObject PreviewPage;
    public TMP_InputField[] Inputs;
    public TMP_Text[] Results;
    public Button SaveButton;
    public Button JrnlBtn;
    public Button PrnoBtn;
}
