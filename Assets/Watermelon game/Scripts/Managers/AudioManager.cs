using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header ( " Elements ")]
    [SerializeField] private AudioSource mergeSource;
    [SerializeField] private AudioSource BGSource;

    // Start is called before the first frame update
    private void Awake()
    {
        MergeManager.onMergeProcessed += MergeProcessedCallBack;
        SettingsManager.onSFXValueChanged += SFXValueChangedCallBack;
    }

    private void OnDestroy()
    {
        MergeManager.onMergeProcessed -= MergeProcessedCallBack;
        SettingsManager.onSFXValueChanged -= SFXValueChangedCallBack;
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void MergeProcessedCallBack(FruitType fruitType , Vector2 mergepos)
    {
        PlayMergeSoung();
    }

    public void PlayMergeSoung()
    {
        mergeSource.pitch = Random.Range (.9f , 1.1f);
        mergeSource.Play();
    }

    private void SFXValueChangedCallBack(bool sfxActive)
    {
        mergeSource.mute = !sfxActive;
        BGSource.mute = !sfxActive;
        //mergeSource.volume = sfxActive ? 1 : 0;   
    }

    private void StartBGAudio()
    {
        BGSource.loop = true;   
        BGSource.Play();
    }

}
