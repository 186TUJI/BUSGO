using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BusGo.Runtime
{
    public sealed class BusGoOriginalFlowSmokeRunner : MonoBehaviour
    {
        private const float TimeoutSeconds = 35f;
        private const float StepIntervalSeconds = 0.25f;

        private BusGoOriginalFlowController controller;
        private bool issuedStart;
        private bool finished;
        private bool observedParking;
        private bool observedQueueChange;
        private bool observedExit;
        private int initialQueue = -1;
        private float startTime;
        private float nextStepTime;

        private void Awake()
        {
            startTime = Time.realtimeSinceStartup;
            nextStepTime = startTime;
            Application.logMessageReceived += OnLogMessage;
            Debug.Log("OriginalFlow PlayMode smoke runner active.");
        }

        private void Update()
        {
            if (finished)
            {
                return;
            }

            if (controller == null)
            {
                controller = FindObjectOfType<BusGoOriginalFlowController>();
                if (controller == null)
                {
                    if (Time.realtimeSinceStartup - startTime > 5f)
                    {
                        Finish(false, "OriginalFlow PlayMode smoke failed: runtime controller was not created.");
                    }
                    return;
                }
            }

            if (!issuedStart)
            {
                controller.LoadLevel(1);
                controller.StartGameFromLogin();
                initialQueue = controller.PassengerQueueCount;
                issuedStart = true;
                Debug.Log("OriginalFlow PlayMode smoke started level 1. Vehicles=" + controller.ActiveVehicleCount + ", Queue=" + initialQueue + ".");
            }

            observedParking = observedParking || controller.ParkedVehicleCount > 0;
            observedQueueChange = observedQueueChange || (initialQueue >= 0 && controller.PassengerQueueCount < initialQueue);
            observedExit = observedExit || controller.ClearedVehicleCount > 0;

            if (controller.IsLevelCompleted || (observedParking && observedQueueChange && observedExit))
            {
                Finish(true, "Validated OriginalFlow PlayMode smoke. Completed=" + controller.IsLevelCompleted + ", Parked=" + controller.ParkedVehicleCount + ", Cleared=" + controller.ClearedVehicleCount + ", Queue=" + controller.PassengerQueueCount + ".");
                return;
            }

            if (Time.realtimeSinceStartup - startTime > TimeoutSeconds)
            {
                if (observedParking && observedQueueChange && observedExit)
                {
                    Finish(true, "Validated OriginalFlow PlayMode smoke: vehicle parked, boarded, and exited.");
                }
                else
                {
                    Finish(false, "OriginalFlow PlayMode smoke timed out before parking, boarding, and exit were observed. Parked=" + controller.ParkedVehicleCount + ", Cleared=" + controller.ClearedVehicleCount + ", Queue=" + controller.PassengerQueueCount + ".");
                }
                return;
            }

            if (Time.realtimeSinceStartup >= nextStepTime)
            {
                controller.AutoStep();
                nextStepTime = Time.realtimeSinceStartup + StepIntervalSeconds;
            }
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= OnLogMessage;
        }

        private void OnLogMessage(string condition, string stackTrace, LogType type)
        {
            if (finished)
            {
                return;
            }

            var text = (condition ?? string.Empty) + "\n" + (stackTrace ?? string.Empty);
            if (type == LogType.Exception ||
                text.Contains("MissingReferenceException") ||
                text.Contains("NullReferenceException") ||
                text.Contains("MissingComponentException") ||
                text.Contains("There are no audio listeners") ||
                text.Contains("event systems in the scene") ||
                text.Contains("Shader error") ||
                text.Contains("referenced script"))
            {
                Finish(false, "OriginalFlow PlayMode smoke failed from runtime log: " + condition);
            }
        }

        private void Finish(bool success, string message)
        {
            if (finished)
            {
                return;
            }

            finished = true;
            Application.logMessageReceived -= OnLogMessage;
            if (success)
            {
                Debug.Log(message);
            }
            else
            {
                Debug.LogError(message);
            }

#if UNITY_EDITOR
            EditorApplication.Exit(success ? 0 : 1);
#else
            Application.Quit(success ? 0 : 1);
#endif
        }
    }
}
