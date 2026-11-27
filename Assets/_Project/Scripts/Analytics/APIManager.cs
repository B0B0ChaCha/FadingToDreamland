
using System;
using System.IO;
using System.Text;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class APIManager : MonoBehaviour
{
    public static APIManager Instance { get; private set; }

    [Header("API Configuration")]
    [SerializeField]
    private string baseURL =
        "https://fading-to-dreamland.vercel.app";

    [Header("Retry Settings")]
    [SerializeField] private int requestTimeout = 15;
    [SerializeField] private float retryInterval = 30f;

    [Header("Debug Settings")]
    [SerializeField] private bool showDebugLogs = true;

    private string apiKey;
    private string pendingFolder;
    private string rejectedFolder;

    private bool isUploading;
    private bool isConfigured;

    public bool IsUploading => isUploading;

    private string SessionsURL =>
        baseURL.Trim().TrimEnd('/', '\\') + "/api/sessions";

    [Serializable]
    private class UploadResponse
    {
        public bool success;
        public bool duplicate;
        public string message;
        public string sessionID;
    }

    private void Awake()
    {
        // Singleton setup.
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        pendingFolder = Path.Combine(
            Application.persistentDataPath,
            "PendingUploads"
        );

        rejectedFolder = Path.Combine(
            Application.persistentDataPath,
            "RejectedUploads"
        );

        try
        {
            Directory.CreateDirectory(pendingFolder);
            Directory.CreateDirectory(rejectedFolder);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "[API] Unable to create upload folders: " +
                exception.Message
            );
        }
    }

    private void Start()
    {
        LoadAPIKey();

        // Retry pending uploads periodically.
        StartCoroutine(RetryPendingUploads());
    }


    private void LoadAPIKey()
    {
        string persistentKeyPath = Path.Combine(
            Application.persistentDataPath,
            "session-api-key.txt"
        );

        string streamingKeyPath = Path.Combine(
            Application.streamingAssetsPath,
            "session-api-key.txt"
        );

        apiKey = null;
        isConfigured = false;

        try
        {
            // Check for a locally configured API key.
            if (File.Exists(persistentKeyPath))
            {
                apiKey = File.ReadAllText(
                    persistentKeyPath
                ).Trim();
            }

            // Otherwise, use the key included in the build.
            if (string.IsNullOrWhiteSpace(apiKey) &&
                File.Exists(streamingKeyPath))
            {
                apiKey = File.ReadAllText(
                    streamingKeyPath
                ).Trim();
            }

            isConfigured =
                !string.IsNullOrWhiteSpace(apiKey);

            if (!isConfigured)
            {
                Debug.LogWarning(
                    "[API] API key is missing."
                );

                return;
            }

            Log("[API] Configuration loaded.");
            Log("[API] Endpoint: " + SessionsURL);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "[API] Configuration failed: " +
                exception.Message
            );
        }
    }


    // Called when a gameplay session ends.
    public void UploadSession(SessionData session)
    {
        if (session == null)
        {
            Debug.LogWarning("[API] Session is null.");
            return;
        }

        if (!Guid.TryParse(session.sessionID, out _))
        {
            Debug.LogWarning("[API] Invalid session ID.");
            return;
        }

        try
        {
            // Convert session data to JSON.
            string json = JsonUtility.ToJson(
                session,
                true
            );

            Directory.CreateDirectory(pendingFolder);

            string filePath = Path.Combine(
                pendingFolder,
                $"Session_{session.sessionID}.json"
            );

            // Save before attempting network upload.
            File.WriteAllText(filePath, json);

            Log(
                "[API] Session queued: " +
                session.sessionID
            );

            // Start uploading immediately if possible.
            TryUploadPendingSessions();
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "[API] Failed to queue session: " +
                exception.Message
            );
        }
    }

    private void TryUploadPendingSessions()
    {
        if (isUploading || !isConfigured)
            return;

        StartCoroutine(ProcessPendingUploads());
    }

    private IEnumerator RetryPendingUploads()
    {
        while (true)
        {
            if (!isConfigured)
                LoadAPIKey();

            TryUploadPendingSessions();

            yield return new WaitForSecondsRealtime(
                Mathf.Max(5f, retryInterval)
            );
        }
    }

    private IEnumerator ProcessPendingUploads()
    {
        isUploading = true;

        try
        {
            string[] files = GetPendingFiles();

            foreach (string filePath in files)
            {
                string json = ReadSessionFile(filePath);

                if (string.IsNullOrWhiteSpace(json))
                    continue;

                yield return StartCoroutine(
                    SendSession(json, filePath)
                );
            }
        }
        finally
        {
            isUploading = false;
        }
    }

    private string[] GetPendingFiles()
    {
        try
        {
            return Directory.GetFiles(
                pendingFolder,
                "Session_*.json"
            );
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "[API] Unable to retrieve pending files: " +
                exception.Message
            );

            return Array.Empty<string>();
        }
    }

    private string ReadSessionFile(string filePath)
    {
        try
        {
            return File.ReadAllText(filePath);
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "[API] Unable to read session: " +
                exception.Message
            );

            return null;
        }
    }

    private IEnumerator SendSession(
        string json,
        string filePath
    )
    {
        byte[] body = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request =
            new UnityWebRequest(SessionsURL, "POST"))
        {
            request.uploadHandler =
                new UploadHandlerRaw(body);

            request.downloadHandler =
                new DownloadHandlerBuffer();

            request.SetRequestHeader(
                "Content-Type",
                "application/json"
            );

            request.SetRequestHeader(
                "x-api-key",
                apiKey
            );

            request.timeout = requestTimeout;

            // Use the exact API endpoint.
            request.redirectLimit = 0;

            Log(
                "[API] Uploading: " +
                Path.GetFileName(filePath)
            );

            yield return request.SendWebRequest();

            long statusCode = request.responseCode;

            string responseBody =
                request.downloadHandler.text;

            if (
                request.result ==
                UnityWebRequest.Result.Success &&
                (statusCode == 200 || statusCode == 201)
            )
            {
                HandleSuccessfulResponse(
                    responseBody,
                    filePath
                );
            }
            else
            {
                Debug.LogWarning(
                    $"[API] Upload failed ({statusCode}): " +
                    request.error
                );

                Log("[API] Response: " + responseBody);

                // Invalid data should not retry forever.
                if (statusCode == 400 ||
                    statusCode == 415)
                {
                    MoveToRejectedFolder(filePath);
                }
                else if (statusCode == 401)
                {
                    // Reload credentials on the next retry.
                    isConfigured = false;

                    Debug.LogWarning(
                        "[API] Check your SESSION_API_KEY."
                    );
                }
                else
                {
                    // Keep the file for a future retry.
                    Log(
                        "[API] Session retained " +
                        "for retry."
                    );
                }
            }
        }
    }

    private void HandleSuccessfulResponse(
        string json,
        string filePath
    )
    {
        try
        {
            UploadResponse response =
                JsonUtility.FromJson<UploadResponse>(
                    json
                );

            if (response == null ||
                !response.success)
            {
                Debug.LogWarning(
                    "[API] Unexpected server response."
                );

                return;
            }

            string expectedFileName =
                $"Session_{response.sessionID}.json";

            if (Path.GetFileName(filePath) !=
                expectedFileName)
            {
                Debug.LogWarning(
                    "[API] Response session ID mismatch."
                );

                return;
            }

            if (response.duplicate)
            {
                Log(
                    "[API] Session already exists: " +
                    response.sessionID
                );
            }
            else
            {
                Log(
                    "[API] Session uploaded successfully: " +
                    response.sessionID
                );
            }

            // Remove only the pending upload copy.
            File.Delete(filePath);
        }
        catch (Exception exception)
        {
            Debug.LogWarning(
                "[API] Unable to process response: " +
                exception.Message
            );
        }
    }

    private void MoveToRejectedFolder(string filePath)
    {
        try
        {
            Directory.CreateDirectory(rejectedFolder);

            string destination = Path.Combine(
                rejectedFolder,
                Path.GetFileName(filePath)
            );

            File.Copy(
                filePath,
                destination,
                true
            );

            File.Delete(filePath);

            Debug.LogWarning(
                "[API] Invalid session moved to: " +
                destination
            );
        }
        catch (Exception exception)
        {
            Debug.LogError(
                "[API] Unable to move rejected session: " +
                exception.Message
            );
        }
    }

    private void Log(string message)
    {
        if (showDebugLogs)
            Debug.Log(message);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
