
// -----------------------------------------------------------------------------
// File: CutSceneTransitions
// Author: Szymon N
// Contributors:
// Created: [31/07/2025]
// Description: Manages cutscene timing and images 
// 
// Unity Version: [6000.0.50f1]
// Project: [Lost Realms]
// 
// Date last modified: [29/07/2025]
// Last modified by: Szymon N
//
// -----------------------------------------------------------------------------
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CutSceneTransitions : MonoBehaviour
{
    public enum CutscenePageID
    {
        Page1,
        Page2,
        Page3,
        Page4,
        Page5,
        Page6,
        Page7,
        Page8,
        Page9,
        Page10,
        Page11,
        Page12,
        Page13,
        Page14,
        Page15,
        Page16,
        Page17,
        Page18,
        Page19,
        Page20,
    }

    [System.Serializable]
    public class CutscenePage
    {
        public CutscenePageID pageID;
        public AudioClip audioClip;
        public float duration = 3f;
        public GameObject pageImage;
        public bool usesTransition;
    }

    [Header("Cutscene Settings")]
    public List<CutscenePage> pages = new List<CutscenePage>();
    public Animator fadeAnimator;
    public AudioSource audioSource;

    private void Start()
    {
        StartCoroutine(PlayCutscene());
    }

    private IEnumerator PlayCutscene()
    {

        foreach (var p in pages)
        {
            if (p.pageImage != null)
                p.pageImage.SetActive(false);
        }


        for (int i = 0; i < pages.Count; i++)
        {
            var page = pages[i];

            if (i > 0)
            {
                fadeAnimator.SetTrigger("FadeOut");
                yield return new WaitForSeconds(0.5f);
            }
            foreach (var p in pages)
            {
                if (p.pageImage != null)
                    p.pageImage.SetActive(p == page);
            }

            if (page.audioClip != null)
            {
                audioSource.clip = page.audioClip;
                audioSource.Play();
            }

            fadeAnimator.SetTrigger("FadeIn");
            yield return new WaitForSeconds(0.5f);

            yield return new WaitForSeconds(page.duration);
        }

        fadeAnimator.SetTrigger("FadeOut");
        yield return new WaitForSeconds(0.5f);

        foreach (var p in pages)
        {
            if (p.pageImage != null)
                p.pageImage.SetActive(false);
        }

        OnCutsceneEnd();
    }

    protected virtual void OnCutsceneEnd()
    {
        Debug.Log("cutscene finished");
    }
}
