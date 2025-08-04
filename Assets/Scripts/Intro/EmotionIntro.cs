using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class EmotionIntro : MonoBehaviour
{
    [SerializeField] protected List<ImgIntro> imgIntroList = new List<ImgIntro>();
    [SerializeField] protected int curImgIntro = 0;
    public Action OnImgIntroNext;
    public Action OnImgIntroDone;
    private void Awake()
    {
        curImgIntro = 0;
        foreach (var img in imgIntroList)
        {
            img.Init();
        }
    }
    private void OnEnable()
    {
        OnImgIntroNext += DisplayImgIntro;
    }
    private void OnDisable() {
        OnImgIntroNext -= DisplayImgIntro;
    }
    private async void Start() {
        await UniTask.Delay(3000);
        DisplayImgIntro();
    }
    protected async virtual void DisplayImgIntro()
    {
        if (curImgIntro >= imgIntroList.Count) return;

        imgIntroList[curImgIntro].GetEffect();
        curImgIntro++;
        if (curImgIntro == imgIntroList.Count)
        {
            await UniTask.Delay(2000);
            OnImgIntroDone?.Invoke();
        }
    }
}
