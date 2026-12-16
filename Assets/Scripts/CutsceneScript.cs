using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using System.Collections;
using JetBrains.Annotations;
using UnityEngine.Events;

public class CutsceneTrigger : MonoBehaviour
{

    public Camera cutSceneCamera;
    public Camera playerCamera;
    public int triggerCount = 1;
    public float cutsceneDurationTime = 5f;
    public int currentTriggerCount = 0;
    public GameObject[] objectsToEnableBefore;
    public GameObject[] objectsToDisableBefore;
    public GameObject[] objectsToEnableAfter;
    public GameObject[] objectsToDisableAfter;
    public Animator cutsceneAnimator;
    public UnityEvent onCutsceneStart;
    public UnityEvent onCutsceneEnd;

    private bool isPlayingCutscene = false;


    public FPMovement movement;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            PlayCutscene();
        }
    }
    
    public void PlayCutscene()
    {
        if(isPlayingCutscene == false && currentTriggerCount < triggerCount)
        {
            onCutsceneStart?.Invoke();
            foreach (GameObject obj in objectsToEnableBefore)
            {
                obj.SetActive(true);
            }
            foreach (GameObject obj in objectsToDisableBefore)
            {
                obj.SetActive(false);
            }
            isPlayingCutscene = true;
            currentTriggerCount++;
            SetActiveCamera(cutSceneCamera, playerCamera);
            cutsceneAnimator.SetTrigger("PlayCutscene");
            cutsceneAnimator.SetBool("isPlaying", true);
            StartCoroutine(CutsceneDuration());
        }
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public IEnumerator CutsceneDuration()
    {
        movement.enabled = false;
        yield return new WaitForSeconds(cutsceneDurationTime);
        EndCutscene();
    }

    public void EndCutscene()
    {
        onCutsceneEnd?.Invoke();
        movement.enabled = true;
        SetActiveCamera(playerCamera, cutSceneCamera);
        isPlayingCutscene = false;
        cutsceneAnimator.SetBool("isPlaying", false);

        foreach (GameObject obj in objectsToEnableAfter)
        {
            obj.SetActive(true);
        }
        foreach (GameObject obj in objectsToDisableAfter)
        {
            obj.SetActive(false);
        }
    }

    private void SetActiveCamera(Camera enableCam, Camera disableCam)
    {
        if (disableCam != null)
        {
            disableCam.enabled = false;
            var oldListener = disableCam.GetComponent<AudioListener>();
            if (oldListener != null) oldListener.enabled = false;
        }

        if (enableCam != null)
        {
            enableCam.enabled = true;
            var newListener = enableCam.GetComponent<AudioListener>();
            if (newListener != null) newListener.enabled = true;
        }
    }
}
