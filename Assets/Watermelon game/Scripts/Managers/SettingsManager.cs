using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;

public class SettingsManager : MonoBehaviour
{
    [Header("Elements")]
    [SerializeField] private GameObject resetProgressPrompt;
    [SerializeField] private Slider pushMagnitudeSlider;
    [SerializeField] private Toggle sfxToggle;

    [Header(" Actions ")]
    public static Action<float> onPushMagnitudChanged;
    public static Action<bool> onSFXValueChanged;

    [Header(" Data ")]
    private const string lastPushMagnitudeKey = "lastPushMagnitude";
    private const string sfxActiveKey = "sfxActiveKey";
    private bool canSave;

    private void Awake()
    {
        LoadData();
    }
    // Start is called before the first frame update
    IEnumerator Start()
    {
        //Initilize the push magnitude value for the merge push effect
        Initialize();
        yield return new WaitForSeconds(.5f);
        canSave = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void Initialize()
    {
        //onPushMagnitudChanged?.Invoke(pushMagnitudeSlider.value);
        //onSFXValueChanged?.Invoke(sfxToggle.isOn);
        // Ensure default values if no saved data exists
        if (!PlayerPrefs.HasKey(lastPushMagnitudeKey))
            pushMagnitudeSlider.value = 0.5f;  // Default slider value

        if (!PlayerPrefs.HasKey(sfxActiveKey))
            sfxToggle.isOn = true;  // Default toggle value

        // Invoke events AFTER setting correct values
        onPushMagnitudChanged?.Invoke(pushMagnitudeSlider.value);
        onSFXValueChanged?.Invoke(sfxToggle.isOn);
    }

    public void ResetProgressButtonCallBack()
    {
        resetProgressPrompt.SetActive(true);
    }

    public void ResetProgressYes()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene(0);
    }

    public void ResetProgressNo()
    {
        resetProgressPrompt.SetActive(false);
    }

    public void SliderValueChangedCallback()
    {
        onPushMagnitudChanged?.Invoke(pushMagnitudeSlider.value);

        SaveData();
    }

    public void ToggleCallBack( bool sfxActive)
    {
       
        onSFXValueChanged?.Invoke(sfxActive);
     
        SaveData();
    }

    private void LoadData()
    {
        pushMagnitudeSlider.value = PlayerPrefs.GetFloat(lastPushMagnitudeKey);
        sfxToggle.isOn =  PlayerPrefs.GetInt(sfxActiveKey) == 1;
    }

    private void SaveData()
    {
        if (!canSave)
            return;
        PlayerPrefs.SetFloat(lastPushMagnitudeKey, pushMagnitudeSlider.value);
        int sfxValue = sfxToggle.isOn ? 1 : 0;
        PlayerPrefs.SetInt(sfxActiveKey, sfxValue);  
        
    }
}
